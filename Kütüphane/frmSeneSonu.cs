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
    public partial class frmSeneSonu : Form
    {
        public frmSeneSonu()
        {
            InitializeComponent();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string Mesaj = "Sene Sonunda Uygulanacak İşlemler:"+"\n";
            Mesaj += "1.  Giriş -Çıkış kayıtlarının silinmesi," + "\n";
            Mesaj += "2.  Tüm kitapların kütüphanede görünmesi," + "\n";
            Mesaj += "3.  8. sınıf öğrencilerinin silnmesi," + "\n";
            Mesaj += "4.  7. sınıf öğrencilerinin kayıtları 8. sınıfa taşınması," + "\n";
            Mesaj += "4.  6. sınıf öğrencilerinin kayıtları 7. sınıfa taşınması," + "\n";
            Mesaj += "4.  5. sınıf öğrencilerinin kayıtları 6. sınıfa taşınması," + "\n\n";
            Mesaj += "Yukarıdaki işlemler senede bir kez uygulanır. Eğer yakınlarda bu işlemleri uyguladıysanız tekrar bir daha uygulamayınız." + "\n\n";
            Mesaj += "Yine de bu 'Sene Sonu İşlemleri'ni uygulamak istiyor musunuz?";
            DialogResult Seçim = MessageBox.Show(Mesaj, "Sene Sonu İşlemleri", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
            if (Seçim == DialogResult.No)
                return;
            //'-------------------- Giriş-Çıkış Kayıtlarının Silinmesi -------------------------------------------
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Id FROM Çıkış", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            foreach (DataRow S in Tablo.Rows)
            {
                Komut = new SqlCommand("DELETE FROM Çıkış WHERE Id=" + S["Id"].ToString(), Form1.Bağlantı);
                Komut.ExecuteNonQuery();               
            }
            Tablo = new DataTable();
            Komut = new SqlCommand("SELECT Id FROM Giriş", Form1.Bağlantı);
            Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            foreach (DataRow S in Tablo.Rows)
            {
                Komut = new SqlCommand("DELETE FROM Giriş WHERE Id=" + S["Id"].ToString(), Form1.Bağlantı);
                Komut.ExecuteNonQuery();
            }

            //'------------------------------- Tüm Kitapların Kütüphanede Görünmesi ----------------------------------------

            Tablo = new DataTable();
            Komut = new SqlCommand("SELECT [Barkod No] FROM Kitaplar", Form1.Bağlantı);
            Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            foreach (DataRow S in Tablo.Rows)
            {
                Komut = new SqlCommand("UPDATE Kitaplar SET [Durum]=0 WHERE [Barkod No]='" + S["Barkod No"].ToString() + "'", Form1.Bağlantı);
                Komut.ExecuteNonQuery();
            }

            Tablo = new DataTable();
            Komut = new SqlCommand("SELECT [Kayıt No] FROM BarkotsuzKitaplar", Form1.Bağlantı);
            Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            foreach (DataRow S in Tablo.Rows)
            {
                Komut = new SqlCommand("UPDATE BarkotsuzKitaplar SET [Durum]=0 WHERE [Kayıt No]='" + S["Kayıt No"].ToString() + "'", Form1.Bağlantı);
                Komut.ExecuteNonQuery();
            }


            //'------------------------------- 8. sınıfların silinmesi -------------------------------------------------------

            Komut = new SqlCommand("DELETE FROM Öğrenciler WHERE Sınıf=8", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            Komut = new SqlCommand("UPDATE Öğrenciler SET Sınıf=8 WHERE Sınıf=7", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            Komut = new SqlCommand("UPDATE Öğrenciler SET Sınıf=7 WHERE Sınıf=6", Form1.Bağlantı);
            Komut.ExecuteNonQuery();

            Komut = new SqlCommand("UPDATE Öğrenciler SET Sınıf=6 WHERE Sınıf=5", Form1.Bağlantı);
            Komut.ExecuteNonQuery();


            Form1.Bağlantı.Close();
            Button2.Enabled = false;
            MessageBox.Show("Sene Sono İşlemleri Başarıyla Gerçekleşti.");

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
