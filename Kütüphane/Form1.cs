using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Kütüphane
{
    
    public partial class Form1 : Form
    {

        public static  SqlConnection Bağlantı;
        public static SqlConnection yBağlantı;
        public string VeritabanınaBağlantıKomutu;
        public static nKullanıcı Kullanıcı;
        public struct nKullanıcı
        {
         public string KullanıcıAdı;
         public string Şifre;
         public int Id;
        }
        public Form1()

        {

            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            label9.Text = "Copyright " + Convert.ToChar(169).ToString() + " 2025 Mitat Altınışık";
            txtŞifre.PasswordChar = Convert.ToChar(108);
            VeritabanınaBağlantıKomutu = "Data Source=.\\SQLEXPRESS;Initial Catalog=yeniKütüphane;Integrated Security=True";
            Bağlantı = new SqlConnection(VeritabanınaBağlantıKomutu);

            try
            {
                Bağlantı.Open();
            }
            catch(    System .Data.SqlClient.SqlException Hata)
            {
                if (Hata.Number == -1)
                   {
                    MessageBox.Show("   Hata : SQLEXPRESS sunucusuna bağlanılamıyor." + "\n\n" + "'Microsoft SQL Server 2014 Express' ürününü yükleyin veya yüklü ise çalıştırın.", "Sunucu Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.ExitThread();
                   }
                else if (Hata.Number == 4060)
                {
                    VeritabanıOluştur();
                    Bağlantı = new SqlConnection(VeritabanınaBağlantıKomutu);
                    TablolarıOluştur();

                }
            }
            finally
                {
                  if  (Bağlantı.State == ConnectionState.Open)
                        Bağlantı.Close();

                }
            SqlCommand Komut = new SqlCommand("SELECT COUNT (Id) FROM Kullanıcılar", Bağlantı);
            Bağlantı.Open();
            int KullanıcıSayısı =(int) Komut.ExecuteScalar();
            Bağlantı.Close();
            if (KullanıcıSayısı == 0)
            {
                Label1.Visible = true;
                Label2.Visible = true;
                Label3.Visible = true;
                ComboBox1.Visible = false;
                txtKullanıcıAdı.Visible = true;
                pnlŞifre.Visible = true;
                label8.Visible = false;
                txtKullanıcıAdı.Text = "Yönetici";
                txtKullanıcıAdı.Enabled = false;
                txtŞifre.Clear();
            }
            else
            {
                Label1.Visible = false;
                Label2.Visible = false;
                Label3.Visible = false;
                pnlŞifre.Visible = false;
                txtKullanıcıAdı.Visible = false;
                ComboBox1.Visible = true;
                ComboBox1.Text = "";
                label8.Visible = true;
            }






        }
        public void VeritabanıOluştur()
        {
            Bağlantı = new SqlConnection("server=.\\SQLExpress;Trusted_Connection=yes");
            Bağlantı.Open();
            SqlCommand Komut = new SqlCommand("CREATE DATABASE yeniKütüphane", Bağlantı);
            try
            {
                Komut.ExecuteNonQuery();          
                System.Threading.Thread.Sleep(20000);
            }
            catch (System .Data .SqlClient .SqlException Hata)
            {
                MessageBox.Show("Veritabanı oluşturulurken hata oluştu." + "\n\n" + "Hata No:  " + Hata.Number.ToString() + "\n" + "Hata Türü:" + Hata.GetType() + "\n" + "Hata Mesajı: " + Hata.Message);
                Application.Exit();
            }
            finally
            {
                if (Bağlantı.State == ConnectionState.Open)
                {
                    Bağlantı.Close();
                }
            }
        }

        public void TablolarıOluştur()
        {
            if (Form1.Bağlantı.State == ConnectionState.Closed)
                Form1.Bağlantı.Open();


            SqlCommand Komut = new SqlCommand("CREATE TABLE Öğrenciler ([Okul No] SMALLINT NOT NULL,[Adı] VARCHAR(30) NOT NULL,[Soyadı] VARCHAR(20) NOT NULL,[Sınıf] VARCHAR(1) NOT NULL,[Şube] VARCHAR(1) NOT NULL,[Çıkış Tarihi] DATE NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Okuduğu Kitap Sayısı] INT NULL,PRIMARY KEY CLUSTERED([Okul No] ASC))", Form1.Bağlantı);
            Komut.ExecuteNonQuery();


            Komut = new SqlCommand("CREATE TABLE Kullanıcılar ([Id] INT NOT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Şifre] VARCHAR(20) NOT NULL,PRIMARY KEY CLUSTERED([Id] ASC))", Form1.Bağlantı);
            Komut.ExecuteNonQuery();
            //------------------------------------------------------------------------------------

            Komut = new SqlCommand("CREATE TABLE Kitaplar ([Barkod No] VARCHAR(24) NOT NULL,[Adı] VARCHAR(100) NOT NULL,[Yazarı] VARCHAR(50) NOT NULL,[Türü] VARCHAR(50) NULL,[Sayfa Sayısı] SMALLINT NULL,[Yayın Evi] VARCHAR(50) NULL,[Açıklama] NVARCHAR(500) NULL,[Durum] VARCHAR(1) NOT  NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,PRIMARY KEY CLUSTERED([Barkod No] ASC))", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            //---------------------------------------------------------------------------------------------
            Komut = new SqlCommand("CREATE TABLE BarkodsuzKitaplar ([Kayıt No] INT IDENTITY(1,1) NOT NULL ,[Adı] VARCHAR(100) NOT NULL,[Yazarı] VARCHAR(50) NOT NULL,[Türü] VARCHAR(50) NULL,[Sayfa Sayısı] SMALLINT NULL,[Yayın Evi] VARCHAR(50) NULL,[Açıklama] NVARCHAR(500) NULL,[Durum] VARCHAR(1) NOT  NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,PRIMARY KEY CLUSTERED([Kayıt No] ASC))", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            //---------------------------------------------------------------------------------------------

            Komut = new SqlCommand("CREATE TABLE Çıkış ([Id] TINYINT NOT NULL,[Çıkış Tarihi] DATETIME NOT NULL,[Okul No] SMALLINT NOT NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Süre] SMALLINT NOT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Açıklama] NVARCHAR(500) NULL,PRIMARY KEY CLUSTERED([Id] ASC))", Form1.Bağlantı);
            Komut.ExecuteNonQuery();
            //------------------------------------------------------------------------------------------------
            Komut = new SqlCommand("CREATE TABLE Giriş ([Id] INT NOT NULL,[Giriş Tarihi] DATETIME NOT NULL,[Okul No] SMALLINT NOT NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Açıklama] NVARCHAR(500) NULL,PRIMARY KEY CLUSTERED([Id] ASC))", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            if (Form1.Bağlantı.State == ConnectionState.Open)
                Form1.Bağlantı.Close();
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboBox1.SelectedIndex == 0)
            {
                Label1.Visible = true;
                Label2.Visible = true;
                txtKullanıcıAdı.Visible = true;
                txtKullanıcıAdı.Text = "Yönetici";
                txtKullanıcıAdı.Enabled = false;
                pnlŞifre.Visible = true;
                txtŞifre.Clear();
                txtŞifre.Focus();
            }
            else 
            {
                Label1.Visible = true;
                Label2.Visible = true;
                txtKullanıcıAdı.Visible = true;
                txtKullanıcıAdı.Clear();
                txtKullanıcıAdı.Enabled = true;
                pnlŞifre.Visible = true;
                txtŞifre.Clear();
                txtKullanıcıAdı.Focus();
            }

        }

        private void txtŞifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                SqlCommand Komut = new SqlCommand("SELECT COUNT (Id) FROM Kullanıcılar", Bağlantı);
                Bağlantı.Open();
                int KullanıcıSayısı = (int)Komut.ExecuteScalar();
                Bağlantı.Close();
                if (KullanıcıSayısı == 0)
                {
                   if (txtŞifre.Text != "")
                    {
                        SqlCommand nKomut = new SqlCommand("INSERT INTO Kullanıcılar (Id,[Kullanıcı Adı],Şifre) VALUES (1,'Yönetici','" + txtŞifre.Text + "')", Bağlantı);
                        Bağlantı.Open();
                        nKomut.ExecuteNonQuery();
                        Bağlantı.Close();
                        Kullanıcı.KullanıcıAdı = "Yönetici";
                        Kullanıcı.Şifre = txtŞifre.Text;
                        Kullanıcı.Id = 1;
                        timer1.Enabled = true;
                        timer1.Start();
                    }
                }
                else
                {
                    if (txtKullanıcıAdı.Text != "" && txtŞifre.Text != "")
                    {
                        DataTable Tablo = new DataTable();
                        Komut = new SqlCommand("SELECT * FROM Kullanıcılar", Bağlantı);
                        SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                        Bağlantı.Open();
                        Adaptör.Fill(Tablo);
                        Bağlantı.Close();
                        bool Tamam = false;
                        foreach (DataRow Satır in Tablo.Rows)
                        {
                            string A = Satır["Kullanıcı Adı"].ToString();
                            string B = Satır["Şifre"].ToString();
                            if (Satır["Kullanıcı Adı"].ToString() == txtKullanıcıAdı.Text && Satır["Şifre"].ToString() == txtŞifre.Text)
                            {
                                Kullanıcı.KullanıcıAdı = txtKullanıcıAdı.Text;
                                Kullanıcı.Şifre = txtŞifre.Text;
                                Kullanıcı.Id = Convert.ToInt32(Satır["Id"].ToString());
                                Tamam = true;
                                break;
                            }
                        }
                        if (Tamam == false)
                            MessageBox.Show("'Kullanıcı Adı' veya 'Şifre' yanlış");
                        else
                        {
                            timer1.Enabled = true;
                            timer1.Start();
                        }
                    }
                    else
                        MessageBox.Show("'Kullanıcı Adı' veya 'Şifre' yanlış");
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Application.DoEvents();
            frmAna G = new frmAna();
            G.Show();
            G.Focus();
            this.Hide();
            timer1.Stop();
            timer1.Enabled = false;
        }

        private void panel2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

       

   

        private void panel2_MouseLeave(object sender, EventArgs e)
        {
            panel2.BackColor = Color.Transparent;
        }

        private void panel2_MouseEnter(object sender, EventArgs e)
        {
            panel2.BackColor = Color.FromArgb(100, 100, 100);

        }
    }
}
