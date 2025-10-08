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
    public partial class frmYeniKullanıcıAta : Form
    {
        public frmYeniKullanıcıAta()
        {
            InitializeComponent();
        }

        private void frmYeniKullanıcıAta_Load(object sender, EventArgs e)
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT * FROM Kullanıcılar", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            DataGridView1.DataSource = Tablo;
            DataGridView1.Columns["Id"].Visible = false;
            DataGridView1.Columns["Şifre"].Visible = false;
            DataGridView1.Columns["Kullanıcı Adı"].Width = 380;
            txtŞifre.PasswordChar = Convert.ToChar(108);
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (DataGridView1.SelectedCells.Count == 0)
            {
                butEkle.Enabled = true;
                butKaydet.Enabled = false;
                butSil.Enabled = false;
                txtKullanıcıAdı.Enabled = false;
                txtŞifre.Enabled = false;
                butEkle.Image = lblEkle.Image;
                butKaydet.Image = lblSolukKaydet.Image;
                butSil.Image = lblSolukSil.Image;
            }
            else
            {
                int i = DataGridView1.SelectedCells[0].RowIndex;
                txtKullanıcıAdı.Text = DataGridView1.Rows[i].Cells["Kullanıcı Adı"].Value.ToString();
                txtŞifre.Text = DataGridView1.Rows[i].Cells["Şifre"].Value.ToString();
                butEkle.Enabled = true;
                butKaydet.Enabled = false;
                butSil.Enabled = true;
                butEkle.Image = lblEkle.Image;
                butKaydet.Image = lblSolukKaydet.Image;
                butSil.Image = lblSil.Image;
                txtKullanıcıAdı.Enabled = false;
                txtŞifre.Enabled = false;

            }
        }

        private void butEkle_Click(object sender, EventArgs e)
        {
            txtKullanıcıAdı.Text = "";
            txtŞifre.Text = "";
            txtŞifre.Enabled = true;
            txtKullanıcıAdı.Enabled = true;
            butEkle.Enabled = false;
            butKaydet.Enabled = true;
            butSil.Enabled = false;
            butEkle.Image = lblSolukEkle.Image;
            butKaydet.Image = lblKaydet.Image;
            butSil.Image = lblSolukSil.Image;
            txtKullanıcıAdı.Focus();

        }

        private void butKaydet_Click(object sender, EventArgs e)
        {
            if (txtKullanıcıAdı.Text.ToUpper() == "YÖNETİCİ")
            {
                MessageBox.Show("Kullanıcı Adı','Yönetici' olamaz.");
                txtŞifre.Text = "";
                txtKullanıcıAdı.Text = "";
                txtKullanıcıAdı.Focus();
            }
            else
            {
                if (txtKullanıcıAdı.Text.Trim() != "" && txtŞifre.Text != "")
                {
                    SqlCommand Komut = new SqlCommand("SELECT COUNT([Kullanıcı Adı]) FROM Kullanıcılar WHERE CAST([Kullanıcı Adı] AS BINARY)=CAST('" + txtKullanıcıAdı.Text + "'  AS BINARY)", Form1.Bağlantı);
                    Form1.Bağlantı.Open();
                    int KayıtSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                    Form1.Bağlantı.Close();
                    if (KayıtSayısı > 0)
                    {
                        MessageBox.Show("Bu 'Kullanıcı Adı' zaten var!");
                        txtKullanıcıAdı.Focus();
                    }
                    else
                    {
                        Komut = new SqlCommand("SELECT MAX(Id) FROM Kullanıcılar", Form1.Bağlantı);
                        Form1.Bağlantı.Open();
                        int ToplamKayıt = int.Parse(Komut.ExecuteScalar().ToString());
                        ToplamKayıt += 1;
                        Komut = new SqlCommand("INSERT INTO Kullanıcılar (Id,[Kullanıcı Adı],Şifre) VALUES (" + ToplamKayıt.ToString() + ",'" + txtKullanıcıAdı.Text + "','" + txtŞifre.Text + "')", Form1.Bağlantı);
                        Komut.ExecuteNonQuery();

                        DataTable Tablo = new DataTable();
                        Komut = new SqlCommand("SELECT * FROM Kullanıcılar", Form1.Bağlantı);
                        SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                        Adaptör.Fill(Tablo);
                        Form1.Bağlantı.Close();
                        DataGridView1.DataSource = Tablo;
                    }
                }
                else
                    MessageBox.Show("'Kullanıcı Adı' veya 'Şifre' girmediniz!");
            }
        }

        private void butSil_Click(object sender, EventArgs e)
        {
            int i = DataGridView1.SelectedCells[0].RowIndex;
            int SilinecekId = Convert.ToInt32(DataGridView1.Rows[i].Cells["Id"].Value);
            string nKullanıcıAdı = DataGridView1.Rows[i].Cells["Kullanıcı Adı"].Value.ToString();
            if (nKullanıcıAdı.ToUpper() == "YÖNETİCİ")
                MessageBox.Show("Yönetici silinemez.");
            else
            {
                DialogResult Seçim = MessageBox.Show("Kullanıcı Adı : " + DataGridView1.Rows[i].Cells["Kullanıcı Adı"].Value + "\n" + "Yukarıdaki Kullanıcı silinecek.", "Kullanıcı Silme", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (Seçim == DialogResult.OK)
                {
                    Form1.Bağlantı.Open();
                    SqlCommand Komut = new SqlCommand("DELETE FROM Kullanıcılar WHERE Id=" + SilinecekId.ToString(), Form1.Bağlantı);
                    Komut.ExecuteNonQuery();
                    DataTable Tablo = new DataTable();
                    Komut = new SqlCommand("SELECT * FROM Kullanıcılar", Form1.Bağlantı);
                    SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                    Adaptör.Fill(Tablo);
                    Form1.Bağlantı.Close();
                    DataGridView1.DataSource = Tablo;
                }
            }
        }
    }
}
