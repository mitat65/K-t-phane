namespace Kütüphane
{
    partial class frmYeniKullanıcıAta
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmYeniKullanıcıAta));
            this.Label1 = new System.Windows.Forms.Label();
            this.txtKullanıcıAdı = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtŞifre = new System.Windows.Forms.TextBox();
            this.DataGridView1 = new System.Windows.Forms.DataGridView();
            this.Panel8 = new System.Windows.Forms.Panel();
            this.lblSolukSil = new System.Windows.Forms.Label();
            this.lblSil = new System.Windows.Forms.Label();
            this.lblSolukKaydet = new System.Windows.Forms.Label();
            this.lblKaydet = new System.Windows.Forms.Label();
            this.lblSolukEkle = new System.Windows.Forms.Label();
            this.lblEkle = new System.Windows.Forms.Label();
            this.butSil = new System.Windows.Forms.Button();
            this.butKaydet = new System.Windows.Forms.Button();
            this.butEkle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1)).BeginInit();
            this.Panel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.BackColor = System.Drawing.Color.Transparent;
            this.Label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label1.Location = new System.Drawing.Point(16, 78);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(95, 17);
            this.Label1.TabIndex = 61;
            this.Label1.Text = "Kullanıcı Adı :";
            // 
            // txtKullanıcıAdı
            // 
            this.txtKullanıcıAdı.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKullanıcıAdı.Location = new System.Drawing.Point(113, 76);
            this.txtKullanıcıAdı.Name = "txtKullanıcıAdı";
            this.txtKullanıcıAdı.Size = new System.Drawing.Size(343, 22);
            this.txtKullanıcıAdı.TabIndex = 62;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(86)))));
            this.Label2.Location = new System.Drawing.Point(67, 104);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(44, 17);
            this.Label2.TabIndex = 63;
            this.Label2.Text = "Şifre :";
            // 
            // txtŞifre
            // 
            this.txtŞifre.Enabled = false;
            this.txtŞifre.Font = new System.Drawing.Font("Wingdings", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.txtŞifre.Location = new System.Drawing.Point(113, 105);
            this.txtŞifre.Name = "txtŞifre";
            this.txtŞifre.Size = new System.Drawing.Size(343, 20);
            this.txtŞifre.TabIndex = 64;
            // 
            // DataGridView1
            // 
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.AllowUserToDeleteRows = false;
            this.DataGridView1.AllowUserToOrderColumns = true;
            this.DataGridView1.AllowUserToResizeColumns = false;
            this.DataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView1.Location = new System.Drawing.Point(12, 142);
            this.DataGridView1.Name = "DataGridView1";
            this.DataGridView1.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.DataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.DataGridView1.Size = new System.Drawing.Size(444, 158);
            this.DataGridView1.TabIndex = 65;
            this.DataGridView1.SelectionChanged += new System.EventHandler(this.DataGridView1_SelectionChanged);
            // 
            // Panel8
            // 
            this.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel8.Controls.Add(this.lblSolukSil);
            this.Panel8.Controls.Add(this.lblSil);
            this.Panel8.Controls.Add(this.lblSolukKaydet);
            this.Panel8.Controls.Add(this.lblKaydet);
            this.Panel8.Controls.Add(this.lblSolukEkle);
            this.Panel8.Controls.Add(this.lblEkle);
            this.Panel8.Location = new System.Drawing.Point(148, 193);
            this.Panel8.Name = "Panel8";
            this.Panel8.Size = new System.Drawing.Size(200, 95);
            this.Panel8.TabIndex = 66;
            this.Panel8.Visible = false;
            // 
            // lblSolukSil
            // 
            this.lblSolukSil.Image = global::Kütüphane.Properties.Resources.SolukDelete30x30;
            this.lblSolukSil.Location = new System.Drawing.Point(49, 40);
            this.lblSolukSil.Name = "lblSolukSil";
            this.lblSolukSil.Size = new System.Drawing.Size(40, 40);
            this.lblSolukSil.TabIndex = 9;
            // 
            // lblSil
            // 
            this.lblSil.Image = global::Kütüphane.Properties.Resources.Delete30x30;
            this.lblSil.Location = new System.Drawing.Point(3, 40);
            this.lblSil.Name = "lblSil";
            this.lblSil.Size = new System.Drawing.Size(40, 40);
            this.lblSil.TabIndex = 8;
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
            // butSil
            // 
            this.butSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butSil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butSil.FlatAppearance.BorderSize = 0;
            this.butSil.Image = global::Kütüphane.Properties.Resources.Delete30x30;
            this.butSil.Location = new System.Drawing.Point(265, 27);
            this.butSil.Name = "butSil";
            this.butSil.Size = new System.Drawing.Size(45, 43);
            this.butSil.TabIndex = 60;
            this.butSil.UseVisualStyleBackColor = true;
            this.butSil.Click += new System.EventHandler(this.butSil_Click);
            // 
            // butKaydet
            // 
            this.butKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butKaydet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butKaydet.FlatAppearance.BorderSize = 0;
            this.butKaydet.Image = global::Kütüphane.Properties.Resources.Save30x30;
            this.butKaydet.Location = new System.Drawing.Point(214, 27);
            this.butKaydet.Name = "butKaydet";
            this.butKaydet.Size = new System.Drawing.Size(45, 43);
            this.butKaydet.TabIndex = 59;
            this.butKaydet.UseVisualStyleBackColor = true;
            this.butKaydet.Click += new System.EventHandler(this.butKaydet_Click);
            // 
            // butEkle
            // 
            this.butEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butEkle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.butEkle.FlatAppearance.BorderSize = 0;
            this.butEkle.Image = global::Kütüphane.Properties.Resources.Add30x30;
            this.butEkle.Location = new System.Drawing.Point(163, 27);
            this.butEkle.Name = "butEkle";
            this.butEkle.Size = new System.Drawing.Size(45, 43);
            this.butEkle.TabIndex = 58;
            this.butEkle.UseVisualStyleBackColor = true;
            this.butEkle.Click += new System.EventHandler(this.butEkle_Click);
            // 
            // frmYeniKullanıcıAta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 311);
            this.Controls.Add(this.Panel8);
            this.Controls.Add(this.DataGridView1);
            this.Controls.Add(this.txtŞifre);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.txtKullanıcıAdı);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.butSil);
            this.Controls.Add(this.butKaydet);
            this.Controls.Add(this.butEkle);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(484, 349);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(484, 349);
            this.Name = "frmYeniKullanıcıAta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yeni Kullanıcı Ekle/Kaldır";
            this.Load += new System.EventHandler(this.frmYeniKullanıcıAta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1)).EndInit();
            this.Panel8.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button butEkle;
        internal System.Windows.Forms.Button butKaydet;
        internal System.Windows.Forms.Button butSil;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtKullanıcıAdı;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox txtŞifre;
        internal System.Windows.Forms.DataGridView DataGridView1;
        internal System.Windows.Forms.Panel Panel8;
        internal System.Windows.Forms.Label lblSolukSil;
        internal System.Windows.Forms.Label lblSil;
        internal System.Windows.Forms.Label lblSolukKaydet;
        internal System.Windows.Forms.Label lblKaydet;
        internal System.Windows.Forms.Label lblSolukEkle;
        internal System.Windows.Forms.Label lblEkle;
    }
}