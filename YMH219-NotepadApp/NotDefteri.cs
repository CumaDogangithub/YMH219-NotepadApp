using System;
using System.Collections.Generic;
using System.Linq;

namespace YMH219_NotepadApp
{
    /// <summary>
    /// Notları bir List&lt;Not&gt; içinde tutar ve ekleme, güncelleme, silme, arama işlemlerini yapar.
    /// Arayüzden ve dosyadan bağımsızdır.
    /// </summary>
    public class NotDefteri
    {
        private readonly List<Not> notlar = new List<Not>();

        public IReadOnlyList<Not> Notlar
        {
            get { return notlar; }
        }

        /// <summary>
        /// Yeni bir not oluşturup listeye ekler. Başlık boşsa ArgumentException fırlatır.
        /// </summary>
        public Not Ekle(string baslik, string icerik, string icerikRtf, string kategori)
        {
            DateTime simdi = DateTime.Now;

            Not yeni = new Not
            {
                Baslik = BasligiDogrula(baslik),
                Icerik = icerik,
                IcerikRtf = icerikRtf,
                Kategori = kategori.Trim(),
                OlusturmaTarihi = simdi,
                DuzenlemeTarihi = simdi
            };

            notlar.Add(yeni);
            return yeni;
        }

        /// <summary>
        /// Var olan bir notu değiştirir ve düzenleme tarihini günceller. Oluşturma tarihi değişmez.
        /// </summary>
        public void Guncelle(Not guncellenecek, string baslik, string icerik, string icerikRtf, string kategori)
        {
            if (!notlar.Contains(guncellenecek))
                throw new InvalidOperationException("Güncellenecek not listede bulunamadı.");

            guncellenecek.Baslik = BasligiDogrula(baslik);
            guncellenecek.Icerik = icerik;
            guncellenecek.IcerikRtf = icerikRtf;
            guncellenecek.Kategori = kategori.Trim();
            guncellenecek.DuzenlemeTarihi = DateTime.Now;
        }

        public bool Sil(Not silinecek)
        {
            return notlar.Remove(silinecek);
        }

        /// <summary>
        /// Başlığında veya içeriğinde arama metni geçen notları döndürür. Kategori verilirse yalnızca
        /// o kategorideki notlar gelir. Sonuç, en son düzenlenen not en üstte olacak şekilde sıralıdır.
        /// </summary>
        public List<Not> Ara(string aramaMetni, string kategori)
        {
            string aranan = aramaMetni.Trim();
            IEnumerable<Not> sonuc = notlar;

            if (kategori.Length > 0)
                sonuc = sonuc.Where(n => string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase));

            if (aranan.Length > 0)
                sonuc = sonuc.Where(n => Icerir(n.Baslik, aranan) || Icerir(n.Icerik, aranan));

            return sonuc.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        /// <summary>Notlarda kullanılan kategorileri tekrarsız ve alfabetik sırada döndürür.</summary>
        public List<string> Kategoriler()
        {
            return notlar
                .Select(n => n.Kategori)
                .Where(k => k.Length > 0)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(k => k, StringComparer.CurrentCulture)
                .ToList();
        }

        /// <summary>Dosyadan yüklenen notlarla listenin tamamını değiştirir.</summary>
        public void TumunuDegistir(IEnumerable<Not> yeniNotlar)
        {
            List<Not> kopya = yeniNotlar.ToList();
            notlar.Clear();
            notlar.AddRange(kopya);
        }

        private static string BasligiDogrula(string baslik)
        {
            string temiz = baslik.Trim();
            if (temiz.Length == 0)
                throw new ArgumentException("Not başlığı boş olamaz.");

            return temiz;
        }

        /// <summary>Büyük/küçük harf ayrımı yapmadan, geçerli dilin kurallarıyla arar.</summary>
        private static bool Icerir(string metin, string aranan)
        {
            return metin.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }
    }
}
