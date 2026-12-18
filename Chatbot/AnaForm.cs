using Chatbot.Sohbet;

namespace Chatbot
{
    /// <summary>
    /// Ana pencere. Sohbet mantığı (istek, JSON, geçmiş) ChatServisi'ndedir;
    /// form yalnızca mesajları gösterir ve kullanıcı işlemlerini servise iletir.
    /// </summary>
    public partial class AnaForm : Form
    {
        private const string Baslik = "YMH219 Chatbot — LLM ile Sohbet";
        private const string TercihEdilenModel = "qwen3.5:4b";

        /// <summary>Hazır roller (sistem talimatları). Son seçenekte kullanıcı kendi talimatını yazar.</summary>
        private static readonly (string Ad, string Talimat)[] Roller =
        {
            ("Ders asistanı (Nesne Tabanlı Programlama)",
             "Sen Nesne Tabanlı Programlama (C#) dersinde öğrencilere yardım eden bir ders asistanısın. " +
             "Türkçe, kısa ve anlaşılır cevaplar ver; gerektiğinde küçük C# kod örnekleri kullan. Markdown kullanma, düz metin yaz."),
            ("Genel asistan",
             "Sen yardımsever bir asistansın. Kullanıcının yazdığı dilde kısa ve net cevaplar ver. Markdown kullanma, düz metin yaz."),
            ("İngilizce pratik arkadaşı",
             "You are a friendly English conversation partner. Reply in simple English and gently correct the user's mistakes. Use plain text, no Markdown."),
            ("Özel (kendi talimatınızı yazın)", "")
        };

        private readonly ChatServisi servis = new ChatServisi();
        private CancellationTokenSource? iptalKaynagi;

        public AnaForm()
        {
            InitializeComponent();
            Text = Baslik;

            foreach (var rol in Roller)
                cmbRol.Items.Add(rol.Ad);
            cmbRol.SelectedIndex = 0;   // txtTalimat'ı da doldurur

            txtMesaj.KeyDown += txtMesaj_KeyDown;
            Load += async (s, e) =>
            {
                ActiveControl = txtMesaj;   // açılışta imleç mesaj kutusunda olsun
                await ModelleriYukleAsync();
            };
            FormClosing += (s, e) => { iptalKaynagi?.Cancel(); servis.Dispose(); };

            SistemNotu($"Servis: {servis.Ad} — {servis.Adres}. Mesajınızı yazıp Enter'a basın (Shift+Enter: yeni satır, /temizle: geçmişi siler).");
            IslemDurumu(false);
            MesajSayisiniGoster();
        }

        // ---------------- Modeller ----------------

        private async Task ModelleriYukleAsync()
        {
            string? onceki = cmbModel.SelectedItem as string;
            btnYenile.Enabled = false;
            DurumYaz("Yüklü modeller alınıyor...");
            try
            {
                List<string> modeller = await servis.ModelleriGetirAsync();
                cmbModel.Items.Clear();
                cmbModel.Items.AddRange(modeller.Cast<object>().ToArray());

                if (modeller.Count == 0)
                {
                    DurumYaz($"Ollama çalışıyor ama yüklü model yok. Komut satırında: ollama pull {TercihEdilenModel}", hata: true);
                    return;
                }
                cmbModel.SelectedItem = modeller.Contains(onceki ?? "") ? onceki
                    : modeller.FirstOrDefault(m => m == TercihEdilenModel) ?? modeller[0];
                DurumYaz($"Hazır. {modeller.Count} model bulundu.");
            }
            catch (ChatHatasi ex)
            {
                DurumYaz("Servise ulaşılamadı — Ollama çalışıyor mu?", hata: true);
                SistemNotu(ex.Message.Replace(Environment.NewLine, " "), hata: true);
            }
            finally
            {
                btnYenile.Enabled = iptalKaynagi == null;
            }
        }

        private async void btnYenile_Click(object? sender, EventArgs e) => await ModelleriYukleAsync();

        private void cmbModel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            servis.Model = cmbModel.SelectedItem as string ?? "";
            if (servis.Model.Length > 0)
                DurumYaz($"Model: {servis.Model}");
        }

        // ---------------- Rol / sistem talimatı ----------------

