using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    /// <summary>
    /// Ana pencere: notların listelendiği, yazıldığı ve dosyaya kaydedildiği ekran.
    /// Notları NotDefteri tutar, dosya işini NotDeposu yapar; form ikisini birbirine bağlar.
    /// </summary>
    public partial class Form1 : Form
    {
        private const string TarihBicimi = "dd.MM.yyyy HH:mm";

        private readonly NotDefteri defter = new NotDefteri();
        private readonly NotDeposu depo = new NotDeposu(NotDeposu.VarsayilanDosyaYolu());

        /// <summary>Düzenleyicide açık olan not. null ise yeni bir not yazılıyor demektir.</summary>
        private Not? seciliNot;

        /// <summary>Düzenleyicideki bilgiler değişti ama henüz nota işlenmedi.</summary>
        private bool duzenleyiciDegisti;

        /// <summary>Bellekteki not listesi dosyadakinden farklı (dosyaya yazılmayı bekliyor).</summary>
        private bool dosyaGuncelDegil;

        /// <summary>Alanları kod doldururken TextChanged gibi olayların iş yapmaması için.</summary>
        private bool arayuzGuncelleniyor;

        public Form1()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        //  Açılış ve kapanış
        // ------------------------------------------------------------------

        private void Form1_Load(object sender, EventArgs e)
        {
            // Önceki oturumda kaydedilen notlar kendiliğinden geri yüklenir.
            DosyadanYukle(true);

            KategorileriYenile();
            ListeyiYenile();
            YeniNotaGec();
            KayitDurumunuGoster();

            // Uygulama açılır açılmaz yeni notun başlığı yazılabilsin.
            ActiveControl = txtBaslik;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 1) Düzenleyicide yarım kalmış bir not var mı?
            if (!DegisiklikleriSonuclandir())
            {
                e.Cancel = true;
                return;
            }

            // 2) Liste dosyaya yazıldı mı? (Otomatik kaydetme kapalıysa ya da kayıt başarısız olduysa)
            if (dosyaGuncelDegil)
            {
                DialogResult cevap = MessageBox.Show(this,
                    "Notlardaki değişiklikler dosyaya kaydedilmedi.\nÇıkmadan önce kaydedilsin mi?",
                    "Not Defteri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (cevap == DialogResult.Cancel || (cevap == DialogResult.Yes && !DosyayaYaz()))
                    e.Cancel = true;
            }
        }

        // ------------------------------------------------------------------
        //  Dosya işlemleri: Kaydet / Yükle
        // ------------------------------------------------------------------

        /// <summary>
        /// Not listesini JSON dosyasına yazar. Yazılamazsa nedenini bildirir ve false döner.
        /// </summary>
        private bool DosyayaYaz()
        {
            try
            {
                depo.Kaydet(defter.Notlar);
                dosyaGuncelDegil = false;
                KayitDurumunuGoster();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                HataGoster("Notlar dosyaya kaydedilemedi.", ex);
                return false;
            }
        }

        /// <summary>"Otomatik Kaydet" işaretliyse, her not işleminden sonra liste dosyaya yazılır.</summary>
        private void OtomatikKaydet()
        {
            if (mnuOtomatikKaydet.Checked)
                DosyayaYaz();
        }

        /// <summary>
        /// Notları JSON dosyasından okuyup listeye alır. Başarılıysa true döner.
        /// Dosya yoksa, bozuksa veya okunamıyorsa nedenini bildirir ve false döner.
        /// </summary>
        /// <param name="acilista">Uygulama açılırken yapılan otomatik yükleme mi?</param>
        private bool DosyadanYukle(bool acilista)
        {
            try
            {
                List<Not> yuklenen = depo.Yukle();
                defter.TumunuDegistir(yuklenen);
                dosyaGuncelDegil = false;
                DurumYaz(yuklenen.Count + " not dosyadan yüklendi.");
                return true;
            }
            catch (FileNotFoundException)
            {
                if (acilista)
                {
                    // İlk çalıştırmada dosyanın olmaması normaldir; hata penceresi gösterilmez.
                    DurumYaz("Kayıt dosyası henüz yok. İlk not kaydedildiğinde oluşturulacak.");
                }
                else
                {
                    // Ekrandaki notlar artık yalnızca bellekte duruyor; kaydedilmeleri gerekir.
                    dosyaGuncelDegil = defter.Notlar.Count > 0;

                    MessageBox.Show(this,
                        "Kayıt dosyası bulunamadı:\n" + depo.DosyaYolu +
                        "\n\nEkrandaki notlar değiştirilmedi. \"Dosya > Kaydet\" ile dosya yeniden oluşturulabilir.",
                        "Dosya bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DurumYaz("Yükleme yapılamadı: kayıt dosyası bulunamadı.");
                }
            }
            catch (InvalidDataException)
            {
                BozukDosyayiBildir(acilista);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Dosya var ama okunamadı. Okunamayan dosyanın üzerine yanlışlıkla yazılmasın diye
                // otomatik kaydetme kapatılır.
                mnuOtomatikKaydet.Checked = false;
                HataGoster("Kayıt dosyası okunamadı. Otomatik kaydetme kapatıldı.", ex);
            }

            return false;
        }

        /// <summary>
        /// Bozuk kayıt dosyasını farklı bir adla kenara alır ve kullanıcıya bilgi verir.
        /// </summary>
        private void BozukDosyayiBildir(bool acilista)
        {
            string aciklama = "Kayıt dosyası bozuk veya beklenen biçimde değil; notlar okunamadı.\n\n";

            try
            {
                string yeniYol = depo.BozukDosyayiKenaraAl();
                aciklama += "Dosya silinmedi, şu adla saklandı:\n" + yeniYol + "\n\n";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Kenara alınamadıysa üzerine yazılmasın diye otomatik kaydetme kapatılır.
                mnuOtomatikKaydet.Checked = false;
                aciklama += "Dosya yeniden adlandırılamadı (" + ex.Message + ").\n" +
                            "Üzerine yazılmaması için otomatik kaydetme kapatıldı.\n\n";
            }

            aciklama += acilista
                ? "Uygulama boş bir not listesiyle açılacak."
                : "Ekrandaki notlar değiştirilmedi.";

            dosyaGuncelDegil = defter.Notlar.Count > 0;

            MessageBox.Show(this, aciklama, "Kayıt dosyası okunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumYaz("Kayıt dosyası okunamadı.");
        }

        private void mnuKaydet_Click(object sender, EventArgs e)
        {
            // Düzenleyicide bekleyen değişiklik varsa önce nota işlenir, sonra tüm liste dosyaya yazılır.
            if (duzenleyiciDegisti && !DuzenleyiciBos() && !NotuKaydet())
                return;

            if (DosyayaYaz())
                DurumYaz(defter.Notlar.Count + " not dosyaya kaydedildi.");
        }

        private void mnuYukle_Click(object sender, EventArgs e)
        {
            if (!DegisiklikleriSonuclandir())
                return;

            if (dosyaGuncelDegil)
            {
                DialogResult cevap = MessageBox.Show(this,
                    "Dosyaya kaydedilmemiş değişiklikler var.\n" +
                    "Dosyadan yükleme yapılırsa bu değişiklikler kaybolur.\n\nYine de yüklensin mi?",
                    "Dosyadan yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (cevap != DialogResult.Yes)
                    return;
            }

            if (DosyadanYukle(false))
            {
                YeniNotaGec();
                KategorileriYenile();
                ListeyiYenile();
            }

            KayitDurumunuGoster();
        }

        private void mnuOtomatikKaydet_Click(object sender, EventArgs e)
        {
            if (mnuOtomatikKaydet.Checked)
            {
                DurumYaz("Otomatik kaydetme açıldı: her işlemden sonra notlar dosyaya yazılır.");

                if (dosyaGuncelDegil)
                    DosyayaYaz();
            }
            else
            {
                DurumYaz("Otomatik kaydetme kapatıldı. Kaydetmek için Dosya > Kaydet (Ctrl+S) kullanın.");
            }
        }

        private void mnuKlasoruAc_Click(object sender, EventArgs e)
        {
            string? klasor = Path.GetDirectoryName(depo.DosyaYolu);

            if (string.IsNullOrEmpty(klasor) || !Directory.Exists(klasor))
            {
                MessageBox.Show(this,
                    "Kayıt klasörü henüz oluşturulmadı. İlk kayıttan sonra şu konumda oluşur:\n" + depo.DosyaYolu,
                    "Kayıt klasörü", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(klasor) { UseShellExecute = true });
            }
            catch (Win32Exception ex)
            {
                HataGoster("Kayıt klasörü açılamadı.", ex);
            }
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ------------------------------------------------------------------
        //  Not işlemleri: ekle, düzenle, sil
        // ------------------------------------------------------------------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            if (!DegisiklikleriSonuclandir())
                return;

            YeniNotaGec();
            txtBaslik.Focus();
            DurumYaz("Yeni not: başlık ve içerik yazıp \"Notu Ekle\" düğmesine basın.");
        }

        private void btnNotuKaydet_Click(object sender, EventArgs e)
        {
            if (NotuKaydet())
                OtomatikKaydet();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
                return;

            DialogResult cevap = MessageBox.Show(this,
                "\"" + seciliNot.Baslik + "\" notu silinsin mi?\nBu işlem geri alınamaz.",
                "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return;

            string baslik = seciliNot.Baslik;
            defter.Sil(seciliNot);

            YeniNotaGec();   // silinen not düzenleyicide kalmasın
            ListeDegisti("\"" + baslik + "\" notu silindi.");
            OtomatikKaydet();
        }

        /// <summary>
        /// Düzenleyicideki bilgileri yeni not olarak ekler ya da açık olan notu günceller.
        /// Başlık boşsa kullanıcıyı uyarır ve false döner.
        /// </summary>
        private bool NotuKaydet()
        {
            bool yeniNot = seciliNot == null;
            string icerikRtf = rtbIcerik.Rtf ?? "";

            try
            {
                if (seciliNot == null)
                    seciliNot = defter.Ekle(txtBaslik.Text, rtbIcerik.Text, icerikRtf, cmbKategori.Text);
                else
                    defter.Guncelle(seciliNot, txtBaslik.Text, rtbIcerik.Text, icerikRtf, cmbKategori.Text);
            }
            catch (ArgumentException ex)
            {
                // NotDefteri boş başlığı kabul etmez.
                MessageBox.Show(this, ex.Message, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return false;
            }

            duzenleyiciDegisti = false;
            ListeDegisti("\"" + seciliNot.Baslik + "\" notu " + (yeniNot ? "eklendi." : "güncellendi."));

            // Kaydedilen not arama ya da kategori filtresi yüzünden listede görünmüyorsa filtre temizlenir.
            if (!lstNotlar.Items.Contains(seciliNot))
                FiltreleriTemizle();

            DuzenleyiciDurumunuGuncelle();
            return true;
        }

        /// <summary>
        /// Düzenleyicide kaydedilmemiş değişiklik varsa ne yapılacağını kullanıcıya sorar.
        /// Devam edilebilecekse true; kullanıcı vazgeçtiyse ya da kayıt yapılamadıysa false döner.
        /// </summary>
        private bool DegisiklikleriSonuclandir()
        {
            if (!duzenleyiciDegisti || DuzenleyiciBos())
                return true;

            DialogResult cevap = MessageBox.Show(this,
                "Düzenlediğiniz notta kaydedilmemiş değişiklikler var.\nKaydedilsin mi?",
                "Kaydedilmemiş değişiklik", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Cancel)
                return false;

            if (cevap == DialogResult.Yes)
            {
                if (!NotuKaydet())
                    return false;

                OtomatikKaydet();
                return true;
            }

            // Hayır: değişiklikler atılır, düzenleyici notun kayıtlı hâline döner.
            if (seciliNot != null)
                NotuDuzenleyicideAc(seciliNot);
            else
                YeniNotaGec();

            return true;
        }

        /// <summary>
        /// Not listesi değiştikten (ekleme, güncelleme, silme) sonra ekranı tazeler.
        /// </summary>
        private void ListeDegisti(string mesaj)
        {
            dosyaGuncelDegil = true;

            KategorileriYenile();
            ListeyiYenile();
            KayitDurumunuGoster();
            DurumYaz(mesaj);
        }

        // ------------------------------------------------------------------
        //  Liste, arama ve kategori filtresi
        // ------------------------------------------------------------------

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (arayuzGuncelleniyor)
                return;

            Not? tiklanan = lstNotlar.SelectedItem as Not;
            if (tiklanan == null || tiklanan == seciliNot)
                return;

            if (!DegisiklikleriSonuclandir())
            {
                // Kullanıcı vazgeçti: listedeki seçim, düzenleyicideki nota geri alınır.
                ListedeSec(seciliNot);
                return;
            }

            NotuDuzenleyicideAc(tiklanan);
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (!arayuzGuncelleniyor)
                ListeyiYenile();
        }

        private void cmbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!arayuzGuncelleniyor)
                ListeyiYenile();
        }

        /// <summary>
        /// ListBox'ı arama metnine ve kategori filtresine uyan notlarla doldurur.
        /// </summary>
        private void ListeyiYenile()
        {
            List<Not> gosterilecek = defter.Ara(txtAra.Text, SeciliKategoriFiltresi());

            arayuzGuncelleniyor = true;

            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not bulunan in gosterilecek)
                lstNotlar.Items.Add(bulunan);
            lstNotlar.EndUpdate();

            // Düzenleyicideki not listede görünüyorsa seçili kalır; görünmüyorsa seçim boşalır.
            lstNotlar.SelectedIndex = seciliNot == null ? -1 : lstNotlar.Items.IndexOf(seciliNot);

            arayuzGuncelleniyor = false;

            lblNotSayisi.Text = gosterilecek.Count == defter.Notlar.Count
                ? defter.Notlar.Count + " not"
                : gosterilecek.Count + " / " + defter.Notlar.Count + " not gösteriliyor";
        }

        /// <summary>Kategori kutularını notlarda kullanılan kategorilerle doldurur.</summary>
        private void KategorileriYenile()
        {
            List<string> kategoriler = defter.Kategoriler();
            string seciliFiltre = SeciliKategoriFiltresi();
            string yazilanKategori = cmbKategori.Text;

            arayuzGuncelleniyor = true;

            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add("Tüm kategoriler");
            cmbKategori.Items.Clear();

            foreach (string kategori in kategoriler)
            {
                cmbKategoriFiltre.Items.Add(kategori);
                cmbKategori.Items.Add(kategori);
            }

            // Önceden seçili filtre hâlâ varsa korunur; yoksa "Tüm kategoriler"e dönülür.
            int indeks = seciliFiltre.Length == 0 ? 0 : cmbKategoriFiltre.FindStringExact(seciliFiltre);
            cmbKategoriFiltre.SelectedIndex = indeks > 0 ? indeks : 0;

            cmbKategori.Text = yazilanKategori;

            arayuzGuncelleniyor = false;
        }

        /// <summary>Filtrede seçili kategori; "Tüm kategoriler" seçiliyse boş metin döner.</summary>
        private string SeciliKategoriFiltresi()
        {
            if (cmbKategoriFiltre.SelectedIndex <= 0)
                return "";

            return cmbKategoriFiltre.SelectedItem as string ?? "";
        }

        private void FiltreleriTemizle()
        {
            arayuzGuncelleniyor = true;
            txtAra.Clear();
            cmbKategoriFiltre.SelectedIndex = 0;
            arayuzGuncelleniyor = false;

            ListeyiYenile();
        }

        /// <summary>Olayları tetiklemeden listedeki seçimi değiştirir (null: seçim yok).</summary>
        private void ListedeSec(Not? secilecek)
        {
            arayuzGuncelleniyor = true;
            lstNotlar.SelectedIndex = secilecek == null ? -1 : lstNotlar.Items.IndexOf(secilecek);
            arayuzGuncelleniyor = false;
        }

        // ------------------------------------------------------------------
        //  Düzenleyici (başlık, kategori, içerik)
        // ------------------------------------------------------------------

        /// <summary>Düzenleyiciyi boşaltır; bundan sonra yazılanlar yeni bir not olur.</summary>
        private void YeniNotaGec()
        {
            seciliNot = null;

            arayuzGuncelleniyor = true;
            txtBaslik.Clear();
            cmbKategori.Text = "";
            DuzMetniGoster("");
            arayuzGuncelleniyor = false;

            duzenleyiciDegisti = false;
            ListedeSec(null);
            DuzenleyiciDurumunuGuncelle();
        }

        private void NotuDuzenleyicideAc(Not acilacak)
        {
            seciliNot = acilacak;

            arayuzGuncelleniyor = true;
            txtBaslik.Text = acilacak.Baslik;
            cmbKategori.Text = acilacak.Kategori;
            IcerigiGoster(acilacak);
            arayuzGuncelleniyor = false;

            duzenleyiciDegisti = false;
            ListedeSec(acilacak);
            DuzenleyiciDurumunuGuncelle();
        }

        /// <summary>
        /// Notun içeriğini düzenleyiciye yerleştirir. Biçimli (RTF) içerik varsa o kullanılır;
        /// yoksa ya da geçersizse düz metin gösterilir.
        /// </summary>
        private void IcerigiGoster(Not acilacak)
        {
            if (acilacak.IcerikRtf.Length > 0)
            {
                try
                {
                    rtbIcerik.Rtf = acilacak.IcerikRtf;
                    return;
                }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
                {
                    // Dosya elle değiştirilmiş ve RTF bozulmuş olabilir; düz metne dönülür.
                }
            }

            DuzMetniGoster(acilacak.Icerik);
        }

        private void DuzMetniGoster(string metin)
        {
            rtbIcerik.Clear();
            rtbIcerik.SelectionFont = rtbIcerik.Font;   // önceki notun kalın/italik ayarı yeni metne taşınmasın
            rtbIcerik.Text = metin;
        }

        /// <summary>Düğmeleri ve tarih satırını, düzenleyicide not açık olup olmamasına göre ayarlar.</summary>
        private void DuzenleyiciDurumunuGuncelle()
        {
            bool notAcik = seciliNot != null;

            btnNotuKaydet.Text = notAcik ? "Notu Güncelle" : "Notu Ekle";
            btnSil.Enabled = notAcik;
            mnuSil.Enabled = notAcik;
            btnDisaAktar.Enabled = notAcik;
            mnuDisaAktar.Enabled = notAcik;

            lblTarihler.Text = seciliNot == null
                ? "Yeni not (henüz eklenmedi)"
                : "Oluşturma: " + seciliNot.OlusturmaTarihi.ToString(TarihBicimi) +
                  "     Son düzenleme: " + seciliNot.DuzenlemeTarihi.ToString(TarihBicimi);
        }

        /// <summary>Yeni not ekranı tamamen boş mu? (Kaydedilecek bir şey yok.)</summary>
        private bool DuzenleyiciBos()
        {
            return seciliNot == null
                && txtBaslik.Text.Trim().Length == 0
                && cmbKategori.Text.Trim().Length == 0
                && rtbIcerik.Text.Trim().Length == 0;
        }

        /// <summary>Başlık, kategori ve içerik kutularının ortak "değişti" olayı.</summary>
        private void Duzenleyici_Degisti(object sender, EventArgs e)
        {
            if (!arayuzGuncelleniyor)
                duzenleyiciDegisti = true;
        }

        // ------------------------------------------------------------------
        //  Biçimlendirme (RichTextBox)
        // ------------------------------------------------------------------

        private void Kalin_Click(object sender, EventArgs e)
        {
            BicimiDegistir(FontStyle.Bold);
        }

        private void Italik_Click(object sender, EventArgs e)
        {
            BicimiDegistir(FontStyle.Italic);
        }

        private void AltiCizili_Click(object sender, EventArgs e)
        {
            BicimiDegistir(FontStyle.Underline);
        }

        /// <summary>
        /// Seçili metinde verilen biçim varsa kaldırır, yoksa ekler.
        /// Seçim yoksa imleçten sonra yazılacak metnin biçimi değişir.
        /// </summary>
        private void BicimiDegistir(FontStyle bicim)
        {
            Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;

            // XOR (^): biçim açıksa kapatır, kapalıysa açar.
            rtbIcerik.SelectionFont = new Font(mevcut, mevcut.Style ^ bicim);

            duzenleyiciDegisti = true;
            rtbIcerik.Focus();
        }

        // ------------------------------------------------------------------
        //  Düz metin (.txt) olarak dışa aktarma
        // ------------------------------------------------------------------

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
                return;

            if (duzenleyiciDegisti)
            {
                DialogResult cevap = MessageBox.Show(this,
                    "Notta kaydedilmemiş değişiklikler var.\nDışa aktarmadan önce not güncellensin mi?\n\n" +
                    "Hayır derseniz notun son kaydedilen hâli dışa aktarılır.",
                    "Dışa aktar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (cevap == DialogResult.Cancel)
                    return;

                if (cevap == DialogResult.Yes)
                {
                    if (!NotuKaydet())
                        return;

                    OtomatikKaydet();
                }
            }

            Not aktarilacak = seciliNot;

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Title = "Notu düz metin olarak dışa aktar";
                pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                pencere.DefaultExt = "txt";
                pencere.FileName = NotDisaAktarici.DosyaAdiOner(aktarilacak);

                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    NotDisaAktarici.DisaAktar(aktarilacak, pencere.FileName);
                    DurumYaz("Not dışa aktarıldı: " + pencere.FileName);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    HataGoster("Not dışa aktarılamadı.", ex);
                }
            }
        }

        // ------------------------------------------------------------------
        //  Kullanıcıya geri bildirim
        // ------------------------------------------------------------------

        private void mnuHakkinda_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Not Defteri\nYMH 219 Nesne Tabanlı Programlama - Ek Uygulama Ödevi\n\n" +
                "Notlar JSON biçiminde şu dosyada saklanır:\n" + depo.DosyaYolu,
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }

        private void KayitDurumunuGoster()
        {
            lblKayitDurumu.Text = dosyaGuncelDegil ? "Kaydedilmemiş değişiklik var" : "Dosya güncel";
        }

        private void HataGoster(string aciklama, Exception hata)
        {
            MessageBox.Show(this, aciklama + "\n\nAyrıntı: " + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumYaz(aciklama);
        }
    }
}
