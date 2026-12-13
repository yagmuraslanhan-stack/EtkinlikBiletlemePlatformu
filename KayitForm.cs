using System;
using System.Windows.Forms;
using Npgsql;

namespace vtysproje
{
    public partial class KayitForm : Form
    {
        public KayitForm()
        {
            InitializeComponent();
            btnKaydiTamamla.Click += BtnKaydiTamamla_Click;
        }

        private void BtnKaydiTamamla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen Ad, Soyad, E-posta ve Şifre alanlarını doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Üst tablo (Kullanici) kaydı ve oluşan ID'yi alma
                        string sqlKullanici = @"
                            INSERT INTO Kullanici (email, sifre) 
                            VALUES (@email, @sifre) 
                            RETURNING kullaniciNo;";

                        int yeniKullaniciNo;
                        using (var cmd1 = new NpgsqlCommand(sqlKullanici, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                            cmd1.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
                            yeniKullaniciNo = Convert.ToInt32(cmd1.ExecuteScalar());
                        }

                        // 2. Alt tablo (Musteri) kalıtım kaydı
                        string sqlMusteri = @"
                            INSERT INTO Musteri (kullaniciNo, adi, soyadi, telefonu, dogumTarihi)
                            VALUES (@kno, @ad, @soyad, @tel, @dogum);";

                        using (var cmd2 = new NpgsqlCommand(sqlMusteri, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@kno", yeniKullaniciNo);
                            cmd2.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                            cmd2.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                            cmd2.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                            cmd2.Parameters.AddWithValue("@dogum", dtpDogumTarihi.Value.Date);
                            cmd2.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show("Kayıt başarıyla tamamlandı! Şimdi giriş yapabilirsiniz.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show("Veritabanı Uyarısı: " + pgEx.MessageText, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}