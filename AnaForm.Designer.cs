namespace vtysproje
{
    partial class AnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUstBar = new Panel();
            btnCikis = new Button();
            lblKullanici = new Label();
            lblBaslik = new Label();
            pnlSolMenu = new Panel();
            btnMenuEtkinlikYonetim = new Button();
            btnMenuMekanSalon = new Button();
            btnMenuHasilat = new Button();
            btnMenuBiletlerim = new Button();
            btnMenuEtkinlikler = new Button();
            tabAnaMenu = new TabControl();
            tabEtkinlikler = new TabPage();
            btnEtkinlikAra = new Button();
            txtEtkinlikAra = new TextBox();
            lblSehirAra = new Label();
            grpBiletAl = new GroupBox();
            lblOdeme = new Label();
            lblKoltuk = new Label();
            lblKategori = new Label();
            btnBiletAl = new Button();
            cmbOdemeYontemi = new ComboBox();
            cmbKoltuk = new ComboBox();
            cmbKategori = new ComboBox();
            dgvEtkinlikler = new DataGridView();
            tabBiletlerim = new TabPage();
            lblIadeNedeni = new Label();
            btnBiletIade = new Button();
            txtIadeNedeni = new TextBox();
            dgvBiletlerim = new DataGridView();
            tabHasilat = new TabPage();
            dgvHasilat = new DataGridView();
            btnHasilatGetir = new Button();
            cmbRaporEtkinlik = new ComboBox();
            tabMekanSalon = new TabPage();
            btnMekanSil = new Button();
            btnMekanGuncelle = new Button();
            lblAdres = new Label();
            lblIlce = new Label();
            lblIl = new Label();
            lblMekanAdi = new Label();
            btnMekanEkle = new Button();
            txtAdres = new TextBox();
            txtIlce = new TextBox();
            txtIl = new TextBox();
            txtMekanAdi = new TextBox();
            dgvMekanSalon = new DataGridView();
            tabEtkinlik = new TabPage();
            dtpEtkinlikTarih = new DateTimePicker();
            btnYeniEtkinlikEkle = new Button();
            txtEtkinlikFiyat = new TextBox();
            txtEtkinlikSaat = new TextBox();
            lblFiyat = new Label();
            lblSaat = new Label();
            lblTarih = new Label();
            cmbEtkinlikSalon = new ComboBox();
            cmbEtkinlikTur = new ComboBox();
            txtSanatciYazar = new TextBox();
            txtYeniEtkinlikAdi = new TextBox();
            lblSalon = new Label();
            lblSanatci = new Label();
            lblTur = new Label();
            lblEtkinlikAdi = new Label();
            dgvEtkinlikYonetim = new DataGridView();
            lblKapasite = new Label();
            lblSalonYaz = new Label();
            txtKapasite = new TextBox();
            txtSalonAdi = new TextBox();
            pnlUstBar.SuspendLayout();
            pnlSolMenu.SuspendLayout();
            tabAnaMenu.SuspendLayout();
            tabEtkinlikler.SuspendLayout();
            grpBiletAl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).BeginInit();
            tabBiletlerim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBiletlerim).BeginInit();
            tabHasilat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHasilat).BeginInit();
            tabMekanSalon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMekanSalon).BeginInit();
            tabEtkinlik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikYonetim).BeginInit();
            SuspendLayout();
            // 
            // pnlUstBar
            // 
            pnlUstBar.BackColor = Color.MediumVioletRed;
            pnlUstBar.Controls.Add(btnCikis);
            pnlUstBar.Controls.Add(lblKullanici);
            pnlUstBar.Controls.Add(lblBaslik);
            pnlUstBar.Dock = DockStyle.Top;
            pnlUstBar.Location = new Point(0, 0);
            pnlUstBar.Name = "pnlUstBar";
            pnlUstBar.Size = new Size(1182, 60);
            pnlUstBar.TabIndex = 0;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Crimson;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(1076, 20);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(94, 29);
            btnCikis.TabIndex = 2;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKullanici.ForeColor = Color.White;
            lblKullanici.Location = new Point(874, 21);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(94, 28);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "Kullanıcı";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(12, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(379, 28);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Etkinlik ve Konser Biletleme Platformu";
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.BackColor = Color.Pink;
            pnlSolMenu.Controls.Add(btnMenuEtkinlikYonetim);
            pnlSolMenu.Controls.Add(btnMenuMekanSalon);
            pnlSolMenu.Controls.Add(btnMenuHasilat);
            pnlSolMenu.Controls.Add(btnMenuBiletlerim);
            pnlSolMenu.Controls.Add(btnMenuEtkinlikler);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 60);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(220, 593);
            pnlSolMenu.TabIndex = 1;
            // 
            // btnMenuEtkinlikYonetim
            // 
            btnMenuEtkinlikYonetim.BackColor = Color.LavenderBlush;
            btnMenuEtkinlikYonetim.FlatStyle = FlatStyle.Flat;
            btnMenuEtkinlikYonetim.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMenuEtkinlikYonetim.Location = new Point(3, 213);
            btnMenuEtkinlikYonetim.Name = "btnMenuEtkinlikYonetim";
            btnMenuEtkinlikYonetim.Size = new Size(214, 29);
            btnMenuEtkinlikYonetim.TabIndex = 4;
            btnMenuEtkinlikYonetim.Text = "Etkinlik Yönetimi";
            btnMenuEtkinlikYonetim.UseVisualStyleBackColor = false;
            // 
            // btnMenuMekanSalon
            // 
            btnMenuMekanSalon.BackColor = Color.LavenderBlush;
            btnMenuMekanSalon.FlatStyle = FlatStyle.Flat;
            btnMenuMekanSalon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMenuMekanSalon.Location = new Point(3, 165);
            btnMenuMekanSalon.Name = "btnMenuMekanSalon";
            btnMenuMekanSalon.Size = new Size(214, 29);
            btnMenuMekanSalon.TabIndex = 3;
            btnMenuMekanSalon.Text = "Mekan ve Salon Yönetimi";
            btnMenuMekanSalon.UseVisualStyleBackColor = false;
            // 
            // btnMenuHasilat
            // 
            btnMenuHasilat.BackColor = Color.LavenderBlush;
            btnMenuHasilat.FlatStyle = FlatStyle.Flat;
            btnMenuHasilat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMenuHasilat.Location = new Point(3, 117);
            btnMenuHasilat.Name = "btnMenuHasilat";
            btnMenuHasilat.Size = new Size(214, 29);
            btnMenuHasilat.TabIndex = 2;
            btnMenuHasilat.Text = "Etkinlik Hasılat Raporu";
            btnMenuHasilat.UseVisualStyleBackColor = false;
            // 
            // btnMenuBiletlerim
            // 
            btnMenuBiletlerim.BackColor = Color.LavenderBlush;
            btnMenuBiletlerim.FlatStyle = FlatStyle.Flat;
            btnMenuBiletlerim.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMenuBiletlerim.Location = new Point(3, 69);
            btnMenuBiletlerim.Name = "btnMenuBiletlerim";
            btnMenuBiletlerim.Size = new Size(214, 29);
            btnMenuBiletlerim.TabIndex = 1;
            btnMenuBiletlerim.Text = "Biletlerim ve İade";
            btnMenuBiletlerim.UseVisualStyleBackColor = false;
            // 
            // btnMenuEtkinlikler
            // 
            btnMenuEtkinlikler.BackColor = Color.LavenderBlush;
            btnMenuEtkinlikler.FlatStyle = FlatStyle.Flat;
            btnMenuEtkinlikler.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMenuEtkinlikler.Location = new Point(3, 21);
            btnMenuEtkinlikler.Name = "btnMenuEtkinlikler";
            btnMenuEtkinlikler.Size = new Size(214, 29);
            btnMenuEtkinlikler.TabIndex = 0;
            btnMenuEtkinlikler.Text = "Etkinlikler ve Bilet Al";
            btnMenuEtkinlikler.UseVisualStyleBackColor = false;
            // 
            // tabAnaMenu
            // 
            tabAnaMenu.Controls.Add(tabEtkinlikler);
            tabAnaMenu.Controls.Add(tabBiletlerim);
            tabAnaMenu.Controls.Add(tabHasilat);
            tabAnaMenu.Controls.Add(tabMekanSalon);
            tabAnaMenu.Controls.Add(tabEtkinlik);
            tabAnaMenu.Dock = DockStyle.Fill;
            tabAnaMenu.Location = new Point(220, 60);
            tabAnaMenu.Name = "tabAnaMenu";
            tabAnaMenu.SelectedIndex = 0;
            tabAnaMenu.Size = new Size(962, 593);
            tabAnaMenu.TabIndex = 2;
            // 
            // tabEtkinlikler
            // 
            tabEtkinlikler.Controls.Add(btnEtkinlikAra);
            tabEtkinlikler.Controls.Add(txtEtkinlikAra);
            tabEtkinlikler.Controls.Add(lblSehirAra);
            tabEtkinlikler.Controls.Add(grpBiletAl);
            tabEtkinlikler.Controls.Add(dgvEtkinlikler);
            tabEtkinlikler.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabEtkinlikler.Location = new Point(4, 29);
            tabEtkinlikler.Name = "tabEtkinlikler";
            tabEtkinlikler.Padding = new Padding(3);
            tabEtkinlikler.Size = new Size(954, 560);
            tabEtkinlikler.TabIndex = 0;
            tabEtkinlikler.Text = "Etkinlik ve Bilet Al";
            tabEtkinlikler.UseVisualStyleBackColor = true;
            // 
            // btnEtkinlikAra
            // 
            btnEtkinlikAra.BackColor = Color.LightGreen;
            btnEtkinlikAra.FlatStyle = FlatStyle.Flat;
            btnEtkinlikAra.Location = new Point(510, 17);
            btnEtkinlikAra.Name = "btnEtkinlikAra";
            btnEtkinlikAra.Size = new Size(135, 30);
            btnEtkinlikAra.TabIndex = 4;
            btnEtkinlikAra.Text = "Ara";
            btnEtkinlikAra.UseVisualStyleBackColor = false;
            // 
            // txtEtkinlikAra
            // 
            txtEtkinlikAra.Location = new Point(165, 19);
            txtEtkinlikAra.Name = "txtEtkinlikAra";
            txtEtkinlikAra.Size = new Size(330, 27);
            txtEtkinlikAra.TabIndex = 3;
            // 
            // lblSehirAra
            // 
            lblSehirAra.AutoSize = true;
            lblSehirAra.Location = new Point(15, 22);
            lblSehirAra.Name = "lblSehirAra";
            lblSehirAra.Size = new Size(139, 20);
            lblSehirAra.TabIndex = 2;
            lblSehirAra.Text = "Etkinlik / Şehir Ara";
            // 
            // grpBiletAl
            // 
            grpBiletAl.Controls.Add(lblOdeme);
            grpBiletAl.Controls.Add(lblKoltuk);
            grpBiletAl.Controls.Add(lblKategori);
            grpBiletAl.Controls.Add(btnBiletAl);
            grpBiletAl.Controls.Add(cmbOdemeYontemi);
            grpBiletAl.Controls.Add(cmbKoltuk);
            grpBiletAl.Controls.Add(cmbKategori);
            grpBiletAl.Location = new Point(660, 15);
            grpBiletAl.Name = "grpBiletAl";
            grpBiletAl.Size = new Size(270, 520);
            grpBiletAl.TabIndex = 1;
            grpBiletAl.TabStop = false;
            grpBiletAl.Text = "Bilet Satın Al";
            // 
            // lblOdeme
            // 
            lblOdeme.AutoSize = true;
            lblOdeme.Location = new Point(20, 133);
            lblOdeme.Name = "lblOdeme";
            lblOdeme.Size = new Size(125, 20);
            lblOdeme.TabIndex = 6;
            lblOdeme.Text = "Ödeme Yöntemi:";
            // 
            // lblKoltuk
            // 
            lblKoltuk.AutoSize = true;
            lblKoltuk.Location = new Point(20, 75);
            lblKoltuk.Name = "lblKoltuk";
            lblKoltuk.Size = new Size(108, 20);
            lblKoltuk.TabIndex = 5;
            lblKoltuk.Text = "Koltuk Seçimi:";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(20, 20);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(120, 20);
            lblKategori.TabIndex = 4;
            lblKategori.Text = "Bilet Kategorisi:";
            // 
            // btnBiletAl
            // 
            btnBiletAl.BackColor = Color.LightGreen;
            btnBiletAl.FlatStyle = FlatStyle.Flat;
            btnBiletAl.Location = new Point(20, 485);
            btnBiletAl.Name = "btnBiletAl";
            btnBiletAl.Size = new Size(243, 29);
            btnBiletAl.TabIndex = 3;
            btnBiletAl.Text = "Bileti Satın Al";
            btnBiletAl.UseVisualStyleBackColor = false;
            // 
            // cmbOdemeYontemi
            // 
            cmbOdemeYontemi.FormattingEnabled = true;
            cmbOdemeYontemi.Location = new Point(21, 157);
            cmbOdemeYontemi.Name = "cmbOdemeYontemi";
            cmbOdemeYontemi.Size = new Size(243, 28);
            cmbOdemeYontemi.TabIndex = 2;
            // 
            // cmbKoltuk
            // 
            cmbKoltuk.FormattingEnabled = true;
            cmbKoltuk.Location = new Point(20, 100);
            cmbKoltuk.Name = "cmbKoltuk";
            cmbKoltuk.Size = new Size(243, 28);
            cmbKoltuk.TabIndex = 1;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(20, 43);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(243, 28);
            cmbKategori.TabIndex = 0;
            // 
            // dgvEtkinlikler
            // 
            dgvEtkinlikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtkinlikler.Location = new Point(15, 60);
            dgvEtkinlikler.Name = "dgvEtkinlikler";
            dgvEtkinlikler.RowHeadersWidth = 51;
            dgvEtkinlikler.Size = new Size(630, 475);
            dgvEtkinlikler.TabIndex = 0;
            // 
            // tabBiletlerim
            // 
            tabBiletlerim.Controls.Add(lblIadeNedeni);
            tabBiletlerim.Controls.Add(btnBiletIade);
            tabBiletlerim.Controls.Add(txtIadeNedeni);
            tabBiletlerim.Controls.Add(dgvBiletlerim);
            tabBiletlerim.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabBiletlerim.Location = new Point(4, 29);
            tabBiletlerim.Name = "tabBiletlerim";
            tabBiletlerim.Padding = new Padding(3);
            tabBiletlerim.Size = new Size(954, 560);
            tabBiletlerim.TabIndex = 1;
            tabBiletlerim.Text = "Biletlerim ve İade";
            tabBiletlerim.UseVisualStyleBackColor = true;
            // 
            // lblIadeNedeni
            // 
            lblIadeNedeni.AutoSize = true;
            lblIadeNedeni.Location = new Point(15, 464);
            lblIadeNedeni.Name = "lblIadeNedeni";
            lblIadeNedeni.Size = new Size(96, 20);
            lblIadeNedeni.TabIndex = 3;
            lblIadeNedeni.Text = "İade Nedeni:";
            // 
            // btnBiletIade
            // 
            btnBiletIade.BackColor = Color.LightGreen;
            btnBiletIade.FlatStyle = FlatStyle.Flat;
            btnBiletIade.Location = new Point(715, 480);
            btnBiletIade.Name = "btnBiletIade";
            btnBiletIade.Size = new Size(215, 35);
            btnBiletIade.TabIndex = 2;
            btnBiletIade.Text = "Seçili Biletleri İade Et";
            btnBiletIade.UseVisualStyleBackColor = false;
            // 
            // txtIadeNedeni
            // 
            txtIadeNedeni.Location = new Point(15, 485);
            txtIadeNedeni.Name = "txtIadeNedeni";
            txtIadeNedeni.Size = new Size(680, 27);
            txtIadeNedeni.TabIndex = 1;
            // 
            // dgvBiletlerim
            // 
            dgvBiletlerim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBiletlerim.Location = new Point(15, 15);
            dgvBiletlerim.Name = "dgvBiletlerim";
            dgvBiletlerim.RowHeadersWidth = 51;
            dgvBiletlerim.Size = new Size(915, 445);
            dgvBiletlerim.TabIndex = 0;
            // 
            // tabHasilat
            // 
            tabHasilat.Controls.Add(dgvHasilat);
            tabHasilat.Controls.Add(btnHasilatGetir);
            tabHasilat.Controls.Add(cmbRaporEtkinlik);
            tabHasilat.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabHasilat.Location = new Point(4, 29);
            tabHasilat.Name = "tabHasilat";
            tabHasilat.Size = new Size(954, 560);
            tabHasilat.TabIndex = 2;
            tabHasilat.Text = "Etkinlik Hasılat Raporu";
            tabHasilat.UseVisualStyleBackColor = true;
            // 
            // dgvHasilat
            // 
            dgvHasilat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHasilat.Location = new Point(15, 68);
            dgvHasilat.Name = "dgvHasilat";
            dgvHasilat.RowHeadersWidth = 51;
            dgvHasilat.Size = new Size(915, 465);
            dgvHasilat.TabIndex = 2;
            // 
            // btnHasilatGetir
            // 
            btnHasilatGetir.BackColor = Color.LightGreen;
            btnHasilatGetir.FlatStyle = FlatStyle.Flat;
            btnHasilatGetir.Location = new Point(485, 17);
            btnHasilatGetir.Name = "btnHasilatGetir";
            btnHasilatGetir.Size = new Size(200, 34);
            btnHasilatGetir.TabIndex = 1;
            btnHasilatGetir.Text = "Hasılatı Hesapla";
            btnHasilatGetir.UseVisualStyleBackColor = false;
            // 
            // cmbRaporEtkinlik
            // 
            cmbRaporEtkinlik.FormattingEnabled = true;
            cmbRaporEtkinlik.Location = new Point(15, 20);
            cmbRaporEtkinlik.Name = "cmbRaporEtkinlik";
            cmbRaporEtkinlik.Size = new Size(151, 28);
            cmbRaporEtkinlik.TabIndex = 0;
            // 
            // tabMekanSalon
            // 
            tabMekanSalon.Controls.Add(lblKapasite);
            tabMekanSalon.Controls.Add(lblSalonYaz);
            tabMekanSalon.Controls.Add(txtKapasite);
            tabMekanSalon.Controls.Add(txtSalonAdi);
            tabMekanSalon.Controls.Add(btnMekanSil);
            tabMekanSalon.Controls.Add(btnMekanGuncelle);
            tabMekanSalon.Controls.Add(lblAdres);
            tabMekanSalon.Controls.Add(lblIlce);
            tabMekanSalon.Controls.Add(lblIl);
            tabMekanSalon.Controls.Add(lblMekanAdi);
            tabMekanSalon.Controls.Add(btnMekanEkle);
            tabMekanSalon.Controls.Add(txtAdres);
            tabMekanSalon.Controls.Add(txtIlce);
            tabMekanSalon.Controls.Add(txtIl);
            tabMekanSalon.Controls.Add(txtMekanAdi);
            tabMekanSalon.Controls.Add(dgvMekanSalon);
            tabMekanSalon.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabMekanSalon.Location = new Point(4, 29);
            tabMekanSalon.Name = "tabMekanSalon";
            tabMekanSalon.Size = new Size(954, 560);
            tabMekanSalon.TabIndex = 3;
            tabMekanSalon.Text = "Mekan ve Salon Yönetimi";
            tabMekanSalon.UseVisualStyleBackColor = true;
            // 
            // btnMekanSil
            // 
            btnMekanSil.BackColor = Color.LightGreen;
            btnMekanSil.FlatStyle = FlatStyle.Flat;
            btnMekanSil.Location = new Point(645, 520);
            btnMekanSil.Name = "btnMekanSil";
            btnMekanSil.Size = new Size(290, 30);
            btnMekanSil.TabIndex = 11;
            btnMekanSil.Text = "Seçili Mekanı Sil";
            btnMekanSil.UseVisualStyleBackColor = false;
            // 
            // btnMekanGuncelle
            // 
            btnMekanGuncelle.BackColor = Color.LightGreen;
            btnMekanGuncelle.FlatStyle = FlatStyle.Flat;
            btnMekanGuncelle.Location = new Point(330, 520);
            btnMekanGuncelle.Name = "btnMekanGuncelle";
            btnMekanGuncelle.Size = new Size(290, 30);
            btnMekanGuncelle.TabIndex = 10;
            btnMekanGuncelle.Text = "Mekan Güncelle";
            btnMekanGuncelle.UseVisualStyleBackColor = false;
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(445, 463);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(85, 20);
            lblAdres.TabIndex = 9;
            lblAdres.Text = "Açık Adres:";
            // 
            // lblIlce
            // 
            lblIlce.AutoSize = true;
            lblIlce.Location = new Point(325, 463);
            lblIlce.Name = "lblIlce";
            lblIlce.Size = new Size(36, 20);
            lblIlce.TabIndex = 8;
            lblIlce.Text = "İlçe:";
            // 
            // lblIl
            // 
            lblIl.AutoSize = true;
            lblIl.Location = new Point(205, 463);
            lblIl.Name = "lblIl";
            lblIl.Size = new Size(21, 20);
            lblIl.TabIndex = 7;
            lblIl.Text = "İl:";
            // 
            // lblMekanAdi
            // 
            lblMekanAdi.AutoSize = true;
            lblMekanAdi.Location = new Point(15, 463);
            lblMekanAdi.Name = "lblMekanAdi";
            lblMekanAdi.Size = new Size(87, 20);
            lblMekanAdi.TabIndex = 6;
            lblMekanAdi.Text = "Mekan Adı:";
            // 
            // btnMekanEkle
            // 
            btnMekanEkle.BackColor = Color.LightGreen;
            btnMekanEkle.FlatStyle = FlatStyle.Flat;
            btnMekanEkle.Location = new Point(15, 520);
            btnMekanEkle.Name = "btnMekanEkle";
            btnMekanEkle.Size = new Size(290, 30);
            btnMekanEkle.TabIndex = 5;
            btnMekanEkle.Text = "Mekan Ekle";
            btnMekanEkle.UseVisualStyleBackColor = false;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(445, 483);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(210, 27);
            txtAdres.TabIndex = 4;
            // 
            // txtIlce
            // 
            txtIlce.Location = new Point(325, 483);
            txtIlce.Name = "txtIlce";
            txtIlce.Size = new Size(105, 27);
            txtIlce.TabIndex = 3;
            // 
            // txtIl
            // 
            txtIl.Location = new Point(205, 483);
            txtIl.Name = "txtIl";
            txtIl.Size = new Size(105, 27);
            txtIl.TabIndex = 2;
            // 
            // txtMekanAdi
            // 
            txtMekanAdi.Location = new Point(15, 483);
            txtMekanAdi.Name = "txtMekanAdi";
            txtMekanAdi.Size = new Size(175, 27);
            txtMekanAdi.TabIndex = 1;
            // 
            // dgvMekanSalon
            // 
            dgvMekanSalon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMekanSalon.Location = new Point(15, 15);
            dgvMekanSalon.Name = "dgvMekanSalon";
            dgvMekanSalon.RowHeadersWidth = 51;
            dgvMekanSalon.Size = new Size(915, 445);
            dgvMekanSalon.TabIndex = 0;
            // 
            // tabEtkinlik
            // 
            tabEtkinlik.Controls.Add(dtpEtkinlikTarih);
            tabEtkinlik.Controls.Add(btnYeniEtkinlikEkle);
            tabEtkinlik.Controls.Add(txtEtkinlikFiyat);
            tabEtkinlik.Controls.Add(txtEtkinlikSaat);
            tabEtkinlik.Controls.Add(lblFiyat);
            tabEtkinlik.Controls.Add(lblSaat);
            tabEtkinlik.Controls.Add(lblTarih);
            tabEtkinlik.Controls.Add(cmbEtkinlikSalon);
            tabEtkinlik.Controls.Add(cmbEtkinlikTur);
            tabEtkinlik.Controls.Add(txtSanatciYazar);
            tabEtkinlik.Controls.Add(txtYeniEtkinlikAdi);
            tabEtkinlik.Controls.Add(lblSalon);
            tabEtkinlik.Controls.Add(lblSanatci);
            tabEtkinlik.Controls.Add(lblTur);
            tabEtkinlik.Controls.Add(lblEtkinlikAdi);
            tabEtkinlik.Controls.Add(dgvEtkinlikYonetim);
            tabEtkinlik.Location = new Point(4, 29);
            tabEtkinlik.Name = "tabEtkinlik";
            tabEtkinlik.Padding = new Padding(3);
            tabEtkinlik.Size = new Size(954, 560);
            tabEtkinlik.TabIndex = 4;
            tabEtkinlik.Text = "Etkinlik Yönetimi";
            tabEtkinlik.UseVisualStyleBackColor = true;
            // 
            // dtpEtkinlikTarih
            // 
            dtpEtkinlikTarih.Format = DateTimePickerFormat.Short;
            dtpEtkinlikTarih.Location = new Point(15, 520);
            dtpEtkinlikTarih.Name = "dtpEtkinlikTarih";
            dtpEtkinlikTarih.Size = new Size(180, 27);
            dtpEtkinlikTarih.TabIndex = 15;
            // 
            // btnYeniEtkinlikEkle
            // 
            btnYeniEtkinlikEkle.BackColor = Color.LightGreen;
            btnYeniEtkinlikEkle.FlatStyle = FlatStyle.Flat;
            btnYeniEtkinlikEkle.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYeniEtkinlikEkle.Location = new Point(545, 515);
            btnYeniEtkinlikEkle.Name = "btnYeniEtkinlikEkle";
            btnYeniEtkinlikEkle.Size = new Size(390, 32);
            btnYeniEtkinlikEkle.TabIndex = 14;
            btnYeniEtkinlikEkle.Text = "Etkinlik Oluştur";
            btnYeniEtkinlikEkle.UseVisualStyleBackColor = false;
            // 
            // txtEtkinlikFiyat
            // 
            txtEtkinlikFiyat.Location = new Point(365, 520);
            txtEtkinlikFiyat.Name = "txtEtkinlikFiyat";
            txtEtkinlikFiyat.Size = new Size(150, 27);
            txtEtkinlikFiyat.TabIndex = 13;
            // 
            // txtEtkinlikSaat
            // 
            txtEtkinlikSaat.Location = new Point(215, 520);
            txtEtkinlikSaat.Name = "txtEtkinlikSaat";
            txtEtkinlikSaat.Size = new Size(130, 27);
            txtEtkinlikSaat.TabIndex = 12;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblFiyat.Location = new Point(365, 500);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(127, 23);
            lblFiyat.TabIndex = 11;
            lblFiyat.Text = "Bilet Fiyatı (TL):";
            // 
            // lblSaat
            // 
            lblSaat.AutoSize = true;
            lblSaat.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSaat.Location = new Point(215, 500);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(47, 23);
            lblSaat.TabIndex = 10;
            lblSaat.Text = "Saat:";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTarih.Location = new Point(15, 500);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(50, 23);
            lblTarih.TabIndex = 9;
            lblTarih.Text = "Tarih:";
            // 
            // cmbEtkinlikSalon
            // 
            cmbEtkinlikSalon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEtkinlikSalon.FormattingEnabled = true;
            cmbEtkinlikSalon.Location = new Point(705, 460);
            cmbEtkinlikSalon.Name = "cmbEtkinlikSalon";
            cmbEtkinlikSalon.Size = new Size(151, 28);
            cmbEtkinlikSalon.TabIndex = 8;
            // 
            // cmbEtkinlikTur
            // 
            cmbEtkinlikTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEtkinlikTur.FormattingEnabled = true;
            cmbEtkinlikTur.Location = new Point(295, 460);
            cmbEtkinlikTur.Name = "cmbEtkinlikTur";
            cmbEtkinlikTur.Size = new Size(151, 28);
            cmbEtkinlikTur.TabIndex = 7;
            // 
            // txtSanatciYazar
            // 
            txtSanatciYazar.Location = new Point(455, 460);
            txtSanatciYazar.Name = "txtSanatciYazar";
            txtSanatciYazar.Size = new Size(125, 27);
            txtSanatciYazar.TabIndex = 6;
            // 
            // txtYeniEtkinlikAdi
            // 
            txtYeniEtkinlikAdi.Location = new Point(15, 460);
            txtYeniEtkinlikAdi.Name = "txtYeniEtkinlikAdi";
            txtYeniEtkinlikAdi.Size = new Size(125, 27);
            txtYeniEtkinlikAdi.TabIndex = 5;
            // 
            // lblSalon
            // 
            lblSalon.AutoSize = true;
            lblSalon.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSalon.Location = new Point(705, 440);
            lblSalon.Name = "lblSalon";
            lblSalon.Size = new Size(56, 23);
            lblSalon.TabIndex = 4;
            lblSalon.Text = "Salon:";
            // 
            // lblSanatci
            // 
            lblSanatci.AutoSize = true;
            lblSanatci.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSanatci.Location = new Point(455, 440);
            lblSanatci.Name = "lblSanatci";
            lblSanatci.Size = new Size(122, 23);
            lblSanatci.TabIndex = 3;
            lblSanatci.Text = "Sanatçı / Yazar";
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTur.Location = new Point(295, 440);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(39, 23);
            lblTur.TabIndex = 2;
            lblTur.Text = "Tür:";
            // 
            // lblEtkinlikAdi
            // 
            lblEtkinlikAdi.AutoSize = true;
            lblEtkinlikAdi.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEtkinlikAdi.Location = new Point(15, 440);
            lblEtkinlikAdi.Name = "lblEtkinlikAdi";
            lblEtkinlikAdi.Size = new Size(99, 23);
            lblEtkinlikAdi.TabIndex = 1;
            lblEtkinlikAdi.Text = "Etkinlik Adı:";
            // 
            // dgvEtkinlikYonetim
            // 
            dgvEtkinlikYonetim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtkinlikYonetim.Location = new Point(15, 15);
            dgvEtkinlikYonetim.Name = "dgvEtkinlikYonetim";
            dgvEtkinlikYonetim.RowHeadersWidth = 51;
            dgvEtkinlikYonetim.Size = new Size(920, 410);
            dgvEtkinlikYonetim.TabIndex = 0;
            // 
            // lblKapasite
            // 
            lblKapasite.AutoSize = true;
            lblKapasite.Location = new Point(820, 463);
            lblKapasite.Name = "lblKapasite";
            lblKapasite.Size = new Size(70, 20);
            lblKapasite.TabIndex = 15;
            lblKapasite.Text = "Kapasite:";
            // 
            // lblSalonYaz
            // 
            lblSalonYaz.AutoSize = true;
            lblSalonYaz.Location = new Point(670, 463);
            lblSalonYaz.Name = "lblSalonYaz";
            lblSalonYaz.Size = new Size(51, 20);
            lblSalonYaz.TabIndex = 14;
            lblSalonYaz.Text = "Salon:";
            // 
            // txtKapasite
            // 
            txtKapasite.Location = new Point(820, 483);
            txtKapasite.Name = "txtKapasite";
            txtKapasite.Size = new Size(115, 27);
            txtKapasite.TabIndex = 13;
            // 
            // txtSalonAdi
            // 
            txtSalonAdi.Location = new Point(670, 483);
            txtSalonAdi.Name = "txtSalonAdi";
            txtSalonAdi.Size = new Size(135, 27);
            txtSalonAdi.TabIndex = 12;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(tabAnaMenu);
            Controls.Add(pnlSolMenu);
            Controls.Add(pnlUstBar);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Etkinlik ve Konser Biletleme Platformu - Ana Panel";
            pnlUstBar.ResumeLayout(false);
            pnlUstBar.PerformLayout();
            pnlSolMenu.ResumeLayout(false);
            tabAnaMenu.ResumeLayout(false);
            tabEtkinlikler.ResumeLayout(false);
            tabEtkinlikler.PerformLayout();
            grpBiletAl.ResumeLayout(false);
            grpBiletAl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).EndInit();
            tabBiletlerim.ResumeLayout(false);
            tabBiletlerim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBiletlerim).EndInit();
            tabHasilat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHasilat).EndInit();
            tabMekanSalon.ResumeLayout(false);
            tabMekanSalon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMekanSalon).EndInit();
            tabEtkinlik.ResumeLayout(false);
            tabEtkinlik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikYonetim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUstBar;
        private Panel pnlSolMenu;
        private Button btnCikis;
        private Label lblKullanici;
        private Label lblBaslik;
        private Button btnMenuBiletlerim;
        private Button btnMenuEtkinlikler;
        private Button btnMenuMekanSalon;
        private Button btnMenuHasilat;
        private TabControl tabAnaMenu;
        private TabPage tabEtkinlikler;
        private TabPage tabBiletlerim;
        private TabPage tabHasilat;
        private TabPage tabMekanSalon;
        private GroupBox grpBiletAl;
        private DataGridView dgvEtkinlikler;
        private Button btnBiletAl;
        private ComboBox cmbOdemeYontemi;
        private ComboBox cmbKoltuk;
        private ComboBox cmbKategori;
        private TextBox txtIadeNedeni;
        private DataGridView dgvBiletlerim;
        private Button btnBiletIade;
        private Button btnHasilatGetir;
        private ComboBox cmbRaporEtkinlik;
        private DataGridView dgvHasilat;
        private TextBox txtAdres;
        private TextBox txtIlce;
        private TextBox txtIl;
        private TextBox txtMekanAdi;
        private DataGridView dgvMekanSalon;
        private Button btnMekanEkle;
        private Label lblAdres;
        private Label lblIlce;
        private Label lblIl;
        private Label lblMekanAdi;
        private Label lblOdeme;
        private Label lblKoltuk;
        private Label lblKategori;
        private Label lblIadeNedeni;
        private Label lblSehirAra;
        private Button btnEtkinlikAra;
        private TextBox txtEtkinlikAra;
        private Button btnMekanSil;
        private Button btnMekanGuncelle;
        private Button btnMenuEtkinlikYonetim;
        private TabPage tabEtkinlik;
        private Label lblSalon;
        private Label lblSanatci;
        private Label lblTur;
        private Label lblEtkinlikAdi;
        private DataGridView dgvEtkinlikYonetim;
        private ComboBox cmbEtkinlikSalon;
        private ComboBox cmbEtkinlikTur;
        private TextBox txtSanatciYazar;
        private TextBox txtYeniEtkinlikAdi;
        private DateTimePicker dtpEtkinlikTarih;
        private Button btnYeniEtkinlikEkle;
        private TextBox txtEtkinlikFiyat;
        private TextBox txtEtkinlikSaat;
        private Label lblFiyat;
        private Label lblSaat;
        private Label lblTarih;
        private Label lblKapasite;
        private Label lblSalonYaz;
        private TextBox txtKapasite;
        private TextBox txtSalonAdi;
    }
}