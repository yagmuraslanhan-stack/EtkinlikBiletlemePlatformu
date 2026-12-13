namespace vtysproje
{
    partial class KayitForm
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
            lblAd = new Label();
            lblSoyad = new Label();
            lblEmail = new Label();
            lblSifre = new Label();
            lblTelefon = new Label();
            lblDogum = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtEmail = new TextBox();
            txtSifre = new TextBox();
            txtTelefon = new TextBox();
            dtpDogumTarihi = new DateTimePicker();
            btnKaydiTamamla = new Button();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAd.Location = new Point(35, 45);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(35, 23);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad:";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSoyad.Location = new Point(35, 100);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(61, 23);
            lblSoyad.TabIndex = 1;
            lblSoyad.Text = "Soyad:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblEmail.Location = new Point(35, 155);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(124, 23);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "E-posta Adresi:";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSifre.Location = new Point(35, 210);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(48, 23);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre:";
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTelefon.Location = new Point(35, 265);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(69, 23);
            lblTelefon.TabIndex = 4;
            lblTelefon.Text = "Telefon:";
            // 
            // lblDogum
            // 
            lblDogum.AutoSize = true;
            lblDogum.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDogum.Location = new Point(35, 320);
            lblDogum.Name = "lblDogum";
            lblDogum.Size = new Size(116, 23);
            lblDogum.TabIndex = 5;
            lblDogum.Text = "Doğum Tarihi:";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(178, 40);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(210, 27);
            txtAd.TabIndex = 6;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(177, 96);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(210, 27);
            txtSoyad.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(178, 150);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(210, 27);
            txtEmail.TabIndex = 8;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(177, 206);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(210, 27);
            txtSifre.TabIndex = 9;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(178, 260);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(210, 27);
            txtTelefon.TabIndex = 10;
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Format = DateTimePickerFormat.Short;
            dtpDogumTarihi.Location = new Point(178, 315);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(210, 27);
            dtpDogumTarihi.TabIndex = 11;
            // 
            // btnKaydiTamamla
            // 
            btnKaydiTamamla.BackColor = Color.LightGreen;
            btnKaydiTamamla.FlatStyle = FlatStyle.Flat;
            btnKaydiTamamla.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydiTamamla.Location = new Point(35, 375);
            btnKaydiTamamla.Name = "btnKaydiTamamla";
            btnKaydiTamamla.Size = new Size(353, 42);
            btnKaydiTamamla.TabIndex = 12;
            btnKaydiTamamla.Text = "Kaydı Tamamla";
            btnKaydiTamamla.UseVisualStyleBackColor = false;
            // 
            // KayitForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(432, 483);
            Controls.Add(btnKaydiTamamla);
            Controls.Add(dtpDogumTarihi);
            Controls.Add(txtTelefon);
            Controls.Add(txtSifre);
            Controls.Add(txtEmail);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblDogum);
            Controls.Add(lblTelefon);
            Controls.Add(lblSifre);
            Controls.Add(lblEmail);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Name = "KayitForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BiletApp - Yeni Müşteri Kaydı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private Label lblSoyad;
        private Label lblEmail;
        private Label lblSifre;
        private Label lblTelefon;
        private Label lblDogum;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtEmail;
        private TextBox txtSifre;
        private TextBox txtTelefon;
        private DateTimePicker dtpDogumTarihi;
        private Button btnKaydiTamamla;
    }
}