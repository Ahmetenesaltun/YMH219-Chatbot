using System.Net;
using System.Text;
using System.Text.Json;

namespace Chatbot.Sohbet
{
    /// <summary>
    /// Bilgisayarda yerel çalışan Ollama (https://ollama.com) üzerinden bir LLM ile sohbet eder.
    /// İstek:  POST http://localhost:11434/api/chat
    ///         { "model": "qwen2.5:3b", "stream": true, "messages": [ {"role":"system",...}, {"role":"user",...}, ... ] }
    /// Cevap:  her satırda bir JSON parçası: { "message": { "role": "assistant", "content": "Mer" }, "done": false }
    /// Bot önceki mesajları hatırlasın diye her istekte konuşma geçmişinin tamamı gönderilir.
    /// </summary>
    public sealed class ChatServisi : IChatServisi, IDisposable
    {
        public const string VarsayilanAdres = "http://localhost:11434";

        // Model ilk kez belleğe yüklenirken cevap gecikebilir; bu süre ilk yanıt satırına kadar beklenir.
        private static readonly TimeSpan ZamanAsimiSuresi = TimeSpan.FromMinutes(3);

        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly HttpClient istemci;
        private readonly List<Mesaj> gecmis = new List<Mesaj>();
        private readonly Dictionary<string, bool> dusunmeDestegi = new Dictionary<string, bool>();

        public string Ad => "Ollama (yerel)";
        public string Adres { get; }
        public string Model { get; set; } = "";
        public string SistemTalimati { get; set; } = "";
        public IReadOnlyList<Mesaj> Gecmis => gecmis;

        /// <summary>Ollama adresi OLLAMA_HOST ortam değişkeniyle değiştirilebilir (Ollama'nın kendi kuralı).</summary>
        public ChatServisi()
            : this(Environment.GetEnvironmentVariable("OLLAMA_HOST") is { Length: > 0 } adres ? AdresiDuzelt(adres) : VarsayilanAdres)
        {
        }

        public ChatServisi(string adres)
        {
            Adres = adres.TrimEnd('/');
            istemci = new HttpClient { BaseAddress = new Uri(Adres + "/"), Timeout = ZamanAsimiSuresi };
        }

        public async Task<string> GonderAsync(string mesaj, IProgress<string>? parca = null, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(mesaj))
                throw new ChatHatasi(HataTuru.GecersizGirdi, "Lütfen bir mesaj yazın.");
            if (string.IsNullOrWhiteSpace(Model))
                throw new ChatHatasi(HataTuru.GecersizGirdi, "Lütfen bir model seçin.");

            Mesaj kullaniciMesaji = new Mesaj(Mesaj.Kullanici, mesaj.Trim());
            gecmis.Add(kullaniciMesaji);
            try
            {
                string yanit = await IstekGonderAsync(parca, iptal);
                gecmis.Add(new Mesaj(Mesaj.Asistan, yanit));
                return yanit;
            }
            catch
            {
                // Yanıt alınamayan mesaj geçmişte kalmasın; kullanıcı aynı mesajı tekrar gönderebilsin.
                gecmis.Remove(kullaniciMesaji);
                throw;
            }
        }

