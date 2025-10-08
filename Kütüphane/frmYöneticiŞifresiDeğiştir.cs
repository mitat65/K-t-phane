using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane
{
    public partial class frmYöneticiŞifresiDeğiştir : Form
    {
        public frmYöneticiŞifresiDeğiştir()
        {
            InitializeComponent();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtŞifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() == Convert .ToChar (13).ToString())
            {
                if (txtŞifre.Text == Form1.Kullanıcı.Şifre)
                {
                    GroupBox1.Enabled = true;
                    txtŞifre.Enabled = false;
                    txtYeniŞifre.Focus();
                }
                else
                    MessageBox.Show("Şifre yanlış.");
            }
        }

        private void frmYöneticiŞifresiDeğiştir_Load(object sender, EventArgs e)
        {
            txtŞifre.PasswordChar = Convert.ToChar(108);
            txtYeniŞifre.PasswordChar = Convert.ToChar(108);
            txtTekrarYeniŞifre.PasswordChar = Convert.ToChar(108);
            txtTekrarYeniŞifre.Text = "";
            txtYeniŞifre.Text = "";
            txtŞifre.Text = "";
            GroupBox1.Enabled = false;

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (txtYeniŞifre.Text == "" || txtTekrarYeniŞifre.Text == "")
                MessageBox.Show("Yeni şifreyi girmediniz.");
            else
            {
                if (txtTekrarYeniŞifre.Text == txtYeniŞifre.Text)
                {
                    System.Data.SqlClient.SqlCommand Komut = new System.Data.SqlClient.SqlCommand("UPDATE Kullanıcılar SET Şifre='" + txtYeniŞifre.Text + "' WHERE Id=1", Form1.Bağlantı);
                    Form1.Bağlantı.Open();
                    Komut.ExecuteNonQuery();
                    Form1.Bağlantı.Close();
                    Form1.Kullanıcı.Şifre = txtYeniŞifre.Text;
                    txtYeniŞifre.Clear();
                    txtTekrarYeniŞifre.Clear();
                    MessageBox.Show("Şifre başarıyla değiştirildi.");
                }
                else
                {
                    MessageBox.Show("İki şifre aynı değil.");
                    txtYeniŞifre.Focus();
                }
            }
        }
    }
}
