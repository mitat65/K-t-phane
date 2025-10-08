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
    public partial class frmBarkodsuzKitapEkle : Form
    {
        public frmBarkodsuzKitapEkle()
        {
            InitializeComponent();
        }

        private void frmBarkodsuzKitapEkle_Load(object sender, EventArgs e)
        {
            TürleriVEYayınEvleriniComboyaAktar();
            txtAdı.Clear();
            txtYazarı.Clear();
            cmbTürü.Text = "";
            txtSayfaSayısı.Clear();
            cmbYayınEvi.Text = "";
            rtxtAçıklama.Text = "";

        }

        public void TürleriVEYayınEvleriniComboyaAktar()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Türü,[Yayın Evi] FROM Kitaplar", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            foreach (DataRow Satır in Tablo.Rows)
            {
                if (frmKitaplar.CombodaVar(Satır["Türü"].ToString(), cmbTürü) == -1)
                    cmbTürü.Items.Add(Satır["Türü"].ToString());
                if (frmKitaplar.CombodaVar(Satır["Yayın Evi"].ToString(), cmbYayınEvi) == -1)
                    cmbYayınEvi.Items.Add(Satır["Yayın Evi"].ToString());
            }
            Tablo = new DataTable();
            Komut = new SqlCommand("SELECT Türü,[Yayın Evi] FROM BarkodsuzKitaplar", Form1.Bağlantı);
            Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            foreach (DataRow Satır in Tablo.Rows)
            {
                if (frmKitaplar.CombodaVar(Satır["Türü"].ToString(), cmbTürü) == -1)
                    cmbTürü.Items.Add(Satır["Türü"].ToString());
                if (frmKitaplar.CombodaVar(Satır["Yayın Evi"].ToString(), cmbYayınEvi) == -1)
                    cmbYayınEvi.Items.Add(Satır["Yayın Evi"].ToString());
            }


        }

        private void butKaydet_Click(object sender, EventArgs e)
        {
            if (txtAdı.Text.Trim() == "")
            {
                MessageBox.Show("Kitabın 'Adı'nı girmediniz.");
                txtAdı.Focus();
            }
            else
            {
                if (txtYazarı.Text.Trim() == "")
                {
                    MessageBox.Show("Kitabın 'Yazarı'nı girmediniz.");
                    txtYazarı.Focus();
                }
                else
                {
                    int A;
                    if (!(int.TryParse(txtSayfaSayısı.Text, out A)) && txtSayfaSayısı.Text != "")
                    {
                        MessageBox.Show("Sayfa Sayısı bir sayı olmalıdır. Sayfa Sayısını boş bırakabilirsiniz.");
                        return;
                    }

                    string Adı = txtAdı.Text.Trim();
                    string Yazarı = txtYazarı.Text.Trim();
                    string Türü = cmbTürü.Text.Trim();
                    int SayfaSayısı;
                    if (txtSayfaSayısı.Text == "")
                        SayfaSayısı = 0;
                    else
                        SayfaSayısı = int.Parse(txtSayfaSayısı.Text);
                    string YayınEvi = cmbYayınEvi.Text.Trim();
                    string Açıklama = rtxtAçıklama.Text;
                    string Durum = "0";
                    string KullanıcıAdı = Form1.Kullanıcı.KullanıcıAdı;

                    SqlCommand Komut = new SqlCommand("SELECT COUNT([Kayıt No]) FROM BarkodsuzKitaplar WHERE Adı=@Adı", Form1.Bağlantı);
                    Komut.Parameters.AddWithValue("@Adı", Adı);
                    Form1.Bağlantı.Open();
                    int Sayı = int.Parse(Komut.ExecuteScalar().ToString());
                    Form1.Bağlantı.Close();
                    if(Sayı > 0)
                    {
                        DialogResult Seçim = MessageBox.Show("Bu kitap zaten kayıtlı.\n Yinede kaydedilsin mi?", "Tekrarlayan Kayıt", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (Seçim == DialogResult.No)
                        {
                            this.Close();
                            return;
                        }
                    }

                    Komut = new SqlCommand("INSERT INTO BarkodsuzKitaplar (Adı,Yazarı,Türü,[Sayfa Sayısı],[Yayın Evi],Açıklama,Durum,[Kullanıcı Adı]) VALUES  ( @Adı, @Yazarı, @Türü, @SayfaSayısı, @YayınEvi, @Açıklama, @Durum, @KullanıcıAdı)", Form1.Bağlantı);

                    Komut.Parameters.AddWithValue("@Adı", Adı);
                    Komut.Parameters.AddWithValue("@Yazarı", Yazarı);
                    Komut.Parameters.AddWithValue("@Türü", Türü);
                    Komut.Parameters.AddWithValue("@SayfaSayısı", SayfaSayısı);
                    Komut.Parameters.AddWithValue("@YayınEvi", YayınEvi);
                    Komut.Parameters.AddWithValue("@Açıklama", Açıklama);
                    Komut.Parameters.AddWithValue("@Durum", Durum);
                    Komut.Parameters.AddWithValue("@KullanıcıAdı", KullanıcıAdı);
                    Form1.Bağlantı.Open();
                    Komut.ExecuteNonQuery();
                    Form1.Bağlantı.Close();
                    TürleriVEYayınEvleriniComboyaAktar();
                    this.Close();
                }
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtAdı_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (txtAdı.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (txtAdı.SelectionStart > 1 && txtAdı.Text[txtAdı.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
        }

        private void txtYazarı_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (txtYazarı.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (txtYazarı.SelectionStart > 1 && txtYazarı.Text[txtYazarı.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void cmbTürü_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (cmbTürü.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (cmbTürü.SelectionStart > 1 && cmbTürü.Text[cmbTürü.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void cmbYayınEvi_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (cmbYayınEvi.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (cmbYayınEvi.SelectionStart > 1 && cmbYayınEvi.Text[cmbYayınEvi.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void txtSayfaSayısı_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }
            else
            {
                if (txtSayfaSayısı.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                    e.Handled = true;
            }

        }
    }
}
