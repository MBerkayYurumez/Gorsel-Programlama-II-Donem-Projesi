namespace Gorsel2DonemProje
{
    partial class frmMain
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
            btnBaslat = new Button();
            btnZorluk = new Button();
            btnKapat = new Button();
            btnLogout = new Button();
            btnLogin = new Button();
            lblUsername = new Label();
            zorluk0 = new RadioButton();
            zorluk1 = new RadioButton();
            zorluk2 = new RadioButton();
            btnOnayla = new Button();
            btnSiralama = new Button();
            panel1 = new Panel();
            dgvScoreBoard = new DataGridView();
            btnMenuyeDon = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScoreBoard).BeginInit();
            SuspendLayout();
            // 
            // btnBaslat
            // 
            btnBaslat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBaslat.Font = new Font("Segoe UI", 25F);
            btnBaslat.Location = new Point(300, 150);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(200, 60);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnZorluk
            // 
            btnZorluk.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnZorluk.Font = new Font("Segoe UI", 25F);
            btnZorluk.Location = new Point(300, 216);
            btnZorluk.Name = "btnZorluk";
            btnZorluk.Size = new Size(200, 60);
            btnZorluk.TabIndex = 2;
            btnZorluk.Text = "Zorluk";
            btnZorluk.UseVisualStyleBackColor = true;
            btnZorluk.Click += btnZorluk_Click;
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnKapat.Font = new Font("Segoe UI", 25F);
            btnKapat.Location = new Point(300, 348);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(200, 60);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // btnLogout
            // 
            btnLogout.Image = Properties.Resources.logout_transformed;
            btnLogout.Location = new Point(12, 492);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(53, 57);
            btnLogout.TabIndex = 4;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Visible = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnLogin
            // 
            btnLogin.Image = Properties.Resources.log_in_transformed;
            btnLogin.Location = new Point(12, 492);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(53, 57);
            btnLogin.TabIndex = 5;
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Visible = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUsername.Location = new Point(24, 21);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(0, 28);
            lblUsername.TabIndex = 6;
            // 
            // zorluk0
            // 
            zorluk0.AutoSize = true;
            zorluk0.BackColor = SystemColors.Control;
            zorluk0.BackgroundImageLayout = ImageLayout.Center;
            zorluk0.Checked = true;
            zorluk0.Font = new Font("Segoe UI", 15F);
            zorluk0.Location = new Point(30, 19);
            zorluk0.Name = "zorluk0";
            zorluk0.Size = new Size(142, 32);
            zorluk0.TabIndex = 7;
            zorluk0.TabStop = true;
            zorluk0.Text = "3 Haneli Sayı";
            zorluk0.UseVisualStyleBackColor = false;
            zorluk0.Visible = false;
            // 
            // zorluk1
            // 
            zorluk1.AutoSize = true;
            zorluk1.BackColor = SystemColors.Control;
            zorluk1.BackgroundImageLayout = ImageLayout.Center;
            zorluk1.Font = new Font("Segoe UI", 15F);
            zorluk1.Location = new Point(30, 76);
            zorluk1.Name = "zorluk1";
            zorluk1.Size = new Size(142, 32);
            zorluk1.TabIndex = 8;
            zorluk1.Text = "4 Haneli Sayı";
            zorluk1.UseVisualStyleBackColor = false;
            zorluk1.Visible = false;
            // 
            // zorluk2
            // 
            zorluk2.AutoSize = true;
            zorluk2.BackColor = SystemColors.Control;
            zorluk2.BackgroundImageLayout = ImageLayout.Center;
            zorluk2.Font = new Font("Segoe UI", 15F);
            zorluk2.Location = new Point(30, 132);
            zorluk2.Name = "zorluk2";
            zorluk2.Size = new Size(142, 32);
            zorluk2.TabIndex = 9;
            zorluk2.Text = "5 Haneli Sayı";
            zorluk2.UseVisualStyleBackColor = false;
            zorluk2.Visible = false;
            // 
            // btnOnayla
            // 
            btnOnayla.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnOnayla.Font = new Font("Segoe UI", 25F);
            btnOnayla.Location = new Point(300, 348);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(200, 60);
            btnOnayla.TabIndex = 11;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Visible = false;
            btnOnayla.Click += btnOnayla_Click;
            // 
            // btnSiralama
            // 
            btnSiralama.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSiralama.Font = new Font("Segoe UI", 25F);
            btnSiralama.Location = new Point(300, 282);
            btnSiralama.Name = "btnSiralama";
            btnSiralama.Size = new Size(200, 60);
            btnSiralama.TabIndex = 12;
            btnSiralama.Text = "Siralama";
            btnSiralama.UseVisualStyleBackColor = true;
            btnSiralama.Click += btnSiralama_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(zorluk2);
            panel1.Controls.Add(zorluk1);
            panel1.Controls.Add(zorluk0);
            panel1.Location = new Point(300, 150);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 192);
            panel1.TabIndex = 13;
            panel1.Visible = false;
            // 
            // dgvScoreBoard
            // 
            dgvScoreBoard.AllowUserToAddRows = false;
            dgvScoreBoard.AllowUserToDeleteRows = false;
            dgvScoreBoard.AllowUserToResizeColumns = false;
            dgvScoreBoard.AllowUserToResizeRows = false;
            dgvScoreBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScoreBoard.Location = new Point(230, 72);
            dgvScoreBoard.Name = "dgvScoreBoard";
            dgvScoreBoard.Size = new Size(340, 270);
            dgvScoreBoard.TabIndex = 14;
            dgvScoreBoard.Visible = false;
            // 
            // btnMenuyeDon
            // 
            btnMenuyeDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuyeDon.Font = new Font("Segoe UI", 25F);
            btnMenuyeDon.Location = new Point(230, 348);
            btnMenuyeDon.Name = "btnMenuyeDon";
            btnMenuyeDon.Size = new Size(340, 60);
            btnMenuyeDon.TabIndex = 15;
            btnMenuyeDon.Text = "Menüye Dön";
            btnMenuyeDon.UseVisualStyleBackColor = true;
            btnMenuyeDon.Visible = false;
            btnMenuyeDon.Click += btnMenuyeDon_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(784, 561);
            Controls.Add(btnMenuyeDon);
            Controls.Add(dgvScoreBoard);
            Controls.Add(panel1);
            Controls.Add(btnSiralama);
            Controls.Add(btnOnayla);
            Controls.Add(lblUsername);
            Controls.Add(btnLogin);
            Controls.Add(btnLogout);
            Controls.Add(btnKapat);
            Controls.Add(btnZorluk);
            Controls.Add(btnBaslat);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sayı Tahmin Oyunu";
            Load += frmMain_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScoreBoard).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBaslat;
        private Button btnZorluk;
        private Button btnKapat;
        private Button btnLogout;
        private Button btnLogin;
        private Label lblUsername;
        private RadioButton zorluk0;
        private RadioButton zorluk1;
        private RadioButton zorluk2;
        private Button btnOnayla;
        private Button btnSiralama;
        private Panel panel1;
        private DataGridView dgvScoreBoard;
        private Button btnMenuyeDon;
    }
}