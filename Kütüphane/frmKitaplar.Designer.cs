namespace Kütüphane
{
    partial class frmKitaplar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKitaplar));
            this.txtBarkoNo = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.Panel8 = new System.Windows.Forms.Panel();
            this.lblKaydet = new System.Windows.Forms.Label();
            this.lblSolukSil = new System.Windows.Forms.Label();
            this.lblSil = new System.Windows.Forms.Label();
            this.lblSolukDüzelt = new System.Windows.Forms.Label();
            this.lblDüzelt = new System.Windows.Forms.Label();
            this.lblSolukKaydet = new System.Windows.Forms.Label();
            this.lblSolukEkle = new System.Windows.Forms.Label();
            this.lblEkle = new System.Windows.Forms.Label();
            this.Panel3 = new System.Windows.Forms.Panel();
            this.cmbAramaKriterleri = new System.Windows.Forms.ComboBox();
            this.lblToplamKitapSayısı = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.Panel4 = new System.Windows.Forms.Panel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.rtxtAçıklama = new System.Windows.Forms.RichTextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtSayfaSayısı = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.cmbYayınEvi = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip4 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
            this.Label4 = new System.Windows.Forms.Label();
            this.cmbTürü = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip3 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtYazarı = new System.Windows.Forms.TextBox();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtAdı = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.aBCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.abcToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.Label2 = new System.Windows.Forms.Label();
            this.butSil = new System.Windows.Forms.Button();
            this.butDüzelt = new System.Windows.Forms.Button();
            this.butKaydet = new System.Windows.Forms.Button();
            this.butEkle = new System.Windows.Forms.Button();
            this.Panel8.SuspendLayout();
            this.Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.contextMenuStrip4.SuspendLayout();
            this.contextMenuStrip3.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBarkoNo
            // 
            this.txtBarkoNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBarkoNo.Location = new System.Drawing.Point(107, 23);
            this.txtBarkoNo.MaxLength = 24;
            this.txtBarkoNo.Name = "txtBarkoNo";
            this.txtBarkoNo.Size = new System.Drawing.Size(451, 25);
            this.txtBarkoNo.TabIndex = 59;
            this.txtBarkoNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBarkoNo_KeyPress);
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.BackColor = System.Drawing.Color.Transparent;
            this.Label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label7.Location = new System.Drawing.Point(29, 27);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(80, 17);
            this.Label7.TabIndex = 78;
            this.Label7.Text = "Barkod No :";
            // 
            // Panel8
            // 
            this.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel8.Controls.Add(this.lblKaydet);
            this.Panel8.Controls.Add(this.lblSolukSil);
            this.Panel8.Controls.Add(this.lblSil);
            this.Panel8.Controls.Add(this.lblSolukDüzelt);
            this.Panel8.Controls.Add(this.lblDüzelt);
            this.Panel8.Controls.Add(this.lblSolukKaydet);
            this.Panel8.Controls.Add(this.lblSolukEkle);
            this.Panel8.Controls.Add(this.lblEkle);
            this.Panel8.Location = new System.Drawing.Point(214, 367);
            this.Panel8.Name = "Panel8";
            this.Panel8.Size = new System.Drawing.Size(200, 154);
            this.Panel8.TabIndex = 77;
            this.Panel8.Visible = false;
            // 
            // lblKaydet
            // 
            this.lblKaydet.Image = global::Kütüphane.Properties.Resources.Save30x30;
            this.lblKaydet.Location = new System.Drawing.Point(95, 0);
            this.lblKaydet.Name = "lblKaydet";
            this.lblKaydet.Size = new System.Drawing.Size(40, 40);
            this.lblKaydet.TabIndex = 10;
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
            this.Panel3.Controls.Add(this.cmbAramaKriterleri);
            this.Panel3.Controls.Add(this.lblToplamKitapSayısı);
            this.Panel3.Controls.Add(this.txtAra);
            this.Panel3.Controls.Add(this.Panel4);
            this.Panel3.Location = new System.Drawing.Point(1, 315);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(618, 33);
            this.Panel3.TabIndex = 76;
            // 
            // cmbAramaKriterleri
            // 
            this.cmbAramaKriterleri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbAramaKriterleri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAramaKriterleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAramaKriterleri.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbAramaKriterleri.FormattingEnabled = true;
            this.cmbAramaKriterleri.Items.AddRange(new object[] {
            "Barkod No",
            "Durum",
            "Adı",
            "Yazarı",
            "Türü",
            "Yayın Evi",
            "Sayfa Sayısı"});
            this.cmbAramaKriterleri.Location = new System.Drawing.Point(405, 4);
            this.cmbAramaKriterleri.Name = "cmbAramaKriterleri";
            this.cmbAramaKriterleri.Size = new System.Drawing.Size(111, 25);
            this.cmbAramaKriterleri.TabIndex = 3;
            this.cmbAramaKriterleri.SelectedIndexChanged += new System.EventHandler(this.cmbAramaKriterleri_SelectedIndexChanged);
            // 
            // lblToplamKitapSayısı
            // 
            this.lblToplamKitapSayısı.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToplamKitapSayısı.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblToplamKitapSayısı.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKitapSayısı.Location = new System.Drawing.Point(518, -1);
            this.lblToplamKitapSayısı.Name = "lblToplamKitapSayısı";
            this.lblToplamKitapSayısı.Size = new System.Drawing.Size(99, 34);
            this.lblToplamKitapSayısı.TabIndex = 2;
            this.lblToplamKitapSayısı.Text = "9842";
            this.lblToplamKitapSayısı.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtAra
            // 
            this.txtAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAra.Location = new System.Drawing.Point(29, 1);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(374, 29);
            this.txtAra.TabIndex = 0;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // Panel4
            // 
            this.Panel4.BackgroundImage = global::Kütüphane.Properties.Resources.Büyüteç_18x18;
            this.Panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Panel4.Location = new System.Drawing.Point(3, 7);
            this.Panel4.Name = "Panel4";
            this.Panel4.Size = new System.Drawing.Size(20, 20);
            this.Panel4.TabIndex = 0;
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeColumns = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv.Location = new System.Drawing.Point(0, 362);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(619, 266);
            this.dgv.TabIndex = 72;
            this.dgv.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_ColumnHeaderMouseClick);
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // rtxtAçıklama
            // 
            this.rtxtAçıklama.Location = new System.Drawing.Point(107, 209);
            this.rtxtAçıklama.MaxLength = 500;
            this.rtxtAçıklama.Name = "rtxtAçıklama";
            this.rtxtAçıklama.Size = new System.Drawing.Size(450, 96);
            this.rtxtAçıklama.TabIndex = 71;
            this.rtxtAçıklama.Text = "";
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label6.Location = new System.Drawing.Point(35, 209);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(74, 17);
            this.Label6.TabIndex = 70;
            this.Label6.Text = "Açıklama :";
            // 
            // txtSayfaSayısı
            // 
            this.txtSayfaSayısı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSayfaSayısı.Location = new System.Drawing.Point(106, 178);
            this.txtSayfaSayısı.MaxLength = 4;
            this.txtSayfaSayısı.Name = "txtSayfaSayısı";
            this.txtSayfaSayısı.Size = new System.Drawing.Size(451, 25);
            this.txtSayfaSayısı.TabIndex = 69;
            this.txtSayfaSayısı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSayfaSayısı_KeyPress);
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label5.Location = new System.Drawing.Point(17, 181);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(91, 17);
            this.Label5.TabIndex = 68;
            this.Label5.Text = "Sayfa Sayısı :";
            // 
            // cmbYayınEvi
            // 
            this.cmbYayınEvi.ContextMenuStrip = this.contextMenuStrip4;
            this.cmbYayınEvi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbYayınEvi.FormattingEnabled = true;
            this.cmbYayınEvi.Location = new System.Drawing.Point(106, 147);
            this.cmbYayınEvi.MaxLength = 50;
            this.cmbYayınEvi.Name = "cmbYayınEvi";
            this.cmbYayınEvi.Size = new System.Drawing.Size(451, 25);
            this.cmbYayınEvi.Sorted = true;
            this.cmbYayınEvi.TabIndex = 67;
            this.cmbYayınEvi.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbYayınEvi_KeyPress);
            // 
            // contextMenuStrip4
            // 
            this.contextMenuStrip4.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aBCToolStripMenuItem9,
            this.abcToolStripMenuItem10,
            this.abcToolStripMenuItem11});
            this.contextMenuStrip4.Name = "contextMenuStrip4";
            this.contextMenuStrip4.Size = new System.Drawing.Size(98, 70);
            // 
            // aBCToolStripMenuItem9
            // 
            this.aBCToolStripMenuItem9.Name = "aBCToolStripMenuItem9";
            this.aBCToolStripMenuItem9.Size = new System.Drawing.Size(97, 22);
            this.aBCToolStripMenuItem9.Text = "ABC";
            this.aBCToolStripMenuItem9.Click += new System.EventHandler(this.aBCToolStripMenuItem9_Click);
            // 
            // abcToolStripMenuItem10
            // 
            this.abcToolStripMenuItem10.Name = "abcToolStripMenuItem10";
            this.abcToolStripMenuItem10.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem10.Text = "Abc";
            this.abcToolStripMenuItem10.Click += new System.EventHandler(this.abcToolStripMenuItem10_Click);
            // 
            // abcToolStripMenuItem11
            // 
            this.abcToolStripMenuItem11.Name = "abcToolStripMenuItem11";
            this.abcToolStripMenuItem11.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem11.Text = "abc";
            this.abcToolStripMenuItem11.Click += new System.EventHandler(this.abcToolStripMenuItem11_Click);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label4.Location = new System.Drawing.Point(35, 150);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(73, 17);
            this.Label4.TabIndex = 66;
            this.Label4.Text = "Yayın Evi :";
            // 
            // cmbTürü
            // 
            this.cmbTürü.ContextMenuStrip = this.contextMenuStrip3;
            this.cmbTürü.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbTürü.FormattingEnabled = true;
            this.cmbTürü.Location = new System.Drawing.Point(106, 116);
            this.cmbTürü.MaxLength = 50;
            this.cmbTürü.Name = "cmbTürü";
            this.cmbTürü.Size = new System.Drawing.Size(451, 25);
            this.cmbTürü.Sorted = true;
            this.cmbTürü.TabIndex = 65;
            this.cmbTürü.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbTürü_KeyPress);
            // 
            // contextMenuStrip3
            // 
            this.contextMenuStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aBCToolStripMenuItem6,
            this.abcToolStripMenuItem7,
            this.abcToolStripMenuItem8});
            this.contextMenuStrip3.Name = "contextMenuStrip3";
            this.contextMenuStrip3.Size = new System.Drawing.Size(98, 70);
            // 
            // aBCToolStripMenuItem6
            // 
            this.aBCToolStripMenuItem6.Name = "aBCToolStripMenuItem6";
            this.aBCToolStripMenuItem6.Size = new System.Drawing.Size(97, 22);
            this.aBCToolStripMenuItem6.Text = "ABC";
            this.aBCToolStripMenuItem6.Click += new System.EventHandler(this.aBCToolStripMenuItem6_Click);
            // 
            // abcToolStripMenuItem7
            // 
            this.abcToolStripMenuItem7.Name = "abcToolStripMenuItem7";
            this.abcToolStripMenuItem7.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem7.Text = "Abc";
            this.abcToolStripMenuItem7.Click += new System.EventHandler(this.abcToolStripMenuItem7_Click);
            // 
            // abcToolStripMenuItem8
            // 
            this.abcToolStripMenuItem8.Name = "abcToolStripMenuItem8";
            this.abcToolStripMenuItem8.Size = new System.Drawing.Size(97, 22);
            this.abcToolStripMenuItem8.Text = "abc";
            this.abcToolStripMenuItem8.Click += new System.EventHandler(this.abcToolStripMenuItem8_Click);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.BackColor = System.Drawing.Color.Transparent;
            this.Label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label3.Location = new System.Drawing.Point(63, 119);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(45, 17);
            this.Label3.TabIndex = 64;
            this.Label3.Text = "Türü :";
            // 
            // txtYazarı
            // 
            this.txtYazarı.ContextMenuStrip = this.contextMenuStrip2;
            this.txtYazarı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYazarı.Location = new System.Drawing.Point(106, 85);
            this.txtYazarı.MaxLength = 50;
            this.txtYazarı.Name = "txtYazarı";
            this.txtYazarı.Size = new System.Drawing.Size(451, 25);
            this.txtYazarı.TabIndex = 63;
            this.txtYazarı.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtYazarı_KeyPress);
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
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.BackColor = System.Drawing.Color.Transparent;
            this.Label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label1.Location = new System.Drawing.Point(53, 88);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(55, 17);
            this.Label1.TabIndex = 62;
            this.Label1.Text = "Yazarı :";
            // 
            // txtAdı
            // 
            this.txtAdı.ContextMenuStrip = this.contextMenuStrip1;
            this.txtAdı.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdı.Location = new System.Drawing.Point(106, 54);
            this.txtAdı.MaxLength = 100;
            this.txtAdı.Name = "txtAdı";
            this.txtAdı.Size = new System.Drawing.Size(451, 25);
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
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label2.Location = new System.Drawing.Point(34, 57);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(74, 17);
            this.Label2.TabIndex = 60;
            this.Label2.Text = "Kitap Adı :";
            // 
            // butSil
            // 
            this.butSil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butSil.Image = global::Kütüphane.Properties.Resources.Delete30x30;
            this.butSil.Location = new System.Drawing.Point(560, 163);
            this.butSil.Name = "butSil";
            this.butSil.Size = new System.Drawing.Size(47, 46);
            this.butSil.TabIndex = 79;
            this.butSil.UseVisualStyleBackColor = true;
            this.butSil.Click += new System.EventHandler(this.butSil_Click);
            // 
            // butDüzelt
            // 
            this.butDüzelt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butDüzelt.Image = global::Kütüphane.Properties.Resources.Edit30x30;
            this.butDüzelt.Location = new System.Drawing.Point(560, 116);
            this.butDüzelt.Name = "butDüzelt";
            this.butDüzelt.Size = new System.Drawing.Size(47, 46);
            this.butDüzelt.TabIndex = 75;
            this.butDüzelt.UseVisualStyleBackColor = true;
            this.butDüzelt.Click += new System.EventHandler(this.butDüzelt_Click);
            // 
            // butKaydet
            // 
            this.butKaydet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butKaydet.Image = global::Kütüphane.Properties.Resources.Save30x30;
            this.butKaydet.Location = new System.Drawing.Point(560, 70);
            this.butKaydet.Name = "butKaydet";
            this.butKaydet.Size = new System.Drawing.Size(47, 46);
            this.butKaydet.TabIndex = 74;
            this.butKaydet.UseVisualStyleBackColor = true;
            this.butKaydet.Click += new System.EventHandler(this.butKaydet_Click);
            // 
            // butEkle
            // 
            this.butEkle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butEkle.Image = global::Kütüphane.Properties.Resources.Add30x30;
            this.butEkle.Location = new System.Drawing.Point(560, 24);
            this.butEkle.Name = "butEkle";
            this.butEkle.Size = new System.Drawing.Size(47, 46);
            this.butEkle.TabIndex = 73;
            this.butEkle.UseVisualStyleBackColor = true;
            this.butEkle.Click += new System.EventHandler(this.butEkle_Click);
            // 
            // frmKitaplar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(619, 628);
            this.Controls.Add(this.butSil);
            this.Controls.Add(this.txtBarkoNo);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.Panel8);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.butDüzelt);
            this.Controls.Add(this.butKaydet);
            this.Controls.Add(this.butEkle);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.rtxtAçıklama);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.txtSayfaSayısı);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.cmbYayınEvi);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.cmbTürü);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txtYazarı);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtAdı);
            this.Controls.Add(this.Label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(635, 666);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(635, 666);
            this.Name = "frmKitaplar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitap Ekle/Düzelt";
            this.Load += new System.EventHandler(this.frmKitaplar_Load);
            this.Panel8.ResumeLayout(false);
            this.Panel3.ResumeLayout(false);
            this.Panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.contextMenuStrip4.ResumeLayout(false);
            this.contextMenuStrip3.ResumeLayout(false);
            this.contextMenuStrip2.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button butSil;
        internal System.Windows.Forms.TextBox txtBarkoNo;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.Panel Panel8;
        internal System.Windows.Forms.Label lblSolukSil;
        internal System.Windows.Forms.Label lblSil;
        internal System.Windows.Forms.Label lblSolukDüzelt;
        internal System.Windows.Forms.Label lblDüzelt;
        internal System.Windows.Forms.Label lblSolukKaydet;
        internal System.Windows.Forms.Label lblSolukEkle;
        internal System.Windows.Forms.Label lblEkle;
        internal System.Windows.Forms.Panel Panel3;
        internal System.Windows.Forms.ComboBox cmbAramaKriterleri;
        internal System.Windows.Forms.Label lblToplamKitapSayısı;
        internal System.Windows.Forms.TextBox txtAra;
        internal System.Windows.Forms.Panel Panel4;
        internal System.Windows.Forms.Button butDüzelt;
        internal System.Windows.Forms.Button butKaydet;
        internal System.Windows.Forms.Button butEkle;
        internal System.Windows.Forms.DataGridView dgv;
        internal System.Windows.Forms.RichTextBox rtxtAçıklama;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtSayfaSayısı;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.ComboBox cmbYayınEvi;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.ComboBox cmbTürü;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtYazarı;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtAdı;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label lblKaydet;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip3;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem7;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem8;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip4;
        private System.Windows.Forms.ToolStripMenuItem aBCToolStripMenuItem9;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem10;
        private System.Windows.Forms.ToolStripMenuItem abcToolStripMenuItem11;
    }
}