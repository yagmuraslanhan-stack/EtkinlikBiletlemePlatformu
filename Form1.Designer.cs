namespace vtysproje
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
            panelGirisUst = new Panel();
            label1 = new Label();
            labelEmail = new Label();
            txtEmail = new TextBox();
            txtSifre = new TextBox();
            labelSifre = new Label();
            btnGiris = new Button();
            btnCikis = new Button();
            btnKayitOl = new Button();
            label2 = new Label();
            panelGirisUst.SuspendLayout();
            SuspendLayout();
            // 
            // panelGirisUst
            // 
            panelGirisUst.BackColor = Color.MediumVioletRed;
            panelGirisUst.Controls.Add(label1);
            panelGirisUst.Dock = DockStyle.Top;
            panelGirisUst.Location = new Point(0, 0);
            panelGirisUst.Margin = new Padding(4, 3, 4, 3);
            panelGirisUst.Name = "panelGirisUst";
            panelGirisUst.Size = new Size(540, 63);
            panelGirisUst.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(154, 20);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(196, 23);
            label1.TabIndex = 1;
            label1.Text = "BiletApp - Kullanıcı Girişi";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelEmail.Location = new Point(0, 97);
            labelEmail.Margin = new Padding(4, 0, 4, 0);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(124, 23);
            labelEmail.TabIndex = 1;
            labelEmail.Text = "E-posta Adresi:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(154, 97);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(374, 30);
            txtEmail.TabIndex = 2;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(154, 164);
            txtSifre.Margin = new Padding(4, 3, 4, 3);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(374, 30);
            txtSifre.TabIndex = 4;
            // 
            // labelSifre
            // 
            labelSifre.AutoSize = true;
            labelSifre.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelSifre.Location = new Point(6, 164);
            labelSifre.Margin = new Padding(4, 0, 4, 0);
            labelSifre.Name = "labelSifre";
            labelSifre.Size = new Size(48, 23);
            labelSifre.TabIndex = 3;
            labelSifre.Text = "Şifre:";
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.LightGreen;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGiris.Location = new Point(410, 311);
            btnGiris.Margin = new Padding(4, 3, 4, 3);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(118, 37);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Crimson;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCikis.Location = new Point(284, 311);
            btnCikis.Margin = new Padding(4, 3, 4, 3);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(118, 37);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.LightGreen;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.Location = new Point(6, 311);
            btnKayitOl.Margin = new Padding(4, 3, 4, 3);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(118, 37);
            btnKayitOl.TabIndex = 7;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(154, 199);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(202, 23);
            label2.TabIndex = 8;
            label2.Text = "Hesabın mı yok? Kayıt Ol";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.Pink;
            ClientSize = new Size(540, 360);
            Controls.Add(label2);
            Controls.Add(btnKayitOl);
            Controls.Add(btnCikis);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(labelSifre);
            Controls.Add(txtEmail);
            Controls.Add(labelEmail);
            Controls.Add(panelGirisUst);
            Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Etkinlik ve Konser Biletleme Platformu-Giriş";
            panelGirisUst.ResumeLayout(false);
            panelGirisUst.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelGirisUst;
        private Label label1;
        private Label labelEmail;
        private TextBox txtEmail;
        private TextBox txtSifre;
        private Label labelSifre;
        private Button btnGiris;
        private Button btnCikis;
        private Button btnKayitOl;
        private Label label2;
    }
}
