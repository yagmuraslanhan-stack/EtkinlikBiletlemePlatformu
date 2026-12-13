using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace vtysproje
{
    public partial class AnaForm : Form
    {
        private int _kullaniciNo;
        private string _adSoyad;
        private string _rol;
        private int _seciliEtkinlikNo = -1;
        private int _seciliSalonNo = -1;
        private int _seciliMekanNo = -1;

        public AnaForm()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        public AnaForm(int kullaniciNo, string adSoyad, string rol) : this()
        {
            _kullaniciNo = kullaniciNo;
            _adSoyad = adSoyad;
            _rol = rol;

            lblKullanici.Text = _adSoyad;

            // Rol bazlı yetkilendirme: Müşteri ise yönetim butonlarını ve sekmelerini gizle
            if (_rol == "Müşteri")
            {
                btnMenuHasilat.Visible = false;
                btnMenuMekanSalon.Visible = false;
                btnMenuEtkinlikYonetim.Visible = false;
                if (tabAnaMenu.TabPages.Count > 4)
                {
                    tabAnaMenu.TabPages.RemoveAt(4);
                    tabAnaMenu.TabPages.RemoveAt(3);
                    tabAnaMenu.TabPages.RemoveAt(2);
                }
            }

            cmbOdemeYontemi.Items.Clear();
            cmbOdemeYontemi.Items.AddRange(new string[] { "Kredi Kartı", "Banka Kartı", "Havale/EFT" });
            if (cmbOdemeYontemi.Items.Count > 0) cmbOdemeYontemi.SelectedIndex = 0;

            cmbEtkinlikTur.Items.Clear();
            cmbEtkinlikTur.Items.AddRange(new string[] { "Konser", "Tiyatro" });
            if (cmbEtkinlikTur.Items.Count > 0) cmbEtkinlikTur.SelectedIndex = 0;

            EtkinlikleriYukle();
            BiletlerimiYukle();
            if (_rol != "Müşteri")
            {
                RaporEtkinlikleriniYukle();
                MekanlariYukle();
                EtkinlikYonetimYukle();
                SalonlariComboYukle();
            }
        }

        private void OlaylariBagla()
        {
            btnMenuEtkinlikler.Click += (s, e) => { tabAnaMenu.SelectedIndex = 0; EtkinlikleriYukle(); };
            btnMenuBiletlerim.Click += (s, e) => { tabAnaMenu.SelectedIndex = 1; BiletlerimiYukle(); };
            btnMenuHasilat.Click += (s, e) =>
            {
                if (tabAnaMenu.TabPages.Count > 2)
                {
                    tabAnaMenu.SelectedIndex = 2;
                    RaporEtkinlikleriniYukle();
                }
            };
            btnMenuMekanSalon.Click += (s, e) =>
            {
                if (tabAnaMenu.TabPages.Count > 3)
                {
                    tabAnaMenu.SelectedIndex = 3;
                    MekanlariYukle();
                }
            };
            btnMenuEtkinlikYonetim.Click += (s, e) =>
            {
                if (tabAnaMenu.TabPages.Count > 4)
                {
                    tabAnaMenu.SelectedIndex = 4;
                    EtkinlikYonetimYukle();
                    SalonlariComboYukle();
                }
            };

            btnCikis.Click += (s, e) =>
            {
                Form1 giris = new Form1();
                giris.Show();
                this.Close();
            };

            // 1. Sekme: Etkinlik Arama & Bilet Alma
            btnEtkinlikAra.Click += (s, e) => EtkinlikleriYukle(txtEtkinlikAra.Text.Trim());
            txtEtkinlikAra.TextChanged += (s, e) => EtkinlikleriYukle(txtEtkinlikAra.Text.Trim());
            dgvEtkinlikler.CellClick += DgvEtkinlikler_CellClick;
            btnBiletAl.Click += BtnBiletAl_Click;

            // 2. Sekme: Bilet İade
            btnBiletIade.Click += (s, e) => BiletIadeEt();

            // 3. Sekme: Hasılat Raporu
            btnHasilatGetir.Click += BtnHasilatGetir_Click;

            // 4. Sekme: Mekan ve Salon Ekleme, Güncelleme, Silme
            dgvMekanSalon.CellClick += DgvMekanSalon_CellClick;
            btnMekanEkle.Click += BtnMekanEkle_Click;
            btnMekanGuncelle.Click += BtnMekanGuncelle_Click;
            btnMekanSil.Click += BtnMekanSil_Click;

            // 5. Sekme: Yeni Etkinlik Ekleme (Konser / Tiyatro)
            btnYeniEtkinlikEkle.Click += BtnYeniEtkinlikEkle_Click;
        }

        // 1. SEKME: ETKİNLİKLERİ LİSTELEME / ARAMA VE BİLET ALMA
        private void EtkinlikleriYukle(string aranan = "")
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT etkinlikNo,
                               etkinlik_adi AS ""Etkinlik Adı"",
                               tarih AS ""Tarih"",
                               saat AS ""Saat"",
                               mekan_adi AS ""Mekan"",
                               sehir AS ""Şehir"",
                               salon_adi AS ""Salon"",
                               salonNo
                        FROM fn_etkinlik_ara(@aranan);";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@aranan", aranan);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvEtkinlikler.DataSource = dt;
                        if (dgvEtkinlikler.Columns["etkinlikNo"] != null) dgvEtkinlikler.Columns["etkinlikNo"].Visible = false;
                        if (dgvEtkinlikler.Columns["salonNo"] != null) dgvEtkinlikler.Columns["salonNo"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Etkinlikler yüklenirken hata: " + ex.Message);
            }
        }

        private void DgvEtkinlikler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEtkinlikler.Rows[e.RowIndex].IsNewRow) return;

            var row = dgvEtkinlikler.Rows[e.RowIndex];
            if (row.Cells["etkinlikNo"].Value == null || row.Cells["etkinlikNo"].Value == DBNull.Value) return;

            _seciliEtkinlikNo = Convert.ToInt32(row.Cells["etkinlikNo"].Value);
            _seciliSalonNo = Convert.ToInt32(row.Cells["salonNo"].Value);

            KategorileriYukle(_seciliEtkinlikNo);
            KoltuklariYukle(_seciliSalonNo, _seciliEtkinlikNo);
        }

        private void KategorileriYukle(int etkinlikNo)
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT kategoriNo, adi || ' - ' || birimFiyati || ' TL' AS gorunum
                        FROM BiletKategorisi
                        WHERE etkinlikNo = @eno;";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@eno", etkinlikNo);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbKategori.DisplayMember = "gorunum";
                        cmbKategori.ValueMember = "kategoriNo";
                        cmbKategori.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenemedi: " + ex.Message);
            }
        }

        private void KoltuklariYukle(int salonNo, int etkinlikNo)
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT k.koltukKimlik, 'Sıra ' || k.sira || ' - No ' || k.koltukNo AS koltuk_bilgi
                        FROM Koltuk k
                        WHERE k.salonNo = @sno
                          AND k.koltukKimlik NOT IN (
                              SELECT bilet.koltukKimlik FROM Bilet bilet
                              WHERE bilet.etkinlikNo = @eno
                                AND bilet.biletNo NOT IN (SELECT biletNo FROM Iade)
                          )
                        ORDER BY k.sira, k.koltukNo;";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@sno", salonNo);
                        da.SelectCommand.Parameters.AddWithValue("@eno", etkinlikNo);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbKoltuk.DisplayMember = "koltuk_bilgi";
                        cmbKoltuk.ValueMember = "koltukKimlik";
                        cmbKoltuk.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koltuklar yüklenemedi: " + ex.Message);
            }
        }

        private void BtnBiletAl_Click(object sender, EventArgs e)
        {
            if (_seciliEtkinlikNo == -1 || cmbKategori.SelectedValue == null || cmbKoltuk.SelectedValue == null)
            {
                MessageBox.Show("Lütfen listeden bir etkinlik, kategori ve boş koltuk seçiniz.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "CALL sp_bilet_satin_al(@p_musteri_no, @p_etkinlik_no, @p_koltuk_kimlik, @p_kategori_no, @p_odeme_yontemi);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p_musteri_no", _kullaniciNo);
                        cmd.Parameters.AddWithValue("@p_etkinlik_no", _seciliEtkinlikNo);
                        cmd.Parameters.AddWithValue("@p_koltuk_kimlik", Convert.ToInt32(cmbKoltuk.SelectedValue));
                        cmd.Parameters.AddWithValue("@p_kategori_no", Convert.ToInt32(cmbKategori.SelectedValue));
                        cmd.Parameters.AddWithValue("@p_odeme_yontemi", cmbOdemeYontemi.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Biletiniz başarıyla satın alındı!", "İşlem Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KoltuklariYukle(_seciliSalonNo, _seciliEtkinlikNo);
                BiletlerimiYukle();
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show("Veritabanı Uyarısı: " + pgEx.MessageText, "Trigger Kontrolü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satın alma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. SEKME: BİLETLERİM VE İADE İŞLEMİ
        private void BiletlerimiYukle()
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT b.biletNo AS ""Bilet No"", b.barkod AS ""Barkod"",
                               e.adi AS ""Etkinlik"", e.tarih AS ""Tarih"",
                               bk.adi AS ""Kategori"", bk.birimFiyati AS ""Tutar"",
                               k.sira || '-' || k.koltukNo AS ""Koltuk""
                        FROM Bilet b
                        JOIN Etkinlik e ON b.etkinlikNo = e.etkinlikNo
                        JOIN BiletKategorisi bk ON b.kategoriNo = bk.kategoriNo
                        JOIN Koltuk k ON b.koltukKimlik = k.koltukKimlik
                        WHERE b.musteriNo = @mno
                          AND b.biletNo NOT IN (SELECT biletNo FROM Iade)
                        ORDER BY b.biletNo DESC;";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@mno", _kullaniciNo);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvBiletlerim.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Biletler yüklenemedi: " + ex.Message);
            }
        }

        private void BiletIadeEt()
        {
            if (dgvBiletlerim.CurrentRow == null || dgvBiletlerim.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen tablodan iade edilecek bileti seçiniz.");
                return;
            }

            int biletNo = Convert.ToInt32(dgvBiletlerim.CurrentRow.Cells["Bilet No"].Value);
            decimal tutar = Convert.ToDecimal(dgvBiletlerim.CurrentRow.Cells["Tutar"].Value);
            string neden = string.IsNullOrWhiteSpace(txtIadeNedeni.Text) ? "Kullanıcı talebi" : txtIadeNedeni.Text.Trim();

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        INSERT INTO Iade (biletNo, toplamTutar, iadeNedeni)
                        VALUES (@bno, @tutar, @neden);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@bno", biletNo);
                        cmd.Parameters.AddWithValue("@tutar", tutar);
                        cmd.Parameters.AddWithValue("@neden", neden);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Bilet iade işlemi başarıyla tamamlandı!", "İade Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtIadeNedeni.Clear();
                BiletlerimiYukle();
                if (_seciliSalonNo != -1 && _seciliEtkinlikNo != -1)
                    KoltuklariYukle(_seciliSalonNo, _seciliEtkinlikNo);
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show("İade Engellendi: " + pgEx.MessageText, "Trigger Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade işlemi sırasında hata: " + ex.Message);
            }
        }

        // 3. SEKME: ETKİNLİK HASILAT RAPORU
        private void RaporEtkinlikleriniYukle()
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "SELECT etkinlikNo, adi FROM Etkinlik ORDER BY tarih DESC;";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbRaporEtkinlik.DisplayMember = "adi";
                        cmbRaporEtkinlik.ValueMember = "etkinlikNo";
                        cmbRaporEtkinlik.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor etkinlikleri yüklenemedi: " + ex.Message);
            }
        }

        private void BtnHasilatGetir_Click(object sender, EventArgs e)
        {
            if (cmbRaporEtkinlik.SelectedValue == null) return;

            int etkinlikNo = Convert.ToInt32(cmbRaporEtkinlik.SelectedValue);

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "SELECT * FROM fn_etkinlik_hasilat_raporu(@eno);";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@eno", etkinlikNo);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvHasilat.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hasılat raporu alınırken hata: " + ex.Message);
            }
        }

        // 4. SEKME: MEKAN VE SALON YÖNETİMİ
        private void MekanlariYukle()
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT m.mekanNo AS ""ID"", m.adi AS ""Mekan Adı"", 
                               m.il AS ""İl"", m.ilce AS ""İlçe"", m.adres AS ""Adres"",
                               s.adi AS ""Salon"", s.kapasite AS ""Kapasite""
                        FROM Mekan m
                        LEFT JOIN Salon s ON m.mekanNo = s.mekanNo
                        ORDER BY m.mekanNo DESC;";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvMekanSalon.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mekan listesi yüklenemedi: " + ex.Message);
            }
        }

        private void DgvMekanSalon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvMekanSalon.Rows[e.RowIndex].IsNewRow) return;

            var row = dgvMekanSalon.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value == DBNull.Value) return;

            _seciliMekanNo = Convert.ToInt32(row.Cells["ID"].Value);
            txtMekanAdi.Text = row.Cells["Mekan Adı"].Value?.ToString() ?? "";
            txtIl.Text = row.Cells["İl"].Value?.ToString() ?? "";
            txtIlce.Text = row.Cells["İlçe"].Value?.ToString() ?? "";
            txtAdres.Text = row.Cells["Adres"].Value?.ToString() ?? "";
            txtSalonAdi.Text = row.Cells["Salon"].Value?.ToString() ?? "";
            txtKapasite.Text = row.Cells["Kapasite"].Value?.ToString() ?? "";
        }

        private void BtnMekanEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMekanAdi.Text) || string.IsNullOrWhiteSpace(txtIl.Text))
            {
                MessageBox.Show("Lütfen en az mekan adı ve il bilgisini giriniz.");
                return;
            }

            int kapasite = 100;
            if (!string.IsNullOrWhiteSpace(txtKapasite.Text) && (!int.TryParse(txtKapasite.Text.Trim(), out kapasite) || kapasite <= 0))
            {
                MessageBox.Show("Lütfen geçerli bir kapasite sayısı giriniz.");
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "CALL sp_mekan_salon_ekle(@ad, @il, @ilce, @adres, @salon, @kapasite);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtMekanAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@il", txtIl.Text.Trim());
                        cmd.Parameters.AddWithValue("@ilce", txtIlce.Text.Trim());
                        cmd.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        cmd.Parameters.AddWithValue("@salon", txtSalonAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@kapasite", kapasite);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Yeni mekan ve salon başarıyla eklendi!", "Ekleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MekanFormunuTemizle();
                MekanlariYukle();
                SalonlariComboYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mekan eklenirken hata: " + ex.Message);
            }
        }

        private void BtnMekanGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMekanNo == -1)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek mekanı seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kapasite = 0;
            if (!string.IsNullOrWhiteSpace(txtKapasite.Text) && (!int.TryParse(txtKapasite.Text.Trim(), out kapasite) || kapasite <= 0))
            {
                MessageBox.Show("Lütfen geçerli bir kapasite sayısı giriniz.");
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "CALL sp_mekan_guncelle(@p_mekan_no, @p_adi, @p_il, @p_ilce, @p_adres, @p_salon, @p_kapasite);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p_mekan_no", _seciliMekanNo);
                        cmd.Parameters.AddWithValue("@p_adi", txtMekanAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_il", txtIl.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_ilce", txtIlce.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_adres", txtAdres.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_salon", txtSalonAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_kapasite", kapasite);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mekan ve salon bilgileri başarıyla güncellendi!", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MekanFormunuTemizle();
                MekanlariYukle();
                SalonlariComboYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mekan güncellenirken hata: " + ex.Message);
            }
        }

        private void BtnMekanSil_Click(object sender, EventArgs e)
        {
            if (_seciliMekanNo == -1)
            {
                MessageBox.Show("Lütfen tablodan silinecek mekanı seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "DELETE FROM Mekan WHERE mekanNo = @mno;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mno", _seciliMekanNo);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Seçili mekan başarıyla silindi!", "Silme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MekanFormunuTemizle();
                MekanlariYukle();
                SalonlariComboYukle();
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show("Silme Engellendi: " + pgEx.MessageText, "Trigger Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mekan silinirken hata: " + ex.Message);
            }
        }

        private void MekanFormunuTemizle()
        {
            _seciliMekanNo = -1;
            txtMekanAdi.Clear();
            txtIl.Clear();
            txtIlce.Clear();
            txtAdres.Clear();
            txtSalonAdi.Clear();
            txtKapasite.Clear();
        }

        // 5. SEKME: ETKİNLİK YÖNETİMİ (KONSER / TİYATRO OLUŞTURMA)
        private void SalonlariComboYukle()
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT s.salonNo, m.adi || ' - ' || s.adi AS salon_gorunum
                        FROM Salon s
                        JOIN Mekan m ON s.mekanNo = m.mekanNo
                        ORDER BY m.adi, s.adi;";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbEtkinlikSalon.DisplayMember = "salon_gorunum";
                        cmbEtkinlikSalon.ValueMember = "salonNo";
                        cmbEtkinlikSalon.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Salonlar yüklenemedi: " + ex.Message);
            }
        }

        private void EtkinlikYonetimYukle()
        {
            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT e.etkinlikNo AS ""ID"",
                               e.adi AS ""Etkinlik Adı"",
                               CASE WHEN k.etkinlikNo IS NOT NULL THEN 'Konser' ELSE 'Tiyatro' END AS ""Tür"",
                               COALESCE(k.muzikTuru, t.yazar) AS ""Müzik Türü / Yazar"",
                               e.tarih AS ""Tarih"",
                               e.saat AS ""Saat"",
                               m.adi || ' (' || s.adi || ')' AS ""Mekan / Salon""
                        FROM Etkinlik e
                        JOIN Salon s ON e.salonNo = s.salonNo
                        JOIN Mekan m ON s.mekanNo = m.mekanNo
                        LEFT JOIN Konser k ON e.etkinlikNo = k.etkinlikNo
                        LEFT JOIN Tiyatro t ON e.etkinlikNo = t.etkinlikNo
                        ORDER BY e.etkinlikNo DESC;";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvEtkinlikYonetim.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Etkinlik yönetim listesi yüklenemedi: " + ex.Message);
            }
        }

        private void BtnYeniEtkinlikEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYeniEtkinlikAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSanatciYazar.Text) ||
                cmbEtkinlikSalon.SelectedValue == null)
            {
                MessageBox.Show("Lütfen etkinlik adı, müzik türü/yazar ve salon bilgilerini eksiksiz giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TimeSpan.TryParse(txtEtkinlikSaat.Text.Trim(), out TimeSpan saat))
            {
                MessageBox.Show("Lütfen saati geçerli biçimde giriniz (Örn: 20:30).", "Hatalı Saat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtEtkinlikFiyat.Text.Trim(), out decimal fiyat) || fiyat <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir bilet fiyatı giriniz.", "Hatalı Fiyat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = "CALL sp_etkinlik_ekle(@p_org, @p_salon, @p_adi, @p_tur, @p_detay, @p_tarih, @p_saat, @p_fiyat);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p_org", _kullaniciNo);
                        cmd.Parameters.AddWithValue("@p_salon", Convert.ToInt32(cmbEtkinlikSalon.SelectedValue));
                        cmd.Parameters.AddWithValue("@p_adi", txtYeniEtkinlikAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_tur", cmbEtkinlikTur.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@p_detay", txtSanatciYazar.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_tarih", dtpEtkinlikTarih.Value.Date);
                        cmd.Parameters.AddWithValue("@p_saat", saat);
                        cmd.Parameters.AddWithValue("@p_fiyat", fiyat);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Yeni etkinlik başarıyla oluşturuldu!", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYeniEtkinlikAdi.Clear();
                txtSanatciYazar.Clear();
                txtEtkinlikSaat.Clear();
                txtEtkinlikFiyat.Clear();

                EtkinlikYonetimYukle();
                EtkinlikleriYukle();
                RaporEtkinlikleriniYukle();
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show("Veritabanı Uyarısı: " + pgEx.MessageText, "Kontrol", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Etkinlik oluşturulurken hata: " + ex.Message);
            }
        }
    }
}