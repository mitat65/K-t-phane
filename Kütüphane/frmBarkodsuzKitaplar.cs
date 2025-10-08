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
    public partial class frmBarkodsuzKitaplar : Form
    {
        public frmBarkodsuzKitaplar()
        {
            InitializeComponent();
        }

        private void frmBarkodsuzKitaplar_Load(object sender, EventArgs e)
        {
            dgvyiYenile();
            SqlCommand Komut = new SqlCommand("SELECT COUNT([Kayıt No]) FROM BarkodsuzKitaplar", Form1.Bağlantı);
            Form1.Bağlantı.Open();
            int TK = int.Parse(Komut.ExecuteScalar().ToString());
            Form1.Bağlantı.Close();
            if (TK == 0)
            {
                frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Ekle;
                butEkle.Enabled = false;
                butKaydet.Enabled = true;
                butDüzelt.Enabled = false;
                butSil.Enabled = false;
                butSil.Image = lblSolukSil.Image;
                butEkle.Image = lblSolukEkle.Image;
                butKaydet.Image = lblKaydet.Image;
                butDüzelt.Image = lblSolukDüzelt.Image;
                txtAdı.Enabled = true;
                txtYazarı.Enabled = true;
                cmbTürü.Enabled = true;
                cmbYayınEvi.Enabled = true;
                txtSayfaSayısı.Enabled = true;
                rtxtAçıklama.Enabled = true;
                txtAdı.Clear();
                txtYazarı.Clear();
                cmbTürü.Text = "";
                cmbYayınEvi.Text = "";
                txtSayfaSayısı.Clear();
                rtxtAçıklama.Clear();

            }
            TürleriVeYayınEvleriniComboyaAktar();
            cmbAramaKriterleri.SelectedIndex = 1;
        }
        public void dgvyiYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT [Kayıt No],Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgv.DataSource = Tablo;


            dgv.Columns["Kayıt No"].Visible = false;

            lblToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
            dgvyiRenklendir();

        }
        public void dgvyiRenklendir()
        {
            Color nColor = Color.FromArgb(255, 221, 232, 242);
            bool Beyaz = true;
            for (int i = 0; i < dgv.RowCount; i++)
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

        public void TürleriVeYayınEvleriniComboyaAktar()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Türü,[Yayın Evi] FROM Kitaplar", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            foreach (DataRow Satır in Tablo.Rows)
            {
                if (CombodaVar(Satır["Türü"].ToString(), cmbTürü) == -1)
                    cmbTürü.Items.Add(Satır["Türü"].ToString());
                if (CombodaVar(Satır["Yayın Evi"].ToString(), cmbYayınEvi) == -1)
                    cmbYayınEvi.Items.Add(Satır["Yayın Evi"].ToString());
            }
            Tablo = new DataTable();
            Komut = new SqlCommand("SELECT Türü,[Yayın Evi] FROM BarkodsuzKitaplar", Form1.Bağlantı);
            Adaptör = new SqlDataAdapter(Komut);
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            foreach (DataRow Satır in Tablo.Rows)
            {
                if (CombodaVar(Satır["Türü"].ToString(), cmbTürü) == -1)
                    cmbTürü.Items.Add(Satır["Türü"].ToString());
                if (CombodaVar(Satır["Yayın Evi"].ToString(), cmbYayınEvi) == -1)
                    cmbYayınEvi.Items.Add(Satır["Yayın Evi"].ToString());
            }

        }

        public static int CombodaVar(string A, ComboBox cmb)
        {
            int index = 0;
            foreach (string st in cmb.Items)
            {
                if (st == A)
                {
                    return index;
                }
                else
                    index++;
            }
            return -1;
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedCells.Count == 0)
            {
                txtAdı.Clear();
                txtYazarı.Clear();
                cmbTürü.Text = "";
                cmbYayınEvi.Text = "";
                txtSayfaSayısı.Clear();
                rtxtAçıklama.Clear();

                txtAdı.Enabled = false;
                txtYazarı.Enabled = false;
                cmbTürü.Enabled = false;
                cmbYayınEvi.Enabled = false;
                txtSayfaSayısı.Enabled = false;
                rtxtAçıklama.Enabled = false;

                butEkle.Enabled = true;
                butKaydet.Enabled = false;
                butDüzelt.Enabled = false;
                butSil.Enabled = false;
                butSil.Image = lblSolukSil.Image;
                butEkle.Image = lblEkle.Image;
                butKaydet.Image = lblSolukKaydet.Image;
                butDüzelt.Image = lblSolukDüzelt.Image;

            }
            else
            {
                int i = dgv.SelectedCells[0].RowIndex;
                txtAdı.Text = dgv.Rows[i].Cells["Adı"].Value.ToString().Trim();
                txtYazarı.Text = dgv.Rows[i].Cells["Yazarı"].Value.ToString().Trim();
                cmbTürü.Text = dgv.Rows[i].Cells["Türü"].Value.ToString().Trim();
                cmbYayınEvi.Text = dgv.Rows[i].Cells["Yayın Evi"].Value.ToString().Trim();
                txtSayfaSayısı.Text = dgv.Rows[i].Cells["Sayfa Sayısı"].Value.ToString().Trim();
                rtxtAçıklama.Text = dgv.Rows[i].Cells["Açıklama"].Value.ToString();

                txtAdı.Enabled = false;
                txtYazarı.Enabled = false;
                cmbTürü.Enabled = false;
                cmbYayınEvi.Enabled = false;
                txtSayfaSayısı.Enabled = false;
                rtxtAçıklama.Enabled = false;

                butEkle.Enabled = true;
                butKaydet.Enabled = false;
                butDüzelt.Enabled = true;
                butSil.Enabled = true;
                butSil.Image = lblSil.Image;

                butEkle.Image = lblEkle.Image;
                butKaydet.Image = lblSolukKaydet.Image;
                butDüzelt.Image = lblDüzelt.Image;

            }

        }

        private void butEkle_Click(object sender, EventArgs e)
        {
            butEkle.Enabled = false;
            butKaydet.Enabled = true;
            butDüzelt.Enabled = false;
            butSil.Enabled = false;
            butSil.Image = lblSolukSil.Image;
            butEkle.Image = lblSolukEkle.Image;
            butKaydet.Image = lblKaydet.Image;
            butDüzelt.Image = lblSolukDüzelt.Image;

            txtAdı.Enabled = true;
            txtYazarı.Enabled = true;
            cmbTürü.Enabled = true;
            cmbYayınEvi.Enabled = true;
            txtSayfaSayısı.Enabled = true;
            rtxtAçıklama.Enabled = true;

            txtAdı.Clear();
            txtYazarı.Clear();
            cmbTürü.Text = "";
            cmbYayınEvi.Text = "";
            txtSayfaSayısı.Clear();
            rtxtAçıklama.Clear();
            frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Ekle;
            txtAdı.Focus();
        }

        private void butDüzelt_Click(object sender, EventArgs e)
        {
            txtAdı.Enabled = true;
            txtYazarı.Enabled = true;
            cmbTürü.Enabled = true;
            cmbYayınEvi.Enabled = true;
            txtSayfaSayısı.Enabled = true;
            rtxtAçıklama.Enabled = true;

            butEkle.Enabled = false;
            butKaydet.Enabled = true;
            butDüzelt.Enabled = false;
            butSil.Enabled = false;
            butSil.Image = lblSolukSil.Image;

            butEkle.Image = lblSolukEkle.Image;
            butKaydet.Image = lblKaydet.Image;
            butDüzelt.Image = lblSolukDüzelt.Image;
            frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Düzelt;

        }

        private void butSil_Click(object sender, EventArgs e)
        {
            int i = dgv.SelectedCells[0].RowIndex;
            string Mesaj = "Adı                    :  " + dgv.Rows[i].Cells["Adı"].Value + "\n";
            Mesaj += "Yazarı                :  " + dgv.Rows[i].Cells["Yazarı"].Value + "\n";
            Mesaj += "Türü                  :  " + dgv.Rows[i].Cells["Türü"].Value + "\n";
            Mesaj += "Yayın Evi           :  " + dgv.Rows[i].Cells["Yayın Evi"].Value + "\n";
            Mesaj += "Sayfa Sayı         :  " + dgv.Rows[i].Cells["Sayfa Sayısı"].Value.ToString() + "\n\n";
            Mesaj += "Yukarıdaki kitap silinecek.";
            int KayıtNo = int.Parse(dgv.Rows[i].Cells["Kayıt No"].Value.ToString());
            DialogResult Seçim = MessageBox.Show(Mesaj, "Kitap Kaydı Siliniyor", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (Seçim == DialogResult.OK)
            {
                SqlCommand Komut = new SqlCommand("DELETE FROM BarkodsuzKitaplar WHERE [Kayıt No]=" + KayıtNo.ToString(), Form1.Bağlantı);
                Form1.Bağlantı.Open();
                Komut.ExecuteNonQuery();

                Komut = new SqlCommand("DELETE FROM Çıkış WHERE [Kayıt No]=" + KayıtNo.ToString(), Form1.Bağlantı);
                Komut.ExecuteNonQuery();

                Komut = new SqlCommand("DELETE FROM Giriş WHERE [Kayıt No]=" + KayıtNo.ToString(), Form1.Bağlantı);
                Komut.ExecuteNonQuery();

                Komut = new SqlCommand("UPDATE Öğrenciler SET [Kayıt No]=0 WHERE [Kayıt No]=@KayıtNo", Form1.Bağlantı);
                Komut.Parameters.AddWithValue("@KayıtNo", KayıtNo);
                Komut.ExecuteNonQuery();

                Form1.Bağlantı.Close();

                dgvyiYenile();
            }

        }

        private void butKaydet_Click(object sender, EventArgs e)
        {

            if (txtAdı.Text.Trim() == "")
            {
                MessageBox.Show("'Adı' alanı boş geçilemez.");
                return;
            }
            if (txtYazarı.Text.Trim() == "")
            {
                MessageBox.Show("'Yazarı' alanı boş geçilemez.");
                return;
            }
            if(txtSayfaSayısı.Text  != "")
            {
                int A;
                if (!(int.TryParse(txtSayfaSayısı.Text, out A)))
                {
                    MessageBox.Show("'Sayfa Sayısı' sayı olmalıdır.");
                    return;
                }

            }


            SqlCommand Komut;

            if (frmAna.KayıtDurumu == frmAna.nKayıtDurumu.Ekle)
            {
                Komut = new SqlCommand("SELECT COUNT([Adı]) FROM BarkodsuzKitaplar WHERE Adı='" + txtAdı.Text.Trim() + "'", Form1.Bağlantı);
                Form1.Bağlantı.Open();
                int KitapSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                Form1.Bağlantı.Close();
                if (KitapSayısı > 0)
                {
                    DialogResult Seçim = MessageBox.Show("Bu 'Kitabın Adı' zaten kayıtlı.\n" + "Yind de kaydedilsin mi?", "Kayıt Zaten Var", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (Seçim == DialogResult.No)
                    {
                        txtAdı.Focus();
                        return;
                    }


                }
                string Durum = "0";
                int SayfaSayısı;
                if (txtSayfaSayısı.Text == "")
                    SayfaSayısı = 0;
                else
                    SayfaSayısı = int.Parse(txtSayfaSayısı.Text);
                Komut = new SqlCommand("INSERT INTO BarkodsuzKitaplar (Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],Durum,Açıklama,[Kullanıcı Adı]) VALUES (@Adı, @Yazarı, @Türü, @YayınEvi, @SayfaSayısı, @Durum, @Açıklama, @KullanıcıAdı)", Form1.Bağlantı);

                Komut.Parameters.AddWithValue("@Adı", txtAdı.Text.Trim());
                Komut.Parameters.AddWithValue("@Yazarı", txtYazarı.Text.Trim());
                Komut.Parameters.AddWithValue("@Türü", cmbTürü.Text.Trim());
                Komut.Parameters.AddWithValue("@YayınEvi", cmbYayınEvi.Text.Trim());
                Komut.Parameters.AddWithValue("@SayfaSayısı", SayfaSayısı);
                Komut.Parameters.AddWithValue("@Durum", Durum);
                Komut.Parameters.AddWithValue("@Açıklama", rtxtAçıklama.Text);
                Komut.Parameters.AddWithValue("@KullanıcıAdı", Form1.Kullanıcı.KullanıcıAdı);

                Form1.Bağlantı.Open();
                Komut.ExecuteNonQuery();
                Form1.Bağlantı.Close();
                TürleriVeYayınEvleriniComboyaAktar();
                dgvyiYenile();

            }
            else
            {
                int KayıtNo = int.Parse(dgv.CurrentRow.Cells["Kayıt No"].Value.ToString());
                Komut = new SqlCommand("UPDATE BarkodsuzKitaplar SET  Adı=@Adı, Yazarı = @Yazarı, Türü = @Türü, [Yayın Evi] = @YayınEvi, [Sayfa Sayısı] = @SayfaSayısı, Açıklama = @Açıklama WHERE [Kayıt No] =@KayıtNo ", Form1.Bağlantı);

                Komut.Parameters.AddWithValue("@Adı", txtAdı.Text.Trim());
                Komut.Parameters.AddWithValue("@Yazarı", txtYazarı.Text.Trim());
                Komut.Parameters.AddWithValue("@Türü", cmbTürü.Text.Trim());
                Komut.Parameters.AddWithValue("@YayınEvi", cmbYayınEvi.Text.Trim());
                Komut.Parameters.AddWithValue("@SayfaSayısı", int.Parse(txtSayfaSayısı.Text));
                Komut.Parameters.AddWithValue("@Açıklama", rtxtAçıklama.Text);
                Komut.Parameters.AddWithValue("@KayıtNo", KayıtNo);
                Form1.Bağlantı.Open();
                Komut.ExecuteNonQuery();
                Form1.Bağlantı.Close();
                TürleriVeYayınEvleriniComboyaAktar();
                dgvyiYenile();

            }
        }

        private void txtAdı_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtAdı.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (txtAdı.SelectionStart > 1 && txtAdı.Text[txtAdı.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void txtYazarı_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtYazarı.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (txtYazarı.SelectionStart > 1 && txtYazarı.Text[txtYazarı.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void cmbTürü_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbTürü.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (cmbTürü.SelectionStart > 1 && cmbTürü.Text[cmbTürü.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void cmbYayınEvi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbYayınEvi.SelectionStart == 0)
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());
            else if (cmbYayınEvi.SelectionStart > 1 && cmbYayınEvi.Text[cmbYayınEvi.SelectionStart - 1].ToString() == " ")
                e.KeyChar = Convert.ToChar(e.KeyChar.ToString().ToUpper());

        }

        private void txtSayfaSayısı_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }

        }

        private void dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvyiRenklendir();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (txtAra.Text == "")
                dgvyiYenile();
            else
            {
                DataTable Tablo = new DataTable();
                SqlCommand Komut = new SqlCommand();
                if (cmbAramaKriterleri.Text == "Durum")
                    Komut = new SqlCommand("SELECT [Kayıt No],  Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar WHERE Durum LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Adı")
                    Komut = new SqlCommand("SELECT [Kayıt No], Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar WHERE Adı LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT [Kayıt No], Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar WHERE Yazarı LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Türü")
                    Komut = new SqlCommand("SELECT [Kayıt No], Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar WHERE Türü LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT [Kayıt No], Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar WHERE [Yayın Evi] LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtAra.Text, out A))
                        Komut = new SqlCommand("SELECT [Kayıt No], Durum,Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM BarkodsuzKitaplar WHERE [Sayfa Sayısı]=" + txtAra.Text + " ORDER BY Adı ASC", Form1.Bağlantı);
                    else
                    {
                        Form1.Bağlantı.Close();
                        return;
                    }
                }

                SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
                Form1.Bağlantı.Open();
                Adaptör.Fill(Tablo);
                Form1.Bağlantı.Close();
                dgv.DataSource = Tablo;
                dgv.Columns["Kayıt No"].Visible = false;

                lblToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
                dgvyiRenklendir();

            }

        }
    }
}

