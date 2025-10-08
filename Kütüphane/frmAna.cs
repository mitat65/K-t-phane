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
using System.Collections;
namespace Kütüphane
{
    public partial class frmAna : Form
    {
        public nBarkodDurumu BarkodDurumu = new nBarkodDurumu();
        public static string BarkodNo;
        public static string BarkodsuzKitapAdı;
        public static int BarkodsuzKitapKayıtNo;
        public static bool EsGeç = true;
        public static DataTable yTablo = new DataTable();
        public static  nKayıtDurumu KayıtDurumu = new nKayıtDurumu();
        public static   int sayfa = 0;
        public  int i = 0;
        public string ÖğrencininOkuduğuKitaplarAdSoyad;
        public static DataGridView ydgv;
        public static string ySınıfŞube;
   

       public  enum nBarkodDurumu
        {
            Barkod = 0,Ara=1      
        }

        public  enum  nKayıtDurumu
        {
            Ekle=1,Düzelt=2
        }




        public frmAna()
        {
            InitializeComponent();
        }



        private void frmAna_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.ExitThread();
        }

        private void frmAna_Load(object sender, EventArgs e)
        {
            Size nSize = new Size( Convert .ToInt32( Screen.PrimaryScreen.WorkingArea.Width * 0.85),Convert .ToInt32( Screen.PrimaryScreen.WorkingArea.Height * 0.95));
            this.Size = nSize;
            this.Location = new Point((Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2, (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2);
            if (Form1.Kullanıcı.KullanıcıAdı == "Yönetici")
            {
                kullanıcıEkleSilToolStripMenuItem.Enabled = true;
                kullanıcıŞifresiEkleDeğiştirToolStripMenuItem.Enabled = false;
                yöneticiŞifresiDeğiştirToolStripMenuItem.Enabled = true;
                öğrenciKaydıEkleDüzeltToolStripMenuItem.Enabled = true;
                kitapKaydıEkleDüzeltToolStripMenuItem.Enabled = true;
                SeneSonuİşlemleriToolStripMenuItem.Enabled = true;

            }
            else
            {
                kullanıcıEkleSilToolStripMenuItem.Enabled = false;
                kullanıcıŞifresiEkleDeğiştirToolStripMenuItem.Enabled = true;
                yöneticiŞifresiDeğiştirToolStripMenuItem.Enabled = false;
                öğrenciKaydıEkleDüzeltToolStripMenuItem.Enabled = false;
                kitapKaydıEkleDüzeltToolStripMenuItem.Enabled = false;
                SeneSonuİşlemleriToolStripMenuItem.Enabled = false;
            }

            tspBarkod.Checked = true;
            cmbAnaKriterler.SelectedIndex = 0;
            cmbÇıkışAramaKriterleri.SelectedIndex = 0;
            cmbGiriş.SelectedIndex = 0;
            cmbKitapNerede.SelectedIndex = 0;
            cmbKOÖKriterler.SelectedIndex = 0;
            DGVAnayıYenile();
            BarkodDurumu = nBarkodDurumu.Barkod;
            tspArama.Checked = false;
            tspBarkod.Checked = true;
            txtAnaBarkodOkuyucu.Clear();
            txtAnaBarkodOkuyucu.Focus();
            lblKitapKimdeOkulNo.Text = "";
            lblKitapKimdeSınıf.Text = "";
            lblKitapKimdeŞube.Text = "";
            lblKitapKimdeAdı.Text = "";
            lblKitapKimdeSoyadı.Text = "";
            GroupBox1.Visible = false;
            lblKitapKimde.Text = "";
            lblKOÖSGDBaşlık.Text = "";
            lblBKitaplarToplamKayitSayisi.Text  = "";
            cmbBKitaplarKriterler.SelectedIndex = 0;
            cmbKOÖBarkodsuzKriterler.SelectedIndex = 0;
            cmbBarkodsuzKitapNerede.SelectedIndex = 0;
        }

        public void DGVAnayıYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT ROW_NUMBER() OvER(ORDER BY Adı) AS [Sıra No], Durum,[Barkod No],Adı,Yazarı,Türü,[Sayfa Sayısı],[Yayın Evi],[Kullanıcı Adı],Açıklama FROM Kitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgvAna.DataSource = Tablo;
            yTablo = Tablo;
            dgvAna.Columns["Sıra No"].Width = 40;
            dgvAna.Columns["Sıra No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAna.Columns["Barkod No"].Width = 130;
            dgvAna.Columns["Barkod No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAna.Columns["Adı"].Width = 500;
            dgvAna.Columns["Türü"].Width = 170;
            dgvAna.Columns["Yazarı"].Width = 170;
            dgvAna.Columns["Durum"].Width = 70;
            dgvAna.Columns["Durum"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvAna.Columns["Açıklama"].Width = 500;
            dgvAna.Columns["Sayfa Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            lblToplamKitapSayısı.Text =Convert.ToString( Tablo.Rows.Count);
            dgvAnaSatırlarınıRenklendir();
        }

        public void dgvAnaSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
        for( int i = 0; i< dgvAna.RowCount; i++)
            {
            if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvAna.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
            else
                {
                    Beyaz = true;
                    dgvAna.Rows[i].DefaultCellStyle.BackColor = nColor;

                }

            }
        }

        private void dgvAna_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvAnaSatırlarınıRenklendir();
        }
        public void dgvÇıkışıYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Çıkış.[Çıkış Tarihi],Kitaplar.Adı as [Kitabın Adı], Kitaplar.Yazarı, Öğrenciler.[Okul No], Öğrenciler.Sınıf, Öğrenciler.Şube, Öğrenciler.Adı as [Öğrencinin Adı], Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama,Süre FROM Çıkış,Kitaplar,Öğrenciler WHERE (Çıkış.[Barkod No]=Kitaplar.[Barkod No]) AND Çıkış.[Okul No]=Öğrenciler.[Okul No]", Form1.Bağlantı);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(Tablo);

            Komut = new SqlCommand("SELECT Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı as [Kitabın Adı], BarkodsuzKitaplar.Yazarı, Öğrenciler.[Okul No], Öğrenciler.Sınıf, Öğrenciler.Şube, Öğrenciler.Adı as [Öğrencinin Adı], Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama,Süre FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE (Çıkış.[Kayıt No]=BarkodsuzKitaplar.[Kayıt No]) AND Çıkış.[Okul No]=Öğrenciler.[Okul No]", Form1.Bağlantı);
            Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);
            Form1.Bağlantı.Close();



            yTablo = Tablo;
             dgvÇıkış.DataSource = Tablo;
           //dgvÇıkış.Columns["Süre"].Width = 50;
            //dgvÇıkış.Columns["Süre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvÇıkış.Columns["Çıkış Tarihi"].Width = 200;
            dgvÇıkış.Columns["Çıkış Tarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvÇıkış.Columns["Kitap Adı"].Width = 380;
            //dgvÇıkış.Columns["Kitabın Yazarı"].Width = 250;
            //dgvÇıkış.Columns["Sınıf"].Width = 40;
            dgvÇıkış.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvÇıkış.Columns["Şube"].Width = 40;
            dgvÇıkış.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvÇıkış.Columns["Kullanıcı Adı"].Width = 200;
            //dgvÇıkış.Columns["Adı"].Width = 180;
            //dgvÇıkış.Columns["Soyadı"].Width = 180;
            //dgvÇıkış.Columns["Açıklama"].Width = 500;
            dgvÇıkış.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkış.Columns["Çıkış Tarihi"].DefaultCellStyle.Format = "D";
            
            dgvÇıkış.Sort(dgvÇıkış.Columns["Çıkış Tarihi"],ListSortDirection.Descending);


            //dgvÇıkış.Columns.Add("Sıra No", "Sıra No");
            //dgvÇıkış.Columns["Sıra No"].DisplayIndex = 0;

            //for(int k=0;k<dgvÇıkış.RowCount; k++)
            //{
            //    dgvÇıkış.Rows[k].Cells["Sıra No"].Value = k + 1;
            //}


            //dgvÇıkış.Columns["Sıra No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkışSatırlarınıRenklendir();
            lblToplamÇıkışSayısı.Text =Convert .ToString (Tablo.Rows.Count);
        }

        public void dgvÇıkışSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for(int  i = 0 ; i< dgvÇıkış.RowCount;i++)
            {
            if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvÇıkış.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);

                }
            else
                {
                    Beyaz = true;
                    dgvÇıkış.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }

        private void dgvBarkodsuzKitaplarıYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT ROW_NUMBER() OvER(ORDER BY Adı) AS [Sıra No],  [Kayıt No],Durum, Adı, Yazarı, Türü,[Yayın Evi], [Sayfa Sayısı], [Kullanıcı Adı], Açıklama FROM BarkodsuzKitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(Tablo);

            Form1.Bağlantı.Close();

            dgvBKitaplar.DataSource = Tablo;
            yTablo = Tablo;
            dgvBKitaplar.Columns["Sıra No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvBKitaplar.Columns["Sıra No"].Width = 30;
            
            dgvBKitaplar.Columns["Kayıt No"].Visible = false;
            //dgvBKitaplar.Columns["Durum"].Width = 100;
            dgvBKitaplar.Columns["Durum"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvBKitaplar.Columns["Adı"].Width = 700;
            //dgvBKitaplar.Columns["Yazarı"].Width = 300;
            dgvBarkodsuzKitaplarıRenklendir();
            lblBKitaplarToplamKayitSayisi.Text = Tablo.Rows.Count.ToString();
        }


        private void dgvÇıkış_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvÇıkışSatırlarınıRenklendir();
        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Application.DoEvents();
            if (TabControl1.SelectedIndex == 0)
                DGVAnayıYenile();
            else if (TabControl1.SelectedIndex == 1)
            {
                dgvBarkodsuzKitaplarıYenile();
            }
            else if (TabControl1.SelectedIndex == 2)
            {
                dgvÇıkışıYenile();
                txtÇıkış.Focus();
            }
            else if (TabControl1.SelectedIndex == 3)
            {
                dgvGirişleriYenile();
                txtGiriş.Focus();
            }
            else if (TabControl1.SelectedIndex == 4)
            {
                dgvGecikenÖğrencileriYenile();
            }
            else if (TabControl1.SelectedIndex == 5)
            {
                dgvTopOnuYenile();
            }
            else if (TabControl1.SelectedIndex == 6)
            {
                txtÖOKOkulNo.ForeColor = SystemColors.ActiveBorder;
                txtÖOKOkulNo.Text = "            Bir öğrenci numarası giriniz";
                txtÖOKOkulNo.SelectionStart = 0;
                lblÖOKSınıf.Text = "";
                lblÖOKŞube.Text = "";
                lblÖOKAdı.Text = "";
                lblÖOKSoyadı.Text = "";
                lblÖOKSayısı.Text = "";
                btYazdırÖğrencininOkuduğuKitaplar.Enabled = false;
                dgvÖğrencininOkuduğuKitaplar.DataSource = null;
                label7.Visible = false;
                txtÖOKOkulNo.Focus();
         }

            else if (TabControl1.SelectedIndex == 7)
            {
                SınıflarıOluştur();
                SınıftaKitapOkuyanÖğrencileriBul();
            }
            else if (TabControl1.SelectedIndex == 8)
            {
                DGVKitapKimdeyıYenile();
                dgvBarkodsuzKitapKimdeYenile();
                dgvKitapKimde.ClearSelection();
                dgvBarkodsuzKitapKimde.ClearSelection();
        }
            else if (TabControl1.SelectedIndex == 9)
                EnÇokOkunanKitaplarıBul();
            else if (TabControl1.SelectedIndex == 10)
            {
                EsGeç = true;
                lblKOÖBaşlık.Text = "";
                dgvKOÖBarkodsuzKitaplarıYenile();
                dgvKOÖKitaplarıYenile();
                dgvKOÖKitaplarıRenklendir();
                dgvKOÖBarkodsuzKitaplarıRenklendir();
                EsGeç = false;
            }

        }

        public void dgvGirişleriYenile()
        {

            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı as [Kitabın Adı], Kitaplar.Yazarı,Türü, Öğrenciler.[Okul No], Öğrenciler.Sınıf, Öğrenciler.Şube, Öğrenciler.Adı as [Öğrencinin Adı], Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı], Giriş.Açıklama FROM Giriş,Kitaplar,Öğrenciler WHERE (Giriş.[Barkod No]=Kitaplar.[Barkod No]) AND Giriş.[Okul No]=Öğrenciler.[Okul No]", Form1.Bağlantı);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(Tablo);

            Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı as [Kitabın Adı], BarkodsuzKitaplar.Yazarı,Türü, Öğrenciler.[Okul No], Öğrenciler.Sınıf, Öğrenciler.Şube, Öğrenciler.Adı as [Öğrencinin Adı], Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Giriş,BarkodsuzKitaplar,Öğrenciler WHERE (Giriş.[Kayıt No]=BarkodsuzKitaplar.[Kayıt No]) AND Giriş.[Okul No]=Öğrenciler.[Okul No]", Form1.Bağlantı);
            Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);
            Form1.Bağlantı.Close();



            dgvGiriş.DataSource = Tablo;




            yTablo = Tablo;
            dgvGiriş.Columns["Giriş Tarihi"].Width = 200;
            dgvGiriş.Columns["Giriş Tarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGiriş.Columns["Giriş Tarihi"].DefaultCellStyle.Format = "D";
            dgvGiriş.Columns["Kitabın Adı"].Width = 500;
            dgvGiriş.Columns["Yazarı"].Width = 260;
            dgvGiriş.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGiriş.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGiriş.Columns["Sınıf"].Width = 50;
            dgvGiriş.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGiriş.Columns["Şube"].Width = 50;
            dgvGiriş.Columns["Öğrencinin Adı"].Width = 260;
            dgvGiriş.Columns["Soyadı"].Width = 260;
            dgvGiriş.Columns["Kullanıcı Adı"].Width = 260;
            dgvGiriş.Columns["Açıklama"].Width = 500;

            dgvGiriş.Sort(dgvGiriş.Columns["Giriş Tarihi"], ListSortDirection.Descending);

            //dgvGiriş.Columns.Add("Sıra No", "Sıra No");
            //dgvGiriş.Columns["Sıra No"].DisplayIndex = 0;
            //for (int k = 0; k < dgvGiriş.RowCount; k++)
            //{
            //    dgvGiriş.Rows[k].Cells["Sıra No"].Value = k + 1;
            //}
            //dgvGiriş.Columns["Sıra NO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGirişSatırlarınıRenklendir();
            lblToplamGirişSayısı.Text =Convert .ToString ( Tablo.Rows.Count);
        }

