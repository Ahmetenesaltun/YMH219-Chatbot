# YMH219-Chatbot — LLM ile Sohbet Botu

Bilgisayarda yerel çalışan bir büyük dil modeline (LLM) bağlanıp kullanıcıyla sohbet eden **Windows Forms** uygulaması.
Model **Ollama** üzerinden ücretsiz ve internetsiz çalışır. Uygulama, `HttpClient` ile Ollama'ya **POST** isteği gönderir,
istek gövdesini `System.Text.Json` ile hazırlar ve **konuşma geçmişinin tamamını** her istekte göndererek
botun önceki mesajların bağlamını korumasını sağlar. Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir.

> Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Kullanılan teknolojiler / NuGet paketleri

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 10 (`net10.0-windows`), Windows Forms | Arayüz: `RichTextBox` (sohbet), `TextBox`, `ComboBox`, `StatusStrip` |
| `System.Net.Http.HttpClient` | Ollama'ya POST (`/api/chat`, `/api/show`) ve GET (`/api/tags`) istekleri |
| `async` / `await`, `IProgress<string>`, `CancellationToken` | Arayüz donmadan yanıtı parça parça (akış hâlinde) gösterme, yanıtı durdurma |
| `System.Text.Json` | İstek gövdesini serileştirme, akıştaki JSON satırlarını çözümleme, sohbeti dosyaya kaydetme |
| `List<Mesaj>` koleksiyonu | Konuşma geçmişi (bağlam yönetimi) |

**Ek NuGet paketi kullanılmadı** — yukarıdakilerin hepsi .NET ile birlikte gelir.

### Tercih edilen model servisi: Ollama (yerel, ücretsiz)

| Bilgi | Değer |
|---|---|
| Servis | Ollama — <https://ollama.com> (bilgisayarda yerel çalışır, `http://localhost:11434`) |
| Varsayılan model | **`qwen3.5:4b`** (~3,3 GB, Türkçe dahil çok dilli). Bilgisayardaki diğer modeller listeden seçilebilir. |
| İstek | `POST /api/chat` → `{ "model": "...", "stream": true, "think": false, "messages": [ {"role":"system",...}, {"role":"user",...}, {"role":"assistant",...}, ... ] }` |
| Cevap | Her satırda bir JSON parçası: `{ "message": { "content": "..." }, "done": false }` |
| API anahtarı | **Gerekmez.** Depoda gizli bilgi yoktur. Bulut tabanlı bir API'ye geçilirse anahtar yerel bir dosyada tutulmalıdır; `ayarlar.local.json`, `appsettings.local.json`, `.env` ve `*.key` dosyaları `.gitignore` ile hariç tutulmuştur. |

`think: false`: `qwen3.5` gibi "düşünen" modeller cevaptan önce uzun bir akıl yürütme metni üretir
(bu bilgisayarda bir cevap ~150 sn sürdü). Uygulama `/api/show` ile modelin bu yeteneğini sorgular ve
destekleyen modellerde düşünmeyi kapatır; yanıt ~1-2 saniyede gelir.

## Kurulum ve çalıştırma

1. **Ollama'yı kurun:** <https://ollama.com/download> (veya `winget install Ollama.Ollama`). Kurulumdan sonra Ollama arka planda çalışır.
2. **Modeli indirin** (komut satırında, bir kez): `ollama pull qwen3.5:4b`
3. `git clone https://github.com/Ahmetenesaltun/YMH219-Chatbot.git`
4. `Chatbot.sln` dosyasını **Visual Studio 2022 (17.12+) / 2026** ile açın (.NET 10 SDK) ve **F5** ile çalıştırın.
5. Model ve bot rolü otomatik seçilir. Mesajınızı yazıp **Enter**'a basın (Shift+Enter: yeni satır).

Ollama farklı bir adreste çalışıyorsa `OLLAMA_HOST` ortam değişkeniyle adres verilebilir.

## Uygulamanın temel özellikleri

