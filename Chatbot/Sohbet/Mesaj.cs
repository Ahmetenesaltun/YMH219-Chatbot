using System.Text.Json.Serialization;

namespace Chatbot.Sohbet
{
    /// <summary>
    /// Sohbetteki tek bir mesaj. Ollama'nın /api/chat isteğindeki "messages" dizisinin elemanıyla
    /// aynı biçimdedir: { "role": "user", "content": "..." }
    /// </summary>
    public sealed class Mesaj
    {
        public const string Sistem = "system";
        public const string Kullanici = "user";
        public const string Asistan = "assistant";

        [JsonPropertyName("role")]
        public string Rol { get; set; } = Kullanici;

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = "";

        /// <summary>Arayüzde ve kayıt dosyasında kullanılır; servise gönderilmez.</summary>
        [JsonPropertyName("zaman")]
        public DateTime Zaman { get; set; } = DateTime.Now;

        public Mesaj()
        {
        }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }
    }
}
