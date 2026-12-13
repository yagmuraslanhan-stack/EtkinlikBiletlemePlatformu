using System;
using System.Windows.Forms;
using Npgsql;

namespace vtysproje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnGiris.Click += BtnGiris_Click;
            btnKayitOl.Click += (s, e) => { new KayitForm().ShowDialog(); };
            btnCikis.Click += (s, e) => { Application.Exit(); };
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen e-posta ve şifrenizi giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = VeritabaniBaglantisi.BaglantiGetir())
                {
                    string sql = @"
                        SELECT k.kullaniciNo,
                               COALESCE(m.adi || ' ' || m.soyadi, o.kurumAdi, k.email) AS ad_soyad,
                               CASE 
                                   WHEN m.kullaniciNo IS NOT NULL THEN 'Müşteri'
                                   WHEN o.kullaniciNo IS NOT NULL THEN 'Organizatör'
                                   ELSE 'Yönetici'
                               END AS rol
                        FROM Kullanici k
                        LEFT JOIN Musteri m ON k.kullaniciNo = m.kullaniciNo
                        LEFT JOIN Organizator o ON k.kullaniciNo = o.kullaniciNo
                        WHERE k.email = @email AND k.sifre = @sifre;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@sifre", sifre);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int kullaniciNo = reader.GetInt32(0);
                                string adSoyad = reader.GetString(1);
                                string rol = reader.GetString(2);

                                AnaForm anaForm = new AnaForm(kullaniciNo, adSoyad, rol);
                                anaForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("E-posta veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}