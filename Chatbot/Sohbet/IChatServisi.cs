namespace Chatbot.Sohbet
{
    /// <summary>
    /// Sohbet servislerinin ortak sözleşmesi. Form bu arayüze göre yazıldığı için
    /// yerel Ollama yerine bir bulut API'sine geçmek yalnızca yeni bir sınıf yazmayı gerektirir.
    /// </summary>
    public interface IChatServisi
    {
        /// <summary>Arayüzde gösterilecek servis adı.</summary>
        string Ad { get; }

        /// <summary>Kullanılacak model (ör. "qwen2.5:3b").</summary>
        string Model { get; set; }

        /// <summary>Bota verilen rol/sistem talimatı. Boşsa gönderilmez.</summary>
        string SistemTalimati { get; set; }

        /// <summary>Konuşma geçmişi (kullanıcı ve bot mesajları, eskiden yeniye).</summary>
        IReadOnlyList<Mesaj> Gecmis { get; }

        /// <summary>Mesajı geçmişle birlikte gönderir; yanıt parça parça geldikçe <paramref name="parca"/> bildirilir.</summary>
        /// <returns>Botun tam yanıtı.</returns>
        /// <exception cref="ChatHatasi">Girdi geçersizse veya servis/ağ hatası olursa.</exception>
        /// <exception cref="OperationCanceledException">Kullanıcı yanıtı durdurursa.</exception>
        Task<string> GonderAsync(string mesaj, IProgress<string>? parca = null, CancellationToken iptal = default);

        /// <summary>Kullanılabilir modellerin adları.</summary>
        Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default);

        /// <summary>Konuşma geçmişini siler (bot önceki mesajları unutur).</summary>
        void GecmisiTemizle();

        /// <summary>Kayıttan okunan bir geçmişi yükler.</summary>
        void GecmisiYukle(IEnumerable<Mesaj> mesajlar);
    }
}
