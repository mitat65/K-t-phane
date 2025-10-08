namespace Kütüphane
{
    partial class frmÖğrenciler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmÖğrenciler));
            this.butSil = new System.Windows.Forms.Button();
            this.butDüzelt = new System.Windows.Forms.Button();
            this.butKaydet = new System.Windows.Forms.Button();
            this.butEkle = new System.Windows.Forms.Button();
            this.Panel8 = new System.Windows.Forms.Panel();
            this.lblSolukSil = new System.Windows.Forms.Label();
            this.lblSil = new System.Windows.Forms.Label();
            this.lblSolukDüzelt = new System.Windows.Forms.Label();
            this.lblDüzelt = new System.Windows.Forms.Label();
            this.lblSolukKaydet = new System.Windows.Forms.Label();
            this.lblKaydet = new System.Windows.Forms.Label();
            this.lblSolukEkle = new System.Windows.Forms.Label();
            this.lblEkle = new System.Windows.Forms.Label();
            this.Panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtAKŞube = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAKSınıf = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbAramaKriterleri = new System.Windows.Forms.ComboBox();
            this.lblToplamÖğrenciSayısı = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.Panel4 = new System.Windows.Forms.Panel();
            this.txtSoyadı = new System.Windows.Forms.TextBox();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.txtAdı = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.txtŞube = new System.Windows.Forms.TextBox();
            this.txtSınıf = new System.Windows.Forms.TextBox();
            this.txtOkulNo = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tümÖğrencileriSilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Panel8.SuspendLayout();
            this.Panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // butSil
            // 
            this.butSil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.butSil.Image = global::Kütüphane.Properties.Resources.Delete30x30;
            this.butSil.Location = new System.Drawing.Point(438, 169);
            this.butSil.Name = "butSil";
            this.butSil.Size = new System.Drawing.Size(47, 46);
            this.butSil.TabIndex = 69;
            this.butSil.UseVisualStyleBackColor = true;
            this.butSil.Click += new System.EventHandler(this.butSil_Click);
            // 
            // butDüzelt
            // 
            this.butDüzelt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.butDüzelt.Image = global::Kütüphane.Properties.Resources.Edit30x30;
            this.butDüzelt.Location = new System.Drawing.Point(438, 117);
            this.butDüzelt.Name = "butDüzelt";
            this.butDüzelt.Size = new System.Drawing.Size(47, 46);
            this.butDüzelt.TabIndex = 68;
            this.butDüzelt.UseVisualStyleBackColor = true;
            this.butDüzelt.Click += new System.EventHandler(this.butDüzelt_Click);
            // 
            // butKaydet
            // 
            this.butKaydet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.butKaydet.Image = global::Kütüphane.Properties.Resources.Save30x30;
            this.butKaydet.Location = new System.Drawing.Point(438, 71);
            this.butKaydet.Name = "butKaydet";
            this.butKaydet.Size = new System.Drawing.Size(47, 46);
            this.butKaydet.TabIndex = 67;
            this.butKaydet.UseVisualStyleBackColor = true;
            this.butKaydet.Click += new System.EventHandler(this.butKaydet_Click);
            // 
            // butEkle
            // 
            this.butEkle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.butEkle.Image = global::Kütüphane.Properties.Resources.Add30x30;
            this.butEkle.Location = new System.Drawing.Point(438, 25);
            this.butEkle.Name = "butEkle";
            this.butEkle.Size = new System.Drawing.Size(47, 46);
            this.butEkle.TabIndex = 66;
            this.butEkle.UseVisualStyleBackColor = true;
            this.butEkle.Click += new System.EventHandler(this.butEkle_Click);
            // 
            // Panel8
            // 
            this.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel8.Controls.Add(this.lblSolukSil);
            this.Panel8.Controls.Add(this.lblSil);
            this.Panel8.Controls.Add(this.lblSolukDüzelt);
            this.Panel8.Controls.Add(this.lblDüzelt);
            this.Panel8.Controls.Add(this.lblSolukKaydet);
            this.Panel8.Controls.Add(this.lblKaydet);
            this.Panel8.Controls.Add(this.lblSolukEkle);
            this.Panel8.Controls.Add(this.lblEkle);
            this.Panel8.Location = new System.Drawing.Point(156, 325);
            this.Panel8.Name = "Panel8";
            this.Panel8.Size = new System.Drawing.Size(200, 88);
            this.Panel8.TabIndex = 65;
            this.Panel8.Visible = false;
            // 
            // lblSolukSil
            // 
            this.lblSolukSil.Image = global::Kütüphane.Properties.Resources.SolukDelete30x30;
            this.lblSolukSil.Location = new System.Drawing.Point(141, 40);
            this.lblSolukSil.Name = "lblSolukSil";
            this.lblSolukSil.Size = new System.Drawing.Size(40, 40);
            this.lblSolukSil.TabIndex = 9;
            // 
            // lblSil
            // 
            this.lblSil.Image = global::Kütüphane.Properties.Resources.Delete30x30;
            this.lblSil.Location = new System.Drawing.Point(95, 40);
            this.lblSil.Name = "lblSil";
            this.lblSil.Size = new System.Drawing.Size(40, 40);
            this.lblSil.TabIndex = 8;
            // 
            // lblSolukDüzelt
            // 
            this.lblSolukDüzelt.Image = global::Kütüphane.Properties.Resources.SolukEdit30x30;
            this.lblSolukDüzelt.Location = new System.Drawing.Point(49, 40);
            this.lblSolukDüzelt.Name = "lblSolukDüzelt";
            this.lblSolukDüzelt.Size = new System.Drawing.Size(40, 40);
            this.lblSolukDüzelt.TabIndex = 5;
            // 
            // lblDüzelt
            // 
            this.lblDüzelt.Image = global::Kütüphane.Properties.Resources.Edit30x30;
            this.lblDüzelt.Location = new System.Drawing.Point(3, 40);
            this.lblDüzelt.Name = "lblDüzelt";
            this.lblDüzelt.Size = new System.Drawing.Size(40, 40);
            this.lblDüzelt.TabIndex = 4;
            // 
            // lblSolukKaydet
            // 
            this.lblSolukKaydet.Image = global::Kütüphane.Properties.Resources.SolukSave30x30;
            this.lblSolukKaydet.Location = new System.Drawing.Point(141, 0);
            this.lblSolukKaydet.Name = "lblSolukKaydet";
            this.lblSolukKaydet.Size = new System.Drawing.Size(40, 40);
            this.lblSolukKaydet.TabIndex = 3;
            // 
            // lblKaydet
            // 
            this.lblKaydet.Image = global::Kütüphane.Properties.Resources.Save30x30;
            this.lblKaydet.Location = new System.Drawing.Point(95, 0);
            this.lblKaydet.Name = "lblKaydet";
            this.lblKaydet.Size = new System.Drawing.Size(40, 40);
            this.lblKaydet.TabIndex = 2;
            // 
            // lblSolukEkle
            // 
            this.lblSolukEkle.Image = global::Kütüphane.Properties.Resources.SolukAdd30x30;
            this.lblSolukEkle.Location = new System.Drawing.Point(49, 0);
            this.lblSolukEkle.Name = "lblSolukEkle";
            this.lblSolukEkle.Size = new System.Drawing.Size(40, 40);
            this.lblSolukEkle.TabIndex = 1;
            // 
            // lblEkle
            // 
            this.lblEkle.Image = global::Kütüphane.Properties.Resources.Add30x30;
            this.lblEkle.Location = new System.Drawing.Point(3, 0);
            this.lblEkle.Name = "lblEkle";
            this.lblEkle.Size = new System.Drawing.Size(40, 40);
            this.lblEkle.TabIndex = 0;
            // 
            // Panel3
            // 
            this.Panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel3.BackColor = System.Drawing.SystemColors.Window;
            this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel3.Controls.Add(this.panel1);
            this.Panel3.Controls.Add(this.cmbAramaKriterleri);
            this.Panel3.Controls.Add(this.lblToplamÖğrenciSayısı);
            this.Panel3.Controls.Add(this.txtAra);
            this.Panel3.Controls.Add(this.Panel4);
            this.Panel3.Location = new System.Drawing.Point(0, 221);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(510, 33);
            this.Panel3.TabIndex = 63;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtAKŞube);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtAKSınıf);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(29, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(268, 29);
            this.panel1.TabIndex = 4;
            // 
            // txtAKŞube
            // 
            this.txtAKŞube.Location = new System.Drawing.Point(151, 4);
            this.txtAKŞube.MaxLength = 1;
            this.txtAKŞube.Name = "txtAKŞube";
            this.txtAKŞube.Size = new System.Drawing.Size(51, 20);
            this.txtAKŞube.TabIndex = 59;
            this.txtAKŞube.TextChanged += new System.EventHandler(this.txtAKŞube_TextChanged);
            this.txtAKŞube.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAKŞube_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.label7.Location = new System.Drawing.Point(99, 6);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 17);
            this.label7.TabIndex = 58;
            this.label7.Text = "Şube :";
            // 
            // txtAKSınıf
            // 
            this.txtAKSınıf.Location = new System.Drawing.Point(41, 4);
            this.txtAKSınıf.MaxLength = 2;
            this.txtAKSınıf.Name = "txtAKSınıf";
            this.txtAKSınıf.Size = new System.Drawing.Size(51, 20);
            this.txtAKSınıf.TabIndex = 56;
            this.txtAKSınıf.TextChanged += new System.EventHandler(this.txtAKSınıf_TextChanged);
            this.txtAKSınıf.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAKSınıf_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.label1.Location = new System.Drawing.Point(-2, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 17);
            this.label1.TabIndex = 55;
            this.label1.Text = "Sınıf :";
            // 
            // cmbAramaKriterleri
            // 
            this.cmbAramaKriterleri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbAramaKriterleri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAramaKriterleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAramaKriterleri.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbAramaKriterleri.FormattingEnabled = true;
            this.cmbAramaKriterleri.Items.AddRange(new object[] {
            "Okul No",
            "Sınıf",
            "Şube",
            "Sınıf/Şube",
            "Adı",
            "Soyadı"});
            this.cmbAramaKriterleri.Location = new System.Drawing.Point(300, 4);
            this.cmbAramaKriterleri.Name = "cmbAramaKriterleri";
            this.cmbAramaKriterleri.Size = new System.Drawing.Size(109, 25);
            this.cmbAramaKriterleri.TabIndex = 3;
            this.cmbAramaKriterleri.SelectedIndexChanged += new System.EventHandler(this.cmbAramaKriterleri_SelectedIndexChanged);
            // 
            // lblToplamÖğrenciSayısı
            // 
            this.lblToplamÖğrenciSayısı.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToplamÖğrenciSayısı.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblToplamÖğrenciSayısı.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamÖğrenciSayısı.Location = new System.Drawing.Point(410, -1);
            this.lblToplamÖğrenciSayısı.Name = "lblToplamÖğrenciSayısı";
            this.lblToplamÖğrenciSayısı.Size = new System.Drawing.Size(99, 34);
            this.lblToplamÖğrenciSayısı.TabIndex = 2;
            this.lblToplamÖğrenciSayısı.Text = "9842";
            this.lblToplamÖğrenciSayısı.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtAra
            // 
            this.txtAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAra.Location = new System.Drawing.Point(29, 1);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(268, 29);
            this.txtAra.TabIndex = 0;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // Panel4
            // 
            this.Panel4.BackgroundImage = global::Kütüphane.Properties.Resources.Büyüteç_28x28;
            this.Panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Panel4.Location = new System.Drawing.Point(3, 7);
            this.Panel4.Name = "Panel4";
            this.Panel4.Size = new System.Drawing.Size(20, 20);
            this.Panel4.TabIndex = 0;
            // 
            // txtSoyadı
            // 
            this.txtSoyadı.ContextMenuStrip = this.contextMenuStrip2;
            this.txtSoyadı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSoyadı.Location = new System.Drawing.Point(78, 161);
            this.txtSoyadı.MaxLength = 20;
            this.txtSoyadı.Name = "txtSoyadı";
            this.txtSoyadı.Size = new System.Drawing.Size(353, 25);
            this.txtSoyadı.TabIndex = 62;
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
            // txtAdı
            // 
            this.txtAdı.ContextMenuStrip = this.contextMenuStrip1;
            this.txtAdı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdı.Location = new System.Drawing.Point(78, 130);
            this.txtAdı.MaxLength = 30;
            this.txtAdı.Name = "txtAdı";
            this.txtAdı.Size = new System.Drawing.Size(353, 25);
            this.txtAdı.TabIndex = 61;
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
            // txtŞube
            // 
            this.txtŞube.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtŞube.Location = new System.Drawing.Point(78, 99);
            this.txtŞube.MaxLength = 1;
            this.txtŞube.Name = "txtŞube";
            this.txtŞube.Size = new System.Drawing.Size(353, 25);
            this.txtŞube.TabIndex = 60;
            this.txtŞube.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtŞube_KeyPress);
            // 
            // txtSınıf
            // 
            this.txtSınıf.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSınıf.Location = new System.Drawing.Point(78, 68);
            this.txtSınıf.MaxLength = 2;
            this.txtSınıf.Name = "txtSınıf";
            this.txtSınıf.Size = new System.Drawing.Size(353, 25);
            this.txtSınıf.TabIndex = 59;
            this.txtSınıf.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSınıf_KeyPress);
            // 
            // txtOkulNo
            // 
            this.txtOkulNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOkulNo.Location = new System.Drawing.Point(78, 37);
            this.txtOkulNo.MaxLength = 4;
            this.txtOkulNo.Name = "txtOkulNo";
            this.txtOkulNo.Size = new System.Drawing.Size(353, 25);
            this.txtOkulNo.TabIndex = 58;
            this.txtOkulNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOkulNo_KeyPress);
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label6.Location = new System.Drawing.Point(26, 102);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(46, 17);
            this.Label6.TabIndex = 57;
            this.Label6.Text = "Şube :";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label5.Location = new System.Drawing.Point(15, 164);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(57, 17);
            this.Label5.TabIndex = 56;
            this.Label5.Text = "Soyadı :";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label4.Location = new System.Drawing.Point(35, 133);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(37, 17);
            this.Label4.TabIndex = 55;
            this.Label4.Text = "Adı :";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.BackColor = System.Drawing.Color.Transparent;
            this.Label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label3.Location = new System.Drawing.Point(28, 71);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(44, 17);
            this.Label3.TabIndex = 54;
            this.Label3.Text = "Sınıf :";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label2.Location = new System.Drawing.Point(6, 40);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(66, 17);
            this.Label2.TabIndex = 53;
            this.Label2.Text = "Okul No :";
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeColumns = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv.Location = new System.Drawing.Point(0, 258);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(510, 253);
            this.dgv.TabIndex = 64;
            this.dgv.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_ColumnHeaderMouseClick);
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(510, 24);
            this.menuStrip1.TabIndex = 70;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tümÖğrencileriSilToolStripMenuItem});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // tümÖğrencileriSilToolStripMenuItem
            // 
            this.tümÖğrencileriSilToolStripMenuItem.Name = "tümÖğrencileriSilToolStripMenuItem";
            this.tümÖğrencileriSilToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.tümÖğrencileriSilToolStripMenuItem.Text = "Tüm Öğrencileri Sil";
            this.tümÖğrencileriSilToolStripMenuItem.Click += new System.EventHandler(this.tümÖğrencileriSilToolStripMenuItem_Click);
            // 
            // frmÖğrenciler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 511);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.butSil);
            this.Controls.Add(this.butDüzelt);
            this.Controls.Add(this.butKaydet);
            this.Controls.Add(this.butEkle);
            this.Controls.Add(this.Panel8);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.txtSoyadı);
            this.Controls.Add(this.txtAdı);
            this.Controls.Add(this.txtŞube);
            this.Controls.Add(this.txtSınıf);
            this.Controls.Add(this.txtOkulNo);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.dgv);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(526, 550);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(526, 550);
            this.Name = "frmÖğrenciler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrenci Ekle/Düzelt";
            this.Load += new System.EventHandler(this.frmÖğrenciler_Load);
            this.Panel8.ResumeLayout(false);
            this.Panel3.ResumeLayout(false);
            this.Panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.contextMenuStrip2.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button butSil;
        internal System.Windows.Forms.Button butDüzelt;
        internal System.Windows.Forms.Button butKaydet;
        internal System.Windows.Forms.Button butEkle;
        internal System.Windows.Forms.Panel Panel8;
        internal System.Windows.Forms.Label lblSolukSil;
        internal System.Windows.Forms.Label lblSil;
        internal System.Windows.Forms.Label lblSolukDüzelt;
        internal System.Windows.Forms.Label lblDüzelt;
        internal System.Windows.Forms.Label lblSolukKaydet;
        internal System.Windows.Forms.Label lblKaydet;
        internal System.Windows.Forms.Label lblSolukEkle;
        internal System.Windows.Forms.Label lblEkle;
        internal System.Windows.Forms.Panel Panel3;
        internal System.Windows.Forms.ComboBox cmbAramaKriterleri;
        internal System.Windows.Forms.Label lblToplamÖğrenciSayısı;
        internal System.Windows.Forms.TextBox txtAra;
        internal System.Windows.Forms.Panel Panel4;
        internal System.Windows.Forms.TextBox txtSoyadı;
        internal System.Windows.Forms.TextBox txtAdı;
        internal System.Windows.Forms.TextBox txtŞube;
        internal System.Windows.Forms.TextBox txtSınıf;
        internal System.Windows.Forms.TextBox txtOkulNo;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtAKŞube;
        internal System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAKSınıf;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem5;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tümÖğrencileriSilToolStripMenuItem;
    }
}