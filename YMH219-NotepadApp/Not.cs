using System;

namespace YMH219_NotepadApp
{
    /// <summary>
    /// Tek bir not: başlık, içerik, kategori ve oluşturma/düzenleme tarihleri.
    /// Özellikleri public get/set olduğu için System.Text.Json ile doğrudan serileştirilir.
    /// </summary>
    public class Not
    {
        public string Baslik { get; set; } = "";

        /// <summary>Notun düz metin içeriği. Arama ve .txt dışa aktarma bu alanı kullanır.</summary>
        public string Icerik { get; set; } = "";

        /// <summary>Kalın, italik gibi biçimlendirmeyi de taşıyan RTF içerik.</summary>
        public string IcerikRtf { get; set; } = "";

        /// <summary>Notun kategorisi; kategori verilmediyse boştur.</summary>
        public string Kategori { get; set; } = "";

        public DateTime OlusturmaTarihi { get; set; }

        public DateTime DuzenlemeTarihi { get; set; }

        /// <summary>ListBox her notu bu metinle gösterir.</summary>
        public override string ToString()
        {
            return Kategori.Length == 0 ? Baslik : Baslik + "  [" + Kategori + "]";
        }
    }
}