- Kullanıcı mesaj yazıp gönderir; botun yanıtı **yazıldıkça** (akış hâlinde) sohbet alanında görünür
- **Konuşma geçmişi** `ChatServisi` içindeki `List<Mesaj>` koleksiyonunda tutulur ve her istekte gönderilir → bot önceki mesajları hatırlar (ekran görüntüsü 1'de adı ve önceki soruyu hatırlıyor)
- **Hata yönetimi** (uygulama hiçbir durumda kapanmaz):
  - Ollama kapalı / adrese ulaşılamıyor (`HttpRequestException`) → *Servise ulaşılamadı* mesajı
  - seçilen model yüklü değil (HTTP 404) → `ollama pull <model>` komutunu öneren mesaj
  - 3 dakika içinde cevap yok → *Zaman aşımı*; beklenmeyen JSON → *Geçersiz servis cevabı*
  - boş mesaj / model seçilmemiş → uyarı
  - yanıt alınamayan mesaj geçmişe **eklenmez** ve tekrar gönderilebilmesi için mesaj kutusuna geri konur
- Model talimata rağmen Markdown kalın yazı (`**...**`) kullanırsa yıldızlar sohbet alanında gösterilmez
- **Kullanıcı geri bildirimi:** başlıkta ve durum çubuğunda "Bot yazıyor...", ilerleme göstergesi, yanıtın kaç saniye sürdüğü (`Stopwatch`), geçmişteki mesaj sayısı; yanıt sürerken Gönder ve diğer düğmeler pasif, **Durdur** aktif
- **İsteğe bağlı geliştirmeler (hepsi yapıldı):**
  - Bota **sistem talimatı / rol** verme: hazır roller (*Ders asistanı*, *Genel asistan*, *İngilizce pratik arkadaşı*) veya kendi talimatınız
  - Sohbet geçmişini **dosyaya kaydetme** (.json / .txt) ve **.json'dan geri okuma** (bot yüklenen bağlamla devam eder)
  - Kullanılacak **modeli seçme** (Ollama'daki yüklü modeller `/api/tags` ile listelenir, *Yenile* ile güncellenir)
  - **Geçmişi temizleme** komutu: *Geçmişi Temizle* düğmesi veya mesaj kutusuna `/temizle` yazmak

### Sınıf tasarımı

| Sınıf | Görevi |
|---|---|
| `Sohbet/IChatServisi` | Sohbet servislerinin ortak arayüzü (`GonderAsync`, `ModelleriGetirAsync`, `GecmisiTemizle`, `Gecmis`, `Model`, `SistemTalimati`) |
| `Sohbet/ChatServisi` | **Sohbet mantığının kapsüllendiği sınıf:** konuşma geçmişi, JSON gövde hazırlama, `HttpClient` ile POST, akış yanıtını çözümleme, ağ/servis hatalarını `ChatHatasi`'na çevirme |
| `Sohbet/Mesaj` | Bir mesaj: rol (`system`/`user`/`assistant`), içerik, zaman — Ollama'nın beklediği JSON biçiminde |
| `Sohbet/ChatHatasi` + `HataTuru` | Servisin fırlattığı tek istisna türü; form hatanın türüne göre başlık seçer |
| `Sohbet/MarkdownTemizleyici` | Modelin kullandığı `**kalın**` işaretlerini akış hâlindeki yanıtta (parçalara bölünse bile) ekrana yazmadan önce siler |
| `Sohbet/SohbetKaydi` | Sohbeti (model, talimat, mesajlar) .json/.txt olarak kaydeder ve geri okur |
| `AnaForm` | Arayüz; ağ, JSON ve dosya işlerini yukarıdaki sınıflara devreder |

Form servisi `IChatServisi` arayüzü üzerinden kullanır; bulut tabanlı bir API'ye geçmek için yalnızca
bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.

## Ekran görüntüleri

**Bağlamı koruyan sohbet** — bot, ikinci mesajda kullanıcının adını ve önceki soruyu hatırlıyor:

![Sohbet ve bağlam](docs/screenshots/1-sohbet-baglam.png)

**Servise erişilemediğinde** — Ollama kapatıldıktan sonra mesaj gönderildi; uygulama çökmeden anlaşılır bir hata
mesajı gösteriyor ve mesajı tekrar gönderilebilmesi için kutuya geri koyuyor:

![Servis hatası](docs/screenshots/2-servis-hatasi.png)

## Bilinen sınırlamalar / geliştirme notları

- Uygulamanın çalışması için bilgisayarda **Ollama kurulu ve çalışır** olmalı, en az bir model indirilmiş olmalıdır.
- Küçük bir yerel model (4 milyar parametre) kullanıldığı için cevaplar bazen **hatalı veya eksik** olabilir; bot bilgisi doğrulanmadan kullanılmamalıdır.
- Model ilk mesajda belleğe yüklenirken ilk cevap birkaç saniye (ekran kartı yoksa daha uzun) gecikebilir.
- Her istekte geçmişin tamamı gönderildiği için çok uzun sohbetlerde istek büyür ve model en eski mesajları dikkate almayabilir; gerektiğinde *Geçmişi Temizle* kullanılmalıdır.
- "Düşünen" modellerde düşünme adımı hız için kapatılmıştır.
- Uygulama yalnızca eğitsel amaçlıdır; zararlı/istismar amaçlı içerik üretmek için kullanılmamalıdır.

## Öğrenci

**Ahmet Enes Altun** — Öğrenci No: **250542020**
