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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Gorsel2DonemProje
{
    public partial class frmGame : Form
    {
        private string cevap;
        private static int tahminhakki;
        private short Zorluk;
        private bool Giris;
        private string Username;
        private int sayac;
        private int Skor;

        public frmGame(short zorluk, string username, bool giris)
        {
            InitializeComponent();
            Zorluk = zorluk;
            Giris = giris;
            Username = username;
        }
        //sql bağlantısı
        static string connectionstring = "Server=DESKTOP-J99QVSD\\SQLEXPRESS01;Initial Catalog=Gorsel2Proje;Integrated Security=True; TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connectionstring);
        
        //oyun başlayacağı zaman sayı atanmasını sağlayan metod
        string Sayiata()
        {
            Random rnd = new Random();
            string rastgelesayi = Convert.ToString(rnd.Next(1, 9)) + Convert.ToString(rnd.Next(0, 9)) + Convert.ToString(rnd.Next(0, 9)) + Convert.ToString(rnd.Next(0, 9)) + Convert.ToString(rnd.Next(0, 9));
            rastgelesayi = rastgelesayi.Substring(0, Zorluk);
            tahminhakki = 10;
            lblSayac.Text = "100";
            sayac = 100;
            return rastgelesayi;
        }


        private void Form3_Load(object sender, EventArgs e)
        {
            cevap = Sayiata();
            lblHak.Text = tahminhakki.ToString();
            tbxTahmin.MaxLength = Zorluk;
            //ödev kontrolü esnasında kod üzerinde yapılması istenen değişiklik(oyun ekranında label üzerinde zorluk seviyesinin yazması)
            //lblZorluk.Text = Zorluk.ToString();
        }

        private void btnKontrol_Click(object sender, EventArgs e)
        {
            tmrSayac.Enabled = true;
            int sayimi = 0;
            string tahmin = tbxTahmin.Text;
            //zorluk ile girilen verinin uzunluğunun eşitliğini kontrol eder
            if (int.TryParse(tahmin, out sayimi) && tbxTahmin.Text.Length == Zorluk)
            {
                tbxTahmin.Clear();
                tbxTahmin.Focus();
                tahminhakki--;
                lblHak.Text = tahminhakki.ToString();
                //tahmin ve cevaptaki tüm hanelerin eşleştirilebilmesi için bool dizileri oluşturulur
                bool[] tahkul = new bool[Zorluk];
                bool[] cevkul = new bool[Zorluk];
                Color[] renk = new Color[Zorluk];
                //sırasıyla yeşil-turuncu-kırmızı renkler yazdırılır.(richtextboxa)
                for (int i = 0; i < Zorluk; i++)
                {
                    if (tahmin[i] == cevap[i])
                    {
                        renk[i] = Color.Green;
                        tahkul[i] = true;
                        cevkul[i] = true;
                    }
                }
                for (int i = 0; i < Zorluk; i++)
                {
                    if (tahkul[i] == true)
                        continue;
                    for (int j = 0; j < Zorluk; j++)
                    {
                        if (!cevkul[j] && tahmin[i] == cevap[j])
                        {
                            renk[i] = Color.Orange;
                            cevkul[j] = true;
                            tahkul[i] = true;
                            break;
                        }
                    }
                }
                for (int i = 0; i < Zorluk; i++)
                {
                    if (tahkul[i] == false)
                    {
                        renk[i] = Color.Red;
                    }
                }
                for (int i = 0; i < Zorluk; i++)
                {
                    rtbxSonuc.SelectionColor = renk[i];
                    rtbxSonuc.AppendText(tahmin[i].ToString());
                }
                rtbxSonuc.AppendText("\n");
                //cevap bulundu
                if (tahmin == cevap)
                {
                    Skor = tahminhakki * (int)(sayac * 0.5);
                    MessageBox.Show("Cevabınız Doğru Tebrikler");
                    MessageBox.Show($"Skorunuz: {Skor}");
                    rtbxSonuc.Clear();
                    cevap = Sayiata();
                    lblHak.Text = tahminhakki.ToString();
                    tmrSayac.Enabled = false;
                    //giriş yapıldıysa veri tabanına skoru ekle
                    if(Giris)
                    {
                        conn.Open();
                        string kullaniciekle = $"insert into Scores values ('{Username}','{Skor}','{Zorluk-2}')";
                        SqlCommand cmd2 = new SqlCommand(kullaniciekle, conn);
                        cmd2.ExecuteReader();
                        conn.Close();
                    }
                }
                //tahmin hakkı tükendi
                else if (tahminhakki == 0)
                {
                    MessageBox.Show("Kaybettiniz. Oyun yeniden başlıyor...\nDoğru Cevap: " + cevap);
                    rtbxSonuc.Clear();
                    cevap = Sayiata();
                }
            }
            //yanlış veri tipi
            else
            {
                MessageBox.Show("Girilen veri uygun değil!.");
                tbxTahmin.Clear();
                tbxTahmin.Focus();
            }
        }

        //oyunu yeniden başlatır
        private void btnReset_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cevap: " + cevap);
            rtbxSonuc.Clear();
            cevap = Sayiata();
            lblHak.Text = tahminhakki.ToString();
            tbxTahmin.Clear();
            tbxTahmin.Focus();
        }

        //ana menüye döner
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            frmMain main = new frmMain(Giris, Username);
            main.Show();

        }

        //sayaç, oyunu bitirir
        private void tmrSayac_Tick(object sender, EventArgs e)
        {
            sayac--;
            lblSayac.Text = sayac.ToString();
            if (sayac <= 0)
            {
                tmrSayac.Stop();
                MessageBox.Show("Süre bitti! Cevap: " + cevap);
                rtbxSonuc.Clear();
                cevap = Sayiata();
                lblHak.Text = tahminhakki.ToString();
                tbxTahmin.Clear();
                tbxTahmin.Focus();
            }

        }

        //sayı butonları işlevleri

        private void btnSayi0_Click(object sender, EventArgs e)
        {
            if(tbxTahmin.Text.Length<Zorluk)
                tbxTahmin.Text += "0";
        }

        private void btnSayi1_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "1";
        }

        private void btnSayi2_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "2";
        }

        private void btnSayi3_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "3";
        }

        private void btnSayi4_Click(object sender, EventArgs e)
        {            if(tbxTahmin.Text.Length<Zorluk)
            tbxTahmin.Text += "4";
        }

        private void btnSayi5_Click(object sender, EventArgs e)
        {  
            if(tbxTahmin.Text.Length<Zorluk)
                tbxTahmin.Text += "5";
        }

        private void btnSayi6_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "6";
        }

        private void btnSayi7_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "7";
        }

        private void btnSayi8_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "8";
        }

        private void btnSayi9_Click(object sender, EventArgs e)
        {
            if (tbxTahmin.Text.Length < Zorluk)
                tbxTahmin.Text += "9";
        }

        private void btnSayiDelete_Click(object sender, EventArgs e)
        {
                tbxTahmin.Clear();
        }
    }
}
