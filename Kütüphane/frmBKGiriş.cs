using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane
{
    public partial class frmBKGiriş : Form
    {
        public int OkulNo;
        public int OkunanKitapSayısı;
        public frmBKGiriş()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmBKGiriş_Load(object sender, EventArgs e)
        {
            DataTable ÇıkışTablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT * FROM Çıkış WHERE [Kayıt No]=@KayıtNo ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@KayıtNo", frmAna.BarkodsuzKitapKayıtNo);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(ÇıkışTablo);
            if (ÇıkışTablo.Rows.Count >= 1)
            {
                OkulNo = int.Parse(ÇıkışTablo.Rows[0]["Okul No"].ToString());
                DataTable ÖğrenciTablo = new DataTable();
                Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul No]=@OkulNo ", Form1.Bağlantı);
                Komut.Parameters.AddWithValue("@OkulNo", OkulNo);
                Adaptor = new SqlDataAdapter(Komut);
                Adaptor.Fill(ÖğrenciTablo);
                if (ÖğrenciTablo.Rows.Count == 1)
                {

                    lblOkulNo.Text = OkulNo.ToString();
                    lblSınıf.Text = ÖğrenciTablo.Rows[0]["Sınıf"].ToString();
                    lblŞube.Text = ÖğrenciTablo.Rows[0]["Şube"].ToString();
                    lblÖğrencininAdı.Text = ÖğrenciTablo.Rows[0]["Adı"].ToString();
                    lblSoyadı.Text = ÖğrenciTablo.Rows[0]["Soyadı"].ToString();
                    OkunanKitapSayısı = int.Parse(ÖğrenciTablo.Rows[0]["Okuduğu Kitap Sayısı"].ToString());
                    DataTable BKitapTablo = new DataTable();
                    Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE [Kayıt No]=@KayıtNo ", Form1.Bağlantı);
                    Komut.Parameters.AddWithValue("@KayıtNo", frmAna.BarkodsuzKitapKayıtNo);
                    Adaptor = new SqlDataAdapter(Komut);
                    Adaptor.Fill(BKitapTablo);

                    if (BKitapTablo.Rows.Count == 1)
                    {
                        lblKitabınAdı.Text = BKitapTablo.Rows[0]["Adı"].ToString();
                        lblYazarı.Text = BKitapTablo.Rows[0]["Yazarı"].ToString();
                        lblTürü.Text = BKitapTablo.Rows[0]["Türü"].ToString();
                        lblYayınevi.Text = BKitapTablo.Rows[0]["Yayın Evi"].ToString();

                    }
                    else
                    { 
                    
                        MessageBox.Show("Hata Oluştu : Barkotsuz kitap bulunamadı.");
                        Form1.Bağlantı.Close();
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Hata Oluştu : Öğrenci bulunamadı.");
                    Form1.Bağlantı.Close();
                    return;
                }

            }
            else
            {
                MessageBox.Show("Hata Oluştu : Çıkış kaydı bulunamadı.");
                Form1.Bağlantı.Close();
                return;
            }
            Form1.Bağlantı.Close();

        }

        private void butKaydet_Click(object sender, EventArgs e)
        {
            int Id;
            SqlCommand Komut = new SqlCommand("SELECT COUNT(Id) FROM Giriş", Form1.Bağlantı);
            Form1.Bağlantı.Open();
            Id = int.Parse(Komut.ExecuteScalar().ToString());
            if (Id > 0)
            {
                Komut = new SqlCommand(" SELECT MAX(Id) FROM Giriş", Form1.Bağlantı);
                Id = int.Parse(Komut.ExecuteScalar().ToString());
            }
            Id += 1;
            Komut = new SqlCommand("INSERT INTO Giriş (Id,[Giriş Tarihi],[Okul No],[Barkod No],[Kayıt No],[Kullanıcı Adı],Açıklama) VALUES (@Id, @GirişTarihi, @OkulNo, @BarkodNo,@KayıtNo, @KullanıcıAdı, @Açıklama)", Form1.Bağlantı);

            Komut.Parameters.AddWithValue("@Id", Id);
            Komut.Parameters.AddWithValue("@GirişTarihi", DateTime.Now);
            Komut.Parameters.AddWithValue("@OkulNo", OkulNo);
            Komut.Parameters.AddWithValue("@BarkodNo", "");
            Komut.Parameters.AddWithValue("@KayıtNo", frmAna.BarkodsuzKitapKayıtNo);
            Komut.Parameters.AddWithValue("@KullanıcıAdı", Form1.Kullanıcı.KullanıcıAdı);
            Komut.Parameters.AddWithValue("@Açıklama", rtxtAçıklama.Text);

            Komut.ExecuteNonQuery();

            Komut = new SqlCommand("UPDATE BarkodsuzKitaplar SET Durum=0 WHERE [Kayıt No]=@KayıtNo", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@KayıtNo", frmAna.BarkodsuzKitapKayıtNo);
            Komut.ExecuteNonQuery();

            OkunanKitapSayısı++;

            Komut = new SqlCommand("UPDATE Öğrenciler SET [Okuduğu Kitap Sayısı]=@OkunanKitapSayısı, [Barkod No]=@BarkodNo,[Kayıt No]=@KayıtNo,[Çıkış Tarihi]=@ÇıkışTarihi WHERE [Okul No]=@OkulNo", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@OkunanKitapSayısı", OkunanKitapSayısı );
            Komut.Parameters.AddWithValue("@OkulNo", OkulNo);
            Komut.Parameters.AddWithValue("@KayıtNo", 0);
            Komut.Parameters.AddWithValue("@BarkodNo", "");
            Komut.Parameters.AddWithValue("@ÇıkışTarihi", "");
            Komut.ExecuteNonQuery();
            Form1.Bağlantı.Close();

            this.Close();

        }
    }
}