        /// <summary>Sistem talimatı + konuşma geçmişini JSON gövdeye çevirir.</summary>
        /// <param name="dusunmeyiKapat">
        /// "Düşünen" modellerde (ör. qwen3.5) cevap öncesi uzun akıl yürütme adımını kapatır;
        /// böylece yanıt dakikalar yerine saniyeler içinde gelir.
        /// </param>
        private string IstekGovdesi(bool dusunmeyiKapat)
        {
            List<Mesaj> mesajlar = new List<Mesaj>();
            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                mesajlar.Add(new Mesaj(Mesaj.Sistem, SistemTalimati.Trim()));
            mesajlar.AddRange(gecmis);

            Dictionary<string, object> govde = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["stream"] = true,
                ["messages"] = mesajlar.Select(m => new { role = m.Rol, content = m.Icerik }).ToList()
            };
            if (dusunmeyiKapat)
                govde["think"] = false;
            return JsonSerializer.Serialize(govde, JsonAyarlari);
        }

        private async Task<string> IstekGonderAsync(IProgress<string>? parca, CancellationToken iptal)
        {
            bool dusunmeyiKapat = await DusunmeDestekliMiAsync(Model, iptal);
            using HttpRequestMessage istek = new HttpRequestMessage(HttpMethod.Post, "api/chat")
            {
                Content = new StringContent(IstekGovdesi(dusunmeyiKapat), Encoding.UTF8, "application/json")
            };

            try
            {
                // ResponseHeadersRead: yanıtın tamamını beklemeden satır satır okumaya başlanır.
                using HttpResponseMessage cevap = await istemci.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, iptal);

                if (!cevap.IsSuccessStatusCode)
                {
                    string hataMetni = HataMesajiniOku(await cevap.Content.ReadAsStringAsync(iptal));
                    if (cevap.StatusCode == HttpStatusCode.NotFound && hataMetni.Contains("not found", StringComparison.OrdinalIgnoreCase))
                        throw new ChatHatasi(HataTuru.ModelYok,
                            $"\"{Model}\" modeli bilgisayarda yüklü değil.{Environment.NewLine}" +
                            $"Komut satırında şu komutla indirebilirsiniz:  ollama pull {Model}");
                    throw new ChatHatasi(HataTuru.ServisHatasi,
                        $"Sohbet servisi hata döndürdü (HTTP {(int)cevap.StatusCode}). {hataMetni}".Trim());
                }

                await using Stream akis = await cevap.Content.ReadAsStreamAsync(iptal);
                using StreamReader okuyucu = new StreamReader(akis, Encoding.UTF8);
                StringBuilder yanit = new StringBuilder();

                string? satir;
                while ((satir = await okuyucu.ReadLineAsync(iptal)) != null)
                {
                    if (string.IsNullOrWhiteSpace(satir))
                        continue;
                    if (ParcayiCozumle(satir, out string metin))
                        break;   // "done": true
                    yanit.Append(metin);
                    if (metin.Length > 0)
                        parca?.Report(metin);
                }

                if (yanit.Length == 0)
                    throw new ChatHatasi(HataTuru.GecersizCevap, "Model boş bir yanıt döndürdü. Tekrar deneyin.");
                return yanit.ToString().Trim();
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new ChatHatasi(HataTuru.ZamanAsimi,
                    $"Sohbet servisi {ZamanAsimiSuresi.TotalMinutes:0} dakika içinde cevap vermedi. Model çok büyük olabilir veya bilgisayar yoğun olabilir.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi(HataTuru.SunucuYok,
                    $"Sohbet servisine ({Adres}) bağlanılamadı.{Environment.NewLine}{Environment.NewLine}" +
                    "Ollama'nın kurulu ve çalışır durumda olduğundan emin olun (Başlat menüsünden \"Ollama\" uygulamasını açın)." +
                    $"{Environment.NewLine}{Environment.NewLine}Ayrıntı: {ex.Message}", ex);
            }
        }

        /// <summary>Akıştaki bir satırı çözümler. Son satırsa (done = true) true döner.</summary>
        private static bool ParcayiCozumle(string satir, out string metin)
        {
            metin = "";
            try
            {
                using JsonDocument belge = JsonDocument.Parse(satir);
                JsonElement kok = belge.RootElement;

                if (kok.TryGetProperty("error", out JsonElement hata))
                    throw new ChatHatasi(HataTuru.ServisHatasi, "Model yanıt üretirken hata oluştu: " + hata.GetString());

                if (kok.TryGetProperty("message", out JsonElement mesaj) &&
                    mesaj.TryGetProperty("content", out JsonElement icerik))
                    metin = icerik.GetString() ?? "";

                return kok.TryGetProperty("done", out JsonElement bitti) && bitti.ValueKind == JsonValueKind.True;
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi(HataTuru.GecersizCevap, "Sohbet servisinden beklenmeyen biçimde bir cevap geldi.", ex);
            }
        }

        /// <summary>Hata cevabındaki { "error": "..." } alanını okur.</summary>
        private static string HataMesajiniOku(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                if (belge.RootElement.TryGetProperty("error", out JsonElement hata))
                    return hata.GetString() ?? "";
            }
            catch (JsonException)
            {
            }
            return json.Length > 200 ? json[..200] : json;
        }

        /// <summary>
        /// POST /api/show ile modelin "thinking" yeteneği olup olmadığını öğrenir (model başına bir kez sorulur).
        /// Desteklemeyen modele "think" alanı gönderilmez. Sorgu başarısız olursa false döner;
        /// asıl hata (ör. servis kapalı) sohbet isteğinde kullanıcıya bildirilir.
        /// </summary>
        private async Task<bool> DusunmeDestekliMiAsync(string model, CancellationToken iptal)
        {
            if (dusunmeDestegi.TryGetValue(model, out bool destekli))
                return destekli;
            try
            {
                string istek = JsonSerializer.Serialize(new { model });
                using HttpResponseMessage cevap = await istemci.PostAsync("api/show",
                    new StringContent(istek, Encoding.UTF8, "application/json"), iptal);
                if (!cevap.IsSuccessStatusCode)
                    return false;
                using JsonDocument belge = JsonDocument.Parse(await cevap.Content.ReadAsStringAsync(iptal));
                destekli = belge.RootElement.TryGetProperty("capabilities", out JsonElement yetenekler) &&
                           yetenekler.ValueKind == JsonValueKind.Array &&
                           yetenekler.EnumerateArray().Any(y => y.GetString() == "thinking");
                dusunmeDestegi[model] = destekli;
                return destekli;
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is JsonException || ex is InvalidOperationException ||
                                       (ex is TaskCanceledException && !iptal.IsCancellationRequested))
            {
                return false;
            }
        }

        /// <summary>GET /api/tags ile bilgisayarda yüklü modelleri listeler.</summary>
        public async Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default)
        {
            try
            {
                using HttpResponseMessage cevap = await istemci.GetAsync("api/tags", iptal);
                cevap.EnsureSuccessStatusCode();
                using JsonDocument belge = JsonDocument.Parse(await cevap.Content.ReadAsStringAsync(iptal));
                return belge.RootElement.GetProperty("models").EnumerateArray()
                    .Select(m => m.GetProperty("name").GetString() ?? "")
                    .Where(ad => ad.Length > 0)
                    .OrderBy(ad => ad)
                    .ToList();
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi(HataTuru.SunucuYok,
                    $"Model listesi alınamadı: Sohbet servisine ({Adres}) bağlanılamadı.{Environment.NewLine}" +
                    "Ollama'nın kurulu ve çalışır durumda olduğundan emin olun.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new ChatHatasi(HataTuru.ZamanAsimi, "Model listesi alınırken zaman aşımı oluştu.", ex);
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new ChatHatasi(HataTuru.GecersizCevap, "Model listesi beklenmeyen biçimde geldi.", ex);
            }
        }

        public void GecmisiTemizle() => gecmis.Clear();

        public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
        {
            gecmis.Clear();
            gecmis.AddRange(mesajlar.Where(m => m.Rol == Mesaj.Kullanici || m.Rol == Mesaj.Asistan));
        }

        /// <summary>"localhost:11434" gibi şemasız adreslere http:// ekler.</summary>
        private static string AdresiDuzelt(string adres) =>
            adres.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? adres : "http://" + adres;

        public void Dispose() => istemci.Dispose();
    }
}
