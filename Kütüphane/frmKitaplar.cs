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
    public partial class frmKitaplar : Form
    {
        public string ÖncekiBarkodNo;
        public frmKitaplar()
        {
            InitializeComponent();
        }

        private void frmKitaplar_Load(object sender, EventArgs e)
        {
            dgvyiYenile();
            cmbAramaKriterleri.SelectedIndex = 0;
            SqlCommand Komut = new SqlCommand("SELECT COUNT([Barkod No]) FROM Kitaplar", Form1.Bağlantı);
            Form1.Bağlantı.Open();
            int KitapSayısı = int.Parse(Komut.ExecuteScalar().ToString());
            Form1.Bağlantı.Close();
            if (KitapSayısı == 0)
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
                txtBarkoNo.Enabled = true;
                txtAdı.Enabled = true;
                txtYazarı.Enabled = true;
                cmbTürü.Enabled = true;
                cmbYayınEvi.Enabled = true;
                txtSayfaSayısı.Enabled = true;
                rtxtAçıklama.Enabled = true;
                txtBarkoNo.Clear();
                txtAdı.Clear();
                txtYazarı.Clear();
                cmbTürü.Text = "";
                cmbYayınEvi.Text = "";
                txtSayfaSayısı.Clear();
                rtxtAçıklama.Clear();
                txtBarkoNo.Focus();
            }
            TürleriVeYayınEvleriniComboyaAktar();
        }

        public void dgvyiYenile()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar ORDER BY Adı ASC", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            dgv.DataSource = Tablo;

            dgv.Columns["Durum"].Width = 50;

            dgv.Columns["Adı"].Width = 240;
            dgv.Columns["Yazarı"].Width = 200;
            dgv.Columns["Türü"].Width = 200;
            dgv.Columns["Açıklama"].Width = 500;
            dgv.Columns["Kullanıcı Adı"].Width = 200;

            lblToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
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

        public void TürleriVeYayınEvleriniComboyaAktar()
        {
            DataTable Tablo = new DataTable();
            SqlCommand Komut = new SqlCommand("SELECT Türü,[Yayın Evi] FROM Kitaplar", Form1.Bağlantı);
            SqlDataAdapter Adaptör = new SqlDataAdapter(Komut);
            Form1.Bağlantı.Open();
            Adaptör.Fill(Tablo);
            Form1.Bağlantı.Close();
            foreach (DataRow Satır in Tablo.Rows)
            {
                if ( CombodaVar (Satır["Türü"].ToString(),cmbTürü)==-1)
                    cmbTürü.Items.Add(Satır["Türü"].ToString());
                if (  CombodaVar (Satır["Yayın Evi"].ToString(),cmbYayınEvi ) == -1)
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
                txtBarkoNo.Clear();
                txtAdı.Clear();
                txtYazarı.Clear();
                cmbTürü.Text = "";
                cmbYayınEvi.Text = "";
                txtSayfaSayısı.Clear();
                rtxtAçıklama.Clear();

                txtBarkoNo.Enabled = false;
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
                txtBarkoNo.Text = dgv.Rows[i].Cells["Barkod No"].Value.ToString().Trim();
                txtAdı.Text = dgv.Rows[i].Cells["Adı"].Value.ToString().Trim();
                txtYazarı.Text = dgv.Rows[i].Cells["Yazarı"].Value.ToString().Trim();
                cmbTürü.Text = dgv.Rows[i].Cells["Türü"].Value.ToString().Trim();
                cmbYayınEvi.Text = dgv.Rows[i].Cells["Yayın Evi"].Value.ToString().Trim();
                txtSayfaSayısı.Text = dgv.Rows[i].Cells["Sayfa Sayısı"].Value.ToString().Trim();
                rtxtAçıklama.Text = dgv.Rows[i].Cells["Açıklama"].Value.ToString();

                txtBarkoNo.Enabled = false;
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

            txtBarkoNo.Enabled = true;
            txtAdı.Enabled = true;
            txtYazarı.Enabled = true;
            cmbTürü.Enabled = true;
            cmbYayınEvi.Enabled = true;
            txtSayfaSayısı.Enabled = true;
            rtxtAçıklama.Enabled = true;

            txtBarkoNo.Clear();
            txtAdı.Clear();
            txtYazarı.Clear();
            cmbTürü.Text = "";
            cmbYayınEvi.Text = "";
            txtSayfaSayısı.Clear();
            rtxtAçıklama.Clear();
            frmAna.KayıtDurumu = frmAna.nKayıtDurumu.Ekle;
            txtBarkoNo.Focus();

        }

        private void butKaydet_Click(object sender, EventArgs e)
        {
            if (txtBarkoNo.Text == "")
            {
                MessageBox.Show("'Barkod No' alanı boş geçilemez.");
                return;
            }
            else
            {
                if (frmAna.HepsiRakam(txtBarkoNo.Text) == false)
                {
                    MessageBox.Show("'Barkod No' rakamlardan oluşmalıdır.");
                    return;    
                }
            }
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
            if (txtSayfaSayısı .Text !="")
            {
                int A;
                if (!(int.TryParse(txtSayfaSayısı .Text ,out A)))
                {
                    MessageBox.Show("'Sayfa Sayısı' sayı olmalıdır.");
                    return;
                }

            }

            if (frmAna . KayıtDurumu ==frmAna.nKayıtDurumu.Ekle)
            {
                SqlCommand Komut = new SqlCommand("SELECT COUNT([Barkod No]) FROM Kitaplar WHERE [Barkod No]='" + txtBarkoNo.Text + "'", Form1.Bağlantı);
                Form1.Bağlantı.Open();
                int KitapSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                Form1.Bağlantı.Close();
                if (KitapSayısı > 0)
                {
                    MessageBox.Show("Bu 'Barkod No' zaten kayıtlı.");
                    txtBarkoNo.Focus();
                    return;
                }
                string Durum = "0";
                int SayfaSayısı;
                if (txtSayfaSayısı.Text == "")
                    SayfaSayısı = 0;
                else
                    SayfaSayısı = int.Parse(txtSayfaSayısı.Text);
                Komut = new SqlCommand("INSERT INTO Kitaplar ([Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],Durum,Açıklama,[Kullanıcı Adı]) VALUES (@BarkodNo, @Adı, @Yazarı, @Türü, @YayınEvi, @SayfaSayısı, @Durum, @Açıklama, @KullanıcıAdı)", Form1.Bağlantı);

                Komut.Parameters.AddWithValue("@BarkodNo", txtBarkoNo.Text);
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
                SqlCommand Komut;

                if (ÖncekiBarkodNo != txtBarkoNo.Text)
                {
                    Komut = new SqlCommand("SELECT COUNT([Barkod No]) FROM Kitaplar WHERE [Barkod No]='" + txtBarkoNo.Text + "'", Form1.Bağlantı);
                    Form1.Bağlantı.Open();
                    int KitapSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                    if (KitapSayısı > 0)
                    {
                        MessageBox.Show("Bu 'Barkod No' zaten kayıtlı.");
                        txtBarkoNo.Focus();
                        return;
                    }
                    Komut = new SqlCommand("UPDATE Çıkış SET [Barkod No]='" + txtBarkoNo.Text + "' WHERE [Barkod No]='" + ÖncekiBarkodNo + "'", Form1.Bağlantı);
                    Komut.ExecuteNonQuery();
                    Komut = new SqlCommand("UPDATE Giriş SET [Barkod No]='" + txtBarkoNo.Text + "' WHERE [Barkod No]='" + ÖncekiBarkodNo + "'", Form1.Bağlantı);
                    Komut.ExecuteNonQuery();

                    Komut = new SqlCommand("UPDATE Öğrenciler SET [Barkod No]='" + txtBarkoNo.Text + "' WHERE [Barkod No]='" + ÖncekiBarkodNo + "'", Form1.Bağlantı);
                    Komut.ExecuteNonQuery();

                    Form1.Bağlantı.Close();


                }
                Komut = new SqlCommand("UPDATE Kitaplar SET [Barkod No]=@BarkodNo, Adı=@Adı, Yazarı = @Yazarı, Türü = @Türü, [Yayın Evi] = @YayınEvi, [Sayfa Sayısı] = @SayfaSayısı, Açıklama = @Açıklama WHERE[Barkod No] = '" + ÖncekiBarkodNo + "'", Form1.Bağlantı);

                Komut.Parameters.AddWithValue("@BarkodNo", txtBarkoNo.Text);
                Komut.Parameters.AddWithValue("@Adı", txtAdı.Text.Trim());
                Komut.Parameters.AddWithValue("@Yazarı", txtYazarı.Text.Trim());
                Komut.Parameters.AddWithValue("@Türü", cmbTürü.Text.Trim());
                Komut.Parameters.AddWithValue("@YayınEvi", cmbYayınEvi.Text.Trim());
                Komut.Parameters.AddWithValue("@SayfaSayısı", int.Parse(txtSayfaSayısı.Text));
                Komut.Parameters.AddWithValue("@Açıklama", rtxtAçıklama.Text);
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

        private void txtBarkoNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((Convert.ToInt32(e.KeyChar) >= Convert.ToInt32('0') && Convert.ToInt32(e.KeyChar) <= Convert.ToInt32('9')) || e.KeyChar.ToString() == Convert.ToChar(8).ToString() || e.KeyChar.ToString() == Convert.ToChar(13).ToString()))
            {
                e.Handled = true;
            }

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

        private void butDüzelt_Click(object sender, EventArgs e)
        {
            txtBarkoNo.Enabled = true;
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
            ÖncekiBarkodNo = txtBarkoNo.Text;
            txtBarkoNo.Focus();

        }

        private void butSil_Click(object sender, EventArgs e)
        {
            int i = dgv.SelectedCells[0].RowIndex;
            string Mesaj = "Barkod No       :  " + dgv.Rows[i].Cells["Barkod No"].Value + "\n";
            Mesaj += "Adı                    :  " + dgv.Rows[i].Cells["Adı"].Value + "\n";
            Mesaj += "Yazarı                :  " + dgv.Rows[i].Cells["Yazarı"].Value + "\n";
            Mesaj += "Türü                  :  " + dgv.Rows[i].Cells["Türü"].Value + "\n";
            Mesaj += "Yayın Evi           :  " + dgv.Rows[i].Cells["Yayın Evi"].Value + "\n";
            Mesaj += "Sayfa Sayı         :  " + dgv.Rows[i].Cells["Sayfa Sayısı"].Value.ToString() + "\n\n";
            Mesaj += "Yukarıdaki kitap silinecek.";

            DialogResult Seçim = MessageBox.Show(Mesaj, "Kitap Kaydı Siliniyor", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (Seçim == DialogResult.OK)
            {
                SqlCommand Komut = new SqlCommand("DELETE FROM Kitaplar WHERE [Barkod No]='" + dgv.Rows[i].Cells["Barkod No"].Value + "'", Form1.Bağlantı);
                Form1.Bağlantı.Open();
                Komut.ExecuteNonQuery();

                Komut = new SqlCommand("DELETE FROM Çıkış WHERE [Barkod No]='" + dgv.Rows[i].Cells["Barkod No"].Value + "'", Form1.Bağlantı);
                Komut.ExecuteNonQuery();

                Komut = new SqlCommand("DELETE FROM Giriş WHERE [Barkod No]='" + dgv.Rows[i].Cells["Barkod No"].Value + "'", Form1.Bağlantı);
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
                if (cmbAramaKriterleri.Text == "Barkod No")
                    Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE [Barkod No] LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Durum")
                    Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE Durum LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Adı")
                    Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE Adı LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Yazarı")
                    Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE Yazarı LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Türü")
                    Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE Türü LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text == "Yayın Evi")
                    Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE [Yayın Evi] LIKE '" + txtAra.Text + "%' ORDER BY Adı ASC", Form1.Bağlantı);
                else if (cmbAramaKriterleri.Text =="Sayfa Sayısı")
                {
                    int A;
                    if (int.TryParse(txtAra.Text, out A))
                        Komut = new SqlCommand("SELECT Durum,[Barkod No],Adı,Yazarı,Türü,[Yayın Evi],[Sayfa Sayısı],[Kullanıcı Adı],Açıklama FROM Kitaplar WHERE [Sayfa Sayısı]=" + txtAra.Text + " ORDER BY Adı ASC", Form1.Bağlantı);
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

                dgv.Columns["Durum"].Width = 50;
                dgv.Columns["Adı"].Width = 240;
                dgv.Columns["Yazarı"].Width = 200;
                dgv.Columns["Türü"].Width = 200;
                dgv.Columns["Açıklama"].Width = 500;
                dgv.Columns["Kullanıcı Adı"].Width = 200;

                lblToplamKitapSayısı.Text = Tablo.Rows.Count.ToString();
                dgvyiRenklendir();

            }
        }

        private void cmbAramaKriterleri_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtAra.Focus();
        }

        private void aBCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtAdı.Text = txtAdı.Text.ToUpper();
        }

        private void abcToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            txtAdı.Text =frmKitapKaydet.İlkiBüyük(txtAdı.Text);
        }

        private void abcToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            txtAdı.Text = txtAdı.Text.ToLower();
        }

        private void aBCToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            txtYazarı.Text = txtYazarı.Text.ToUpper();
        }

        private void abcToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            txtYazarı.Text = frmKitapKaydet.İlkiBüyük(txtYazarı.Text);
        }

        private void abcToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            txtYazarı.Text = txtYazarı.Text.ToLower();
        }

        private void aBCToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            cmbTürü.Text = cmbTürü.Text.ToUpper();
        }

        private void abcToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            cmbTürü.Text = frmKitapKaydet.İlkiBüyük(cmbTürü.Text);
        }

        private void abcToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            cmbTürü.Text = cmbTürü.Text.ToLower();
        }

        private void aBCToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            cmbYayınEvi.Text = cmbYayınEvi.Text.ToUpper();
        }

        private void abcToolStripMenuItem10_Click(object sender, EventArgs e)
        {
            cmbYayınEvi.Text = frmKitapKaydet.İlkiBüyük(cmbYayınEvi.Text);
        }

        private void abcToolStripMenuItem11_Click(object sender, EventArgs e)
        {
            cmbYayınEvi.Text = cmbYayınEvi.Text.ToLower();
        }
    }
}
