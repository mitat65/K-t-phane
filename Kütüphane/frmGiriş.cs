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
    public partial class frmGiriş : Form
    {
        public int OkulNo;
        public frmGiriş()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmGiriş_Load(object sender, EventArgs e)
        {
            DataTable kitapTablo = new DataTable();
            DataTable öğrenciTablo = new DataTable();
            DataTable çıkışTablo = new DataTable();
            try
            {
                SqlCommand Komut = new SqlCommand("SELECT * FROM Çıkış WHERE [Barkod No]='" + frmAna.BarkodNo + "' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                Form1.Bağlantı.Open();
                Adaptör.Fill(çıkışTablo);
                Form1.Bağlantı.Close();

                Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul No]=" + çıkışTablo.Rows[0]["Okul No"].ToString(), Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Form1.Bağlantı.Open();
                Adaptör.Fill(öğrenciTablo);
                Form1.Bağlantı.Close();

                if (öğrenciTablo.Rows.Count > 0)
                {
                    lblOkulNo.Text = öğrenciTablo.Rows[0]["Okul No"].ToString();
                    lblSınıf.Text = öğrenciTablo.Rows[0]["Sınıf"].ToString();
                    lblŞube.Text = öğrenciTablo.Rows[0]["Şube"].ToString();
                    lblÖğrencininAdı.Text = öğrenciTablo.Rows[0]["Adı"].ToString();
                    lblSoyadı.Text = öğrenciTablo.Rows[0]["Soyadı"].ToString();
                    OkulNo = int.Parse(öğrenciTablo.Rows[0]["Okul No"].ToString());

                }
                else
                    lblOkulNo.Text = "Bu öğrenci kayıtlı değil...";


                SqlCommand nKomut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Barkod No]='" + frmAna.BarkodNo + "'", Form1.Bağlantı);
                SqlDataAdapter nAdaptör = new SqlDataAdapter(nKomut);
                Form1.Bağlantı.Open();
                nAdaptör.Fill(kitapTablo);
                Form1.Bağlantı.Close();

                if (kitapTablo.Rows.Count > 0)
                {
                    lblKitabınAdı.Text = kitapTablo.Rows[0]["Adı"].ToString();
                    lblYazarı.Text = kitapTablo.Rows[0]["Yazarı"].ToString();
                    lblTürü.Text = kitapTablo.Rows[0]["Türü"].ToString();
                    lblYayınevi.Text = kitapTablo.Rows[0]["Yayın Evi"].ToString();
                }
                else
                    lblKitabınAdı.Text = "Bu kitap kayıtlı değil...";
            }
            catch  (Exception ex)
            {
                MessageBox.Show("Hata Oluştu" + "\n" + ex.Message);
            }
            rtxtAçıklama.Focus();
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
            Komut = new SqlCommand("INSERT INTO Giriş (Id,[Giriş Tarihi],[Okul No],[Barkod No],[Kullanıcı Adı],Açıklama) VALUES (@Id, @GirişTarihi, @OkulNo, @BarkodNo, @KullanıcıAdı, @Açıklama)", Form1.Bağlantı);

            Komut.Parameters.AddWithValue("@Id", Id);
            Komut.Parameters.AddWithValue("@GirişTarihi", DateTime.Now);
            Komut.Parameters.AddWithValue("@OkulNo", OkulNo);
            Komut.Parameters.AddWithValue("@BarkodNo", frmAna.BarkodNo);
            Komut.Parameters.AddWithValue("@KullanıcıAdı", Form1.Kullanıcı.KullanıcıAdı);
            Komut.Parameters.AddWithValue("@Açıklama", rtxtAçıklama.Text);

            Komut.ExecuteNonQuery();

            Komut = new SqlCommand("UPDATE Kitaplar SET Durum=0 WHERE [Barkod No]='" + frmAna.BarkodNo + "'", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            DataTable Tablo = new DataTable();
            Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul No]=@OkulNo ", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@OkulNo", OkulNo);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);

            int OkuduğuKitapSayısı = int.Parse(Tablo.Rows[0]["Okuduğu Kitap Sayısı"].ToString());
            OkuduğuKitapSayısı++;
            Komut = new SqlCommand("UPDATE Öğrenciler SET [Okuduğu Kitap Sayısı]=@OkuduğuKitapSayısı, [Çıkış Tarihi]=@ÇıkışTarihi, [Barkod No]=@BarkodNo, [Kayıt No]=@KayıtNo WHERE [Okul No]=@OkulNo ", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@OkuduğuKitapSayısı", OkuduğuKitapSayısı);
            Komut.Parameters.AddWithValue("@ÇıkışTarihi", "");
            Komut.Parameters.AddWithValue("@BarkodNo", "");
            Komut.Parameters.AddWithValue("@KayıtNo", 0);
            Komut.Parameters.AddWithValue("@OkulNo", OkulNo);
            Komut.ExecuteNonQuery();
            Form1.Bağlantı.Close();

            this.Close();

        }
    }
}
