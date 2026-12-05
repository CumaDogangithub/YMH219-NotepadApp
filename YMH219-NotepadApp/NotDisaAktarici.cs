using System;
using System.IO;
using System.Linq;
using System.Text;

namespace YMH219_NotepadApp
{
    /// <summary>
    /// Bir notu düz metin (.txt) dosyası olarak dışa aktarır.
    /// </summary>
    public static class NotDisaAktarici
    {
        private const string TarihBicimi = "dd.MM.yyyy HH:mm";

        /// <summary>
        /// Notun başlığını, kategorisini, tarihlerini ve düz metin içeriğini dosyaya yazar.
        /// Yazılamazsa IOException veya UnauthorizedAccessException fırlatır.
        /// </summary>
        public static void DisaAktar(Not aktarilacak, string dosyaYolu)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8))
            {
                yazici.WriteLine(aktarilacak.Baslik);
                yazici.WriteLine(new string('=', Math.Max(10, aktarilacak.Baslik.Length)));

                if (aktarilacak.Kategori.Length > 0)
                    yazici.WriteLine("Kategori: " + aktarilacak.Kategori);

                yazici.WriteLine("Oluşturma: " + aktarilacak.OlusturmaTarihi.ToString(TarihBicimi));
                yazici.WriteLine("Son düzenleme: " + aktarilacak.DuzenlemeTarihi.ToString(TarihBicimi));
                yazici.WriteLine();
                yazici.WriteLine(SatirSonlariniDuzelt(aktarilacak.Icerik));
            }
        }

        /// <summary>
        /// Not başlığından dosya adı önerir; dosya adında kullanılamayan karakterler '_' yapılır.
        /// </summary>
        public static string DosyaAdiOner(Not aktarilacak)
        {
            char[] gecersiz = Path.GetInvalidFileNameChars();
            string ad = new string(aktarilacak.Baslik.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray()).Trim();

            if (ad.Length == 0)
                ad = "not";

            return ad + ".txt";
        }

        /// <summary>
        /// RichTextBox satırları yalnızca '\n' ile ayırır; metin dosyasında işletim sisteminin
        /// satır sonu kullanılır ki Not Defteri gibi programlar satırları doğru göstersin.
        /// </summary>
        private static string SatirSonlariniDuzelt(string metin)
        {
            return metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine).TrimEnd();
        }
    }
}
