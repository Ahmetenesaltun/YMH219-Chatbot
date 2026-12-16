namespace Chatbot.Sohbet
{
    /// <summary>Sohbet isteğinin neden başarısız olduğunu belirtir.</summary>
    public enum HataTuru
    {
        GecersizGirdi,   // boş mesaj, model seçilmemiş
        SunucuYok,       // Ollama çalışmıyor / adrese ulaşılamıyor
        ModelYok,        // seçilen model bilgisayarda yüklü değil
        ZamanAsimi,      // servis belirlenen sürede cevap vermedi
        ServisHatasi,    // servis hata kodu döndürdü
        GecersizCevap    // JSON beklenen biçimde değil
    }

    /// <summary>
    /// ChatServisi'nin fırlattığı tek istisna türü. Form ağ/JSON ayrıntılarını bilmeden
    /// yalnızca bu istisnayı yakalayıp kullanıcıya anlaşılır bir mesaj gösterir.
    /// </summary>
    public sealed class ChatHatasi : Exception
    {
        public HataTuru Tur { get; }

        public ChatHatasi(HataTuru tur, string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
            Tur = tur;
        }
    }
}
