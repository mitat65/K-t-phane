namespace Kütüphane
{
    partial class frmBarkodsuzKitapEkle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBarkodsuzKitapEkle));
            this.Button1 = new System.Windows.Forms.Button();
            this.rtxtAçıklama = new System.Windows.Forms.RichTextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.cmbYayınEvi = new System.Windows.Forms.ComboBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtSayfaSayısı = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.cmbTürü = new System.Windows.Forms.ComboBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtYazarı = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtAdı = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.butKaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Button1
            // 
            this.Button1.Location = new System.Drawing.Point(603, 355);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(75, 33);
            this.Button1.TabIndex = 49;
            this.Button1.Text = "İptal";
            this.Button1.UseVisualStyleBackColor = true;
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // rtxtAçıklama
            // 
            this.rtxtAçıklama.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rtxtAçıklama.Location = new System.Drawing.Point(124, 225);
            this.rtxtAçıklama.MaxLength = 500;
            this.rtxtAçıklama.Name = "rtxtAçıklama";
            this.rtxtAçıklama.Size = new System.Drawing.Size(554, 96);
            this.rtxtAçıklama.TabIndex = 48;
            this.rtxtAçıklama.Text = "";
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.BackColor = System.Drawing.Color.Transparent;
            this.Label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label7.Location = new System.Drawing.Point(44, 251);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(74, 17);
            this.Label7.TabIndex = 47;
            this.Label7.Text = "Açıklama :";
            // 
            // cmbYayınEvi
            // 
            this.cmbYayınEvi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbYayınEvi.FormattingEnabled = true;
            this.cmbYayınEvi.Location = new System.Drawing.Point(124, 194);
            this.cmbYayınEvi.MaxLength = 50;
            this.cmbYayınEvi.Name = "cmbYayınEvi";
            this.cmbYayınEvi.Size = new System.Drawing.Size(554, 25);
            this.cmbYayınEvi.TabIndex = 46;
            this.cmbYayınEvi.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbYayınEvi_KeyPress_1);
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label6.Location = new System.Drawing.Point(44, 197);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(73, 17);
            this.Label6.TabIndex = 45;
            this.Label6.Text = "Yayın Evi :";
            // 
            // txtSayfaSayısı
            // 
            this.txtSayfaSayısı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSayfaSayısı.Location = new System.Drawing.Point(124, 163);
            this.txtSayfaSayısı.MaxLength = 4;
            this.txtSayfaSayısı.Name = "txtSayfaSayısı";
            this.txtSayfaSayısı.Size = new System.Drawing.Size(554, 25);
            this.txtSayfaSayısı.TabIndex = 44;
            this.txtSayfaSayısı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSayfaSayısı_KeyPress_1);
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label5.Location = new System.Drawing.Point(27, 166);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(91, 17);
            this.Label5.TabIndex = 43;
            this.Label5.Text = "Sayfa Sayısı :";
            // 
            // cmbTürü
            // 
            this.cmbTürü.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbTürü.FormattingEnabled = true;
            this.cmbTürü.Location = new System.Drawing.Point(124, 132);
            this.cmbTürü.MaxLength = 50;
            this.cmbTürü.Name = "cmbTürü";
            this.cmbTürü.Size = new System.Drawing.Size(554, 25);
            this.cmbTürü.TabIndex = 42;
            this.cmbTürü.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbTürü_KeyPress_1);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label4.Location = new System.Drawing.Point(73, 135);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(45, 17);
            this.Label4.TabIndex = 41;
            this.Label4.Text = "Türü :";
            // 
            // txtYazarı
            // 
            this.txtYazarı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYazarı.Location = new System.Drawing.Point(124, 101);
            this.txtYazarı.MaxLength = 50;
            this.txtYazarı.Name = "txtYazarı";
            this.txtYazarı.Size = new System.Drawing.Size(554, 25);
            this.txtYazarı.TabIndex = 40;
            this.txtYazarı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtYazarı_KeyPress_1);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.BackColor = System.Drawing.Color.Transparent;
            this.Label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label3.Location = new System.Drawing.Point(63, 104);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(55, 17);
            this.Label3.TabIndex = 39;
            this.Label3.Text = "Yazarı :";
            // 
            // txtAdı
            // 
            this.txtAdı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdı.Location = new System.Drawing.Point(124, 70);
            this.txtAdı.MaxLength = 100;
            this.txtAdı.Name = "txtAdı";
            this.txtAdı.Size = new System.Drawing.Size(554, 25);
            this.txtAdı.TabIndex = 36;
            this.txtAdı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAdı_KeyPress_1);
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label2.Location = new System.Drawing.Point(44, 73);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(74, 17);
            this.Label2.TabIndex = 38;
            this.Label2.Text = "Kitap Adı :";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label1.Location = new System.Drawing.Point(12, 27);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(289, 17);
            this.Label1.TabIndex = 37;
            this.Label1.Text = "Aşağıdaki bilgileri doldurup \'Kaydet\'e tıklatınız.";
            // 
            // butKaydet
            // 
            this.butKaydet.Image = global::Kütüphane.Properties.Resources.Save22x22;
            this.butKaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.butKaydet.Location = new System.Drawing.Point(522, 355);
            this.butKaydet.Name = "butKaydet";
            this.butKaydet.Size = new System.Drawing.Size(75, 33);
            this.butKaydet.TabIndex = 50;
            this.butKaydet.Text = "      Kaydet";
            this.butKaydet.UseVisualStyleBackColor = true;
            this.butKaydet.Click += new System.EventHandler(this.butKaydet_Click);
            // 
            // frmBarkodsuzKitapEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 414);
            this.Controls.Add(this.butKaydet);
            this.Controls.Add(this.Button1);
            this.Controls.Add(this.rtxtAçıklama);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.cmbYayınEvi);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.txtSayfaSayısı);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.cmbTürü);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txtYazarı);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txtAdı);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmBarkodsuzKitapEkle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Barkodsuz Kitap Ekle";
            this.Load += new System.EventHandler(this.frmBarkodsuzKitapEkle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button butKaydet;
        internal System.Windows.Forms.Button Button1;
        internal System.Windows.Forms.RichTextBox rtxtAçıklama;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.ComboBox cmbYayınEvi;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtSayfaSayısı;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.ComboBox cmbTürü;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtYazarı;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtAdı;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
    }
}