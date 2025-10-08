using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
namespace Kütüphane
{
    public partial class frmHakkında : Form
    {
        public Color[] Renkler = new Color[9];
        public  int i;
        public frmHakkında()
        {
            InitializeComponent();
        }

        private void frmHakkında_Load(object sender, EventArgs e)
        {
            label5.Text = "Copyright " + Convert .ToChar(169).ToString() + " 2025 Mitat Altınışık";
            RichTextBox1.SelectionColor = Color.Red;
            RichTextBox1.SelectionFont = new Font(RichTextBox1.Font.Name, 18F, FontStyle.Bold);
            RichTextBox1.AppendText("UYARI:");

            RichTextBox1.SelectionColor = Color.Black;
            RichTextBox1.SelectionFont = new Font(RichTextBox1.Font.Name, 8F, FontStyle.Regular);

            RichTextBox1.AppendText(" Bu bilgisayar programı telif hakkı yasaları ve uluslararası anlaşmalar tarafından korunmaktadır. ");
            RichTextBox1.SelectionFont = new Font(RichTextBox1.Font.Name, 8F, FontStyle.Bold);

            RichTextBox1.AppendText("Bu programın veya bir bölümünün izinsiz çoğaltılmasının veya dağıtılmasının ciddi yasal veya cezai sonuçları olabilir. ");
            RichTextBox1.SelectionFont = new Font(RichTextBox1.Font.Name, 8F, FontStyle.Regular);

            RichTextBox1.AppendText("İzinsiz çoğaltma veya dağıtım, yasalarca izin verilen azami ölçüde hukuki takibata konu olacaktır.");
            Renkler[0] = Color.Red;
            Renkler[1] = Color.Orange;
            Renkler[2] = Color.Yellow;
            Renkler[3] = Color.Green;
            Renkler[4] = Color.Blue;
            Renkler[5] = Color.Navy;
            Renkler[6] = Color.Purple;
            Renkler[7] = Color.Red;
            Renkler[8] = Color.Orange;
            timer1.Enabled = true;
            i = -1;
            timer1.Start();
            label6.Text = "";

        }
    

      

        private void timer1_Tick(object sender, EventArgs e)
        {
            i++;
            if (i == 9)
                i = 0;
            label7.ForeColor = Renkler[i];
                i++;
            if (i == 9)
                i = 0;
            label8.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label9.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label10.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label11.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label12.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label13.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label14.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label15.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label16.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label17.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label18.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label19.ForeColor = Renkler[i];

            i++;
            if (i == 9)
                i = 0;
            label20.ForeColor = Renkler[i];


            if (label6.Text == "/")
                label6.Text = "\\";
            else
                label6.Text = "/";
        }

        private void frmHakkında_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer1.Enabled = false;
        }
    }
}