        private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbRol.SelectedIndex < 0)
                return;
            bool ozel = Roller[cmbRol.SelectedIndex].Talimat.Length == 0;
            if (!ozel)
                txtTalimat.Text = Roller[cmbRol.SelectedIndex].Talimat;
            else
                txtTalimat.Focus();
        }

        private void txtTalimat_TextChanged(object? sender, EventArgs e)
        {
            // Talimat bir sonraki mesajdan itibaren geçerli olur.
            servis.SistemTalimati = txtTalimat.Text;
        }

        // ---------------- Mesaj gönderme ----------------

        private void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;   // Enter gönderir, Shift+Enter yeni satır ekler
                btnGonder.PerformClick();
            }
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            if (iptalKaynagi != null)
                return;   // önceki yanıt sürüyor

            string metin = txtMesaj.Text.Trim();
            if (metin.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                GecmisiTemizle();
                return;
            }
            if (metin.Length == 0)
            {
                DurumYaz("Lütfen bir mesaj yazın.", hata: true);
                return;
            }

            using CancellationTokenSource kaynak = new CancellationTokenSource();
            iptalKaynagi = kaynak;
            IslemDurumu(true);
            txtMesaj.Clear();
            MesajBasligi("Sen", Color.FromArgb(0, 90, 170));
            MetinEkle(metin + Environment.NewLine);
            MesajBasligi($"Bot ({servis.Model})", Color.FromArgb(0, 128, 80));
            DurumYaz("Bot yazıyor...");

            bool parcaGeldi = false;
            System.Diagnostics.Stopwatch sure = System.Diagnostics.Stopwatch.StartNew();   // yanıt süresini ölçer
            MarkdownTemizleyici temizleyici = new MarkdownTemizleyici();
            // Progress<T> parçaları arayüz iş parçacığına taşır; yanıt yazıldıkça ekranda görünür.
            Progress<string> parca = new Progress<string>(p =>
            {
                parcaGeldi = true;
                MetinEkle(temizleyici.Parca(p));
            });

            try
            {
                await servis.GonderAsync(metin, parca, kaynak.Token);
                await Task.Yield();   // son parçanın ekrana yazılmasını bekle
                MetinEkle(temizleyici.Bitir() + Environment.NewLine);
                sure.Stop();
                DurumYaz($"Yanıt tamamlandı ({sure.Elapsed.TotalSeconds:0.0} sn).");
            }
            catch (OperationCanceledException)
            {
                YanitAlinamadi(metin, parcaGeldi, "Yanıt durduruldu.");
            }
            catch (ChatHatasi ex)
            {
                IslemDurumu(false);
                YanitAlinamadi(metin, parcaGeldi, "Yanıt alınamadı: " + IlkSatir(ex.Message));
                MessageBox.Show(this, ex.Message, HataBasligi(ex.Tur), MessageBoxButtons.OK,
                    ex.Tur == HataTuru.GecersizGirdi ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir durumda bile uygulama kapanmaz.
                IslemDurumu(false);
                YanitAlinamadi(metin, parcaGeldi, "Beklenmeyen hata: " + ex.Message);
                MessageBox.Show(this, "Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                iptalKaynagi = null;
                IslemDurumu(false);
                MesajSayisiniGoster();
                txtMesaj.Focus();
            }
        }

        /// <summary>Başarısız mesaj geçmişe eklenmez; kullanıcı tekrar gönderebilsin diye kutuya geri konur.</summary>
        private void YanitAlinamadi(string metin, bool parcaGeldi, string neden)
        {
            if (parcaGeldi)
                MetinEkle(Environment.NewLine);
            SistemNotu(neden + " Bu mesaj konuşma geçmişine eklenmedi.", hata: true);
            DurumYaz(neden, hata: true);
            if (txtMesaj.TextLength == 0)
                txtMesaj.Text = metin;
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            iptalKaynagi?.Cancel();
        }

        // ---------------- Geçmiş ----------------

        private void btnTemizle_Click(object? sender, EventArgs e) => GecmisiTemizle();

        private void GecmisiTemizle()
        {
            servis.GecmisiTemizle();
            rtbSohbet.Clear();
            SistemNotu("Konuşma geçmişi temizlendi; bot önceki mesajları artık hatırlamaz.");
            DurumYaz("Geçmiş temizlendi.");
            MesajSayisiniGoster();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (servis.Gecmis.Count == 0)
            {
                DurumYaz("Kaydedilecek mesaj yok.", hata: true);
                return;
            }
            using SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "Sohbeti kaydet",
                Filter = "Sohbet kaydı (*.json)|*.json|Metin dosyası (*.txt)|*.txt",
                FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmm}.json"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                SohbetKaydi.Olustur(servis).Kaydet(dlg.FileName);
                DurumYaz($"{servis.Gecmis.Count} mesaj kaydedildi: {dlg.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Dosya kaydedilemedi:" + Environment.NewLine + ex.Message, "Kaydetme hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAc_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "Kayıtlı sohbeti aç",
                Filter = "Sohbet kaydı (*.json)|*.json"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                SohbetKaydi kayit = SohbetKaydi.Yukle(dlg.FileName);
                servis.GecmisiYukle(kayit.Mesajlar);
                if (kayit.SistemTalimati.Length > 0)
                {
                    cmbRol.SelectedIndex = Array.FindIndex(Roller, r => r.Talimat == kayit.SistemTalimati) is int i and >= 0 ? i : Roller.Length - 1;
                    txtTalimat.Text = kayit.SistemTalimati;
                }
                if (cmbModel.Items.Contains(kayit.Model))
                    cmbModel.SelectedItem = kayit.Model;
                SohbetiYenidenCiz();
                SistemNotu($"Sohbet yüklendi ({kayit.KayitTarihi:dd.MM.yyyy HH:mm}). Bot bu mesajların bağlamıyla devam eder.");
                DurumYaz($"{servis.Gecmis.Count} mesaj yüklendi.");
                MesajSayisiniGoster();
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Sohbet açılamadı:" + Environment.NewLine + ex.Message, "Açma hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SohbetiYenidenCiz()
        {
            rtbSohbet.Clear();
            foreach (Mesaj m in servis.Gecmis)
            {
                if (m.Rol == Mesaj.Kullanici)
                    MesajBasligi("Sen", Color.FromArgb(0, 90, 170), m.Zaman);
                else
                    MesajBasligi("Bot", Color.FromArgb(0, 128, 80), m.Zaman);
                MetinEkle(MarkdownTemizleyici.Temizle(m.Icerik) + Environment.NewLine);
            }
        }

        // ---------------- Görünüm yardımcıları ----------------

        private void MesajBasligi(string kim, Color renk, DateTime? zaman = null)
        {
            if (rtbSohbet.TextLength > 0)
                MetinEkle(Environment.NewLine);
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.AppendText($"{kim}  ");
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Regular);
            rtbSohbet.SelectionColor = SystemColors.GrayText;
            rtbSohbet.AppendText($"{zaman ?? DateTime.Now:HH:mm}{Environment.NewLine}");
            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
        }

        private void MetinEkle(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
            rtbSohbet.AppendText(metin);
            rtbSohbet.ScrollToCaret();
        }

        private void SistemNotu(string metin, bool hata = false)
        {
            if (rtbSohbet.TextLength > 0)
                MetinEkle(Environment.NewLine);
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Italic);
            rtbSohbet.SelectionColor = hata ? Color.Firebrick : SystemColors.GrayText;
            rtbSohbet.AppendText((hata ? "⚠ " : "ℹ ") + metin + Environment.NewLine);
            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
            rtbSohbet.ScrollToCaret();
        }

        /// <summary>Yanıt beklenirken çift gönderimi engeller, ilerleme göstergesini açar.</summary>
        private void IslemDurumu(bool suruyor)
        {
            btnGonder.Enabled = !suruyor;
            btnDurdur.Enabled = suruyor;
            cmbModel.Enabled = btnYenile.Enabled = cmbRol.Enabled = !suruyor;
            txtTalimat.ReadOnly = suruyor;
            btnTemizle.Enabled = btnKaydet.Enabled = btnAc.Enabled = !suruyor;
            pbIslem.Visible = suruyor;
            Text = suruyor ? Baslik + " — Bot yazıyor..." : Baslik;
        }

        private void DurumYaz(string mesaj, bool hata = false)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
        }

        private void MesajSayisiniGoster()
        {
            lblMesajSayisi.Text = $"Geçmiş: {servis.Gecmis.Count} mesaj";
        }

        private static string HataBasligi(HataTuru tur) => tur switch
        {
            HataTuru.GecersizGirdi => "Eksik bilgi",
            HataTuru.SunucuYok => "Servise ulaşılamadı",
            HataTuru.ModelYok => "Model bulunamadı",
            HataTuru.ZamanAsimi => "Zaman aşımı",
            HataTuru.GecersizCevap => "Geçersiz servis cevabı",
            _ => "Servis hatası"
        };

        private static string IlkSatir(string metin)
        {
            int i = metin.IndexOfAny(new[] { '\r', '\n' });
            return i < 0 ? metin : metin[..i];
        }
    }
}
