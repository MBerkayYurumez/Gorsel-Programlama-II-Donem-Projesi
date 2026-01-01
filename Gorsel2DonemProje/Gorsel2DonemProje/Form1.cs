using System.Data;
using System.Data.SqlTypes;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Gorsel2DonemProje
{

    public partial class frmLogin : Form
    {
        private bool girisyap = false;
        public void UiKayit()
        {
            btnGiris.Visible = false;
            btnDevam.Visible = false;
            btnKayitOl.Visible = false;
            btnKayitOl2.Visible = true;
            btnKayitÝptal.Visible = true;
        }
        public void UiGiris()
        {
            btnGiris.Visible = true;
            btnDevam.Visible = true;
            btnKayitOl.Visible = true;
            btnKayitOl2.Visible = false;
            btnKayitÝptal.Visible = false;
        }
        //giriþ yapmadan devam etmek için
        private void button1_Click(object sender, EventArgs e)
        {
            string username = "";
            frmMain frm = new frmMain(girisyap, username);
            frm.Show();
            this.Hide();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            UiKayit();
        }

        private void btnKayitÝptal_Click(object sender, EventArgs e)
        {
            UiGiris();
        }

        public frmLogin()
        {
            InitializeComponent();
        }
        static string connectionstring = "Server=DESKTOP-J99QVSD\\SQLEXPRESS01;Initial Catalog=Gorsel2Proje;Integrated Security=True; TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connectionstring);

        //kullanýcý adý ve þifre ile giriþ
        private void btnGiris_Click(object sender, EventArgs e)
        {
            conn.Open();
            //Textboxlara girilen kullanýcý adý ve þifre deðiþkenlere atanýr
            string username = tbxKullaniciAdi.Text;
            string password = mtbxSifre.Text;
            if (username != "" && password != "")
            {
                //kullanýcý adý ve þifre kontrolü
                string sqlString = $"SELECT * FROM [Users] WHERE [username]='{username}' AND [password]='{password}'";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlString, conn);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);

                SqlCommand cmd = new SqlCommand(sqlString, conn);
                cmd.CommandType = CommandType.Text;
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    girisyap = true;
                    frmMain frm = new frmMain(girisyap, username);
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanýcý adý veya þifre hatalý!");
                }
            }
            else
            {
                MessageBox.Show("Kullanýcý adý veya þifre alaný boþ býrakýlamaz.");
            }
            conn.Close();
        }

        //kayýt olmak için
        private void btnKayitOl2_Click(object sender, EventArgs e)
        {
            conn.Open();
            string username = tbxKullaniciAdi.Text;
            string password = mtbxSifre.Text;
            if (username != "" && password != "")
            {
                string sqlString = $"SELECT * FROM [Users] WHERE [username]='{username}'";

                SqlCommand cmd = new SqlCommand(sqlString, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                //kullanýcý adý yerine girilen metin, veri tabanýnda varsa hata mesajý verir, yoksa ekler.
                if (reader.Read())
                {
                    MessageBox.Show("Kullanýcý Adý Daha Önce Alýnmýþ.");
                }
                else
                {
                    conn.Close();
                    conn.Open();
                    string kullaniciekle = $"insert into Users values ('{username}','{password}')";
                    SqlCommand cmd2 = new SqlCommand(kullaniciekle, conn);
                    cmd2.ExecuteReader();
                    MessageBox.Show("Baþarýyla Kayýt olundu!");
                    UiGiris();
                }
            }
            else
            {
                MessageBox.Show("Kullanýcý adý veya þifre alaný boþ býrakýlamaz.");
            }
            conn.Close();
        }
    }
}