        public void dgvGecikenÖğrencileriYenile()
        {

            DateTime BoşTarih = Convert.ToDateTime("01.01.1900");
            DateTime ŞimdikiTarih = DateTime.Today;
            DataTable Tablo = new DataTable();

            SqlCommand Komut = new SqlCommand("SELECT (Çıkış.Süre- DATEDIFF(DAY , Çıkış.[Çıkış Tarihi] ,@ŞimdikiTarih)) AS [Kalan Süre] ,  Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı, Kitaplar.Adı AS [Kitabın Adı] FROM  Kitaplar Inner Join Çıkış  on Çıkış.[Barkod No]=Kitaplar.[Barkod No] Inner Join Öğrenciler on Çıkış.[Okul No]=Öğrenciler.[Okul No] WHERE  (SELECT COUNT(*) FROM Giriş WHERE Giriş.[Barkod No]=Çıkış.[Barkod No] AND  Çıkış.[Çıkış Tarihi]<=Giriş.[Giriş Tarihi])=0   ORDER BY [Kalan Süre] ", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@BoşTarih", BoşTarih);
            Komut.Parameters.AddWithValue("@ŞimdikiTarih", ŞimdikiTarih);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(Tablo);

            Komut = new SqlCommand("SELECT (Çıkış.Süre- DATEDIFF(DAY, Çıkış.[Çıkış Tarihi], @ŞimdikiTarih)) AS [Kalan Süre] ,  Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı, BarkodsuzKitaplar.Adı AS [Kitabın Adı] FROM BarkodsuzKitaplar Inner Join Çıkış  on Çıkış.[Kayıt No]=BarkodsuzKitaplar.[Kayıt No] Inner join Öğrenciler on Çıkış.[Okul No]=Öğrenciler.[Okul No] WHERE (SELECT COUNT(*) FROM Giriş WHERE Giriş.[Kayıt No]=Çıkış.[Kayıt No] AND  Çıkış.[Çıkış Tarihi]<=Giriş.[Giriş Tarihi])=0  ORDER BY [Kalan Süre]  ", Form1.Bağlantı);           //Komut = new SqlCommand("SELECT (Çıkış.Süre- DATEDIFF(DAY, Öğrenciler.[Çıkış Tarihi], @ŞimdikiTarih)) AS [Kalan Süre] ,  Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı, BarkodsuzKitaplar.Adı AS [Kitabın Adı] FROM Çıkış,Öğrenciler,BarkodsuzKitaplar   WHERE Öğrenciler.[Çıkış Tarihi]>@BoşTarih  AND Öğrenciler.[Kayıt No]=BarkodsuzKitaplar.[Kayıt No]  AND Çıkış.Süre>0 AND Öğrenciler.[Kayıt No]>0 AND Öğrenciler.[Barkod No]='' AND Öğrenciler.[Okul No]=Çıkış.[Okul No]  ", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@BoşTarih", BoşTarih);
            Komut.Parameters.AddWithValue("@ŞimdikiTarih", ŞimdikiTarih);
            Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);

            Form1.Bağlantı.Close();
            
            dgvGecikenÖğrenciler.DataSource = Tablo;
            yTablo = Tablo;
            dgvGecikenÖğrenciler.Columns["Kalan Süre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGecikenÖğrenciler.Columns["Kalan Süre"].Width = 55;
            dgvGecikenÖğrenciler.Columns["Okul No"].Width = 53;
            dgvGecikenÖğrenciler.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGecikenÖğrenciler.Columns["Sınıf"].Width = 50;
            dgvGecikenÖğrenciler.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGecikenÖğrenciler.Columns["Şube"].Width = 50;
            dgvGecikenÖğrenciler.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGecikenÖğrenciler.Columns["Öğrencinin Adı"].Width = 280;
            dgvGecikenÖğrenciler.Columns["Soyadı"].Width = 280;
            dgvGecikenÖğrenciler.Columns["Kitabın Adı"].Width = 360;
            dgvGecikenÖğrenciler.Sort(dgvGecikenÖğrenciler.Columns["Kalan Süre"], ListSortDirection.Ascending);

            dgvGecikenÖğrenciler.Columns.Add("Sıra No", "Sıra No");
            dgvGecikenÖğrenciler.Columns["Sıra No"].DisplayIndex = 0;

            for (int k = 0; k < dgvGecikenÖğrenciler.RowCount; k++)
            {
                dgvGecikenÖğrenciler.Rows[k].Cells["Sıra No"].Value = k + 1;
            }

            dgvGecikenÖğrenciler.Columns["Sıra No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            ydgv = dgvGecikenÖğrenciler;
            dgvGecikenÖğrencileriRenklendir();

        }

        public void dgvGecikenÖğrencileriRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
        for (int i = 0;i< dgvGecikenÖğrenciler.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvGecikenÖğrenciler.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvGecikenÖğrenciler.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }

        }

        public void dgvTopOnuYenile()
        {


            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT TOP 10 ROW_NUMBER() OvER(ORDER BY [Okuduğu Kitap Sayısı] DESC) AS [Sıra No],  [Okuduğu Kitap Sayısı], [Okul No],Sınıf,Şube, Adı, Soyadı FROM Öğrenciler WHERE [Okuduğu Kitap Sayısı]>0 ORDER BY [Okuduğu Kitap Sayısı] DESC  ", Form1.Bağlantı);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgvTopOn.DataSource = Tablo;
            yTablo = Tablo;


            //dgvTopOn.Sort(dgvTopOn.Columns["Okunan Kitap Sayısı"], ListSortDirection.Descending);
            //dgvTopOn.Columns.Add("Sıra No","Sıra No" );
            //dgvTopOn.Columns["Sıra No"].DisplayIndex = 0;
            //for (int i=0; i<dgvTopOn .Rows.Count; i++)
            //{
            //    dgvTopOn.Rows[i].Cells["Sıra No"].Value = i + 1;
            //}


            dgvTopOn.Columns["Sıra No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTopOn.Columns["Sıra No"].Width = 50;

            dgvTopOn.Columns["Okuduğu Kitap Sayısı"].Width = 100;
            dgvTopOn.Columns["Okuduğu Kitap Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTopOn.Columns["Okul No"].Width = 80;
            dgvTopOn.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTopOn.Columns["Sınıf"].Width = 60;
            dgvTopOn.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTopOn.Columns["Şube"].Width = 60;
            dgvTopOn.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTopOn.Columns["Adı"].Width = 350;
            dgvTopOn.Columns["Soyadı"].Width = 350;
            dgvTopOnSatırlarınıRenklendir();

        }

        public void dgvTopOnSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i< dgvTopOn.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvTopOn.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvTopOn.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }

        private void dgvTopOn_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvTopOnSatırlarınıRenklendir();
        }

      

        public void SınıflarıOluştur()
        {
            DataTable GirişTablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT [Okul No] FROM Giriş ", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(GirişTablo);
            Form1.Bağlantı.Close();

            ArrayList Sınıflar = new ArrayList();
            DataTable ÖğrenciTablo = new DataTable();
            Form1.Bağlantı.Open();
        foreach ( DataRow Satır  in GirişTablo.Rows)
            {
                ÖğrenciTablo = new DataTable();
                Komut = new SqlCommand("SELECT Sınıf,Şube FROM Öğrenciler WHERE [Okul No]=" + Satır["Okul No"].ToString(), Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(ÖğrenciTablo);
                if (Sınıflar.IndexOf(ÖğrenciTablo.Rows[0]["Sınıf"].ToString() + "/" + ÖğrenciTablo.Rows[0]["Şube"].ToString()) == -1)
                    Sınıflar.Add(ÖğrenciTablo.Rows[0]["Sınıf"].ToString() + "/" + ÖğrenciTablo.Rows[0]["Şube"].ToString());
            }
            Form1.Bağlantı.Close();
            Sınıflar.Sort();

            DataTable Tablo = new DataTable();
            Tablo.Columns.Add("Sınıf/Şube", typeof(string));

            foreach (string Sınıf in Sınıflar)
                Tablo.Rows.Add(Sınıf);
            dgvSGOKDSınıflar.DataSource = Tablo;
            dgvSGOKDSınıflar.Columns["Sınıf/Şube"].Width = 200;
            dgvSGOKDSınıflar.Columns["Sınıf/Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSGOKDSınıflarınıRenklendir();
        }

        public void dgvSGOKDSınıflarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for ( int i = 0; i< dgvSGOKDSınıflar.RowCount; i++)
                {
                    if ( Beyaz == true)
                    {
                        Beyaz = false;
                        dgvSGOKDSınıflar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                    }
                    else
                    {
                    Beyaz = true;
                    dgvSGOKDSınıflar.Rows[i].DefaultCellStyle.BackColor = nColor;
                    }
                }
        }

        public void SınıftaKitapOkuyanÖğrencileriBul()
        {
            if (dgvSGOKDSınıflar.SelectedCells.Count == 0)
                return;
            int i = dgvSGOKDSınıflar.SelectedCells[0].RowIndex;
            string SınıfŞube = dgvSGOKDSınıflar.Rows[i].Cells["Sınıf/Şube"].Value.ToString().Trim();
            string Sınıf = SınıfŞube[0].ToString();
            string Şube = SınıfŞube[2].ToString();
            ySınıfŞube = SınıfŞube;
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT [Okuduğu Kitap Sayısı],[Okul No],Sınıf,Şube,Adı,Soyadı  FROM Öğrenciler WHERE [Okuduğu Kitap Sayısı]>0 AND Sınıf='" + Sınıf + "' AND Şube='" + Şube + "' ORDER BY [Okul no] ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);


            Form1.Bağlantı.Close();
            dgvSGOKDÖğrenciler.DataSource = Tablo;
            if(Tablo .Rows .Count > 0)
            {
                btyazdırSGOK.Enabled = true;
                yTablo = Tablo;
                 
            }
            else
            {
                btyazdırSGOK.Enabled = false;
            }
            dgvSGOKDÖğrenciler.Columns["Okuduğu Kitap Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSGOKDÖğrenciler.Columns["Okuduğu Kitap Sayısı"].Width = 70;
            dgvSGOKDÖğrenciler.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSGOKDÖğrenciler.Columns["Okul No"].Width = 50;
            dgvSGOKDÖğrenciler.Columns["Sınıf"].DefaultCellStyle.Alignment= DataGridViewContentAlignment.MiddleCenter;
            dgvSGOKDÖğrenciler.Columns["Sınıf"].Width = 50;
            dgvSGOKDÖğrenciler.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSGOKDÖğrenciler.Columns["Şube"].Width = 50;
            dgvSGOKDÖğrenciler.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSGOKDÖğrenciler.Columns["Adı"].Width = 350;
            dgvSGOKDÖğrenciler.Columns["Soyadı"].Width = 300;
            dgvSGOKDÖğrencilerınıRenklendir();
            lblKOÖSGDBaşlık.Text = Sınıf +"/" + Şube+ "  SINIFINDA KİTAP OKUYAN ÖĞRENCİLER";
        }

        public void dgvSGOKDÖğrencilerınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for(int i = 0 ;i< dgvSGOKDÖğrenciler.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvSGOKDÖğrenciler.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvSGOKDÖğrenciler.Rows[i].DefaultCellStyle.BackColor = nColor;
                }

            }
        }

