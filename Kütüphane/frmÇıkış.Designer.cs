namespace Kütüphane
{
    partial class frmÇıkış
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmÇıkış));
            this.chcYinedeBuKitabıAlsın = new System.Windows.Forms.CheckBox();
            this.lblUyarı = new System.Windows.Forms.Label();
            this.lblBaşlık = new System.Windows.Forms.Label();
            this.lblKitabınAdı = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.rtxtAçıklama = new System.Windows.Forms.RichTextBox();
            this.Label8 = new System.Windows.Forms.Label();
            this.txtSüre = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtŞube = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.butKaydet = new System.Windows.Forms.Button();
            this.Button1 = new System.Windows.Forms.Button();
            this.txtSoyadı = new System.Windows.Forms.TextBox();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.Label5 = new System.Windows.Forms.Label();
            this.txtAdı = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtSınıf = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtOkulNo = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.picUyarı = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUyarı)).BeginInit();
            this.SuspendLayout();
            // 
            // chcYinedeBuKitabıAlsın
            // 
            this.chcYinedeBuKitabıAlsın.AutoSize = true;
            this.chcYinedeBuKitabıAlsın.Location = new System.Drawing.Point(175, 454);
            this.chcYinedeBuKitabıAlsın.Name = "chcYinedeBuKitabıAlsın";
            this.chcYinedeBuKitabıAlsın.Size = new System.Drawing.Size(132, 17);
            this.chcYinedeBuKitabıAlsın.TabIndex = 52;
            this.chcYinedeBuKitabıAlsın.Text = "Yine de bu kitabı alsın.";
            this.chcYinedeBuKitabıAlsın.UseVisualStyleBackColor = true;
            this.chcYinedeBuKitabıAlsın.Visible = false;
            this.chcYinedeBuKitabıAlsın.CheckedChanged += new System.EventHandler(this.chcYinedeBuKitabıAlsın_CheckedChanged);
            // 
            // lblUyarı
            // 
            this.lblUyarı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUyarı.ForeColor = System.Drawing.Color.Red;
            this.lblUyarı.Location = new System.Drawing.Point(286, 396);
            this.lblUyarı.Name = "lblUyarı";
            this.lblUyarı.Size = new System.Drawing.Size(304, 56);
            this.lblUyarı.TabIndex = 51;
            this.lblUyarı.Text = "Bu öğrencinin kütüphaneye teslim etmediği bir kitabı var.";
            this.lblUyarı.Visible = false;
            // 
            // lblBaşlık
            // 
            this.lblBaşlık.AutoSize = true;
            this.lblBaşlık.BackColor = System.Drawing.Color.Transparent;
            this.lblBaşlık.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaşlık.ForeColor = System.Drawing.Color.Red;
            this.lblBaşlık.Location = new System.Drawing.Point(231, 397);
            this.lblBaşlık.Name = "lblBaşlık";
            this.lblBaşlık.Size = new System.Drawing.Size(49, 17);
            this.lblBaşlık.TabIndex = 50;
            this.lblBaşlık.Text = "Uyarı :";
            this.lblBaşlık.Visible = false;
            // 
            // lblKitabınAdı
            // 
            this.lblKitabınAdı.AutoSize = true;
            this.lblKitabınAdı.BackColor = System.Drawing.Color.Transparent;
            this.lblKitabınAdı.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKitabınAdı.ForeColor = System.Drawing.SystemColors.MenuText;
            this.lblKitabınAdı.Location = new System.Drawing.Point(95, 14);
            this.lblKitabınAdı.Name = "lblKitabınAdı";
            this.lblKitabınAdı.Size = new System.Drawing.Size(0, 17);
            this.lblKitabınAdı.TabIndex = 48;
            // 
            // Label9
            // 
            this.Label9.AutoSize = true;
            this.Label9.BackColor = System.Drawing.Color.Transparent;
            this.Label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label9.Location = new System.Drawing.Point(7, 14);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(86, 17);
            this.Label9.TabIndex = 47;
            this.Label9.Text = "Kitabın Adı :";
            // 
            // rtxtAçıklama
            // 
            this.rtxtAçıklama.Location = new System.Drawing.Point(175, 284);
            this.rtxtAçıklama.MaxLength = 500;
            this.rtxtAçıklama.Name = "rtxtAçıklama";
            this.rtxtAçıklama.Size = new System.Drawing.Size(415, 96);
            this.rtxtAçıklama.TabIndex = 46;
            this.rtxtAçıklama.Text = "";
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.BackColor = System.Drawing.Color.Transparent;
            this.Label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label8.Location = new System.Drawing.Point(95, 284);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(74, 17);
            this.Label8.TabIndex = 45;
            this.Label8.Text = "Açıklama :";
            // 
            // txtSüre
            // 
            this.txtSüre.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSüre.Location = new System.Drawing.Point(175, 253);
            this.txtSüre.MaxLength = 3;
            this.txtSüre.Name = "txtSüre";
            this.txtSüre.Size = new System.Drawing.Size(415, 25);
            this.txtSüre.TabIndex = 44;
            this.txtSüre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSüre_KeyPress);
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.BackColor = System.Drawing.Color.Transparent;
            this.Label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label7.Location = new System.Drawing.Point(51, 256);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(118, 17);
            this.Label7.TabIndex = 43;
            this.Label7.Text = "Süre (Gün Sayısı):";
            // 
            // txtŞube
            // 
            this.txtŞube.Enabled = false;
            this.txtŞube.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtŞube.Location = new System.Drawing.Point(175, 160);
            this.txtŞube.MaxLength = 1;
            this.txtŞube.Name = "txtŞube";
            this.txtŞube.Size = new System.Drawing.Size(415, 25);
            this.txtŞube.TabIndex = 42;
            this.txtŞube.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtŞube_KeyPress);
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label6.Location = new System.Drawing.Point(123, 163);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(46, 17);
            this.Label6.TabIndex = 41;
            this.Label6.Text = "Şube :";
            // 
            // butKaydet
            // 
            this.butKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.butKaydet.Image = global::Kütüphane.Properties.Resources.Save22x22;
            this.butKaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.butKaydet.Location = new System.Drawing.Point(438, 461);
            this.butKaydet.Name = "butKaydet";
            this.butKaydet.Size = new System.Drawing.Size(75, 34);
            this.butKaydet.TabIndex = 40;
            this.butKaydet.Text = "        Kaydet";
            this.butKaydet.UseVisualStyleBackColor = true;
            this.butKaydet.Click += new System.EventHandler(this.butKaydet_Click);
            // 
            // Button1
            // 
            this.Button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Button1.Location = new System.Drawing.Point(519, 461);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(75, 34);
            this.Button1.TabIndex = 39;
            this.Button1.Text = "İptal";
            this.Button1.UseVisualStyleBackColor = true;
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // txtSoyadı
            // 
            this.txtSoyadı.ContextMenuStrip = this.contextMenuStrip2;
            this.txtSoyadı.Enabled = false;
            this.txtSoyadı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSoyadı.Location = new System.Drawing.Point(175, 222);
            this.txtSoyadı.MaxLength = 20;
            this.txtSoyadı.Name = "txtSoyadı";
            this.txtSoyadı.Size = new System.Drawing.Size(415, 25);
            this.txtSoyadı.TabIndex = 38;
            this.txtSoyadı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSoyadı_KeyPress);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aBCToolStripMenuItem3,
            this.abcToolStripMenuItem4,
            this.abcToolStripMenuItem5});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(98, 70);
            // 
            // aBCToolStripMenuItem3
            // 
            this.aBCToolStripMenuItem3.Name = "aBCToolStripMenuItem3";
            this.aBCToolStripMenuItem3.Size = new System.Drawing.Size(97, 22);
            this.aBCToolStripMenuItem3.Text = "ABC";
            this.aBCToolStripMenuItem3.Click += new System.EventHandler(this.aBCToolStripMenuItem3_Click);
            // 
            // abcToolStripMenuItem4
            // 
            this.abcToolStripMenuItem4.Name = "abcToolStripMenuItem4";
            this.abcToolStripMenuItem4.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem4.Text = "Abc";
            this.abcToolStripMenuItem4.Click += new System.EventHandler(this.abcToolStripMenuItem4_Click);
            // 
            // abcToolStripMenuItem5
            // 
            this.abcToolStripMenuItem5.Name = "abcToolStripMenuItem5";
            this.abcToolStripMenuItem5.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem5.Text = "abc";
            this.abcToolStripMenuItem5.Click += new System.EventHandler(this.abcToolStripMenuItem5_Click);
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label5.Location = new System.Drawing.Point(112, 225);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(57, 17);
            this.Label5.TabIndex = 37;
            this.Label5.Text = "Soyadı :";
            // 
            // txtAdı
            // 
            this.txtAdı.ContextMenuStrip = this.contextMenuStrip1;
            this.txtAdı.Enabled = false;
            this.txtAdı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdı.Location = new System.Drawing.Point(175, 191);
            this.txtAdı.MaxLength = 30;
            this.txtAdı.Name = "txtAdı";
            this.txtAdı.Size = new System.Drawing.Size(415, 25);
            this.txtAdı.TabIndex = 36;
            this.txtAdı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAdı_KeyPress);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aBCToolStripMenuItem,
            this.abcToolStripMenuItem1,
            this.abcToolStripMenuItem2});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(98, 70);
            // 
            // aBCToolStripMenuItem
            // 
            this.aBCToolStripMenuItem.Name = "aBCToolStripMenuItem";
            this.aBCToolStripMenuItem.Size = new System.Drawing.Size(97, 22);
            this.aBCToolStripMenuItem.Text = "ABC";
            this.aBCToolStripMenuItem.Click += new System.EventHandler(this.aBCToolStripMenuItem_Click);
            // 
            // abcToolStripMenuItem1
            // 
            this.abcToolStripMenuItem1.Name = "abcToolStripMenuItem1";
            this.abcToolStripMenuItem1.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem1.Text = "Abc";
            this.abcToolStripMenuItem1.Click += new System.EventHandler(this.abcToolStripMenuItem1_Click);
            // 
            // abcToolStripMenuItem2
            // 
            this.abcToolStripMenuItem2.Name = "abcToolStripMenuItem2";
            this.abcToolStripMenuItem2.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem2.Text = "abc";
            this.abcToolStripMenuItem2.Click += new System.EventHandler(this.abcToolStripMenuItem2_Click);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label4.Location = new System.Drawing.Point(132, 194);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(37, 17);
            this.Label4.TabIndex = 35;
            this.Label4.Text = "Adı :";
            // 
            // txtSınıf
            // 
            this.txtSınıf.Enabled = false;
            this.txtSınıf.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSınıf.Location = new System.Drawing.Point(175, 129);
            this.txtSınıf.MaxLength = 2;
            this.txtSınıf.Name = "txtSınıf";
            this.txtSınıf.Size = new System.Drawing.Size(415, 25);
            this.txtSınıf.TabIndex = 34;
            this.txtSınıf.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSınıf_KeyPress);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.BackColor = System.Drawing.Color.Transparent;
            this.Label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label3.Location = new System.Drawing.Point(125, 132);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(44, 17);
            this.Label3.TabIndex = 33;
            this.Label3.Text = "Sınıf :";
            // 
            // txtOkulNo
            // 
            this.txtOkulNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOkulNo.Location = new System.Drawing.Point(175, 98);
            this.txtOkulNo.MaxLength = 4;
            this.txtOkulNo.Name = "txtOkulNo";
            this.txtOkulNo.Size = new System.Drawing.Size(415, 25);
            this.txtOkulNo.TabIndex = 32;
            this.txtOkulNo.TextChanged += new System.EventHandler(this.txtOkulNo_TextChanged);
            this.txtOkulNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOkulNo_KeyPress);
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label2.Location = new System.Drawing.Point(103, 101);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(66, 17);
            this.Label2.TabIndex = 31;
            this.Label2.Text = "Okul No :";
            // 
            // Label1
            // 
            this.Label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label1.Location = new System.Drawing.Point(18, 40);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(532, 40);
            this.Label1.TabIndex = 30;
            this.Label1.Text = "Bu kitap öğrenciye teslim edilecekse aşağıdaki öğrenci bilgilerini doldurup \'Kayd" +
    "et\' butonuna basınız.";
            // 
            // picUyarı
            // 
            this.picUyarı.BackgroundImage = global::Kütüphane.Properties.Resources.Earth_Stop_icon1;
            this.picUyarı.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picUyarı.Location = new System.Drawing.Point(175, 386);
            this.picUyarı.Name = "picUyarı";
            this.picUyarı.Size = new System.Drawing.Size(50, 50);
            this.picUyarı.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUyarı.TabIndex = 49;
            this.picUyarı.TabStop = false;
            this.picUyarı.Visible = false;
            // 
            // frmÇıkış
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(601, 507);
            this.Controls.Add(this.chcYinedeBuKitabıAlsın);
            this.Controls.Add(this.lblUyarı);
            this.Controls.Add(this.lblBaşlık);
            this.Controls.Add(this.picUyarı);
            this.Controls.Add(this.lblKitabınAdı);
            this.Controls.Add(this.Label9);
            this.Controls.Add(this.rtxtAçıklama);
            this.Controls.Add(this.Label8);
            this.Controls.Add(this.txtSüre);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.txtŞube);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.butKaydet);
            this.Controls.Add(this.Button1);
            this.Controls.Add(this.txtSoyadı);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.txtAdı);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txtSınıf);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txtOkulNo);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(617, 545);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(617, 545);
            this.Name = "frmÇıkış";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrencinin Kitap Alması";
            this.Load += new System.EventHandler(this.frmÇıkış_Load);
            this.contextMenuStrip2.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picUyarı)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.CheckBox chcYinedeBuKitabıAlsın;
        internal System.Windows.Forms.Label lblUyarı;
        internal System.Windows.Forms.Label lblBaşlık;
        internal System.Windows.Forms.PictureBox picUyarı;
        internal System.Windows.Forms.Label lblKitabınAdı;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.RichTextBox rtxtAçıklama;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.TextBox txtSüre;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.TextBox txtŞube;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Button butKaydet;
        internal System.Windows.Forms.Button Button1;
        internal System.Windows.Forms.TextBox txtSoyadı;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtAdı;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtSınıf;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtOkulNo;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem5;
    }
}