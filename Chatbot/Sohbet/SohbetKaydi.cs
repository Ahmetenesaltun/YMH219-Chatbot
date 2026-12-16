using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Chatbot.Sohbet
{
    /// <summary>
    /// Sohbetin dosyaya kaydedilen hâli: model, sistem talimatı ve mesajlar.
    /// JSON olarak kaydedilip geri okunabilir; ayrıca okunabilir .txt olarak dışa aktarılabilir.
    /// </summary>
    public sealed class SohbetKaydi
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe karakterler dosyada okunur kalsın
        };

        public string Model { get; set; } = "";
        public string SistemTalimati { get; set; } = "";
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public List<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();

        public static SohbetKaydi Olustur(IChatServisi servis) => new SohbetKaydi
        {
            Model = servis.Model,
            SistemTalimati = servis.SistemTalimati,
            KayitTarihi = DateTime.Now,
            Mesajlar = servis.Gecmis.ToList()
        };

        /// <summary>Uzantı .txt ise okunabilir metin, değilse JSON olarak yazar.</summary>
        public void Kaydet(string yol)
        {
            string icerik = Path.GetExtension(yol).Equals(".txt", StringComparison.OrdinalIgnoreCase)
                ? MetinOlustur()
                : JsonSerializer.Serialize(this, JsonAyarlari);
            File.WriteAllText(yol, icerik, Encoding.UTF8);
        }

        /// <exception cref="InvalidDataException">Dosya sohbet kaydı değilse veya bozuksa.</exception>
        public static SohbetKaydi Yukle(string yol)
        {
            try
            {
                SohbetKaydi? kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(yol, Encoding.UTF8), JsonAyarlari);
                if (kayit == null || kayit.Mesajlar == null)
                    throw new InvalidDataException("Dosyada sohbet bulunamadı.");
                return kayit;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Dosya geçerli bir sohbet kaydı değil (yalnızca bu uygulamanın kaydettiği .json dosyaları açılabilir).", ex);
            }
        }

        private string MetinOlustur()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("YMH219 Chatbot — Sohbet Kaydı");
            sb.AppendLine($"Tarih: {KayitTarihi:dd.MM.yyyy HH:mm}   Model: {Model}");
            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                sb.AppendLine("Sistem talimatı: " + SistemTalimati);
            sb.AppendLine(new string('=', 60));
            foreach (Mesaj m in Mesajlar)
            {
                string kim = m.Rol == Mesaj.Kullanici ? "Sen" : "Bot";
                sb.AppendLine($"[{m.Zaman:HH:mm}] {kim}: {m.Icerik}");
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
