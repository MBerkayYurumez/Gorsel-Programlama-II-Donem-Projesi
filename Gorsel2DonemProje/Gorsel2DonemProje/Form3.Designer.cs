namespace Gorsel2DonemProje
{
    partial class frmGame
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
            components = new System.ComponentModel.Container();
            btnKontrol = new Button();
            tbxTahmin = new TextBox();
            btnReset = new Button();
            lblTahminHakki = new Label();
            rtbxSonuc = new RichTextBox();
            lblHak = new Label();
            btnGeri = new Button();
            label1 = new Label();
            tmrSayac = new System.Windows.Forms.Timer(components);
            lblSayac = new Label();
            btnSayi1 = new Button();
            btnSayi2 = new Button();
            btnSayi3 = new Button();
            btnSayi4 = new Button();
            btnSayi5 = new Button();
            btnSayi6 = new Button();
            btnSayi7 = new Button();
            btnSayi8 = new Button();
            btnSayi9 = new Button();
            btnSayi0 = new Button();
            btnSayiDelete = new Button();
            lblSure = new Label();
            lblZorluk = new Label();
            SuspendLayout();
            // 
            // btnKontrol
            // 
            btnKontrol.Font = new Font("Segoe UI", 25.75F);
            btnKontrol.Location = new Point(220, 174);
            btnKontrol.Name = "btnKontrol";
            btnKontrol.Size = new Size(200, 60);
            btnKontrol.TabIndex = 0;
            btnKontrol.Text = "Kontrol Et";
            btnKontrol.UseVisualStyleBackColor = true;
            btnKontrol.Click += btnKontrol_Click;
            // 
            // tbxTahmin
            // 
            tbxTahmin.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold);
            tbxTahmin.Location = new Point(220, 116);
            tbxTahmin.Name = "tbxTahmin";
            tbxTahmin.Size = new Size(200, 52);
            tbxTahmin.TabIndex = 1;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Segoe UI", 25F);
            btnReset.Location = new Point(21, 372);
            btnReset.Margin = new Padding(20);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(162, 118);
            btnReset.TabIndex = 2;
            btnReset.Text = "Yeniden Başla";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblTahminHakki
            // 
            lblTahminHakki.AutoSize = true;
            lblTahminHakki.Font = new Font("Segoe UI", 15F);
            lblTahminHakki.Location = new Point(254, 246);
            lblTahminHakki.Name = "lblTahminHakki";
            lblTahminHakki.Size = new Size(128, 56);
            lblTahminHakki.TabIndex = 3;
            lblTahminHakki.Text = "      Kalan \r\nTahmin Hakkı";
            // 
            // rtbxSonuc
            // 
            rtbxSonuc.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            rtbxSonuc.Location = new Point(450, 90);
            rtbxSonuc.Margin = new Padding(10);
            rtbxSonuc.Name = "rtbxSonuc";
            rtbxSonuc.ReadOnly = true;
            rtbxSonuc.Size = new Size(250, 400);
            rtbxSonuc.TabIndex = 4;
            rtbxSonuc.Text = "";
            // 
            // lblHak
            // 
            lblHak.AutoSize = true;
            lblHak.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHak.Location = new Point(291, 302);
            lblHak.Name = "lblHak";
            lblHak.Size = new Size(49, 37);
            lblHak.TabIndex = 5;
            lblHak.Text = "10";
            // 
            // btnGeri
            // 
            btnGeri.Font = new Font("Segoe UI", 25F);
            btnGeri.Location = new Point(12, 12);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(109, 60);
            btnGeri.TabIndex = 6;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(244, 85);
            label1.Name = "label1";
            label1.Size = new Size(156, 28);
            label1.TabIndex = 7;
            label1.Text = "Tahmininizi Girin";
            // 
            // tmrSayac
            // 
            tmrSayac.Interval = 1000;
            tmrSayac.Tick += tmrSayac_Tick;
            // 
            // lblSayac
            // 
            lblSayac.AutoSize = true;
            lblSayac.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSayac.Location = new Point(285, 453);
            lblSayac.Name = "lblSayac";
            lblSayac.Size = new Size(65, 37);
            lblSayac.TabIndex = 8;
            lblSayac.Text = "100";
            // 
            // btnSayi1
            // 
            btnSayi1.Font = new Font("Segoe UI", 25F);
            btnSayi1.Location = new Point(21, 230);
            btnSayi1.Name = "btnSayi1";
            btnSayi1.Size = new Size(50, 50);
            btnSayi1.TabIndex = 9;
            btnSayi1.Text = "1";
            btnSayi1.UseVisualStyleBackColor = true;
            btnSayi1.Click += btnSayi1_Click;
            // 
            // btnSayi2
            // 
            btnSayi2.Font = new Font("Segoe UI", 25F);
            btnSayi2.Location = new Point(77, 230);
            btnSayi2.Name = "btnSayi2";
            btnSayi2.Size = new Size(50, 50);
            btnSayi2.TabIndex = 10;
            btnSayi2.Text = "2";
            btnSayi2.UseVisualStyleBackColor = true;
            btnSayi2.Click += btnSayi2_Click;
            // 
            // btnSayi3
            // 
            btnSayi3.Font = new Font("Segoe UI", 25F);
            btnSayi3.Location = new Point(133, 230);
            btnSayi3.Name = "btnSayi3";
            btnSayi3.Size = new Size(50, 50);
            btnSayi3.TabIndex = 11;
            btnSayi3.Text = "3";
            btnSayi3.UseVisualStyleBackColor = true;
            btnSayi3.Click += btnSayi3_Click;
            // 
            // btnSayi4
            // 
            btnSayi4.Font = new Font("Segoe UI", 25F);
            btnSayi4.Location = new Point(21, 174);
            btnSayi4.Name = "btnSayi4";
            btnSayi4.Size = new Size(50, 50);
            btnSayi4.TabIndex = 12;
            btnSayi4.Text = "4";
            btnSayi4.UseVisualStyleBackColor = true;
            btnSayi4.Click += btnSayi4_Click;
            // 
            // btnSayi5
            // 
            btnSayi5.Font = new Font("Segoe UI", 25F);
            btnSayi5.Location = new Point(77, 174);
            btnSayi5.Name = "btnSayi5";
            btnSayi5.Size = new Size(50, 50);
            btnSayi5.TabIndex = 13;
            btnSayi5.Text = "5";
            btnSayi5.UseVisualStyleBackColor = true;
            btnSayi5.Click += btnSayi5_Click;
            // 
            // btnSayi6
            // 
            btnSayi6.Font = new Font("Segoe UI", 25F);
            btnSayi6.Location = new Point(133, 174);
            btnSayi6.Name = "btnSayi6";
            btnSayi6.Size = new Size(50, 50);
            btnSayi6.TabIndex = 14;
            btnSayi6.Text = "6";
            btnSayi6.UseVisualStyleBackColor = true;
            btnSayi6.Click += btnSayi6_Click;
            // 
            // btnSayi7
            // 
            btnSayi7.Font = new Font("Segoe UI", 25F);
            btnSayi7.Location = new Point(21, 118);
            btnSayi7.Name = "btnSayi7";
            btnSayi7.Size = new Size(50, 50);
            btnSayi7.TabIndex = 15;
            btnSayi7.Text = "7";
            btnSayi7.UseVisualStyleBackColor = true;
            btnSayi7.Click += btnSayi7_Click;
            // 
            // btnSayi8
            // 
            btnSayi8.Font = new Font("Segoe UI", 25F);
            btnSayi8.Location = new Point(77, 118);
            btnSayi8.Name = "btnSayi8";
            btnSayi8.Size = new Size(50, 50);
            btnSayi8.TabIndex = 16;
            btnSayi8.Text = "8";
            btnSayi8.UseVisualStyleBackColor = true;
            btnSayi8.Click += btnSayi8_Click;
            // 
            // btnSayi9
            // 
            btnSayi9.Font = new Font("Segoe UI", 25F);
            btnSayi9.Location = new Point(133, 118);
            btnSayi9.Name = "btnSayi9";
            btnSayi9.Size = new Size(50, 50);
            btnSayi9.TabIndex = 17;
            btnSayi9.Text = "9";
            btnSayi9.UseVisualStyleBackColor = true;
            btnSayi9.Click += btnSayi9_Click;
            // 
            // btnSayi0
            // 
            btnSayi0.Font = new Font("Segoe UI", 25F);
            btnSayi0.Location = new Point(21, 286);
            btnSayi0.Name = "btnSayi0";
            btnSayi0.Size = new Size(50, 50);
            btnSayi0.TabIndex = 18;
            btnSayi0.Text = "0";
            btnSayi0.UseVisualStyleBackColor = true;
            btnSayi0.Click += btnSayi0_Click;
            // 
            // btnSayiDelete
            // 
            btnSayiDelete.Font = new Font("Segoe UI", 25F);
            btnSayiDelete.Location = new Point(77, 286);
            btnSayiDelete.Name = "btnSayiDelete";
            btnSayiDelete.Size = new Size(106, 50);
            btnSayiDelete.TabIndex = 19;
            btnSayiDelete.Text = "X";
            btnSayiDelete.UseVisualStyleBackColor = true;
            btnSayiDelete.Click += btnSayiDelete_Click;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Font = new Font("Segoe UI", 15F);
            lblSure.Location = new Point(268, 372);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(104, 28);
            lblSure.TabIndex = 21;
            lblSure.Text = "Kalan Süre";
            // 
            // lblZorluk
            // 
            lblZorluk.AutoSize = true;
            lblZorluk.Location = new Point(268, 29);
            lblZorluk.Name = "lblZorluk";
            lblZorluk.Size = new Size(0, 15);
            lblZorluk.TabIndex = 22;
            // 
            // frmGame
            // 
            AcceptButton = btnKontrol;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(lblZorluk);
            Controls.Add(lblSure);
            Controls.Add(btnSayiDelete);
            Controls.Add(btnSayi0);
            Controls.Add(btnSayi9);
            Controls.Add(btnSayi8);
            Controls.Add(btnSayi7);
            Controls.Add(btnSayi6);
            Controls.Add(btnSayi5);
            Controls.Add(btnSayi4);
            Controls.Add(btnSayi3);
            Controls.Add(btnSayi2);
            Controls.Add(btnSayi1);
            Controls.Add(lblSayac);
            Controls.Add(label1);
            Controls.Add(btnGeri);
            Controls.Add(lblHak);
            Controls.Add(rtbxSonuc);
            Controls.Add(lblTahminHakki);
            Controls.Add(btnReset);
            Controls.Add(tbxTahmin);
            Controls.Add(btnKontrol);
            Name = "frmGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sayı Tahmin Oyunu";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnKontrol;
        private TextBox tbxTahmin;
        private Button btnReset;
        private Label lblTahminHakki;
        private RichTextBox rtbxSonuc;
        private Label lblHak;
        private Button btnGeri;
        private Label label1;
        private System.Windows.Forms.Timer tmrSayac;
        private Label lblSayac;
        private Button btnSayi1;
        private Button btnSayi2;
        private Button btnSayi3;
        private Button btnSayi4;
        private Button btnSayi5;
        private Button btnSayi6;
        private Button btnSayi7;
        private Button btnSayi8;
        private Button btnSayi9;
        private Button btnSayi0;
        private Button btnSayiDelete;
        private Label lblSure;
        private Label lblZorluk;
    }
}