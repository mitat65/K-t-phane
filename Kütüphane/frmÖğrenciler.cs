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
    public partial class frmÖğrenciler : Form
    {
        public int ÖncekiOkulNo;
        public System.Globalization.CultureInfo Türk;
        
        public frmÖğrenciler()
        {
            InitializeComponent();
        }

        private void frmÖğrenciler_Load(object sender, EventArgs e)
        {
            Türk = new System.Globalization.CultureInfo("tr");
            dgvyiYenile();
            cmbAramaKriterleri.SelectedIndex = 0;
            SqlCommand Komut = new SqlCommand("SELECT COUNT([Okul No]) FROM Öğrenciler", Form1.Bağlantı);
            Form1.Bağlantı.Open();
            int ÖğrenciSayısı = int.Parse(Komut.ExecuteScalar().ToString());
            Form1.Bağlantı.Close();
            if (ÖğrenciSayısı == 0)
            {
                frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Ekle;
                butEkle.Enabled = false;
                butKaydet.Enabled = true;
                butDüzelt.Enabled = false;
                butSil.Enabled = false;
                butEkle.Image = lblSolukEkle.Image;
                butKaydet.Image = lblKaydet.Image;
                butDüzelt.Image = lblSolukDüzelt.Image;
                butSil.Image = lblSolukSil.Image;
                txtAdı.Enabled = true;
                txtSoyadı.Enabled = true;
                txtOkulNo.Enabled = true;
                txtSınıf.Enabled = true;
                txtŞube.Enabled = true;
                txtSınıf.Clear();
                txtŞube.Clear();
                txtOkulNo.Clear();
                txtAdı.Clear();
                txtSoyadı.Clear();
            }
        }

        public void dgvyiYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler ORDER BY [Okul No] ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgv.DataSource = Tablo;
            dgv.Columns["Okul No"].Width = 60;
            dgv.Columns["Sınıf"].Width = 40;
            dgv.Columns["Şube"].Width = 40;
            dgv.Columns["Adı"].Width = 260;
            dgv.Columns["Soyadı"].Width = 200;

            lblToplamÖğrenciSayısı.Text = Tablo.Rows.Count.ToString();
            dgvyiRenklendir();

        }

        public void dgvyiRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i< dgv.RowCount; i++)
            {
                if (Beyaz == true)
                {
                    Beyaz = false;
                    dgv.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255, 255);
                }
                else
                {
                    Beyaz = true;
                    dgv.Rows[i].DefaultCellStyle.BackColor = nColor;
                }
            }
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedCells.Count == 0)
            {
                txtOkulNo.Clear();
                txtSınıf.Clear();
                txtŞube.Clear();
                txtAdı.Clear();
                txtSoyadı.Clear();

                txtOkulNo.Enabled = false;
                txtSınıf.Enabled = false;
                txtŞube.Enabled = false;
                txtAdı.Enabled = false;
                txtSoyadı.Enabled = false;

                butEkle.Image = lblEkle.Image;
                butKaydet.Image = lblSolukKaydet.Image;
                butDüzelt.Image = lblSolukDüzelt.Image;
                butSil.Image = lblSolukSil.Image;
                butEkle.Enabled = true;
                butKaydet.Enabled = false;
                butDüzelt.Enabled = false;
                butSil.Enabled = false;
            }
            else
            {
                txtOkulNo.Enabled = false;
                txtSınıf.Enabled = false;
                txtŞube.Enabled = false;
                txtAdı.Enabled = false;
                txtSoyadı.Enabled = false;
                int i = dgv.SelectedCells[0].RowIndex;
                txtOkulNo.Text = dgv.Rows[i].Cells["Okul No"].Value.ToString().Trim();
                txtSınıf.Text = dgv.Rows[i].Cells["Sınıf"].Value.ToString().Trim();
                txtŞube.Text = dgv.Rows[i].Cells["Şube"].Value.ToString().Trim();
                txtAdı.Text = dgv.Rows[i].Cells["Adı"].Value.ToString().Trim();
                txtSoyadı.Text = dgv.Rows[i].Cells["Soyadı"].Value.ToString().Trim();
                butEkle.Image = lblEkle.Image;
                butKaydet.Image = lblSolukKaydet.Image;
                butDüzelt.Image = lblDüzelt.Image;
                butSil.Image = lblSil.Image;
                butSil.Enabled = true;
                butEkle.Enabled = true;
                butKaydet.Enabled = false;
                butDüzelt.Enabled = true;
            }
        }

        private void butEkle_Click(object sender, EventArgs e)
        {
            txtOkulNo.Clear();
            txtSınıf.Clear();
            txtŞube.Clear();
            txtAdı.Clear();
            txtSoyadı.Clear();
            txtOkulNo.Enabled = true;
            txtSınıf.Enabled = true;
            txtŞube.Enabled = true;
            txtAdı.Enabled = true;
            txtSoyadı.Enabled = true;
            frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Ekle;
            butEkle.Image = lblSolukEkle.Image;
            butKaydet.Image = lblKaydet.Image;
            butDüzelt.Image = lblSolukDüzelt.Image;
            butSil.Image = lblSolukSil.Image;
            butSil.Enabled = false;
            butEkle.Enabled = false;
            butKaydet.Enabled = true;
            butDüzelt.Enabled = false;
            txtOkulNo.Focus();

        }

        private void butKaydet_Click(object sender, EventArgs e)
        {
            if (txtOkulNo.Text.Trim () == "")
            {
                MessageBox.Show("'Okul No'yu girmediniz.");
                txtOkulNo.Focus();
                return;
            }
            else
            {
                int A;
                if(!(int.TryParse(txtOkulNo .Text ,out A)))
                {
                    MessageBox.Show("'Okul No' bir sayı olmalıdır.");
                    return; 
                }
            }
            if (txtSınıf.Text.Trim () == "")
            {
                MessageBox.Show("'Sınıf'ı girmediniz.");
                txtSınıf.Focus();
                return;
            }
            else
            {
                int B;
                if (!(int.TryParse(txtSınıf.Text, out B)))
                {
                    MessageBox.Show("'Sınıf' bir sayı olmalıdır.");
                    return;
                }
            }

            if (txtŞube.Text.Trim() == "")
            {
                MessageBox.Show("'Şube'yi girmediniz.");
                txtŞube.Focus();
                return;
            }
            else
            {
                if (HepsiHarf (txtŞube.Text) == false)
                {
                    MessageBox.Show("'Şube' bir harf olmalıdır.");
                    return;
                }

            }

            if (txtAdı.Text.Trim() == "")
            {
                MessageBox.Show("'Adı'nı girmediniz.");
                txtAdı.Focus();
                return;
            }

            if (txtSoyadı.Text.Trim()== "")
            {
                MessageBox.Show("'Soyadı'nı girmediniz.");
                txtSoyadı.Focus();
                return;
            }
            SqlCommand Komut;
            if (frmAna.KayıtDurumu == frmAna.nKayıtDurumu.Ekle)
            {
                Form1.Bağlantı.Open();
                Komut = new SqlCommand("SELECT COUNT([Okul No]) FROM Öğrenciler WHERE [Okul No]=" + txtOkulNo.Text, Form1.Bağlantı);
                int ÖğrenciSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                Form1.Bağlantı.Close();
                if (ÖğrenciSayısı > 0)
                {
                    MessageBox.Show("Bu 'Okul NO' zaten kayıtlı.");
                    return;
                }
                else
                {
                    Komut = new SqlCommand("INSERT INTO Öğrenciler ([Okul No],Sınıf,Şube,Adı,Soyadı,[Çıkış Tarihi],[Barkod No],[Kayıt No],[Okuduğu Kitap Sayısı]) VALUES (@OkulNo,@Sınıf,@Şube,@Adı,@Soyadı,@ÇıkışTarihi,@BarkodNo,@KayıtNo,@OkuduğuKitapSayısı)", Form1.Bağlantı);
                    Komut.Parameters.AddWithValue("@OkulNo", txtOkulNo.Text.Trim ());
                    Komut.Parameters.AddWithValue("@Sınıf", txtSınıf.Text.Trim ());
                    Komut.Parameters.AddWithValue("@Şube", txtŞube.Text.Trim().ToUpper());
                    Komut.Parameters.AddWithValue("@Adı", txtAdı.Text.Trim());
                    Komut.Parameters.AddWithValue("@Soyadı", txtSoyadı.Text.Trim());
                    Komut.Parameters.AddWithValue("@ÇıkışTarihi", "");
                    Komut.Parameters.AddWithValue("@BarkodNo", "");
                    Komut.Parameters.AddWithValue("@KayıtNo", 0);
                    Komut.Parameters.AddWithValue("@OkuduğuKitapSayısı", 0);
                    Form1.Bağlantı.Open();
                    Komut.ExecuteNonQuery();
                    Form1.Bağlantı.Close();
                    dgvyiYenile();
                }
            }
            else
            {
                
                if (int.Parse(txtOkulNo.Text) != ÖncekiOkulNo)
                {
                    Komut = new SqlCommand("SELECT COUNT([Okul No]) FROM Öğrenciler WHERE [Okul No]=" + txtOkulNo.Text, Form1.Bağlantı);
                    Form1.Bağlantı.Open();
                    int ÖğrenciSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                    Form1.Bağlantı.Close();
                    if (ÖğrenciSayısı > 0)
                    {
                        MessageBox.Show("Bu 'Okul NO' zaten kayıtlı.");
                        return;
                    }
                    Komut = new SqlCommand("UPDATE Çıkış SET [Okul No]='" + txtOkulNo.Text + "' WHERE [Okul No]='" + ÖncekiOkulNo.ToString() + "'", Form1.Bağlantı);
                    Form1.Bağlantı.Open();
                    Komut.ExecuteNonQuery();
                    Komut = new SqlCommand("UPDATE Giriş SET [Okul No]='" + txtOkulNo.Text + "' WHERE [Okul No]='" + ÖncekiOkulNo.ToString() + "'", Form1.Bağlantı);
                    Komut.ExecuteNonQuery();
                    Form1.Bağlantı.Close();

                }
            }

            Komut = new SqlCommand("UPDATE Öğrenciler SET [Okul No]=@OkulNo, Sınıf=@Sınıf, Şube=@Şube, Adı=@Adı, Soyadı=@Soyadı WHERE [Okul No]=" + ÖncekiOkulNo.ToString(), Form1.Bağlantı);
            Komut.Parameters.AddWithValue("@OkulNo", txtOkulNo.Text.Trim ());
            Komut.Parameters.AddWithValue("@Sınıf", txtSınıf.Text.Trim ());
            Komut.Parameters.AddWithValue("@Şube", txtŞube.Text.Trim());
            Komut.Parameters.AddWithValue("@Adı", txtAdı.Text.Trim());
            Komut.Parameters.AddWithValue("@Soyadı", txtSoyadı.Text.Trim());
            Form1.Bağlantı.Open();
            Komut.ExecuteNonQuery();
            Form1.Bağlantı.Close();
            dgvyiYenile();

        }

        private void butDüzelt_Click(object sender, EventArgs e)
        {
            txtOkulNo.Enabled = true;
            txtSınıf.Enabled = true;
            txtŞube.Enabled = true;
            txtAdı.Enabled = true;
            txtSoyadı.Enabled = true;
            frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Düzelt;
            ÖncekiOkulNo = int.Parse(txtOkulNo.Text);
            butEkle.Image = lblSolukEkle.Image;
            butKaydet.Image = lblKaydet.Image;
            butDüzelt.Image = lblSolukDüzelt.Image;
            butSil.Image = lblSolukSil.Image;
            butSil.Enabled = false;
            butEkle.Enabled = false;
            butKaydet.Enabled = true;
            butDüzelt.Enabled = false;
            txtOkulNo.Focus();

        }

        private void txtOkulNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }
            else
                if (txtOkulNo.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                e.Handled = true;
        }

        private void txtSınıf_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }
            else
                if (txtSınıf.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                    e.Handled = true;
        }

        private void txtŞube_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool A = Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('A') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('Z');
            bool B = Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('a') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('z');

            if (!(A || B || e.KeyChar == Convert.ToChar(8) || e.KeyChar.ToString().ToUpper() == "Ç" || e.KeyChar.ToString().ToUpper(Türk) == "I" || e.KeyChar.ToString().ToUpper(Türk) == "İ" || e.KeyChar.ToString().ToUpper() == "Ğ" || e.KeyChar.ToString().ToUpper() == "Ö" || e.KeyChar.ToString().ToUpper() == "Ş" || e.KeyChar.ToString().ToUpper() == "Ü"))
            {
                e.Handled = true;
            }
            else
                e.KeyChar =Convert .ToChar ( e.KeyChar.ToString().ToUpper());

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

        private void butSil_Click(object sender, EventArgs e)
        {
            int i = dgv.SelectedCells[0].RowIndex;
            string Mesaj = "";
            Mesaj = "Okul No :" + dgv.Rows[i].Cells["Okul No"].Value.ToString() + "\n";
            Mesaj += "Sınıf   :" + dgv.Rows[i].Cells["Sınıf"].Value + "\n";
            Mesaj += "Şube    :" + dgv.Rows[i].Cells["Şube"].Value + "\n";
            Mesaj += "Adı     :" + dgv.Rows[i].Cells["Adı"].Value + "\n";
            Mesaj += "Soyadı  :" + dgv.Rows[i].Cells["Soyadı"].Value + "\n\n";

            Mesaj += "Yukarıdaki öğrencinin kaydı silinecek.";
            DialogResult Seçim = MessageBox.Show(Mesaj, "Öğrenci Kaydı Siliniyor", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (Seçim == DialogResult.OK)
            {
                SqlCommand Komut = new SqlCommand("DELETE FROM Öğrenciler WHERE [Okul No]=" + dgv.Rows[i].Cells["Okul No"].Value.ToString(), Form1.Bağlantı);
                Form1.Bağlantı.Open();
                Komut.ExecuteNonQuery();
                Komut = new SqlCommand("DELETE FROM Çıkış WHERE [Okul No]=" + dgv.Rows[i].Cells["Okul No"].Value.ToString(), Form1.Bağlantı);
                Komut.ExecuteNonQuery();
                Komut = new SqlCommand("DELETE FROM Giriş WHERE [Okul No]=" + dgv.Rows[i].Cells["Okul No"].Value.ToString(), Form1.Bağlantı);
                Komut.ExecuteNonQuery();
                Form1.Bağlantı.Close();
                dgvyiYenile();
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (txtAra.Text == "")
                dgvyiYenile();
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                Form1.Bağlantı.Open();
                if (cmbAramaKriterleri.Text == "Okul No")
                {
                    int A;
                    if (int.TryParse(txtAra.Text, out A))
                        Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler WHERE [Okul No]=" + txtAra.Text + " ORDER BY [Okul No] ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }
                else if (cmbAramaKriterleri.Text == "Sınıf")
                {
                    int A;
                    if (int.TryParse(txtAra.Text, out A))
                        Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler WHERE Sınıf='" + txtAra.Text + "' ORDER BY [Okul No] ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }
                else if (cmbAramaKriterleri.Text == "Şube")
                    Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler WHERE Şube='" + txtAra.Text + "' ORDER BY [Okul No] ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Adı")
                    Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler WHERE Adı LIKE '" + txtAra.Text + "%' ORDER BY [Okul No] ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Soyadı")
                    Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler WHERE Soyadı LIKE '" + txtAra.Text + "%' ORDER BY [Okul No] ASC", Form1.Bağlantı);
                SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgv.DataSource = Tablo;
                dgv.Columns["Okul No"].Width = 60;
                dgv.Columns["Sınıf"].Width = 40;
                dgv.Columns["Şube"].Width = 40;
                dgv.Columns["Adı"].Width = 260;
                dgv.Columns["Soyadı"].Width = 200;

                lblToplamÖğrenciSayısı.Text = Tablo.Rows.Count.ToString();
                dgvyiRenklendir();
            }
        }

        private void cmbAramaKriterleri_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbAramaKriterleri .SelectedIndex )
            {
                case 0:
                case 1:
                case 2:
                    panel1.Visible = false;
                    txtAra.Enabled = true;
                    break;
                case 3:
                    panel1.Visible = true;
                    txtAra.Enabled = false;
                    break;
                default:
                    panel1.Visible = false;
                    txtAra.Enabled = true;
                    break;
            }

            txtAra.Focus();
        }

        private void SınıfŞubeOrtakArama()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand();
            if (txtAKSınıf.Text != "" && txtAKŞube.Text != "")
                Komut = new SqlCommand("SELECT [Okul No],Sınıf,Şube,Adı,Soyadı FROM Öğrenciler WHERE Şube='" + txtAKŞube.Text + "' AND Sınıf='" + txtAKSınıf.Text + "' ORDER BY [Okul No] ASC", Form1.Bağlantı);
            else
                return;

            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgv.DataSource = Tablo;
            dgv.Columns["Okul No"].Width = 60;
            dgv.Columns["Sınıf"].Width = 40;
            dgv.Columns["Şube"].Width = 40;
            dgv.Columns["Adı"].Width = 260;
            dgv.Columns["Soyadı"].Width = 200;

            lblToplamÖğrenciSayısı.Text = Tablo.Rows.Count.ToString();
            dgvyiRenklendir();

        }

        private void txtAKSınıf_TextChanged(object sender, EventArgs e)
        {
            SınıfŞubeOrtakArama();
        }

        private void txtAKŞube_TextChanged(object sender, EventArgs e)
        {
            SınıfŞubeOrtakArama();
        }

        private void txtAKSınıf_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }
            else
                if (txtSınıf.SelectionStart == 0 && e.KeyChar.ToString() == "0")
                            e.Handled = true;

        }

        private void txtAKŞube_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool A = Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('A') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('Z');
            bool B = Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('a') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('z');

            if (!(A || B || e.KeyChar == Convert.ToChar(8) || e.KeyChar.ToString().ToUpper() == "Ç" || e.KeyChar.ToString().ToUpper(Türk) == "I" || e.KeyChar.ToString().ToUpper(Türk) == "İ" || e.KeyChar.ToString().ToUpper() == "Ğ" || e.KeyChar.ToString().ToUpper() == "Ö" || e.KeyChar.ToString().ToUpper() == "Ş" || e.KeyChar.ToString().ToUpper() == "Ü"))
            {
                e.Handled = true;
            }
            else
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

        private void dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvyiRenklendir();
        }

        public static bool  HepsiHarf(string Metin)
        {
            foreach (char S in Metin)
            {
                bool A = Convert.ToInt32(S) >= Convert.ToInt32('A') && Convert.ToInt32(S) <= Convert.ToInt32('Z');
                bool B = Convert.ToInt32(S) >= Convert.ToInt32('a') && Convert.ToInt32(S) <= Convert.ToInt32('z');

                if (!(A || B || S == Convert.ToChar(8) || S.ToString().ToUpper() == "Ç" || S.ToString().ToUpper() == "I" || S.ToString().ToUpper() == "İ" || S.ToString().ToUpper() == "Ğ" || S.ToString().ToUpper() == "Ö" || S.ToString().ToUpper() == "Ş" || S.ToString().ToUpper() == "Ü"))
                    return false;
            }
            return true;
        }

        private void tümÖğrencileriSilToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DialogResult Seçim = MessageBox.Show("Tüm öğrencileri silmek istediğinizden emin misiniz?", "Tüm Öğrenciler Siliniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if(Seçim == DialogResult.Yes)
            {
                SqlCommand Komut = new SqlCommand("DELETE FROM Öğrenciler", Form1.Bağlantı);
                Form1.Bağlantı.Open();
                Komut.ExecuteNonQuery();
                Form1.Bağlantı.Close();
                dgvyiYenile();
            }

        }
    }
}
