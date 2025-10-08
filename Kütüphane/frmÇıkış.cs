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
    public partial class frmÇıkış : Form
    {
        public frmÇıkış()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmÇıkış_Load(object sender, EventArgs e)
        {
            txtOkulNo.Clear();
            txtSınıf.Clear();
            txtŞube.Clear();
            txtAdı.Clear();
            txtSoyadı.Clear();
            txtSüre.Clear();
            rtxtAçıklama.Text = "";

            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Adı FROM Kitaplar WHERE [Barkod No]='" + frmAna.BarkodNo + "'", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            lblKitabınAdı.Text = Tablo.Rows[0]["Adı"].ToString();
            picUyarı.Visible = false;
            lblBaşlık.Visible = false;
            lblUyarı.Visible = false;
            chcYinedeBuKitabıAlsın.Visible = false;

        }

        private void txtOkulNo_TextChanged(object sender, EventArgs e)
        {
            if (txtOkulNo.Text != "")
            {
                int A;
                if (!(int.TryParse(txtOkulNo.Text, out A)))
                    return;
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand("SELECT * FROM Öğrenciler WHERE [Okul No]=" + txtOkulNo.Text, Form1.Bağlantı);
                SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                Form1.Bağlantı.Open();
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                if (Tablo.Rows.Count == 1)
                {
                    txtSınıf.Text = Tablo.Rows[0]["Sınıf"].ToString();
                    txtŞube.Text = Tablo.Rows[0]["Şube"].ToString();
                    txtAdı.Text = Tablo.Rows[0]["Adı"].ToString();
                    txtSoyadı.Text = Tablo.Rows[0]["Soyadı"].ToString();
                    txtSınıf.Enabled = false;
                    txtŞube.Enabled = false;
                    txtAdı.Enabled = false;
                    txtSoyadı.Enabled = false;

                    DataTable ÇıkışTablo = new DataTable();
                    Komut = new SqlCommand("SELECT [Barkod No] FROM Çıkış WHERE [Okul No]=" + txtOkulNo.Text + " ORDER BY [Çıkış Tarihi] DESC", Form1.Bağlantı);
                    Adaptör = new SqlDataAdapter(Komut);
                    Form1.Bağlantı.Open();
                    Adaptör.Fill(ÇıkışTablo);
                    Form1.Bağlantı.Close();
                    if (ÇıkışTablo.Rows.Count == 0)
                    {
                        picUyarı.Visible = false;
                        lblBaşlık.Visible = false;
                        lblUyarı.Visible = false;
                        chcYinedeBuKitabıAlsın.Visible = false;
                        butKaydet.Enabled = true;
                    }
                    else
                    {
                        DataTable GirişTablo = new DataTable();
                        Komut = new SqlCommand("SELECT * FROM Giriş WHERE [Barkod No]='" + ÇıkışTablo.Rows[0]["Barkod No"].ToString() + "' AND [Okul No]=" + txtOkulNo.Text + " ORDER BY [Giriş Tarihi] DESC", Form1.Bağlantı);
                        Adaptör = new SqlDataAdapter(Komut);
                        Form1.Bağlantı.Open();
                        Adaptör.Fill(GirişTablo);
                        Form1.Bağlantı.Close();
                        if (GirişTablo.Rows.Count == 0)
                        {
                            picUyarı.Visible = true;
                            lblBaşlık.Visible = true;
                            lblUyarı.Visible = true;
                            chcYinedeBuKitabıAlsın.Visible = true;
                            chcYinedeBuKitabıAlsın.Checked = false;
                            butKaydet.Enabled = false;
                        }
                        else
                        {
                            picUyarı.Visible = false;
                            lblBaşlık.Visible = false;
                            lblUyarı.Visible = false;
                            chcYinedeBuKitabıAlsın.Visible = false;
                            butKaydet.Enabled = true;
                        }
                    }
                }
                else
                {
                    txtSınıf.Enabled = true;
                    txtŞube.Enabled = true;
                    txtAdı.Enabled = true;
                    txtSoyadı.Enabled = true;

                    txtSınıf.Clear();
                    txtŞube.Clear();
                    txtAdı.Clear();
                    txtSoyadı.Clear();
                    picUyarı.Visible = false;
                    lblBaşlık.Visible = false;
                    lblUyarı.Visible = false;
                    chcYinedeBuKitabıAlsın.Visible = false;
                    butKaydet.Enabled = true;
                }

            }
            else
            {
                txtSınıf.Enabled =false ;
                txtŞube.Enabled = false ;
                txtAdı.Enabled = false ;
                txtSoyadı.Enabled = false ;

                txtSınıf.Clear();
                txtŞube.Clear();
                txtAdı.Clear();
                txtSoyadı.Clear();
                picUyarı.Visible = false;
                lblBaşlık.Visible = false;
                lblUyarı.Visible = false;
                chcYinedeBuKitabıAlsın.Visible = false;
                butKaydet.Enabled = true;

            }

        }

        private void txtOkulNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
                e.Handled = true;
            else
                if (txtOkulNo.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                    e.Handled = true;
        }

        private void txtSınıf_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
                e.Handled = true;
            else
                if (txtSınıf.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                e.Handled = true;
        }

        private void txtSüre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }
            else
                if (txtSüre.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                e.Handled = true;

        }

        private void txtŞube_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('A') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('Z') || Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('a') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('z')) || e.KeyChar == Convert.ToChar(8) || e.KeyChar.ToString().ToUpper() == "Ç" || e.KeyChar.ToString().ToUpper() == "I" || e.KeyChar.ToString().ToUpper() == "İ" || e.KeyChar.ToString().ToUpper() == "Ğ" || e.KeyChar.ToString().ToUpper() == "Ö" || e.KeyChar.ToString().ToUpper() == "Ş" || e.KeyChar.ToString().ToUpper() == "Ü")
            {
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            }
            else
                e.Handled = true;
        }

        private void butKaydet_Click(object sender, EventArgs e)
        {
            if (txtOkulNo.Text.Trim () == "")
            {
                MessageBox.Show("'Okul No' girmediniz.");
                txtOkulNo.Focus();
                return;
            }
            else
            {
                int A;
                if (!(int.TryParse(txtOkulNo.Text.Trim(), out A)))
                {
                    MessageBox.Show("'Okul No' bir sayı olmalıdır.");
                    return;
                }
            }


            if (txtSınıf.Text.Trim() == "")
            {
                MessageBox.Show("'Sınıf'ı girmediniz.");
                txtSınıf.Focus();
                return;
            }
            else
            {
                int B;
                if(!(int.TryParse(txtSınıf.Text , out B)))
                {
                    MessageBox.Show("'Sınıf' bir sayı olmalıdır.");
                    return;
                }
            }
            
            if (txtŞube.Text.Trim () == "")
            {
                MessageBox.Show("'Şube'yi girmediniz.");
                txtŞube.Focus();
                return;
            }
            else
            {
                if(frmÖğrenciler .HepsiHarf(txtŞube .Text )==false)
                {
                    MessageBox.Show("'Şube' bir harf olmalıdır.");
                    return;
                }

            }
                   
            if (txtAdı.Text.Trim ()== "")
            {
                MessageBox.Show("'Adı' girmediniz.");
                txtAdı.Focus();
                return;
            }
            if (txtSoyadı.Text.Trim() == "")
            {
                MessageBox.Show("'Soyadı'nı girmediniz.");
                txtSoyadı.Focus();
                return;
            }
            
            if (txtSüre.Text.Trim () == "")
            {
                MessageBox.Show("'Süre'yi girmediniz.");
                txtSüre.Focus();
                return;
            }
            int OkulNo = Convert.ToInt32(txtOkulNo.Text.Trim ());
            SqlCommand Komut = new SqlCommand("SELECT COUNT([Okul No]) FROM Öğrenciler WHERE [Okul No]=" + OkulNo.ToString(), Form1.Bağlantı);
            Form1.Bağlantı.Open();
            int ÖğrenciSayısı =Convert .ToInt32( Komut.ExecuteScalar());
            
            int Sınıf = Convert.ToInt32(txtSınıf.Text.Trim ());
            if (ÖğrenciSayısı == 0)
            {
                Komut = new SqlCommand("INSERT INTO Öğrenciler ([Okul No],Sınıf,Şube,Adı,Soyadı,[Çıkış Tarihi],[Barkod No],[Kayıt No],[Okuduğu Kitap Sayısı]) VALUES (@OkulNo,@Sınıf,@Şube,@Adı,@Soyadı,@ÇıkışTarihi,@BarkodNo,@KayıtNo,@OkuduğuKitapSayısı)", Form1.Bağlantı);
                Komut.Parameters.AddWithValue("@OkulNo", Convert.ToInt32(txtOkulNo.Text.Trim ()));
                Komut.Parameters.AddWithValue("@Sınıf", Sınıf .ToString().Trim());
                Komut.Parameters.AddWithValue("@Şube", txtŞube.Text.Trim().ToUpper());
                Komut.Parameters.AddWithValue("@Adı", txtAdı.Text.Trim());
                Komut.Parameters.AddWithValue("@Soyadı", txtSoyadı.Text.Trim());
                Komut.Parameters.AddWithValue("@ÇıkışTarihi", DateTime .Today );
                Komut.Parameters.AddWithValue("@BarkodNo", frmAna .BarkodNo );
                Komut.Parameters.AddWithValue("@KayıtNo", 0);
                Komut.Parameters.AddWithValue("@OkuduğuKitapSayısı", 0);
                Komut.ExecuteNonQuery();
            }
            else
            {
                Komut = new SqlCommand("UPDATE Öğrenciler SET [Çıkış Tarihi]=@ÇıkışTarihi, [Barkod No]=@BarkodNo , [Kayıt No]=@KayıtNo WHERE [Okul No]=@OkulNo", Form1.Bağlantı);
                Komut.Parameters.AddWithValue("@ÇıkışTarihi", DateTime.Today);
                Komut.Parameters.AddWithValue("@BarkodNo", frmAna.BarkodNo);
                Komut.Parameters.AddWithValue("@KayıtNo", 0);
                Komut.Parameters.AddWithValue("@OkulNo", Convert.ToInt32(txtOkulNo.Text.Trim()));
                Komut.ExecuteNonQuery();
            }

            Komut = new SqlCommand("SELECT COUNT(Id) FROM Çıkış", Form1.Bağlantı);
            int ÇıkışSayısı =Convert.ToInt32( Komut.ExecuteScalar());
            int Id;
            if (ÇıkışSayısı == 0)
                Id = 0;
            else
            {
                Komut = new SqlCommand("SELECT MAX(Id) FROM Çıkış", Form1.Bağlantı);
                Id = Convert.ToInt32(Komut.ExecuteScalar());
            }
            Id += 1;
            DateTime ÇıkışTarihi = DateTime.Now;
            int nOkulNo = Convert.ToInt32(txtOkulNo.Text.Trim ());
            int Süre = Convert.ToInt32(txtSüre.Text.Trim ());
            string Açıklama = rtxtAçıklama.Text;
            string KullanıcıAdı = Form1.Kullanıcı.KullanıcıAdı;
            Komut = new SqlCommand("INSERT INTO Çıkış (Id,[Çıkış Tarihi],[Okul No],[Barkod No],[Kayıt No],Süre,[Kullanıcı Adı],Açıklama) VALUES (@Id, @ÇıkışTarihi, @OkulNo, @BarkodNo,@KayıtNo, @Süre, @KullanıcıAdı, @Açıklama)", Form1.Bağlantı);

            //Komut = new SqlCommand("CREATE TABLE Çıkış ([Id] TINYINT NOT NULL,[Çıkış Tarihi] DATETIME NOT NULL,[Okul No] SMALLINT NOT NULL,[Barkod No] VARCHAR(24) NULL,[Kayıt No] INT NULL,[Süre] SMALLINT NOT NULL,[Kullanıcı Adı] VARCHAR(20) NOT NULL,[Açıklama] NVARCHAR(500) NULL,PRIMARY KEY CLUSTERED([Id] ASC))", Form1.yBağlantı);


            Komut.Parameters.AddWithValue("@Id", Id);
            Komut.Parameters.AddWithValue("@ÇıkışTarihi", ÇıkışTarihi);
            Komut.Parameters.AddWithValue("@OkulNo", nOkulNo);
            Komut.Parameters.AddWithValue("@BarkodNo", frmAna.BarkodNo);
            Komut.Parameters.AddWithValue("@KayıtNo", 0);
            Komut.Parameters.AddWithValue("@Süre", Süre);
            Komut.Parameters.AddWithValue("@KullanıcıAdı", KullanıcıAdı);
            Komut.Parameters.AddWithValue("@Açıklama", Açıklama);

            Komut.ExecuteNonQuery();

            Komut = new SqlCommand("UPDATE Kitaplar SET Durum=1 WHERE [Barkod No]='" + frmAna.BarkodNo + "'", Form1.Bağlantı);
            Komut.ExecuteNonQuery();
            Form1.Bağlantı.Close();

            this.Close();           

        }

        private void chcYinedeBuKitabıAlsın_CheckedChanged(object sender, EventArgs e)
        {
            butKaydet.Enabled = chcYinedeBuKitabıAlsın.Checked;
        }

        private void txtAdı_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtAdı.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (txtAdı.SelectionStart > 1 && txtAdı.Text[txtAdı.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
        }

        private void txtSoyadı_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtSoyadı.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (txtSoyadı.SelectionStart > 1 && txtSoyadı.Text[txtSoyadı.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void aBCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtAdı.Text = txtAdı.Text.ToUpper();
        }

        private void abcToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            txtAdı.Text = frmKitapKaydet.İlkiBüyük(txtAdı.Text);
        }

        private void abcToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            txtAdı.Text = txtAdı.Text.ToLower();
        }

        private void aBCToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            txtSoyadı.Text = txtSoyadı.Text.ToUpper();
        }

        private void abcToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            txtSoyadı.Text = frmKitapKaydet.İlkiBüyük(txtSoyadı.Text);
        }

        private void abcToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            txtSoyadı.Text = txtSoyadı.Text.ToLower();
        }
    }
}

