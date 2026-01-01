using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Gorsel2DonemProje
{
    public partial class frmMain : Form
    {
        private bool giris;
        private string UserName;
        private short zorluk = 3;
        public frmMain(bool kontrolGiris, string username)
        {
            InitializeComponent();
            UserName = username;
            giris = kontrolGiris;
        }
        //giriş yapıldıysa sol üst kısımda kullanıcı adını gösterir(label üzerinde)
        public void GirisKontrol()
        {
            lblUsername.Text = UserName;
            if (giris)
            {
                btnLogout.Visible = true;
                btnLogin.Visible = false;
            }
            else
            {
                btnLogout.Visible = false;
                btnLogin.Visible = true;
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            GirisKontrol();
            //datagridviewa veriler yüklenir
            conn = new SqlConnection(connectionString);
            dgvScoreBoard.ReadOnly = true;
            dgvScoreBoard.ScrollBars = ScrollBars.None;
            conn.Open();
            string sql = "select top 10 * from Scores order by skor desc";
            adapter = new SqlDataAdapter(sql, conn);
            adapter.Fill(dt);
            dgvScoreBoard.DataSource = dt;
            conn.Close();
        }
        //aynı form üzerinde farklı görüntüleri elde etmek için kullandığım metodlar(sıralama-zorluk vs.)
        public void UiBos()
        {
            btnOnayla.Visible = false;
            btnZorluk.Visible = false;
            btnLogin.Visible = false;
            btnLogout.Visible = false;
            btnKapat.Visible = false;
            btnBaslat.Visible = false;
            btnSiralama.Visible = false;
            zorluk0.Visible = false;
            zorluk1.Visible = false;
            zorluk2.Visible = false;
            panel1.Visible = false;
            dgvScoreBoard.Visible = false;
            btnMenuyeDon.Visible = false;
        }
        public void UiMain()
        {
            GirisKontrol();
            btnZorluk.Visible = true;
            btnKapat.Visible = true;
            btnBaslat.Visible = true;
            btnSiralama.Visible = true;
            lblUsername.Visible = true;
        }
        public void UiZorluk()
        {
            UiBos();
            btnOnayla.Visible = true;
            zorluk0.Visible = true;
            zorluk1.Visible = true;
            zorluk2.Visible = true;
            panel1.Visible = true;
            lblUsername.Visible = false;
        }
        //birden fazla yerde giriş formuna dönüleceği için yazdığım metod
        public void GiriseDon()
        {
            this.Visible = false;
            frmLogin frmLogin = new frmLogin();
            frmLogin.Show();
        }
        //hesaptan çıkış yapar
        private void btnLogout_Click(object sender, EventArgs e)
        {
            GiriseDon();
        }
        //uygulama kapanır
        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //giriş formuna döner
        private void btnLogin_Click(object sender, EventArgs e)
        {
            GiriseDon();
        }
        //zorluk sayfası
        private void btnZorluk_Click(object sender, EventArgs e)
        {
            UiZorluk();
        }

        //zorluk onaylanır
        private void btnOnayla_Click(object sender, EventArgs e)
        {
            UiBos();
            UiMain();
            if (zorluk0.Checked)
            {
                zorluk = 3;
            }
            else if (zorluk1.Checked)
            {
                zorluk = 4;
            }
            else if (zorluk2.Checked)
            {
                zorluk = 5;
            }
        }
        //giriş ekranına yönlendirir
        private void btnMenuyeDon_Click(object sender, EventArgs e)
        {
            UiBos();
            UiMain();
        }
        //seçilen zorluk seviyesiyle form 3 e geçer oyunu başlatır
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            frmGame frmOyun = new frmGame(zorluk, UserName, giris);
            frmOyun.Show();
        }


        //sql bağlantısı(skor tablosu için)
        string connectionString = "Server=DESKTOP-J99QVSD\\SQLEXPRESS01;Initial Catalog=Gorsel2Proje;Integrated Security=True;TrustServerCertificate=True";
        private void btnSiralama_Click(object sender, EventArgs e)
        {
            UiBos();
            dgvScoreBoard.Visible = true;
            btnMenuyeDon.Visible = true;
        }

        DataTable dt = new DataTable();
        public SqlConnection conn;
        public SqlDataAdapter adapter;


    }
}
