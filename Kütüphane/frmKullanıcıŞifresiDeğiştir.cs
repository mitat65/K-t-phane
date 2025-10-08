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
    public partial class frmKullanıcıŞifresiDeğiştir : Form
    {
        public frmKullanıcıŞifresiDeğiştir()
        {
            InitializeComponent();
        }

        private void frmKullanıcıŞifresiDeğiştir_Load(object sender, EventArgs e)
        {
            txtŞifre.PasswordChar = Convert.ToChar(108);
            txtYeniŞifre.PasswordChar = Convert.ToChar(108);
            txtTekrarYeniŞifre.PasswordChar = Convert.ToChar(108);
            txtŞifre.Clear();
            txtYeniKullanıcıAdı.Clear();
            txtYeniŞifre.Clear();
            txtTekrarYeniŞifre.Clear();
            grpKullanıcıAdı.Enabled = false;
            grpKullanıcıŞifresi.Enabled = false;
            txtŞifre.Enabled = true;
            txtŞifre.Focus();

        }

        private void txtŞifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString () == Convert .ToChar(13).ToString())
            {
                if (txtŞifre.Text != Form1.Kullanıcı.Şifre)
                    MessageBox.Show("Şifre yanlış.");
                else
                {
                    grpKullanıcıAdı.Enabled = true;
                    grpKullanıcıŞifresi.Enabled = true;
                    txtŞifre.Enabled = false;
                }
            }
        }

        private void butKullanıcıAdıKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand Komut;
            if (txtYeniKullanıcıAdı.Text.ToUpper() == "YÖNETİCİ")
            {
                MessageBox.Show("'Kullanıcı Adı' 'Yönetici' olamaz.");
                txtYeniKullanıcıAdı.Focus();
            }
            else
            {
                if (txtYeniKullanıcıAdı.Text == "")
                {
                    MessageBox.Show("'Yeni Kullanıcı Adı'nı girmediniz.");
                    txtYeniKullanıcıAdı.Focus();
                }
                else
                {
                    if (txtYeniKullanıcıAdı.Text == Form1.Kullanıcı.KullanıcıAdı)
                    {
                        MessageBox.Show("Kullanıcı Adı'nı değiştirmediniz.");
                        txtYeniKullanıcıAdı.Focus();
                    }
                    else
                    {
                        if (txtYeniKullanıcıAdı.Text.ToUpper() != Form1.Kullanıcı.KullanıcıAdı.ToUpper())
                        {
                            Komut = new SqlCommand("SELECT COUNT([Kullanıcı Adı]) FROM Kullanıcılar WHERE CAST([Kullanıcı Adı] AS BINARY) = CAST('" + txtYeniKullanıcıAdı.Text + "' AS BINARY)", Form1.Bağlantı);
                            Form1.Bağlantı.Open();
                            int KullanıcıAdıSayısı = int.Parse(Komut.ExecuteScalar().ToString());
                            Form1.Bağlantı.Close();
                            if (KullanıcıAdıSayısı > 0)
                            {
                                MessageBox.Show("Bu 'Kullanıcı Adı' zaten var.");
                                txtYeniKullanıcıAdı.Focus();
                                return;
                            }
                        }
                        Komut = new SqlCommand("UPDATE Kullanıcılar SET [Kullanıcı Adı]='" + txtYeniKullanıcıAdı.Text + "' WHERE Id=" + Form1.Kullanıcı.Id.ToString(), Form1.Bağlantı);
                        Form1.Bağlantı.Open();
                        Komut.ExecuteNonQuery();
                        Form1.Bağlantı.Close();
                        MessageBox.Show("'Kullanıcı Adı' başarıyla değiştirildi.");
                        txtYeniKullanıcıAdı.Clear();
                    }
                }
            }
        }

        private void butKullanıcıŞifresiKaydet_Click(object sender, EventArgs e)
        {
            if (txtYeniŞifre.Text == "" || txtTekrarYeniŞifre.Text == "")
                MessageBox.Show("'Yeni şifreyi girmediniz.");
            else
            {
                if (txtYeniŞifre.Text != txtTekrarYeniŞifre.Text)
                    MessageBox.Show("Yeni şifreler aynı değil.");
                else
                {
                    SqlCommand Komut = new SqlCommand("UPDATE Kullanıcılar SET Şifre='" + txtYeniŞifre.Text + "' WHERE Id=" + Form1.Kullanıcı.Id.ToString(), Form1.Bağlantı);
                    Form1.Bağlantı.Open();
                    Komut.ExecuteNonQuery();
                    Form1.Bağlantı.Close();
                    MessageBox.Show("'Şifre başarıyla değiştirildi.");
                    txtYeniŞifre.Clear();
                    txtTekrarYeniŞifre.Clear();
                }
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
