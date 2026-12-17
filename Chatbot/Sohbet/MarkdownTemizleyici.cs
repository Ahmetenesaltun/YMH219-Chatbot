namespace Chatbot.Sohbet
{
    /// <summary>
    /// Modelin kalın yazı için kullandığı "**" işaretlerini ekranda göstermeden önce siler
    /// (sistem talimatında "Markdown kullanma" denmesine rağmen küçük modeller bazen kullanır).
    /// Yanıt parça parça geldiği için "**" iki parçaya bölünebilir ("*" + "*"); bu yüzden
    /// sonu '*' ile biten parçanın son yıldızı bir sonraki parçaya kadar bekletilir.
    /// Konuşma geçmişindeki asıl metin değişmez; yalnızca görünüm temizlenir.
    /// </summary>
    public sealed class MarkdownTemizleyici
    {
        private string bekleyen = "";

        /// <summary>Akıştan gelen bir parçayı temizleyip ekrana yazılacak hâlini döndürür.</summary>
        public string Parca(string metin)
        {
            string tum = bekleyen + metin;
            bekleyen = "";
            if (tum.EndsWith('*'))
            {
                bekleyen = "*";
                tum = tum[..^1];
            }
            return Temizle(tum);
        }

        /// <summary>Yanıt bittiğinde bekletilen karakteri (tek bir '*') geri verir.</summary>
        public string Bitir()
        {
            string kalan = bekleyen;
            bekleyen = "";
            return kalan;
        }

        /// <summary>Tamamı elde olan bir metindeki "**" işaretlerini siler.</summary>
        public static string Temizle(string metin) => metin.Replace("**", "");
    }
}
