namespace Gorsel2DonemProje
{
    partial class frmLogin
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
            tbxKullaniciAdi = new TextBox();
            mtbxSifre = new MaskedTextBox();
            lblId = new Label();
            label1 = new Label();
            btnGiris = new Button();
            btnDevam = new Button();
            btnKayitOl = new Button();
            btnKayitOl2 = new Button();
            btnKayitİptal = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // tbxKullaniciAdi
            // 
            tbxKullaniciAdi.Font = new Font("Segoe UI", 25F);
            tbxKullaniciAdi.Location = new Point(270, 130);
            tbxKullaniciAdi.Margin = new Padding(10);
            tbxKullaniciAdi.Name = "tbxKullaniciAdi";
            tbxKullaniciAdi.Size = new Size(260, 52);
            tbxKullaniciAdi.TabIndex = 0;
            // 
            // mtbxSifre
            // 
            mtbxSifre.Font = new Font("Segoe UI", 25F);
            mtbxSifre.Location = new Point(270, 212);
            mtbxSifre.Margin = new Padding(10);
            mtbxSifre.Name = "mtbxSifre";
            mtbxSifre.PasswordChar = '*';
            mtbxSifre.Size = new Size(260, 52);
            mtbxSifre.TabIndex = 1;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 12F);
            lblId.Location = new Point(270, 109);
            lblId.Name = "lblId";
            lblId.Size = new Size(95, 21);
            lblId.TabIndex = 2;
            lblId.Text = "Kullanıcı Adı";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(270, 192);
            label1.Name = "label1";
            label1.Size = new Size(42, 21);
            label1.TabIndex = 3;
            label1.Text = "Şifre";
            // 
            // btnGiris
            // 
            btnGiris.Font = new Font("Segoe UI", 25F);
            btnGiris.Location = new Point(270, 277);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(108, 66);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnDevam
            // 
            btnDevam.Font = new Font("Segoe UI", 25F);
            btnDevam.Location = new Point(384, 277);
            btnDevam.Name = "btnDevam";
            btnDevam.Size = new Size(146, 66);
            btnDevam.TabIndex = 5;
            btnDevam.Text = "Misafir";
            btnDevam.UseVisualStyleBackColor = true;
            btnDevam.Click += button1_Click;
            // 
            // btnKayitOl
            // 
            btnKayitOl.Font = new Font("Segoe UI", 25F);
            btnKayitOl.Location = new Point(270, 349);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(260, 60);
            btnKayitOl.TabIndex = 6;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = true;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // btnKayitOl2
            // 
            btnKayitOl2.Font = new Font("Segoe UI", 25F);
            btnKayitOl2.Location = new Point(270, 277);
            btnKayitOl2.Name = "btnKayitOl2";
            btnKayitOl2.Size = new Size(260, 66);
            btnKayitOl2.TabIndex = 7;
            btnKayitOl2.Text = "Kayıt Ol";
            btnKayitOl2.UseVisualStyleBackColor = true;
            btnKayitOl2.Visible = false;
            btnKayitOl2.Click += btnKayitOl2_Click;
            // 
            // btnKayitİptal
            // 
            btnKayitİptal.Font = new Font("Segoe UI", 25F);
            btnKayitİptal.Location = new Point(270, 349);
            btnKayitİptal.Name = "btnKayitİptal";
            btnKayitİptal.Size = new Size(260, 60);
            btnKayitİptal.TabIndex = 9;
            btnKayitİptal.Text = "İptal Et";
            btnKayitİptal.UseVisualStyleBackColor = true;
            btnKayitİptal.Visible = false;
            btnKayitİptal.Click += btnKayitİptal_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 531);
            label2.Name = "label2";
            label2.Size = new Size(353, 21);
            label2.TabIndex = 10;
            label2.Text = "Giriş Yapmadığınız Sürece Skorlarınız Kaydolmaz!\r\n";
            // 
            // frmLogin
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(label2);
            Controls.Add(btnKayitİptal);
            Controls.Add(btnKayitOl2);
            Controls.Add(btnKayitOl);
            Controls.Add(btnDevam);
            Controls.Add(btnGiris);
            Controls.Add(label1);
            Controls.Add(lblId);
            Controls.Add(mtbxSifre);
            Controls.Add(tbxKullaniciAdi);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sayı Tahmin Oyunu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbxKullaniciAdi;
        private MaskedTextBox mtbxSifre;
        private Label lblId;
        private Label label1;
        private Button btnGiris;
        private Button btnDevam;
        private Button btnKayitOl;
        private Button btnKayitOl2;
        private Button btnKayitİptal;
        private Label label2;
    }
}
