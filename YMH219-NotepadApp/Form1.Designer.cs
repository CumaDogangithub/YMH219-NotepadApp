namespace YMH219_NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYukle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyirici1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuOtomatikKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKlasoruAc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyirici2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNot = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYeniNot = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSil = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyirici3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDisaAktar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBicim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKalin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItalik = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAltiCizili = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHakkinda = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblNotSayisi = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblKayitDurumu = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblKategoriFiltre = new System.Windows.Forms.Label();
            this.cmbKategoriFiltre = new System.Windows.Forms.ComboBox();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.lstNotlar = new System.Windows.Forms.ListBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.btnKalin = new System.Windows.Forms.Button();
            this.btnItalik = new System.Windows.Forms.Button();
            this.btnAltiCizili = new System.Windows.Forms.Button();
            this.lblTarihler = new System.Windows.Forms.Label();
            this.rtbIcerik = new System.Windows.Forms.RichTextBox();
            this.btnNotuKaydet = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDosya,
            this.mnuNot,
            this.mnuBicim,
            this.mnuYardim});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            //
            // mnuDosya
            //
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKaydet,
            this.mnuYukle,
            this.mnuAyirici1,
            this.mnuOtomatikKaydet,
            this.mnuKlasoruAc,
            this.mnuAyirici2,
            this.mnuCikis});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(51, 20);
            this.mnuDosya.Text = "&Dosya";
            //
            // mnuKaydet
            //
            this.mnuKaydet.Name = "mnuKaydet";
            this.mnuKaydet.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuKaydet.Size = new System.Drawing.Size(240, 22);
            this.mnuKaydet.Text = "&Kaydet (dosyaya yaz)";
            this.mnuKaydet.Click += new System.EventHandler(this.mnuKaydet_Click);
            //
            // mnuYukle
            //
            this.mnuYukle.Name = "mnuYukle";
            this.mnuYukle.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuYukle.Size = new System.Drawing.Size(240, 22);
            this.mnuYukle.Text = "&Yükle (dosyadan oku)";
            this.mnuYukle.Click += new System.EventHandler(this.mnuYukle_Click);
            //
            // mnuAyirici1
            //
            this.mnuAyirici1.Name = "mnuAyirici1";
            this.mnuAyirici1.Size = new System.Drawing.Size(237, 6);
            //
            // mnuOtomatikKaydet
            //
            this.mnuOtomatikKaydet.Checked = true;
            this.mnuOtomatikKaydet.CheckOnClick = true;
            this.mnuOtomatikKaydet.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuOtomatikKaydet.Name = "mnuOtomatikKaydet";
            this.mnuOtomatikKaydet.Size = new System.Drawing.Size(240, 22);
            this.mnuOtomatikKaydet.Text = "&Otomatik Kaydet";
            this.mnuOtomatikKaydet.Click += new System.EventHandler(this.mnuOtomatikKaydet_Click);
            //
            // mnuKlasoruAc
            //
            this.mnuKlasoruAc.Name = "mnuKlasoruAc";
            this.mnuKlasoruAc.Size = new System.Drawing.Size(240, 22);
            this.mnuKlasoruAc.Text = "Kayıt Klasörünü &Aç";
            this.mnuKlasoruAc.Click += new System.EventHandler(this.mnuKlasoruAc_Click);
            //
            // mnuAyirici2
            //
            this.mnuAyirici2.Name = "mnuAyirici2";
            this.mnuAyirici2.Size = new System.Drawing.Size(237, 6);
            //
            // mnuCikis
            //
            this.mnuCikis.Name = "mnuCikis";
            this.mnuCikis.Size = new System.Drawing.Size(240, 22);
            this.mnuCikis.Text = "&Çıkış";
            this.mnuCikis.Click += new System.EventHandler(this.mnuCikis_Click);
            //
            // mnuNot
            //
            this.mnuNot.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuYeniNot,
            this.mnuSil,
            this.mnuAyirici3,
            this.mnuDisaAktar});
            this.mnuNot.Name = "mnuNot";
            this.mnuNot.Size = new System.Drawing.Size(39, 20);
            this.mnuNot.Text = "&Not";
            //
            // mnuYeniNot
            //
            this.mnuYeniNot.Name = "mnuYeniNot";
            this.mnuYeniNot.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuYeniNot.Size = new System.Drawing.Size(250, 22);
            this.mnuYeniNot.Text = "&Yeni Not";
            this.mnuYeniNot.Click += new System.EventHandler(this.btnYeni_Click);
            //
            // mnuSil
            //
            this.mnuSil.Name = "mnuSil";
            this.mnuSil.Size = new System.Drawing.Size(250, 22);
            this.mnuSil.Text = "Notu &Sil";
            this.mnuSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // mnuAyirici3
            //
            this.mnuAyirici3.Name = "mnuAyirici3";
            this.mnuAyirici3.Size = new System.Drawing.Size(247, 6);
            //
            // mnuDisaAktar
            //
            this.mnuDisaAktar.Name = "mnuDisaAktar";
            this.mnuDisaAktar.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.mnuDisaAktar.Size = new System.Drawing.Size(250, 22);
            this.mnuDisaAktar.Text = ".txt Olarak &Dışa Aktar...";
            this.mnuDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);
            //
            // mnuBicim
            //
            this.mnuBicim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKalin,
            this.mnuItalik,
            this.mnuAltiCizili});
            this.mnuBicim.Name = "mnuBicim";
            this.mnuBicim.Size = new System.Drawing.Size(48, 20);
            this.mnuBicim.Text = "&Biçim";
            //
            // mnuKalin
            //
            this.mnuKalin.Name = "mnuKalin";
            this.mnuKalin.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.mnuKalin.Size = new System.Drawing.Size(180, 22);
            this.mnuKalin.Text = "&Kalın";
            this.mnuKalin.Click += new System.EventHandler(this.Kalin_Click);
            //
            // mnuItalik
            //
            this.mnuItalik.Name = "mnuItalik";
            this.mnuItalik.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
            this.mnuItalik.Size = new System.Drawing.Size(180, 22);
            this.mnuItalik.Text = "&İtalik";
            this.mnuItalik.Click += new System.EventHandler(this.Italik_Click);
            //
            // mnuAltiCizili
            //
            this.mnuAltiCizili.Name = "mnuAltiCizili";
            this.mnuAltiCizili.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.mnuAltiCizili.Size = new System.Drawing.Size(180, 22);
            this.mnuAltiCizili.Text = "&Altı Çizili";
            this.mnuAltiCizili.Click += new System.EventHandler(this.AltiCizili_Click);
            //
            // mnuYardim
            //
            this.mnuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHakkinda});
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new System.Drawing.Size(56, 20);
            this.mnuYardim.Text = "&Yardım";
            //
            // mnuHakkinda
            //
            this.mnuHakkinda.Name = "mnuHakkinda";
            this.mnuHakkinda.Size = new System.Drawing.Size(180, 22);
            this.mnuHakkinda.Text = "&Hakkında";
            this.mnuHakkinda.Click += new System.EventHandler(this.mnuHakkinda_Click);
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum,
            this.lblNotSayisi,
            this.lblKayitDurumu});
            this.statusStrip1.Location = new System.Drawing.Point(0, 538);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(900, 24);
            this.statusStrip1.TabIndex = 14;
            this.statusStrip1.Text = "statusStrip1";
            //
            // lblDurum
            //
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(673, 19);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNotSayisi
            //
            this.lblNotSayisi.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblNotSayisi.Name = "lblNotSayisi";
            this.lblNotSayisi.Size = new System.Drawing.Size(40, 19);
            this.lblNotSayisi.Text = "0 not";
            //
            // lblKayitDurumu
            //
            this.lblKayitDurumu.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblKayitDurumu.Name = "lblKayitDurumu";
            this.lblKayitDurumu.Size = new System.Drawing.Size(81, 19);
            this.lblKayitDurumu.Text = "Dosya güncel";
            //
            // lblAra
            //
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 34);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(134, 15);
            this.lblAra.TabIndex = 15;
            this.lblAra.Text = "Ara (başlık veya içerik):";
            //
            // txtAra
            //
            this.txtAra.Location = new System.Drawing.Point(12, 52);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(260, 23);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            //
            // lblKategoriFiltre
            //
            this.lblKategoriFiltre.AutoSize = true;
            this.lblKategoriFiltre.Location = new System.Drawing.Point(12, 82);
            this.lblKategoriFiltre.Name = "lblKategoriFiltre";
            this.lblKategoriFiltre.Size = new System.Drawing.Size(90, 15);
            this.lblKategoriFiltre.TabIndex = 16;
            this.lblKategoriFiltre.Text = "Kategori filtresi:";
            //
            // cmbKategoriFiltre
            //
            this.cmbKategoriFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategoriFiltre.FormattingEnabled = true;
            this.cmbKategoriFiltre.Location = new System.Drawing.Point(12, 100);
            this.cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            this.cmbKategoriFiltre.Size = new System.Drawing.Size(260, 23);
            this.cmbKategoriFiltre.TabIndex = 2;
            this.cmbKategoriFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbKategoriFiltre_SelectedIndexChanged);
            //
            // lblNotlar
            //
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Location = new System.Drawing.Point(12, 130);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(43, 15);
            this.lblNotlar.TabIndex = 17;
            this.lblNotlar.Text = "Notlar:";
            //
            // lstNotlar
            //
            this.lstNotlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstNotlar.FormattingEnabled = true;
            this.lstNotlar.IntegralHeight = false;
            this.lstNotlar.ItemHeight = 15;
            this.lstNotlar.Location = new System.Drawing.Point(12, 148);
            this.lstNotlar.Name = "lstNotlar";
            this.lstNotlar.Size = new System.Drawing.Size(260, 334);
            this.lstNotlar.TabIndex = 3;
            this.lstNotlar.SelectedIndexChanged += new System.EventHandler(this.lstNotlar_SelectedIndexChanged);
            //
            // btnYeni
            //
            this.btnYeni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnYeni.Location = new System.Drawing.Point(12, 492);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(126, 32);
            this.btnYeni.TabIndex = 4;
            this.btnYeni.Text = "Yeni Not";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            //
            // btnSil
            //
            this.btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSil.Location = new System.Drawing.Point(146, 492);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(126, 32);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Notu Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(288, 34);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(40, 15);
            this.lblBaslik.TabIndex = 18;
            this.lblBaslik.Text = "Başlık:";
            //
            // txtBaslik
            //
            this.txtBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBaslik.Location = new System.Drawing.Point(288, 52);
            this.txtBaslik.MaxLength = 100;
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(400, 23);
            this.txtBaslik.TabIndex = 6;
            this.txtBaslik.TextChanged += new System.EventHandler(this.Duzenleyici_Degisti);
            //
            // lblKategori
            //
            this.lblKategori.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(700, 34);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(54, 15);
            this.lblKategori.TabIndex = 19;
            this.lblKategori.Text = "Kategori:";
            //
            // cmbKategori
            //
            this.cmbKategori.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(700, 52);
            this.cmbKategori.MaxLength = 40;
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(188, 23);
            this.cmbKategori.TabIndex = 7;
            this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.Duzenleyici_Degisti);
            this.cmbKategori.TextChanged += new System.EventHandler(this.Duzenleyici_Degisti);
            //
            // btnKalin
            //
            this.btnKalin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKalin.Location = new System.Drawing.Point(288, 84);
            this.btnKalin.Name = "btnKalin";
            this.btnKalin.Size = new System.Drawing.Size(34, 28);
            this.btnKalin.TabIndex = 8;
            this.btnKalin.TabStop = false;
            this.btnKalin.Text = "K";
            this.toolTip1.SetToolTip(this.btnKalin, "Kalın (Ctrl+B)");
            this.btnKalin.UseVisualStyleBackColor = true;
            this.btnKalin.Click += new System.EventHandler(this.Kalin_Click);
            //
            // btnItalik
            //
            this.btnItalik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.btnItalik.Location = new System.Drawing.Point(326, 84);
            this.btnItalik.Name = "btnItalik";
            this.btnItalik.Size = new System.Drawing.Size(34, 28);
            this.btnItalik.TabIndex = 9;
            this.btnItalik.TabStop = false;
            this.btnItalik.Text = "İ";
            this.toolTip1.SetToolTip(this.btnItalik, "İtalik (Ctrl+I)");
            this.btnItalik.UseVisualStyleBackColor = true;
            this.btnItalik.Click += new System.EventHandler(this.Italik_Click);
            //
            // btnAltiCizili
            //
            this.btnAltiCizili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline);
            this.btnAltiCizili.Location = new System.Drawing.Point(364, 84);
            this.btnAltiCizili.Name = "btnAltiCizili";
            this.btnAltiCizili.Size = new System.Drawing.Size(34, 28);
            this.btnAltiCizili.TabIndex = 10;
            this.btnAltiCizili.TabStop = false;
            this.btnAltiCizili.Text = "A";
            this.toolTip1.SetToolTip(this.btnAltiCizili, "Altı çizili (Ctrl+U)");
            this.btnAltiCizili.UseVisualStyleBackColor = true;
            this.btnAltiCizili.Click += new System.EventHandler(this.AltiCizili_Click);
            //
            // lblTarihler
            //
            this.lblTarihler.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTarihler.Location = new System.Drawing.Point(408, 84);
            this.lblTarihler.Name = "lblTarihler";
            this.lblTarihler.Size = new System.Drawing.Size(480, 28);
            this.lblTarihler.TabIndex = 20;
            this.lblTarihler.Text = "Yeni not (henüz eklenmedi)";
            this.lblTarihler.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // rtbIcerik
            //
            this.rtbIcerik.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbIcerik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbIcerik.HideSelection = false;
            this.rtbIcerik.Location = new System.Drawing.Point(288, 118);
            this.rtbIcerik.Name = "rtbIcerik";
            this.rtbIcerik.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbIcerik.Size = new System.Drawing.Size(600, 364);
            this.rtbIcerik.TabIndex = 11;
            this.rtbIcerik.Text = "";
            this.rtbIcerik.TextChanged += new System.EventHandler(this.Duzenleyici_Degisti);
            //
            // btnNotuKaydet
            //
            this.btnNotuKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNotuKaydet.Location = new System.Drawing.Point(288, 492);
            this.btnNotuKaydet.Name = "btnNotuKaydet";
            this.btnNotuKaydet.Size = new System.Drawing.Size(150, 32);
            this.btnNotuKaydet.TabIndex = 12;
            this.btnNotuKaydet.Text = "Notu Ekle";
            this.btnNotuKaydet.UseVisualStyleBackColor = true;
            this.btnNotuKaydet.Click += new System.EventHandler(this.btnNotuKaydet_Click);
            //
            // btnDisaAktar
            //
            this.btnDisaAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDisaAktar.Location = new System.Drawing.Point(446, 492);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(190, 32);
            this.btnDisaAktar.TabIndex = 13;
            this.btnDisaAktar.Text = ".txt Olarak Dışa Aktar...";
            this.btnDisaAktar.UseVisualStyleBackColor = true;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 562);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.btnNotuKaydet);
            this.Controls.Add(this.rtbIcerik);
            this.Controls.Add(this.lblTarihler);
            this.Controls.Add(this.btnAltiCizili);
            this.Controls.Add(this.btnItalik);
            this.Controls.Add(this.btnKalin);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.lstNotlar);
            this.Controls.Add(this.lblNotlar);
            this.Controls.Add(this.cmbKategoriFiltre);
            this.Controls.Add(this.lblKategoriFiltre);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(840, 500);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Not Defteri";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuYukle;
        private System.Windows.Forms.ToolStripSeparator mnuAyirici1;
        private System.Windows.Forms.ToolStripMenuItem mnuOtomatikKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuKlasoruAc;
        private System.Windows.Forms.ToolStripSeparator mnuAyirici2;
        private System.Windows.Forms.ToolStripMenuItem mnuCikis;
        private System.Windows.Forms.ToolStripMenuItem mnuNot;
        private System.Windows.Forms.ToolStripMenuItem mnuYeniNot;
        private System.Windows.Forms.ToolStripMenuItem mnuSil;
        private System.Windows.Forms.ToolStripSeparator mnuAyirici3;
        private System.Windows.Forms.ToolStripMenuItem mnuDisaAktar;
        private System.Windows.Forms.ToolStripMenuItem mnuBicim;
        private System.Windows.Forms.ToolStripMenuItem mnuKalin;
        private System.Windows.Forms.ToolStripMenuItem mnuItalik;
        private System.Windows.Forms.ToolStripMenuItem mnuAltiCizili;
        private System.Windows.Forms.ToolStripMenuItem mnuYardim;
        private System.Windows.Forms.ToolStripMenuItem mnuHakkinda;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.ToolStripStatusLabel lblNotSayisi;
        private System.Windows.Forms.ToolStripStatusLabel lblKayitDurumu;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblKategoriFiltre;
        private System.Windows.Forms.ComboBox cmbKategoriFiltre;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Button btnKalin;
        private System.Windows.Forms.Button btnItalik;
        private System.Windows.Forms.Button btnAltiCizili;
        private System.Windows.Forms.Label lblTarihler;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Button btnNotuKaydet;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