        private void dgvSGOKDÖğrenciler_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvSGOKDÖğrencilerınıRenklendir();
        }

        public void DGVKitapKimdeyıYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Sayfa Sayısı],[Yayın Evi],[Kullanıcı Adı],Açıklama FROM Kitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgvKitapKimde.DataSource = Tablo;



            dgvKitapKimde.Columns["Barkod No"].Width = 150;
            dgvKitapKimde.Columns["Barkod No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKitapKimde.Columns["Adı"].Width = 450;
            dgvKitapKimde.Columns["Türü"].Width = 400;
            dgvKitapKimde.Columns["Yazarı"].Width = 200;
            dgvKitapKimde.Columns["Durum"].Width = 70;
            dgvKitapKimde.Columns["Durum"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKitapKimde.Columns["Açıklama"].Width = 500;
            dgvKitapKimde.Columns["Sayfa Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            lblKitapNeredeToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
            dgvKitapKimdeSatırlarınıRenklendir();

        }
        private void dgvBarkodsuzKitapKimdeYenile()
        {
             DataTable   Tablo = new DataTable();
            SqlCommand   Komut = new SqlCommand("SELECT Durum,[Kayıt No],Adı,Yazarı,Türü,[Sayfa Sayısı],[Yayın Evi],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter    Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgvBarkodsuzKitapKimde.DataSource = Tablo;
            dgvBarkodsuzKitapKimde.Columns["Kayıt No"].Visible = false;
            dgvBarkodsuzKitapKimdeSatırlarınıRenklendir();
            lblBarkodsuzKitapNeredeToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
        }
        public void dgvKitapKimdeSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0;i< dgvKitapKimde.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvKitapKimde.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvKitapKimde.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }

        public void dgvBarkodsuzKitapKimdeSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvBarkodsuzKitapKimde.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvBarkodsuzKitapKimde.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvBarkodsuzKitapKimde.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }
        public void dgvGirişSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
        for (int i = 0;i< dgvGiriş.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvGiriş.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvGiriş.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }

        private void dgvGiriş_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvGirişSatırlarınıRenklendir();
        }

        private void dgvGecikenÖğrenciler_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvGecikenÖğrencileriRenklendir();
        }
        public void dgvÖOKSatırlarınıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0;i < dgvÖğrencininOkuduğuKitaplar.RowCount; i++)
            {
                if (Beyaz == true) 
                {
                    Beyaz = false;
                    dgvÖğrencininOkuduğuKitaplar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvÖğrencininOkuduğuKitaplar.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }
        }
        public void dgvÖğrencininOkuduğuKitaplar_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvÖOKSatırlarınıRenklendir();
        }

        private void dgvSGOKDSınıflar_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvSGOKDSınıflarınıRenklendir();
        }

        private void tspBarkod_Click(object sender, EventArgs e)
        {
            txtAnaBarkodOkuyucu.Clear();
            BarkodDurumu = nBarkodDurumu.Barkod;
            tspArama.Checked = false;
            tspBarkod.Checked = true;
            txtAnaBarkodOkuyucu.Focus();
        }

        private void tspArama_Click(object sender, EventArgs e)
        {
            txtAnaBarkodOkuyucu.Clear();
            BarkodDurumu = nBarkodDurumu.Ara;
            tspBarkod.Checked = false;
            tspArama.Checked = true;
            txtAnaBarkodOkuyucu.Focus();

        }

        private void txtAnaBarkodOkuyucu_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (BarkodDurumu == nBarkodDurumu.Ara)
            {
                return;
            }
            if (!((Convert.ToInt32(e.KeyChar)>= Convert .ToInt32('0') && Convert .ToInt32(e.KeyChar) <= Convert.ToInt32 ('9')) || e.KeyChar.ToString()  == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }
            if(e.KeyChar .ToString() == Convert .ToChar (13).ToString())
            {
                if (txtAnaBarkodOkuyucu.Text == "")
                {
                    return;
                }
                else
                {
                    if(!(HepsiRakam(txtAnaBarkodOkuyucu.Text)))
                    {
                        MessageBox.Show("'Barkot No' rakamlardan oluşmalıdır.");
                        return;
                    }
                }
                BarkodNo = txtAnaBarkodOkuyucu.Text;
                SqlCommand Komut = new SqlCommand("SELECT COUNT([Barkod No]) FROM Kitaplar WHERE [Barkod No]='" + BarkodNo + "'", Form1.Bağlantı);
                Form1.Bağlantı.Open();
                int KitapSayısı = Convert.ToInt32(Komut.ExecuteScalar());
                Form1.Bağlantı.Close();
                if (KitapSayısı == 0)
                {
                    frmKitapKaydet frm = new frmKitapKaydet();
                    frm.ShowDialog();
                    txtAnaBarkodOkuyucu.Clear();
                    DGVAnayıYenile();
                }
                else 
                {
                    DataTable Tablo = new DataTable();
                    Komut = new SqlCommand("SELECT Durum FROM Kitaplar WHERE [Barkod No]='" + BarkodNo + "'", Form1.Bağlantı);
                    SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                    Form1.Bağlantı.Open();
                    Adaptör.Fill(Tablo);
                    Form1.Bağlantı.Close();
                    if (Convert.ToInt32(Tablo.Rows[0]["Durum"].ToString()) == 0)
                    {
                        frmÇıkış frm = new frmÇıkış();
                        frm.ShowDialog();
                        txtAnaBarkodOkuyucu.Clear();
                        DGVAnayıYenile();
                    }
                    else
                    {
                        frmGiriş frm = new frmGiriş();
                        frm.ShowDialog();
                        txtAnaBarkodOkuyucu.Clear();
                        DGVAnayıYenile();
                    }
                }
            }
        }

        private void txtAnaBarkodOkuyucu_TextChanged(object sender, EventArgs e)
        {
            if (BarkodDurumu == nBarkodDurumu.Barkod)
            {
                return;
            }
            if (txtAnaBarkodOkuyucu.Text == "")
            {
                DGVAnayıYenile();
                dgvAnaSatırlarınıRenklendir();
            }

            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbAnaKriterler.Text == "Barkod No")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Barkod No] LIKE '" + txtAnaBarkodOkuyucu.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAnaKriterler.Text == "Adı")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Adı LIKE '" + txtAnaBarkodOkuyucu.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAnaKriterler.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Yazarı LIKE '" + txtAnaBarkodOkuyucu.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAnaKriterler.Text == "Türü")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Türü LIKE '" + txtAnaBarkodOkuyucu.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAnaKriterler.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Yayın Evi] LIKE '" + txtAnaBarkodOkuyucu.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAnaKriterler.Text == "Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtAnaBarkodOkuyucu.Text, out A))
                        Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Sayfa Sayısı] =" + txtAnaBarkodOkuyucu.Text + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }
                else if (cmbAnaKriterler.Text == "Durum")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Durum]='" + txtAnaBarkodOkuyucu.Text + "' ORDER BY Adı ASC", Form1.Bağlantı);

                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgvAna.DataSource = Tablo;
                dgvAnaSatırlarınıRenklendir();
            }
        }

        private void txtÇıkış_TextChanged(object sender, EventArgs e)
        {
            if (txtÇıkış.Text == "")
            {
                dgvÇıkışıYenile();
                dgvÇıkışSatırlarınıRenklendir();
            }
            else
            {
                //dgvÇıkış.DataSource = null;
                //dgvÇıkış.ColumnCount = 11;
                //dgvÇıkış.Columns[0].Name = "Süre";
                //dgvÇıkış.Columns[1].Name = "Çıkış Tarihi";
                //dgvÇıkış.Columns[2].Name = "Kitabın Adı";
                //dgvÇıkış.Columns[3].Name = "Yazarı";
                //dgvÇıkış.Columns[4].Name = "Okul No";
                //dgvÇıkış.Columns[5].Name = "Sınıf";
                //dgvÇıkış.Columns[6].Name = "Şube";
                //dgvÇıkış.Columns[7].Name = "Öğrencinin Adı";
                //dgvÇıkış.Columns[8].Name = "Soyadı";
                //dgvÇıkış.Columns[9].Name = "Kullanıcı Adı";
                //dgvÇıkış.Columns[10].Name = "Açıklama";

                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();

                if (cmbÇıkışAramaKriterleri.Text == "Kitabın Adı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Kitaplar.Adı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Kitabın Yazarı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Kitaplar.Yazarı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Öğrenci No")
                {
                    int A;
                    if (int.TryParse(txtÇıkış.Text, out A) == true)
                        Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.[Okul No]=" + txtÇıkış.Text + " ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        dgvÇıkışıYenile();
                        dgvÇıkışSatırlarınıRenklendir();
                        return;
                    }
                }
                else if (cmbÇıkışAramaKriterleri.Text == "Süre")
                {
                    int A;
                    if (int.TryParse(txtÇıkış.Text, out A) == true)
                        Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Çıkış.[Süre]=" + txtÇıkış.Text + " ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }

                else if (cmbÇıkışAramaKriterleri.Text == "Sınıf")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Sınıf LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Şube")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Şube LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Öğrencinin Adı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Adı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Soyadı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı,Öğrenciler.[Okul No] ,Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı as [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Soyadı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);


                //i = 0;
                //if (Tablo.Rows.Count > 0)
                //{
                //    for ( int i = 0; i < Tablo.Rows.Count; i++)
                //    {
                //        i = dgvÇıkış.Rows.Add();
                //        dgvÇıkış.Rows[i].Cells[0].Value =int.Parse ( Tablo.Rows[i]["Süre"].ToString());
                //        dgvÇıkış.Rows[i].Cells[1].Value = Convert.ToDateTime(Tablo.Rows[i]["Çıkış Tarihi"].ToString());
                //        dgvÇıkış.Rows[i].Cells[2].Value = Tablo.Rows[i]["Kitabın Adı"].ToString();
                //        dgvÇıkış.Rows[i].Cells[3].Value = Tablo.Rows[i]["Yazarı"].ToString();
                //        dgvÇıkış.Rows[i].Cells[4].Value = int.Parse(Tablo.Rows[i]["Okul No"].ToString());
                //        dgvÇıkış.Rows[i].Cells[5].Value = Tablo.Rows[i]["Sınıf"].ToString();
                //        dgvÇıkış.Rows[i].Cells[6].Value = Tablo.Rows[i]["Şube"].ToString();
                //        dgvÇıkış.Rows[i].Cells[7].Value = Tablo.Rows[i]["Öğrencinin Adı"].ToString();
                //        dgvÇıkış.Rows[i].Cells[8].Value = Tablo.Rows[i]["Soyadı"].ToString();
                //        dgvÇıkış.Rows[i].Cells[9].Value = Tablo.Rows[i]["Kullanıcı Adı"].ToString();
                //        dgvÇıkış.Rows[i].Cells[10].Value = Tablo.Rows[i]["Açıklama"].ToString();
                //    }
                //}


                //K["Süre"], K["Çıkış Tarihi"], K["Kitabın Adı"], K["Yazarı"], K["Okul No"], K["Sınıf"], K["Şube"], K["Öğrencinin Adı"], K["Soyadı"], K["Kullanıcı Adı"], K["Açıklama"]

                if (cmbÇıkışAramaKriterleri.Text == "Kitabın Adı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND BarkodsuzKitaplar.Adı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Kitabın Yazarı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND BarkodsuzKitaplar.Yazarı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Öğrenci No")
                {
                    int A;
                    if (int.TryParse(txtÇıkış.Text, out A) == true)
                        Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.[Okul No]= " + txtÇıkış.Text + " ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        dgvÇıkışıYenile();
                        dgvÇıkışSatırlarınıRenklendir();
                        return;
                    }
                }
                else if (cmbÇıkışAramaKriterleri.Text == "Süre")
                {
                    int A;
                    if (int.TryParse(txtÇıkış.Text, out A) == true)
                        Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Çıkış.[Süre]=" + txtÇıkış.Text + " ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }

                else if (cmbÇıkışAramaKriterleri.Text == "Sınıf")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Sınıf LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Şube")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Şube LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Öğrencinin Adı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Adı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                else if (cmbÇıkışAramaKriterleri.Text == "Soyadı")
                    Komut = new SqlCommand("SELECT Çıkış.Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,Öğrenciler.[Okul No],Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND Öğrenciler.Soyadı LIKE '" + txtÇıkış.Text + "%' ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);

                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();


                dgvÇıkış.DataSource = Tablo;
                dgvÇıkış.Columns["Süre"].Width = 50;
                dgvÇıkış.Columns["Süre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvÇıkış.Columns["Çıkış Tarihi"].Width = 200;
                dgvÇıkış.Columns["Çıkış Tarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvÇıkış.Columns["Kitabın Adı"].Width = 380;
                dgvÇıkış.Columns["Yazarı"].Width = 250;
                dgvÇıkış.Columns["Sınıf"].Width = 40;
                dgvÇıkış.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvÇıkış.Columns["Şube"].Width = 40;
                dgvÇıkış.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvÇıkış.Columns["Kullanıcı Adı"].Width = 200;
                dgvÇıkış.Columns["Öğrencinin Adı"].Width = 180;
                dgvÇıkış.Columns["Soyadı"].Width = 180;
                dgvÇıkış.Columns["Açıklama"].Width = 500;
                dgvÇıkış.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvÇıkış.Columns["Çıkış Tarihi"].DefaultCellStyle.Format = "D";
                dgvÇıkışSatırlarınıRenklendir();
                lblToplamÇıkışSayısı.Text = Tablo.Rows.Count.ToString();

            }
        }

        private void txtGiriş_TextChanged(object sender, EventArgs e)
        {
            if (txtGiriş.Text == "")
            {
                dgvGirişleriYenile();
                dgvGirişSatırlarınıRenklendir();
            }
            else
            {
                //dgvGiriş.DataSource = null;
                //dgvGiriş.ColumnCount = 11;
                //dgvGiriş.Columns[0].Name = "Giriş Tarihi";
                //dgvGiriş.Columns[1].Name = "Kitabın Adı";
                //dgvGiriş.Columns[2].Name = "Yazarı";
                //dgvGiriş.Columns[3].Name = "Türü";
                //dgvGiriş.Columns[4].Name = "Okul No";
                //dgvGiriş.Columns[5].Name = "Sınıf";
                //dgvGiriş.Columns[6].Name = "Şube";
                //dgvGiriş.Columns[7].Name = "Öğrencinin Adı";
                //dgvGiriş.Columns[8].Name = "Soyadı";
                //dgvGiriş.Columns[9].Name = "Kullanıcı Adı";
                //dgvGiriş.Columns[10].Name = "Açıklama";

                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbGiriş.Text == "Kitabın Adı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Kitaplar.Adı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Kitabın Yazarı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Kitaplar.Yazarı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Türü")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Kitaplar.Türü LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Öğrenci No")
                {
                    int A;
                    if (int.TryParse(txtGiriş.Text, out A) == true)
                        Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Öğrenciler.[Okul No]=" + txtGiriş.Text + " ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }
                else if (cmbGiriş.Text == "Sınıf")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Öğrenciler.Sınıf LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Şube")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Öğrenciler.Şube LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Öğrencinin Adı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Öğrenciler.Adı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Soyadı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND Öğrenciler.Soyadı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);

                //if (Tablo.Rows.Count > 0)
                //{
                //    for (i = 0; i < Tablo.Rows.Count; i++)
                //    {
                //        int i = dgvGiriş.Rows.Add();
                //        dgvGiriş.Rows[i].Cells[0].Value = Convert.ToDateTime(Tablo.Rows[i]["Giriş Tarihi"].ToString());
                //        dgvGiriş.Rows[i].Cells[1].Value = Tablo.Rows[i]["Kitabın Adı"].ToString();
                //        dgvGiriş.Rows[i].Cells[2].Value = Tablo.Rows[i]["Yazarı"].ToString();
                //        dgvGiriş.Rows[i].Cells[3].Value = Tablo.Rows[i]["Türü"].ToString();
                //        dgvGiriş.Rows[i].Cells[4].Value = int.Parse(Tablo.Rows[i]["Okul No"].ToString());
                //        dgvGiriş.Rows[i].Cells[5].Value = Tablo.Rows[i]["Sınıf"].ToString();
                //        dgvGiriş.Rows[i].Cells[6].Value = Tablo.Rows[i]["Şube"].ToString();
                //        dgvGiriş.Rows[i].Cells[7].Value = Tablo.Rows[i]["Öğrencinin Adı"].ToString();
                //        dgvGiriş.Rows[i].Cells[8].Value = Tablo.Rows[i]["Soyadı"].ToString();
                //        dgvGiriş.Rows[i].Cells[9].Value = Tablo.Rows[i]["Kullanıcı Adı"].ToString();
                //        dgvGiriş.Rows[i].Cells[10].Value = Tablo.Rows[i]["Açıklama"].ToString();
                //    }
                //}
                //else
                //{
                //    i = 0;
                //}


                if (cmbGiriş.Text == "Kitabın Adı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt NO]=Giriş.[Kayıt No] AND BarkodsuzKitaplar.Adı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Kitabın Yazarı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND BarkodsuzKitaplar.Yazarı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Türü")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND BarkodsuzKitaplar.Türü LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Öğrenci No")
                {
                    int A;
                    if (int.TryParse(txtGiriş.Text, out A) == true)
                        Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND Öğrenciler.[Okul No]=" + txtGiriş.Text + " ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }
                else if (cmbGiriş.Text == "Sınıf")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND Öğrenciler.Sınıf LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Şube")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND Öğrenciler.Şube LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Öğrencinin Adı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND Öğrenciler.Adı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                else if (cmbGiriş.Text == "Soyadı")
                    Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND Öğrenciler.Soyadı LIKE '" + txtGiriş.Text + "%' ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();

                //if (Tablo.Rows.Count > 0)
                //{
                //    for (int j = 0; j < Tablo.Rows.Count; i++, j++)
                //    {
                //        i = dgvGiriş.Rows.Add();
                //        dgvGiriş.Rows[i].Cells[0].Value = Convert.ToDateTime(Tablo.Rows[j]["Giriş Tarihi"].ToString());
                //        dgvGiriş.Rows[i].Cells[1].Value = Tablo.Rows[j]["Kitabın Adı"].ToString();
                //        dgvGiriş.Rows[i].Cells[2].Value = Tablo.Rows[j]["Yazarı"].ToString();
                //        dgvGiriş.Rows[i].Cells[3].Value = Tablo.Rows[j]["Türü"].ToString();
                //        dgvGiriş.Rows[i].Cells[4].Value = int.Parse(Tablo.Rows[j]["Okul No"].ToString());
                //        dgvGiriş.Rows[i].Cells[5].Value = Tablo.Rows[j]["Sınıf"].ToString();
                //        dgvGiriş.Rows[i].Cells[6].Value = Tablo.Rows[j]["Şube"].ToString();
                //        dgvGiriş.Rows[i].Cells[7].Value = Tablo.Rows[j]["Öğrencinin Adı"].ToString();
                //        dgvGiriş.Rows[i].Cells[8].Value = Tablo.Rows[j]["Soyadı"].ToString();
                //        dgvGiriş.Rows[i].Cells[9].Value = Tablo.Rows[j]["Kullanıcı Adı"].ToString();
                //        dgvGiriş.Rows[i].Cells[10].Value = Tablo.Rows[j]["Açıklama"].ToString();

                //    }
                //}
                //else
                //{
                    
                //}

                dgvGiriş.DataSource = Tablo;
                dgvGiriş.Columns["Giriş Tarihi"].Width = 200;
                dgvGiriş.Columns["Kitabın Adı"].Width = 300;
                dgvGiriş.Columns["Yazarı"].Width = 260;
                dgvGiriş.Columns["Türü"].Width = 260;
                dgvGiriş.Columns["Türü"].DisplayIndex = 3;
                dgvGiriş.Columns["Öğrencinin Adı"].Width = 260;
                dgvGiriş.Columns["Soyadı"].Width = 260;
                dgvGiriş.Columns["Kullanıcı Adı"].Width = 260;
                dgvGiriş.Columns["Açıklama"].Width = 500;
                dgvGiriş.Columns["Giriş Tarihi"].DefaultCellStyle.Format = "D";
                dgvGirişSatırlarınıRenklendir();
                lblToplamGirişSayısı.Text = Tablo.Rows.Count.ToString();

            }
        }

        private void txtÖOKOkulNo_TextChanged(object sender, EventArgs e)
        {
            if (dgvÖğrencininOkuduğuKitaplar.Columns.Count > 0)
            {
                dgvÖğrencininOkuduğuKitaplar.Columns.Clear();
            }

            if (txtÖOKOkulNo.Text == "            Bir öğrenci numarası giriniz")
                return;
            if (txtÖOKOkulNo.Text == "")
            {
                lblÖOKSınıf.Text = "";
                lblÖOKŞube.Text = "";
                lblÖOKAdı.Text = "";
                lblÖOKSoyadı.Text = "";
                dgvÖğrencininOkuduğuKitaplar.DataSource = null;
                lblÖOKSayısı.Text = "";
                btYazdırÖğrencininOkuduğuKitaplar.Enabled = false;
                label7.Visible = false;

            }
            else
            {

                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul NO]=" + txtÖOKOkulNo.Text, Form1.Bağlantı);
                SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                Form1.Bağlantı.Open();
                Adaptör.Fill(Tablo);
                ArrayList Kitaplar = new ArrayList();
                if (Tablo.Rows.Count == 0)
                {
                    lblÖOKSınıf.Text = "";
                    lblÖOKŞube.Text = "";
                    lblÖOKAdı.Text = "";
                    lblÖOKSoyadı.Text = "";
                    lblÖOKSayısı.Text = "";
                    dgvÖğrencininOkuduğuKitaplar.DataSource = null;
                    lblÖOKSayısı.Text = "";
                    btYazdırÖğrencininOkuduğuKitaplar.Enabled = false;
                    label7.Visible =false;
                }
                else
                {
                    lblÖOKSınıf.Text = Tablo.Rows[0]["Sınıf"].ToString();
                    lblÖOKŞube.Text = Tablo.Rows[0]["Şube"].ToString();
                    lblÖOKAdı.Text = Tablo.Rows[0]["Adı"].ToString();
                    lblÖOKSoyadı.Text = Tablo.Rows[0]["Soyadı"].ToString();
                    btYazdırÖğrencininOkuduğuKitaplar.Enabled = true;
                    ÖğrencininOkuduğuKitaplarAdSoyad= Tablo.Rows[0]["Adı"].ToString() + " " + Tablo.Rows[0]["Soyadı"].ToString();
                    Tablo = new DataTable();
                    Komut = new SqlCommand("SELECT Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü, Kitaplar.[Yayın Evi],Kitaplar.[Sayfa Sayısı] FROM Giriş,Kitaplar WHERE Giriş.[Okul No]=@OkulNo AND Giriş.[Barkod No]=Kitaplar.[Barkod No]", Form1.Bağlantı);
                    Komut.Parameters.AddWithValue("@OkulNo", txtÖOKOkulNo.Text);
                    SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
                    Adaptor.Fill(Tablo);

                    Komut = new SqlCommand("SELECT BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü, BarkodsuzKitaplar.[Yayın Evi],BarkodsuzKitaplar.[Sayfa Sayısı] FROM Giriş,BarkodsuzKitaplar WHERE Giriş.[Okul No]=@OkulNo AND Giriş.[Kayıt No]=BarkodsuzKitaplar.[Kayıt No]", Form1.Bağlantı);
                    Komut.Parameters.AddWithValue("@OkulNo", txtÖOKOkulNo.Text);
                    Adaptor = new SqlDataAdapter(Komut);
                    Adaptor.Fill(Tablo);
                    if(Tablo .Rows.Count > 0)
                    {
                        dgvÖğrencininOkuduğuKitaplar.DataSource = null;
                        dgvÖğrencininOkuduğuKitaplar.DataSource = Tablo;

                        btYazdırÖğrencininOkuduğuKitaplar.Enabled = true;
                        label7.Visible = false;
                        yTablo = Tablo;
                        dgvÖğrencininOkuduğuKitaplar.Sort(dgvÖğrencininOkuduğuKitaplar.Columns["Kitabın Adı"], ListSortDirection.Ascending);
                        dgvÖğrencininOkuduğuKitaplar.Columns.Add("Sıra No", "Sıra No");
                        dgvÖğrencininOkuduğuKitaplar.Columns["Sıra No"].DisplayIndex = 0;

                        for (int k = 0; k < dgvÖğrencininOkuduğuKitaplar.RowCount; k++)
                        {
                            dgvÖğrencininOkuduğuKitaplar.Rows[k].Cells["Sıra No"].Value = k + 1;
                        }

                        lblÖOKSayısı.Text = Tablo.Rows.Count.ToString();
                        dgvÖğrencininOkuduğuKitaplarRenklendir();
                        dgvÖğrencininOkuduğuKitaplar.Columns["Sıra No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvÖğrencininOkuduğuKitaplar.Columns["Sayfa Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    }
                    else
                    {
                        dgvÖğrencininOkuduğuKitaplar.DataSource = null;
                        btYazdırÖğrencininOkuduğuKitaplar.Enabled = false;
                         label7.Visible = true ;
                    }


                }
                Form1.Bağlantı.Close();

            }

        }
        public void dgvÖğrencininOkuduğuKitaplarRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvÖğrencininOkuduğuKitaplar.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvÖğrencininOkuduğuKitaplar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvÖğrencininOkuduğuKitaplar.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }
        }

        private void dgvKitapKimde_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvKitapKimdeSatırlarınıRenklendir();
        }

        private void dgvKitapKimde_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKitapKimde.SelectedRows.Count == 0)
            {
                GroupBox1.Visible = false;
                lblKitapKimde.Visible = false;
                lblKitapAdı.Visible = false;
            }
            else
            {
                int Durum = int.Parse(dgvKitapKimde.CurrentRow.Cells["Durum"].Value.ToString());
                lblKitapAdı.Text = dgvKitapKimde.CurrentRow .Cells["Adı"].Value.ToString();
                if (Durum == 0)
                {
                    lblKitapKimde.Visible = true;
                    lblKitapKimde.Text = "Kitap Kütüphanede";
                    GroupBox1.Visible = false;
                    lblKitapAdı.Visible = true;
                }
                else
                {
                    lblKitapKimde.Text = "Kitap Öğrencide";
                    lblKitapKimde.Visible = true;
                    GroupBox1.Visible = true;
                    lblKitapAdı.Visible = true;

                    string BarkodNo = Convert.ToString(dgvKitapKimde.CurrentRow .Cells["Barkod No"].Value);
                    DataTable Tablo = new DataTable();
                    SqlCommand Komut = new SqlCommand("SELECT * FROM Çıkış WHERE [Barkod No]='" + BarkodNo + "' ORDER BY  [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                    Form1.Bağlantı.Open();
                    Adaptör.Fill(Tablo);
                    Form1.Bağlantı.Close();
                    int OkulNo = int.Parse(Tablo.Rows[0]["Okul No"].ToString());
                    Tablo = new DataTable();
                    Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul No]=" + OkulNo.ToString(), Form1.Bağlantı);
                    Adaptör = new SqlDataAdapter(Komut);
                    Adaptör.Fill(Tablo);
                    lblKitapKimdeOkulNo.Text = Tablo.Rows[0]["Okul No"].ToString();
                    lblKitapKimdeSınıf.Text = Tablo.Rows[0]["Sınıf"].ToString();
                    lblKitapKimdeŞube.Text = Tablo.Rows[0]["Şube"].ToString();
                    lblKitapKimdeAdı.Text = Tablo.Rows[0]["Adı"].ToString();
                    lblKitapKimdeSoyadı.Text = Tablo.Rows[0]["Soyadı"].ToString();
                }
            }
        }

        private void kitapKaydıEkleDüzeltToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKitaplar frm = new frmKitaplar();
            frm.ShowDialog();
        }

        private void dgvSGOKDSınıflar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSGOKDSınıflar.SelectedCells.Count > 0)
                SınıftaKitapOkuyanÖğrencileriBul();
        }

        private void cmbAnaKriterler_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtAnaBarkodOkuyucu.Focus();
        }

        private void öğrenciKaydıEkleDüzeltToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmÖğrenciler frm = new frmÖğrenciler();
            frm.ShowDialog();
        }

        private void yöneticiŞifresiDeğiştirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmYöneticiŞifresiDeğiştir frm = new frmYöneticiŞifresiDeğiştir();
            frm.ShowDialog();
        }

        private void kullanıcıEkleSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmYeniKullanıcıAta frm = new frmYeniKullanıcıAta();
            frm.ShowDialog();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.ExitThread();
        }

        private void kullanıcıŞifresiEkleDeğiştirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKullanıcıŞifresiDeğiştir frm = new frmKullanıcıŞifresiDeğiştir();
            frm.ShowDialog();
        }

        private void SeneSonuİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DateTime güncelTarih = DateTime.Now.Date;
            if (güncelTarih.Month == 9)
            {
                frmSeneSonu frm = new frmSeneSonu();
                frm.ShowDialog();
            }
            else
                MessageBox.Show("'Sene Sonu İşlemleri' yanlızca eylülde uygulanır.", "Sene Sonu İşlemleri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void hakkındaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmHakkında frm = new frmHakkında();
            frm.ShowDialog();
        }

        private void cmbÇıkışAramaKriterleri_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtÇıkış.Text = "";
            switch (cmbÇıkışAramaKriterleri.SelectedIndex)
            {      
                case 0:
                    dtpÇıkışTarihi.Visible = false;
                    txtÇıkış.Enabled = true;
                    break;
                case 1:
                    dtpÇıkışTarihi.Visible = true;
                    txtÇıkış.Enabled = false;
                    break;
               default :
                    dtpÇıkışTarihi.Visible = false;
                    txtÇıkış.Enabled = true;
                    break;
            }

            txtÇıkış.Focus();
        }

        private void cmbGiriş_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtGiriş.Text = "";
            switch (cmbGiriş.SelectedIndex)
            {
                case 0:
                    dtpGirişTarihi.Visible = true;
                    txtGiriş.Enabled = false;
                break;
                default:
                    dtpGirişTarihi.Visible = false;
                    txtGiriş.Enabled = true;
                    break;
            }

            txtÇıkış.Focus();

            txtGiriş.Focus();
        }

        private void cmbKitapNerede_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtKitapNerede.Focus();
        }

        private void txtKitapNerede_TextChanged(object sender, EventArgs e)
        {
            if (txtKitapNerede.Text == "")
            {
                DGVKitapKimdeyıYenile();
                dgvKitapKimdeSatırlarınıRenklendir();
            }
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbKitapNerede.Text == "Barkod No")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Barkod No] LIKE '" + txtKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKitapNerede.Text == "Adı")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Adı LIKE '" + txtKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKitapNerede.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Yazarı LIKE '" + txtKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKitapNerede.Text == "Türü")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Türü LIKE '" + txtKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKitapNerede.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Yayın Evi] LIKE '" + txtKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKitapNerede.Text == "Sayfa Sayısı")
                {
                    int A;
                    if ( int.TryParse(txtKitapNerede.Text ,out A))
                        Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Sayfa Sayısı]=" + txtKitapNerede.Text + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }

                }
                else if (cmbKitapNerede.Text == "Durum")
                    Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE Durum ='" + txtKitapNerede.Text + "' ORDER BY Adı ASC", Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgvKitapKimde.DataSource = Tablo;
                dgvKitapKimdeSatırlarınıRenklendir();
                lblKitapNeredeToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
            }
        }

        private void dtpGirişTarihi_ValueChanged(object sender, EventArgs e)
        {
            DateTime GirişTarihi = dtpGirişTarihi.Value;
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],Kitaplar.Adı AS [Kitabın Adı],Kitaplar.Yazarı,Kitaplar.Türü,Öğrenciler.[Okul No] , Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM Kitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND Kitaplar.[Barkod No]=Giriş.[Barkod No] AND CONVERT(DATE,Giriş.[Giriş Tarihi],103)=CONVERT(DATE,@GirişTarihi,103) ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@GirişTarihi", GirişTarihi);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);

            Komut = new SqlCommand("SELECT Giriş.[Giriş Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],BarkodsuzKitaplar.Yazarı,BarkodsuzKitaplar.Türü,Öğrenciler.[Okul No], Öğrenciler.Sınıf,Öğrenciler.Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Öğrenciler.Soyadı,Giriş.[Kullanıcı Adı],Giriş.Açıklama FROM BarkodsuzKitaplar,Öğrenciler,Giriş WHERE Giriş.[Okul No]=Öğrenciler.[Okul No] AND BarkodsuzKitaplar.[Kayıt No]=Giriş.[Kayıt No] AND CONVERT(DATE,Giriş.[Giriş Tarihi],103)=CONVERT(DATE,@GirişTarihi,103) ORDER BY Giriş.[Giriş Tarihi] DESC ", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@GirişTarihi", GirişTarihi);
            Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();



            dgvGiriş.DataSource = Tablo;
            dgvGiriş.Columns["Giriş Tarihi"].Width = 200;
            dgvGiriş.Columns["Kitabın Adı"].Width = 300;
            dgvGiriş.Columns["Yazarı"].Width = 260;
            dgvGiriş.Columns["Türü"].Width = 260;
            dgvGiriş.Columns["Öğrencinin Adı"].Width = 260;
            dgvGiriş.Columns["Soyadı"].Width = 260;
            dgvGiriş.Columns["Kullanıcı Adı"].Width = 260;
            dgvGiriş.Columns["Açıklama"].Width = 500;
            dgvGiriş.Columns["Giriş Tarihi"].DefaultCellStyle.Format = "D";
            dgvGirişSatırlarınıRenklendir();
            lblToplamGirişSayısı.Text = Tablo.Rows.Count.ToString();

        }

        private void dtpÇıkışTarihi_ValueChanged(object sender, EventArgs e)
        {
            DateTime ÇıkışTarihi = dtpÇıkışTarihi.Value.Date;
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Süre,Çıkış.[Çıkış Tarihi],Kitaplar.Adı AS [Kitabın Adı],Yazarı ,Öğrenciler.[Okul No] ,Sınıf,Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,Kitaplar,Öğrenciler WHERE Kitaplar.[Barkod No]=Çıkış.[Barkod No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND CONVERT(DATE, Çıkış.[Çıkış Tarihi],103)=CONVERT(DATE, @ÇıkışTarihi,103) ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@ÇıkışTarihi", ÇıkışTarihi);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();


            Komut = new SqlCommand("SELECT Süre,Çıkış.[Çıkış Tarihi],BarkodsuzKitaplar.Adı AS [Kitabın Adı],Yazarı ,Öğrenciler.[Okul No] ,Sınıf,Şube,Öğrenciler.Adı AS [Öğrencinin Adı],Soyadı,Çıkış.[Kullanıcı Adı],Çıkış.Açıklama FROM Çıkış,BarkodsuzKitaplar,Öğrenciler WHERE BarkodsuzKitaplar.[Kayıt No]=Çıkış.[Kayıt No] AND Öğrenciler.[Okul No]=çıkış.[Okul No] AND CONVERT(DATE, Çıkış.[Çıkış Tarihi],103)=CONVERT(DATE, @ÇıkışTarihi,103) ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@ÇıkışTarihi", ÇıkışTarihi);
            Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();





            dgvÇıkış.DataSource = Tablo;
            dgvÇıkış.Columns["Süre"].Width = 50;
            dgvÇıkış.Columns["Süre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkış.Columns["Çıkış Tarihi"].Width = 200;
            dgvÇıkış.Columns["Çıkış Tarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkış.Columns["Kitabın Adı"].Width = 380;
            dgvÇıkış.Columns["Yazarı"].Width = 250;
            dgvÇıkış.Columns["Sınıf"].Width = 40;
            dgvÇıkış.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkış.Columns["Şube"].Width = 40;
            dgvÇıkış.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkış.Columns["Kullanıcı Adı"].Width = 200;
            dgvÇıkış.Columns["Öğrencinin Adı"].Width = 180;
            dgvÇıkış.Columns["Soyadı"].Width = 180;
            dgvÇıkış.Columns["Açıklama"].Width = 500;
            dgvÇıkış.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvÇıkış.Columns["Çıkış Tarihi"].DefaultCellStyle.Format = "D";
            dgvÇıkışSatırlarınıRenklendir();
            lblToplamÇıkışSayısı.Text = Tablo.Rows.Count.ToString();

        }

        private void EnÇokOkunanKitaplarıBul()
        {
            //long Başlama = DateTime.Now.Ticks;

            DataTable nTablo = new DataTable();
            nTablo.Columns.Add("Kaç Kez Okunduğu", typeof(int));
            nTablo.Columns.Add("Kitabın Adı", typeof(string));
            nTablo.Columns.Add("Yazarı", typeof(string));
            nTablo.Columns.Add("Türü", typeof(string));
            nTablo.Columns.Add("Yayın Evi", typeof(string));
            nTablo.Columns.Add("Sayfa Sayısı", typeof(int));
            nTablo.Columns.Add("Açıklama", typeof(string));


            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT COUNT(*) AS [Kaç Kez Okunduğu] , Giriş.[Barkod No] FROM Giriş WHERE Giriş.[Barkod No]<>'' GROUP BY Giriş.[Barkod No]", Form1.Bağlantı);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptor.Fill(Tablo);

            foreach (DataRow K in Tablo.Rows)
            {
                DataTable kTablo = new DataTable();
                Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Barkod No]='" + K["Barkod No"] + "'", Form1.Bağlantı);
                Adaptor = new SqlDataAdapter(Komut);
                Adaptor.Fill(kTablo);
                nTablo.Rows.Add(K["Kaç Kez Okunduğu"], kTablo.Rows[0]["Adı"], kTablo.Rows[0]["Yazarı"], kTablo.Rows[0]["Türü"], kTablo.Rows[0]["Yayın Evi"], kTablo.Rows[0]["Sayfa Sayısı"], kTablo.Rows[0]["Açıklama"]);
            }

            Tablo = new DataTable();
            Komut = new SqlCommand("SELECT COUNT(*) AS [Kaç Kez Okunduğu] ,Giriş.[Kayıt No] FROM Giriş WHERE Giriş.[Kayıt No]>0  GROUP BY Giriş.[Kayıt No]", Form1.Bağlantı);
            Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);

            foreach (DataRow K in Tablo.Rows)
            {
                DataTable kTablo = new DataTable();
                Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE [Kayıt No]='" + K["Kayıt No"] + "'", Form1.Bağlantı);
                Adaptor = new SqlDataAdapter(Komut);
                Adaptor.Fill(kTablo);
                nTablo.Rows.Add(K["Kaç kez Okunduğu"], kTablo.Rows[0]["Adı"], kTablo.Rows[0]["Yazarı"], kTablo.Rows[0]["Türü"], kTablo.Rows[0]["Yayın Evi"], kTablo.Rows[0]["Sayfa Sayısı"], kTablo.Rows[0]["Açıklama"]);
            }
            Form1.Bağlantı.Close();

            dgvEnÇokOkunanKitaplar.DataSource = nTablo;
            dgvEnÇokOkunanKitaplar.Sort(dgvEnÇokOkunanKitaplar.Columns["Kaç Kez Okunduğu"], ListSortDirection.Descending);

            dgvEnÇokOkunanKitaplar.Columns["Kitabın Adı"].Width = 450;
            dgvEnÇokOkunanKitaplar.Columns["Türü"].Width = 400;
            dgvEnÇokOkunanKitaplar.Columns["Yazarı"].Width = 200;
            dgvEnÇokOkunanKitaplar.Columns["Yayın Evi"].Width = 200;
            //dgvEnÇokOkunanKitaplar.Columns["Açıklama"].Width = 500;
            dgvEnÇokOkunanKitaplar.Columns["Sayfa Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvEnÇokOkunanKitaplar.Columns["Kaç Kez Okunduğu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvEnÇokOkunanKitaplarıRenklendir();

            //long Bitiş = DateTime.Now.Ticks;
            //float Sonuç = (Bitiş - Başlama) / 1000000f;
            //MessageBox.Show(Sonuç.ToString());
            //---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

            //long Başlama = DateTime.Now.Ticks;

            //DataTable barkodTablo = new DataTable();
            //SqlCommand Komut = new SqlCommand("SELECT [Barkod No] FROM Giriş WHERE [Barkod No]<>''", Form1.Bağlantı);
            //SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            //Form1.Bağlantı.Open();
            //Adaptör.Fill(barkodTablo);

            //DataTable KayıtNoTablo = new DataTable();
            //Komut = new SqlCommand("SELECT [Kayıt No] FROM Giriş WHERE [Kayıt No]>0", Form1.Bağlantı);
            //Adaptör = new SqlDataAdapter(Komut);
            //Adaptör.Fill(KayıtNoTablo);





            //DataTable Tablo = new DataTable();
            //Tablo.Columns.Add("Kaç Kez Okunduğu", typeof(int));
            //Tablo.Columns.Add("Kitabın Adı", typeof(string));
            //Tablo.Columns.Add("Yazarı", typeof(string));
            //Tablo.Columns.Add("Türü", typeof(string));
            //Tablo.Columns.Add("Yayın Evi", typeof(string));
            //Tablo.Columns.Add("Sayfa Sayısı", typeof(int));
            //Tablo.Columns.Add("Açıklama", typeof(string));
            //ArrayList Barkodlar = new ArrayList();
            //foreach (DataRow K in barkodTablo.Rows)
            //{
            //    if (Barkodlar.IndexOf(K["Barkod No"].ToString()) == -1)
            //    {
            //        Barkodlar.Add(K["Barkod No"].ToString());
            //        DataTable KitapTablo = new DataTable();
            //        Komut = new SqlCommand("SELECT * FROM Kitaplar WHERE [Barkod No]='" + K["Barkod No"].ToString() + "'", Form1.Bağlantı);
            //        Adaptör = new SqlDataAdapter(Komut);
            //        Adaptör.Fill(KitapTablo);
            //        Komut = new SqlCommand("SELECT COUNT([Barkod No]) FROM Giriş WHERE [Barkod No]='" + K["Barkod No"].ToString() + "'", Form1.Bağlantı);
            //        string OkunmaSayısı = Convert.ToString(Komut.ExecuteScalar());
            //        Tablo.Rows.Add(OkunmaSayısı, KitapTablo.Rows[0]["Adı"], KitapTablo.Rows[0]["Yazarı"], KitapTablo.Rows[0]["Türü"], KitapTablo.Rows[0]["Yayın Evi"], KitapTablo.Rows[0]["Sayfa Sayısı"], KitapTablo.Rows[0]["Açıklama"]);
            //    }
            //}
            //foreach (DataRow K in KayıtNoTablo.Rows)
            //{
            //    if (Barkodlar.IndexOf(K["Kayıt No"].ToString()) == -1)
            //    {
            //        Barkodlar.Add(K["Kayıt No"].ToString());
            //        DataTable KitapTablo = new DataTable();
            //        Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE [Kayıt No]='" + K["Kayıt No"].ToString() + "'", Form1.Bağlantı);
            //        Adaptör = new SqlDataAdapter(Komut);
            //        Adaptör.Fill(KitapTablo);
            //        Komut = new SqlCommand("SELECT COUNT([Kayıt No]) FROM Giriş WHERE [Kayıt No]='" + K["Kayıt No"].ToString() + "'", Form1.Bağlantı);
            //        string OkunmaSayısı = Convert.ToString(Komut.ExecuteScalar());
            //        Tablo.Rows.Add(OkunmaSayısı, KitapTablo.Rows[0]["Adı"], KitapTablo.Rows[0]["Yazarı"], KitapTablo.Rows[0]["Türü"], KitapTablo.Rows[0]["Yayın Evi"], KitapTablo.Rows[0]["Sayfa Sayısı"], KitapTablo.Rows[0]["Açıklama"]);
            //    }
            //}

            //Form1.Bağlantı.Close();
            //dgvEnÇokOkunanKitaplar.DataSource = Tablo;
            //dgvEnÇokOkunanKitaplar.Columns["Kitabın Adı"].Width = 450;
            //dgvEnÇokOkunanKitaplar.Columns["Türü"].Width = 400;
            //dgvEnÇokOkunanKitaplar.Columns["Yazarı"].Width = 200;
            //dgvEnÇokOkunanKitaplar.Columns["Yayın Evi"].Width = 200;
            ////dgvEnÇokOkunanKitaplar.Columns["Açıklama"].Width = 500;
            //dgvEnÇokOkunanKitaplar.Columns["Sayfa Sayısı"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvEnÇokOkunanKitaplar.Columns["Kaç Kez Okunduğu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvEnÇokOkunanKitaplar.Sort(dgvEnÇokOkunanKitaplar.Columns["Kaç Kez Okunduğu"], ListSortDirection.Descending);
            //dgvEnÇokOkunanKitaplarıRenklendir();

            //long Bitiş = DateTime.Now.Ticks;
            //float Sonuç = (Bitiş - Başlama) / 1000000f;
            //MessageBox.Show(Sonuç.ToString());

        }
        public void dgvEnÇokOkunanKitaplarıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvEnÇokOkunanKitaplar .RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvEnÇokOkunanKitaplar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvEnÇokOkunanKitaplar.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }
        }

        private void dgvEnÇokOkunanKitaplar_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvEnÇokOkunanKitaplarıRenklendir();
        }

        private void txtÖOKOkulNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtÖOKOkulNo.Text == "            Bir öğrenci numarası giriniz" && txtÖOKOkulNo.ForeColor ==SystemColors.ActiveBorder )
            {
                txtÖOKOkulNo.Text = "";
                txtÖOKOkulNo.ForeColor = SystemColors.WindowText;
            }
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
                e.Handled = true;
            else
    if (txtÖOKOkulNo.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                e.Handled = true;

        }

        public static  bool HepsiRakam(string Metin)
        {
            foreach (char C in Metin)
            {
                if (!(Convert.ToInt32(C) >= Convert.ToInt32('0') && Convert.ToInt32(C) <= Convert.ToInt32('9')))
                    return false;
            }
            return true;
        }
        public void dgvKOÖKitaplarıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvKOÖKitaplar.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvKOÖKitaplar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvKOÖKitaplar.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }

        }

        public void dgvKOÖBarkodsuzKitaplarıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvKOÖBarkodsuzKitaplar.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvKOÖBarkodsuzKitaplar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvKOÖBarkodsuzKitaplar.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }

        }
        public void dgvKOÖKitaplarıYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT [Barkod No], Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı] FROM Kitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgvKOÖKitaplar.DataSource = Tablo;
            lblKOÖToplamKayıtSayısı.Text = Convert.ToString(Tablo.Rows.Count);

       }
        private void dgvKOÖBarkodsuzKitaplarıYenile()
        {
            DataTable  Tablo = new DataTable();
            SqlCommand  Komut = new SqlCommand("SELECT [Kayıt No], Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı] FROM BarkodsuzKitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter   Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgvKOÖBarkodsuzKitaplar.DataSource = Tablo;
            dgvKOÖBarkodsuzKitaplar.Columns["Kayıt No"].Visible = false;

            lblKOÖBarkodsuzToplamKayıtSayısı.Text = Tablo.Rows.Count.ToString();

        }
        private void dgvKOÖKitaplar_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvKOÖKitaplarıRenklendir();
        }

        private void txtKOÖAra_TextChanged(object sender, EventArgs e)
        {
            if (txtKOÖAra.Text == "")
            {
                dgvKOÖKitaplarıYenile();
                dgvKOÖKitaplarıRenklendir();
            }
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbKOÖKriterler.Text == "Barkod No")
                    Komut = new SqlCommand("SELECT [Barkod No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM Kitaplar WHERE [Barkod No] LIKE '" + txtKOÖAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖKriterler.Text == "Adı")
                    Komut = new SqlCommand("SELECT [Barkod No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM Kitaplar WHERE Adı LIKE '" + txtKOÖAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖKriterler.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT [Barkod No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM Kitaplar WHERE Yazarı LIKE '" + txtKOÖAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖKriterler.Text == "Türü")
                    Komut = new SqlCommand("SELECT [Barkod No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM Kitaplar WHERE Türü LIKE '" + txtKOÖAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖKriterler.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT [Barkod No], Adı, Yazarı, Türü, [Sayfa Sayısı], [Yayın Evi] FROM Kitaplar WHERE [Yayın Evi] LIKE '" + txtKOÖAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖKriterler.Text == "Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtKOÖAra.Text, out A))
                        Komut = new SqlCommand("SELECT [Barkod No], Adı, Yazarı, Türü, [Sayfa Sayısı],[Yayın Evi] FROM Kitaplar WHERE [Sayfa Sayısı]=" + txtKOÖAra.Text + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }

                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgvKOÖKitaplar.DataSource = Tablo;
                dgvKOÖKitaplarıRenklendir();
                lblKOÖToplamKayıtSayısı.Text = Tablo.Rows.Count.ToString();
            }

        }
        private void KitabıOkuyanÖğrencileriBul()
        {
            dgvKOÖÖğrenciler.DataSource = null;
            if (EsGeç || dgvKOÖKitaplar.CurrentRow == null)
            {
                dgvKOÖKitaplar.ClearSelection();    
                dgvKOÖBarkodsuzKitaplar.ClearSelection();
                return;

            }
            string BarkodNo = dgvKOÖKitaplar.CurrentRow.Cells["Barkod No"].Value.ToString();
            string KitapAdı = dgvKOÖKitaplar.CurrentRow .Cells["Adı"].Value.ToString().Trim();
            lblKOÖBaşlık.Text = KitapAdı;

            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Öğrenciler.[Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler,Giriş WHERE Giriş.[Barkod No]=@BarkodNo AND Giriş.[Okul No]=Öğrenciler.[Okul No]", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@BarkodNo", BarkodNo);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);

            dgvKOÖÖğrenciler.DataSource = Tablo;
            dgvKOÖÖğrenciler.Columns["Okul No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKOÖÖğrenciler.Columns["Sınıf"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKOÖÖğrenciler.Columns["Şube"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            dgvKOÖÖğrencileriRenklendir();

        }

        private void BarkodsuzKitabıOkuyanÖğrencileriBul()
        {
            if (EsGeç || dgvKOÖBarkodsuzKitaplar.CurrentRow==null)
                return;
            int KayıtNo = int.Parse(dgvKOÖBarkodsuzKitaplar.CurrentRow.Cells["Kayıt No"].Value.ToString());
            string KitapAdı = dgvKOÖBarkodsuzKitaplar.CurrentRow.Cells["Adı"].Value.ToString();

            lblKOÖBaşlık.Text = KitapAdı;

            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Öğrenciler.[Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler,Giriş WHERE Giriş.[Kayıt no]=@KayıtNo AND Giriş.[Okul No]=Öğrenciler.[Okul No]", Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@KayıtNo", KayıtNo );
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            Adaptor.Fill(Tablo);

            dgvKOÖÖğrenciler.DataSource = Tablo;
            dgvKOÖÖğrencileriRenklendir();

        }
        private void dgvKOÖKitaplar_SelectionChanged(object sender, EventArgs e)
        {
            KitabıOkuyanÖğrencileriBul();
        }
        public void dgvKOÖÖğrencileriRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvKOÖÖğrenciler.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvKOÖÖğrenciler.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvKOÖÖğrenciler.Rows[i].DefaultCellStyle.BackColor = nColor;

                }
            }

        }

        private void dgvKOÖÖğrenciler_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvKOÖÖğrencileriRenklendir();
        }

        public void YeniVeritabaınOlustur()
        {
            Form1.yBağlantı = new SqlConnection("server=.\\SQLExpress;Trusted_Connection=yes");
           Form1. Bağlantı.Open();
            SqlCommand Komut = new SqlCommand("CREATE DATABASE yeniKütüphane",Form1.Bağlantı);
            try
            {
                Komut.ExecuteNonQuery();
                System.Threading.Thread.Sleep(2000);
            }
            catch (System.Data.SqlClient.SqlException Hata)
            {
                MessageBox.Show("Veritabanı oluşturulurken hata oluştu." + "\n\n" + "Hata No:  " + Hata.Number.ToString() + "\n" + "Hata Türü:" + Hata.GetType() + "\n" + "Hata Mesajı: " + Hata.Message);
                Application.Exit();
            }
            finally
            {
                if (Form1.Bağlantı.State == ConnectionState.Open)
                {
                  Form1.Bağlantı.Close();
                }
            }

        }

        public void yeniTablolarıOluştur()
        {
            if (Form1.yBağlantı.State == ConnectionState.Closed)
               Form1.yBağlantı.Open();


            SqlCommand Komut = new SqlCommand("CREATE TABLE Öğrenciler ([Okul No] SMALLINT NOT NULL,[Adı] VARCHAR(30) NOT NULL,[Soyadı] VARCHAR(20) NOT NULL,[Sınıf] VARCHAR(1) NOT NULL,[Şube] VARCHAR(1) NOT NULL,[Çıkış Tarihi] DATE NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Okuduğu Kitap Sayısı] INT NULL,PRIMARY KEY CLUSTERED([Okul No] ASC))", Form1.yBağlantı);
            Komut.ExecuteNonQuery();
            

            Komut = new SqlCommand("CREATE TABLE Kullanıcılar ([Id] INT NOT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Şifre] VARCHAR(20) NOT NULL,PRIMARY KEY CLUSTERED([Id] ASC))",Form1.yBağlantı);
            Komut.ExecuteNonQuery();
            //------------------------------------------------------------------------------------

            Komut = new SqlCommand("CREATE TABLE Kitaplar ([Barkod No] VARCHAR(24) NOT NULL,[Adı] VARCHAR(100) NOT NULL,[Yazarı] VARCHAR(50) NOT NULL,[Türü] VARCHAR(50) NULL,[Sayfa Sayısı] SMALLINT NULL,[Yayın Evi] VARCHAR(50) NULL,[Açıklama] NVARCHAR(500) NULL,[Durum] VARCHAR(1) NOT  NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,PRIMARY KEY CLUSTERED([Barkod No] ASC))",Form1 .yBağlantı);
            Komut.ExecuteNonQuery();

            //---------------------------------------------------------------------------------------------
            Komut = new SqlCommand("CREATE TABLE BarkodsuzKitaplar ([Kayıt No] INT IDENTITY(1,1) NOT NULL ,[Adı] VARCHAR(100) NOT NULL,[Yazarı] VARCHAR(50) NOT NULL,[Türü] VARCHAR(50) NULL,[Sayfa Sayısı] SMALLINT NULL,[Yayın Evi] VARCHAR(50) NULL,[Açıklama] NVARCHAR(500) NULL,[Durum] VARCHAR(1) NOT  NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,PRIMARY KEY CLUSTERED([Kayıt No] ASC))", Form1.yBağlantı);
            Komut.ExecuteNonQuery();

            //---------------------------------------------------------------------------------------------

            Komut = new SqlCommand("CREATE TABLE Çıkış ([Id] TINYINT NOT NULL,[Çıkış Tarihi] DATETIME NOT NULL,[Okul No] SMALLINT NOT NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Süre] SMALLINT NOT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Açıklama] NVARCHAR(500) NULL,PRIMARY KEY CLUSTERED([Id] ASC))",Form1.yBağlantı);
            Komut.ExecuteNonQuery();
            //------------------------------------------------------------------------------------------------
            Komut = new SqlCommand("CREATE TABLE Giriş ([Id] INT NOT NULL,[Giriş Tarihi] DATETIME NOT NULL,[Okul No] SMALLINT NOT NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Açıklama] NVARCHAR(500) NULL,PRIMARY KEY CLUSTERED([Id] ASC))",Form1.yBağlantı);
            Komut.ExecuteNonQuery();

            if (Form1.yBağlantı.State == ConnectionState.Open)
               Form1.yBağlantı.Close();
        }

  


        private void butEkle_Click(object sender, EventArgs e)
        {
            frmBarkodsuzKitapEkle frm = new frmBarkodsuzKitapEkle();
            frm.ShowDialog();
            dgvBarkodsuzKitaplarıYenile();
        }

        private void dgvBKitaplar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            BarkodsuzKitapAdı = dgvBKitaplar.CurrentRow.Cells["Adı"].Value.ToString();
            BarkodsuzKitapKayıtNo = int.Parse(dgvBKitaplar.CurrentRow.Cells["Kayıt No"].Value.ToString());
            int Durum = int.Parse(dgvBKitaplar.CurrentRow.Cells["Durum"].Value.ToString());
            if (Durum == 0)
            {
                frmBKCikis frm = new frmBKCikis();
                frm.ShowDialog();
                dgvBarkodsuzKitaplarıYenile();
            }
            else
            {
                frmBKGiriş frm = new frmBKGiriş();
                frm.ShowDialog();
                dgvBarkodsuzKitaplarıYenile();
            }
        }


        private void txtKOÖBarkodsuzAra_TextChanged(object sender, EventArgs e)
        {
            if (txtKOÖBarkodsuzAra.Text == "")
            {
                dgvKOÖBarkodsuzKitaplarıYenile();
                dgvKOÖBarkodsuzKitaplarıRenklendir();
            }
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbKOÖBarkodsuzKriterler.Text == "Adı")
                    Komut = new SqlCommand("SELECT [Kayıt No],  Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM BarkodsuzKitaplar WHERE Adı LIKE '" + txtKOÖBarkodsuzAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖBarkodsuzKriterler.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT [Kayıt No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM BarkodsuzKitaplar WHERE Yazarı LIKE '" + txtKOÖBarkodsuzAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖBarkodsuzKriterler.Text == "Türü")
                    Komut = new SqlCommand("SELECT [Kayıt No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM BarkodsuzKitaplar WHERE Türü LIKE '" + txtKOÖBarkodsuzAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖBarkodsuzKriterler.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT [Kayıt No],  Adı, Yazarı, Türü, [Sayfa Sayısı], [Yayın Evi] FROM BarkodsuzKitaplar WHERE [Yayın Evi] LIKE '" + txtKOÖBarkodsuzAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbKOÖBarkodsuzKriterler.Text == "Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtKOÖBarkodsuzAra.Text, out A))
                        Komut = new SqlCommand("SELECT [Kayıt No], Adı, Yazarı, Türü, [Sayfa Sayısı],[Yayın Evi] FROM BarkodsuzKitaplar WHERE [Sayfa Sayısı]=" + A.ToString() + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }

                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgvKOÖBarkodsuzKitaplar.DataSource = Tablo;
                dgvKOÖBarkodsuzKitaplar.Columns["Kayıt No"].Visible = false;
                dgvKOÖBarkodsuzKitaplarıRenklendir();
                lblKOÖBarkodsuzToplamKayıtSayısı.Text = Tablo.Rows.Count.ToString();
            }
         }

        private void dgvKOÖBarkodsuzKitaplar_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvKOÖBarkodsuzKitaplarıRenklendir();
        }

        private void dgvKOÖBarkodsuzKitaplar_SelectionChanged(object sender, EventArgs e)
        {
            BarkodsuzKitabıOkuyanÖğrencileriBul();
        }

        public void dgvBarkodsuzKitaplarıRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgvBKitaplar.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgvBKitaplar.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgvBKitaplar.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }

        private void dgvBKitaplar_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvBarkodsuzKitaplarıRenklendir();
        }

        private void dgvBarkodsuzKitapKimde_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvBarkodsuzKitapKimdeSatırlarınıRenklendir();
        }

        private void txtBarkodsuzKitapNerede_TextChanged(object sender, EventArgs e)
        {
            if (txtBarkodsuzKitapNerede.Text == "")
            {
                dgvBarkodsuzKitapKimdeYenile();
                dgvBarkodsuzKitapKimdeSatırlarınıRenklendir();
            }
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbBarkodsuzKitapNerede.Text == "Adı")
                    Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE Adı LIKE '" + txtBarkodsuzKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBarkodsuzKitapNerede.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE Yazarı LIKE '" + txtBarkodsuzKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBarkodsuzKitapNerede.Text == "Türü")
                    Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE Türü LIKE '" + txtBarkodsuzKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBarkodsuzKitapNerede.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE [Yayın Evi] LIKE '" + txtBarkodsuzKitapNerede.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBarkodsuzKitapNerede.Text == "Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtBarkodsuzKitapNerede.Text, out A))
                        Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE [Sayfa Sayısı]=" + txtBarkodsuzKitapNerede.Text + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }

                }
                else if (cmbBarkodsuzKitapNerede.Text == "Durum")
                    Komut = new SqlCommand("SELECT * FROM BarkodsuzKitaplar WHERE Durum ='" + txtBarkodsuzKitapNerede.Text + "' ORDER BY Adı ASC", Form1.Bağlantı);
                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgvBarkodsuzKitapKimde.DataSource = Tablo;
                dgvBarkodsuzKitapKimdeSatırlarınıRenklendir();
                lblBarkodsuzKitapNeredeToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
            }

        }

        private void dgvBarkodsuzKitapKimde_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBarkodsuzKitapKimde.SelectedRows.Count == 0)
            {
                GroupBox1.Visible = false;
                lblKitapKimde.Visible = false;
                lblKitapAdı.Visible = false;
            }
            else
            {
                int Durum = int.Parse(dgvBarkodsuzKitapKimde.CurrentRow.Cells["Durum"].Value.ToString());
                lblKitapAdı.Text = dgvBarkodsuzKitapKimde.CurrentRow.Cells["Adı"].Value.ToString();
                if (Durum == 0)
                {
                    lblKitapKimde.Visible = true;
                    lblKitapKimde.Text = "Kitap Kütüphanede";
                    GroupBox1.Visible = false;
                    lblKitapAdı.Visible = true;
                }
                else
                {
                    lblKitapKimde.Text = "Kitap Öğrencide";
                    lblKitapKimde.Visible = true;
                    GroupBox1.Visible = true;
                    lblKitapAdı.Visible = true;

                    string KayıtNo = Convert.ToString(dgvBarkodsuzKitapKimde.CurrentRow.Cells["Kayıt No"].Value);
                    DataTable Tablo = new DataTable();
                    SqlCommand Komut = new SqlCommand("SELECT * FROM Çıkış WHERE [Kayıt No]='" + KayıtNo  + "' ORDER BY  [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                    Form1.Bağlantı.Open();
                    Adaptör.Fill(Tablo);
                    Form1.Bağlantı.Close();
                    int OkulNo = int.Parse(Tablo.Rows[0]["Okul No"].ToString());
                    Tablo = new DataTable();
                    Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul No]=" + OkulNo.ToString(), Form1.Bağlantı);
                    Adaptör = new SqlDataAdapter(Komut);
                    Adaptör.Fill(Tablo);
                    lblKitapKimdeOkulNo.Text = Tablo.Rows[0]["Okul No"].ToString();
                    lblKitapKimdeSınıf.Text = Tablo.Rows[0]["Sınıf"].ToString();
                    lblKitapKimdeŞube.Text = Tablo.Rows[0]["Şube"].ToString();
                    lblKitapKimdeAdı.Text = Tablo.Rows[0]["Adı"].ToString();
                    lblKitapKimdeSoyadı.Text = Tablo.Rows[0]["Soyadı"].ToString();
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
               i = 0;
               sayfa = 0;
            printDocument1.DefaultPageSettings.Landscape = true;
               printPreviewDialog1.ShowDialog();
               
        }
        

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {



                int En, Boy, x, y, hucreH, hucreW1, hucreW2, hucreW3, hucreW4;
                En =   20;
                Boy = 20;
                x = En;
                y = Boy;
                hucreH = 30;
                hucreW1 = 500;
                hucreW2 = 200;
                hucreW3 = 150;
                hucreW4 = 200;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 16, FontStyle.Bold);
                e.Graphics.DrawString("BARKOTLU KİTAPLAR", nfont,nBrush , x, y);
                y += 30;
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width -En*2, y);
                e.Graphics.DrawLine(npen, x, y, x , y +hucreH );

                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("Adı", nfont, nBrush, x, y);
                e.Graphics.DrawLine(npen, x+hucreW1, y, x+hucreW1 , y+hucreH);

                e.Graphics.DrawString("Yazarı", nfont, nBrush, x + hucreW1, y );
                e.Graphics.DrawLine(npen, x + hucreW1+hucreW2, y, x + hucreW1+hucreW2, y + hucreH);

                e.Graphics.DrawString("Türü", nfont, nBrush, x + hucreW1 + hucreW2, y );
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);

                e.Graphics.DrawString("Yayın Evi", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3, y );
                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);

                e.Graphics.DrawString("Sayfa", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y-2);
                e.Graphics.DrawString("Sayısı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y+12);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 , y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 , y + hucreH);

                e.Graphics.DrawLine(npen, x, y+hucreH , x + e.PageBounds.Width - En * 2, y +hucreH );


                nfont = new Font("Segoe UI",7,  FontStyle.Bold);
                for ( ; i < yTablo .Rows.Count ; )
                {
                    y = y + hucreH ;
                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);

                    e.Graphics.DrawString( yTablo .Rows[i]["Adı"].ToString(), nfont, nBrush, x + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Yazarı"].ToString(), nfont, nBrush, x + hucreW1 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Türü"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Yayın Evi"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 2, y + 10);

                    e.Graphics.DrawString(yTablo.Rows[i]["Sayfa Sayısı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 20, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4  , y, x + hucreW1 + hucreW2 + hucreW3 +hucreW4   , y + hucreH);


                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);

                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if(i==yTablo .Rows .Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                       frmAna. sayfa++;
                        e.Graphics.DrawString(frmAna. sayfa.ToString () , nfont, nBrush, e.PageBounds.Width-50, e.PageBounds.Height-30);

                        e.HasMorePages = true;
                        return;
                    }
                      
                }
                e.HasMorePages = false;
                e.Cancel = true;

                
            }
            catch (Exception Hata)
            { 

                MessageBox.Show("Hata Oluştu : \n" + Hata.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            i = 0;
            frmAna.sayfa = 0;
            pdBarkodsuzKitaplar.DefaultPageSettings.Landscape = true;
            printPreviewDialog1.Document = pdBarkodsuzKitaplar;
            printPreviewDialog1.ShowDialog();
        }

        private void pdBarkodsuzKitaplar_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {



                int En, Boy, x, y, hucreH, hucreW1, hucreW2, hucreW3, hucreW4;
                En = 20;
                Boy = 20;
                x = En;
                y = Boy;
                hucreH = 30;
                hucreW1 = 500;
                hucreW2 = 200;
                hucreW3 = 150;
                hucreW4 = 200;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 16, FontStyle.Bold);
                e.Graphics.DrawString("BARKOTLU KİTAPLAR", nfont, nBrush, x, y);
                y += 30;
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);
                e.Graphics.DrawLine(npen, x, y, x, y + hucreH);

                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("Adı", nfont, nBrush, x, y);
                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);

                e.Graphics.DrawString("Yazarı", nfont, nBrush, x + hucreW1, y);
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);

                e.Graphics.DrawString("Türü", nfont, nBrush, x + hucreW1 + hucreW2, y);
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);

                e.Graphics.DrawString("Yayın Evi", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3, y);
                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);

                e.Graphics.DrawString("Sayfa", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y - 2);
                e.Graphics.DrawString("Sayısı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + 12);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + hucreH);

                e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);


                nfont = new Font("Segoe UI", 7, FontStyle.Bold);
                for (; i < yTablo.Rows.Count;)
                {
                    y = y + hucreH;
                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Adı"].ToString(), nfont, nBrush, x + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Yazarı"].ToString(), nfont, nBrush, x + hucreW1 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Türü"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Yayın Evi"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 2, y + 10);

                    e.Graphics.DrawString(yTablo.Rows[i]["Sayfa Sayısı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 20, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + hucreH);


                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);

                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if (i == yTablo.Rows.Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }

                }
                e.HasMorePages = false;
                e.Cancel = true;


            }
            catch (Exception Hata)
            {

                MessageBox.Show("Hata Oluştu : \n" + Hata.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
                i = 0;
                frmAna.sayfa = 0;
                printPreviewDialog1.Document = pdTeslimEdilmeyenKitaplar;
                printPreviewDialog1.ShowDialog();
        }

        private void pdTeslimEdilmeyenKitaplar_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                
                e.PageSettings.Landscape = true;

                int En, Boy, x, y, hucreH, hucreW1, hucreW2, hucreW3, hucreW4;

                En = 30;
                Boy = 30;
                x = En;
                y = Boy;
                hucreH = 30;
                hucreW1 = 50;
                hucreW2 = 50;
                hucreW3 = 50;
                hucreW4 = 180;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("KİTABINI TESLİM ETMESİ GEREKENLERİN LİSTESİ", nfont, nBrush, x, y);
                y += 30;
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);
                e.Graphics.DrawLine(npen, x, y, x, y + hucreH +30);

                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("Kalan", nfont, nBrush, x + 2, y + 10);
                e.Graphics.DrawString("Süre", nfont, nBrush, x + 2, y + 30);
                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH + 30);

                e.Graphics.DrawString("Okul", nfont, nBrush, x + hucreW1 + 2, y + 10);
                e.Graphics.DrawString("No", nfont, nBrush, x + hucreW1 + 2, y + 30);
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH + 30);





                e.Graphics.DrawString("Sınıf", nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH + 30);

                e.Graphics.DrawString("Adı Soyadı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 10, y + 10);
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + hucreH + 30);

                e.Graphics.DrawString("Kitabın Adı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 10, y + 10);




                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH + 30);

                e.Graphics.DrawLine(npen, x, y + hucreH + 30, x + e.PageBounds.Width - En * 2, y + hucreH + 30);


                nfont = new Font("Segoe UI", 6.4f, FontStyle.Bold);
                y = y + 30;
                for (; i < ydgv.Rows.Count;)
                {
                    y = y + hucreH;
                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);

                    e.Graphics.DrawString(ydgv.Rows[i].Cells["Kalan süre"].Value.ToString(), nfont, nBrush, x + 10, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);

                    e.Graphics.DrawString(ydgv.Rows[i].Cells["Okul No"].Value .ToString(), nfont, nBrush, x + hucreW1 + 10, y  + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);

                    e.Graphics.DrawString(ydgv.Rows[i].Cells["Sınıf"].Value .ToString() + "-" + yTablo.Rows[i]["Şube"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 10, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);

                    e.Graphics.DrawString(ydgv.Rows[i].Cells["Öğrencinin Adı"].Value .ToString() + " " + yTablo.Rows[i]["Soyadı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 +hucreW4, y, x + hucreW1 + hucreW2 + hucreW3+hucreW4, y + hucreH);

                    e.Graphics.DrawString(ydgv.Rows[i].Cells["Kitabın Adı"].Value .ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);



                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if (i == ydgv.Rows.Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }

                }
                e.HasMorePages = false;
                e.Cancel = true;


            }
            catch (Exception Hata)
            {

                MessageBox.Show("Hata Oluştu : \n" + Hata.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            i = 0;
            sayfa = 0;
            printPreviewDialog1.Document = pdÇıkışlar;
            printPreviewDialog1.ShowDialog();
        }

        private void pdÇıkışlar_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {

                int En, Boy, x, y, hucreH, hucreW1, hucreW2;

                En = 30;
                Boy = 30;
                x = En;
                y = Boy;
                hucreH = 25;
                hucreW1 = 130;
                hucreW2 = 450;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("KÜTÜPHANEDEN ÇIKAN KİTAPLAR", nfont, nBrush, x, y);
                y += 30;
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);
                e.Graphics.DrawLine(npen, x, y, x, y + hucreH + 20);

                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("Çıkış Tarihi", nfont, nBrush, x + 2, y + 10);
                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH + 20);

                e.Graphics.DrawString("Kitabın Adı", nfont, nBrush, x + hucreW1 + 2, y + 10);
                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH + 20);

                e.Graphics.DrawString("Öğrenci", nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);
                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH + 20);

                e.Graphics.DrawLine(npen, x, y + hucreH + 20, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                y += 20;
                nfont = new Font("Segoe UI", 6.4f, FontStyle.Bold);
                for (; i < yTablo.Rows.Count;)
                {
                    y += hucreH;
                    DateTime Tarih = Convert.ToDateTime(yTablo.Rows[i]["Çıkış Tarihi"].ToString());
                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);

                    e.Graphics.DrawString(Tarih.ToLongDateString(), nfont, nBrush, x, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Kitabın Adı"].ToString(), nfont, nBrush, x + hucreW1 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Okul No"].ToString() + "   " + yTablo.Rows[i]["Sınıf"].ToString() + "-" + yTablo.Rows[i]["Şube"].ToString() + " " + yTablo.Rows[i]["Öğrencinin Adı"].ToString() + " " + yTablo.Rows[i]["Soyadı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);

                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if (i == yTablo.Rows.Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }

                }
                e.HasMorePages = false;
                e.Cancel = true;

            }
            catch (Exception Hata)
            {
                MessageBox.Show("Hata oluştu : \n" + Hata.Message);
                
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            i = 0;
            sayfa = 0;
            printPreviewDialog1.Document = pdGirişler;
            printPreviewDialog1.ShowDialog();
        }

        private void pdGirişler_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                int En, Boy, x, y, hucreH, hucreW1, hucreW2;

                En = 30;
                Boy = 30;
                x = En;
                y = Boy;
                hucreH = 25;
                hucreW1 = 130;
                hucreW2 = 450;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("KÜTÜPHANEYE DÖNÜŞ YAPAN KİTAPLAR", nfont, nBrush, x, y);
                y += 30;
                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);

                e.Graphics.DrawLine(npen, x, y, x, y + hucreH + 20);
                e.Graphics.DrawString("Giriş Tarihi", nfont, nBrush, x + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH + 20);
                e.Graphics.DrawString("Kitabın Adı", nfont, nBrush, x + hucreW1 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH + 20);
                e.Graphics.DrawString("Öğrenci", nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH + 20);

                e.Graphics.DrawLine(npen, x, y + hucreH + 20, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                y += 20;
                nfont = new Font("Segoe UI", 6.4f, FontStyle.Bold);
                for (; i < yTablo.Rows.Count;)
                {
                    y += hucreH;
                    DateTime Tarih = Convert.ToDateTime(yTablo.Rows[i]["Giriş Tarihi"].ToString());
                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);

                    e.Graphics.DrawString(Tarih.ToLongDateString(), nfont, nBrush, x, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Kitabın Adı"].ToString(), nfont, nBrush, x + hucreW1 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);

                    e.Graphics.DrawString(yTablo.Rows[i]["Okul No"].ToString() + "   " + yTablo.Rows[i]["Sınıf"].ToString() + "-" + yTablo.Rows[i]["Şube"].ToString() + " " + yTablo.Rows[i]["Öğrencinin Adı"].ToString() + " " + yTablo.Rows[i]["Soyadı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);
                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);

                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if (i == yTablo.Rows.Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }

                }
                e.HasMorePages = false;
                e.Cancel = true;

            }
            catch (Exception Hata)
            {
                MessageBox.Show("Hata oluştu : \n" + Hata.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            i = 0;
            sayfa = 0;
            printPreviewDialog1.Document = pdTopOn;
            printPreviewDialog1.ShowDialog();
        }

        private void pdTopOn_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                int En, Boy, x, y, hucreH, hucreW1, hucreW2, hucreW3, hucreW4, hucreW5;

                En = 30;
                Boy = 30;
                x = En;
                y = Boy;
                hucreH = 25;
                hucreW1 = 185;
                hucreW2 = 80;
                hucreW3 = 60;
                hucreW4 = 60;
                hucreW5 = 200;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString("EN ÇOK KİTAP OKUYAN ÖĞRENCİLERİN LİSTESİ", nfont, nBrush, x, y);
                y += 30;

                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);

                e.Graphics.DrawLine(npen, x, y, x, y + hucreH + 20);
                e.Graphics.DrawString("Okuduğu Kitap Sayısı", nfont, nBrush, x + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH + 20);
                e.Graphics.DrawString("Okul No", nfont, nBrush, x + hucreW1 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH + 20);
                e.Graphics.DrawString("Sınıf", nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 , y, x + hucreW1 + hucreW2 + hucreW3 , y + hucreH + 20);
                e.Graphics.DrawString("Şube", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3  + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 , y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 , y + hucreH + 20);
                e.Graphics.DrawString("Adı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 +hucreW4  + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5 , y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5 , y + hucreH + 20);
                e.Graphics.DrawString("Soyadı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5  + 2, y + 10);

                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                e.Graphics.DrawLine(npen, x , y + hucreH +20, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                y += 20;

                nfont = new Font("Segoe UI", 6.4f, FontStyle.Bold);

                for (; i < yTablo.Rows.Count;)
                {
                    y += hucreH;

                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH );
                    e.Graphics.DrawString(yTablo .Rows [i]["Okuduğu Kitap Sayısı"].ToString(), nfont, nBrush, x + 90, y +7);

                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH );
                    e.Graphics.DrawString(yTablo.Rows[i]["Okul No"].ToString(), nfont, nBrush, x + hucreW1 + 35, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH );
                    e.Graphics.DrawString(yTablo.Rows[i]["Sınıf"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 25, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH );
                    e.Graphics.DrawString(yTablo.Rows[i]["Şube"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 25, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Adı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 10, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5, y + hucreH );
                    e.Graphics.DrawString(yTablo.Rows[i]["Soyadı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5 + 10, y + 7);

                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH );
                    e.Graphics.DrawLine(npen, x, y + hucreH , x + e.PageBounds.Width - En * 2, y + hucreH );
                    i++;
                    if (i == yTablo.Rows.Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }

                }
                e.HasMorePages = false;
                e.Cancel = true;
            }
            catch (Exception Hata)
            {
                MessageBox.Show("Hata oluştu : \n" + Hata.Message);
            }
        }

        private void btYazdırÖğrencininOkuduğuKitaplar_Click(object sender, EventArgs e)
        {
            i = 0;
            sayfa = 0;
            printPreviewDialog1.Document = pdÖğrencininOkuduğuKitaplar;
            printPreviewDialog1.ShowDialog();
        }

        private void pdÖğrencininOkuduğuKitaplar_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                int En, Boy, x, y, hucreH, hucreW1, hucreW2, hucreW3;

                En = 30;
                Boy = 30;
                x = En;
                y = Boy;
                hucreH = 25;
                hucreW1 = 450;
                hucreW2 = 150;
                hucreW3 = 100;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString( ÖğrencininOkuduğuKitaplarAdSoyad +"'İN OKUDUĞU KİTAPLARIN LİSTESİ", nfont, nBrush, x, y);
                y += 30;

                nfont = new Font("Segoe UI", 10, FontStyle.Bold);
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);

                e.Graphics.DrawLine(npen, x, y, x, y + hucreH + 20);
                e.Graphics.DrawString("Kitabın Adı", nfont, nBrush, x + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH + 20);
                e.Graphics.DrawString("Yazarı", nfont, nBrush, x + hucreW1 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH + 20);
                e.Graphics.DrawString("Türü", nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH + 20);
                e.Graphics.DrawString("Sayfa", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 2, y + 5);
                e.Graphics.DrawString("Sayısı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 2, y + 20);




                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                e.Graphics.DrawLine(npen, x, y + hucreH + 20, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                y += 20;
                nfont = new Font("Segoe UI", 6.4f, FontStyle.Bold);
                for (; i < yTablo.Rows.Count;)
                {
                    y += hucreH;

                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Kitabın Adı"].ToString(), nfont, nBrush, x + 5, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Yazarı"].ToString(), nfont, nBrush, x + hucreW1 + 5, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Türü"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 5, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Sayfa Sayısı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 35, y + 7);

                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);
                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if (i == yTablo.Rows.Count)
                    {
                        sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }


                }

            }
            catch (Exception Hata)
            {
                MessageBox.Show("Hata oluştu : \n" + Hata.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            i = 0;
            sayfa = 0;
            printPreviewDialog1.Document = pdSınıflaraGöreDağılımı;
            printPreviewDialog1.ShowDialog();
            
        }

        private void pdSınıflaraGöreDağılımı_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                int En, Boy, x, y, hucreH, hucreW1, hucreW2, hucreW3, hucreW4, hucreW5;

                En = 30;
                Boy = 30;
                x = En;
                y = Boy;
                hucreH = 25;
                hucreW1 = 185;
                hucreW2 = 80;
                hucreW3 = 60;
                hucreW4 = 60;
                hucreW5 = 200;
                SolidBrush nBrush = new SolidBrush(Color.Black);
                Pen npen = new Pen(Color.Black);
                Font nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawString(ySınıfŞube + " SINIFINDA KİTAP OKUYAN ÖĞRENCİLERİN LİSTESİ", nfont, nBrush, x, y);
                y += 30;

                nfont = new Font("Segoe UI", 12, FontStyle.Bold);
                e.Graphics.DrawLine(npen, x, y, x + e.PageBounds.Width - En * 2, y);

                e.Graphics.DrawLine(npen, x, y, x, y + hucreH + 20);
                e.Graphics.DrawString("Okuduğu Kitap Sayısı", nfont, nBrush, x + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH + 20);
                e.Graphics.DrawString("Okul No", nfont, nBrush, x + hucreW1 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH + 20);
                e.Graphics.DrawString("Sınıf", nfont, nBrush, x + hucreW1 + hucreW2 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH + 20);
                e.Graphics.DrawString("Şube", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + hucreH + 20);
                e.Graphics.DrawString("Adı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5, y + hucreH + 20);
                e.Graphics.DrawString("Soyadı", nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5 + 2, y + 10);

                e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                e.Graphics.DrawLine(npen, x, y + hucreH + 20, x + e.PageBounds.Width - En * 2, y + hucreH + 20);
                y += 20;

                nfont = new Font("Segoe UI", 6.4f, FontStyle.Bold);

                for (; i < yTablo.Rows.Count;)
                {
                    y += hucreH;

                    e.Graphics.DrawLine(npen, x, y, x, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Okuduğu Kitap Sayısı"].ToString(), nfont, nBrush, x + 90, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1, y, x + hucreW1, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Okul No"].ToString(), nfont, nBrush, x + hucreW1 + 35, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2, y, x + hucreW1 + hucreW2, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Sınıf"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + 25, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3, y, x + hucreW1 + hucreW2 + hucreW3, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Şube"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + 25, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Adı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + 10, y + 7);

                    e.Graphics.DrawLine(npen, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5, y, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5, y + hucreH);
                    e.Graphics.DrawString(yTablo.Rows[i]["Soyadı"].ToString(), nfont, nBrush, x + hucreW1 + hucreW2 + hucreW3 + hucreW4 + hucreW5 + 10, y + 7);

                    e.Graphics.DrawLine(npen, x + e.PageBounds.Width - En * 2, y, x + e.PageBounds.Width - En * 2, y + hucreH);
                    e.Graphics.DrawLine(npen, x, y + hucreH, x + e.PageBounds.Width - En * 2, y + hucreH);
                    i++;
                    if (i == yTablo.Rows.Count)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                    }

                    if (y + hucreH >= e.PageBounds.Height - 50)
                    {
                        frmAna.sayfa++;
                        e.Graphics.DrawString(frmAna.sayfa.ToString(), nfont, nBrush, e.PageBounds.Width - 50, e.PageBounds.Height - 30);

                        e.HasMorePages = true;
                        return;
                    }

                }
                e.HasMorePages = false;
                e.Cancel = true;
            }
            catch (Exception Hata)
            {
                MessageBox.Show("Hata oluştu : \n" + Hata.Message);
            }
        }

        private void txtBKitaplarAra_TextChanged(object sender, EventArgs e)
        {
            if (txtBKitaplarAra.Text == "")
            {
                dgvBarkodsuzKitaplarıYenile();
                dgvBarkodsuzKitaplarıRenklendir();
            }
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                SqlDataAdapter Adaptör;
                Form1.Bağlantı.Open();
                if (cmbBKitaplarKriterler.Text == "Adı")
                    Komut = new SqlCommand("SELECT [Kayıt No],  Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM BarkodsuzKitaplar WHERE Adı LIKE '" + txtBKitaplarAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBKitaplarKriterler.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT [Kayıt No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM BarkodsuzKitaplar WHERE Yazarı LIKE '" + txtBKitaplarAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBKitaplarKriterler.Text == "Türü")
                    Komut = new SqlCommand("SELECT [Kayıt No], Adı, Yazarı, Türü, [Sayfa Sayısı] ,[Yayın Evi] FROM BarkodsuzKitaplar WHERE Türü LIKE '" + txtBKitaplarAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBKitaplarKriterler.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT [Kayıt No],  Adı, Yazarı, Türü, [Sayfa Sayısı], [Yayın Evi] FROM BarkodsuzKitaplar WHERE [Yayın Evi] LIKE '" + txtBKitaplarAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbBKitaplarKriterler.Text == "Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtBKitaplarAra.Text, out A))
                        Komut = new SqlCommand("SELECT [Kayıt No], Adı, Yazarı, Türü, [Sayfa Sayısı],[Yayın Evi] FROM BarkodsuzKitaplar WHERE [Sayfa Sayısı]=" + A.ToString() + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }

                Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgvBKitaplar.DataSource = Tablo;
                dgvBKitaplar.Columns["Kayıt No"].Visible = false;
                dgvBarkodsuzKitaplarıRenklendir();
                lblBKitaplarToplamKayitSayisi.Text = Tablo.Rows.Count.ToString();
            }

        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            frmBarkodsuzKitaplar frm = new frmBarkodsuzKitaplar();
            frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
           string Kaynak = "Data Source=.\\SQLEXPRESS;Initial Catalog=Kütüphane;Integrated Security=True";
           SqlConnection  eBağlantı = new SqlConnection(Kaynak );

            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT * FROM Kitaplar", eBağlantı);
            SqlDataAdapter Adaptor = new SqlDataAdapter(Komut);
            eBağlantı.Open();
            Adaptor.Fill(Tablo);
            eBağlantı.Close();
             Form1.Bağlantı.Open();
            for (int i = 0; i < Tablo .Rows.Count ; i++)
            {
                string BarkodNo = Tablo.Rows[i]["Barkod No"].ToString();
                string Adi = Tablo.Rows[i]["Adı"].ToString();
                string Yazari = Tablo.Rows[i]["Yazarı"].ToString();
                string Turu = Tablo.Rows[i]["Türü"].ToString();
                Int16 SayfaSayisi = Convert.ToInt16(Tablo.Rows[i]["Sayfa Sayısı"].ToString());
                string YayinEvi = Tablo.Rows[i]["Yayın Evi"].ToString();
                string Aciklama = Tablo.Rows[i]["Açıklama"].ToString();
                string Durum = Tablo.Rows[i]["Durum"].ToString();
                string KullaniciAdi = Tablo.Rows[i]["Kullanıcı Adı"].ToString();

                Komut = new SqlCommand("INSERT INTO Kitaplar ([Barkod No],Adı,Yazarı,Türü,[Sayfa Sayısı],[Yayın Evi],Açıklama,Durum,[Kullanıcı Adı]) VALUES  (@BarkodNo, @Adı, @Yazarı, @Türü, @SayfaSayısı, @YayınEvi, @Açıklama, @Durum, @KullanıcıAdı)", Form1.Bağlantı);

                Komut.Parameters.AddWithValue("@BarkodNo", BarkodNo);
                Komut.Parameters.AddWithValue("@Adı", Adi);
                Komut.Parameters.AddWithValue("@Yazarı", Yazari);
                Komut.Parameters.AddWithValue("@Türü", Turu);
                Komut.Parameters.AddWithValue("@SayfaSayısı", SayfaSayisi);
                Komut.Parameters.AddWithValue("@YayınEvi", YayinEvi);
                Komut.Parameters.AddWithValue("@Açıklama", Aciklama);
                Komut.Parameters.AddWithValue("@Durum", Durum);
                Komut.Parameters.AddWithValue("@KullanıcıAdı", KullaniciAdi);
                Komut.ExecuteNonQuery();
                this.Text = i.ToString();

            }
                Form1.Bağlantı.Close();

        }
    }
}

