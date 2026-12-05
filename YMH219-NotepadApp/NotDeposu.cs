using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace YMH219_NotepadApp
{
    /// <summary>
    /// Notları JSON biçiminde dosyaya kaydeder ve dosyadan geri yükler (serileştirme).
    /// </summary>
    public class NotDeposu
    {
        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions
        {
            // Dosya girintili yazılsın ki açıp okunabilsin.
            WriteIndented = true,

            // Türkçe harfler ş gibi kodlarla değil, olduğu gibi yazılsın.
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        public string DosyaYolu { get; }

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        /// <summary>
        /// Varsayılan kayıt dosyası: kullanıcının AppData klasöründe YMH219-NotepadApp\notlar.json.
        /// </summary>
        public static string VarsayilanDosyaYolu()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "YMH219-NotepadApp", "notlar.json");
        }

        /// <summary>
        /// Not listesini JSON'a serileştirip dosyaya yazar. Yazılamazsa IOException veya
        /// UnauthorizedAccessException fırlatır.
        /// </summary>
        public void Kaydet(IReadOnlyList<Not> notlar)
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(notlar, JsonSecenekleri);

            using (StreamWriter yazici = new StreamWriter(DosyaYolu, false, new UTF8Encoding(false)))
            {
                yazici.Write(json);
            }
        }

        /// <summary>
        /// Dosyadaki JSON'u okuyup not listesine çevirir.
        /// Dosya yoksa FileNotFoundException, içeriği geçerli değilse InvalidDataException fırlatır.
        /// </summary>
        public List<Not> Yukle()
        {
            if (!File.Exists(DosyaYolu))
                throw new FileNotFoundException("Kayıt dosyası bulunamadı.", DosyaYolu);

            string json;
            using (StreamReader okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                json = okuyucu.ReadToEnd();
            }

            // Boş dosya "hiç not yok" demektir.
            if (json.Trim().Length == 0)
                return new List<Not>();

            List<Not>? notlar;
            try
            {
                notlar = JsonSerializer.Deserialize<List<Not>>(json, JsonSecenekleri);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Kayıt dosyası bozuk veya beklenen biçimde değil.", ex);
            }

            if (notlar == null)
                return new List<Not>();

            notlar.RemoveAll(n => n == null);

            foreach (Not yuklenen in notlar)
                EksikAlanlariTamamla(yuklenen);

            return notlar;
        }

        /// <summary>
        /// Okunamayan kayıt dosyasını aynı klasörde farklı bir adla saklar ve yeni yolunu döndürür.
        /// Böylece sonraki kayıt bozuk dosyanın üzerine yazmaz, eski içerik de kaybolmaz.
        /// </summary>
        public string BozukDosyayiKenaraAl()
        {
            string klasor = Path.GetDirectoryName(DosyaYolu) ?? "";
            string yeniAd = Path.GetFileNameWithoutExtension(DosyaYolu)
                + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json";
            string yeniYol = Path.Combine(klasor, yeniAd);

            File.Move(DosyaYolu, yeniYol);
            return yeniYol;
        }

        /// <summary>
        /// Elle düzenlenmiş bir dosyada alanlar eksik ya da null olabilir;
        /// uygulamanın geri kalanı null ile uğraşmasın diye burada düzeltilir.
        /// </summary>
        private static void EksikAlanlariTamamla(Not yuklenen)
        {
            if (yuklenen.Baslik == null || yuklenen.Baslik.Trim().Length == 0)
                yuklenen.Baslik = "(Başlıksız not)";

            if (yuklenen.Icerik == null)
                yuklenen.Icerik = "";

            if (yuklenen.IcerikRtf == null)
                yuklenen.IcerikRtf = "";

            if (yuklenen.Kategori == null)
                yuklenen.Kategori = "";

            if (yuklenen.OlusturmaTarihi == default(DateTime))
                yuklenen.OlusturmaTarihi = DateTime.Now;

            if (yuklenen.DuzenlemeTarihi == default(DateTime))
                yuklenen.DuzenlemeTarihi = yuklenen.OlusturmaTarihi;
        }
    }
}
