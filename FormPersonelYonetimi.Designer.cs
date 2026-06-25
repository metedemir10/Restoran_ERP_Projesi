namespace RestoranProjesi_1
{
    partial class FormPersonelYonetimi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPersonel = new System.Windows.Forms.DataGridView();
            this.txtPersonelTelefon = new System.Windows.Forms.TextBox();
            this.txtPersonelEposta = new System.Windows.Forms.TextBox();
            this.txtPersonelGorev = new System.Windows.Forms.TextBox();
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.btnPersonelGuncelle = new System.Windows.Forms.Button();
            this.btnPersonelSil = new System.Windows.Forms.Button();
            this.btnPersonelTemizle = new System.Windows.Forms.Button();
            this.txtPersonelAdi = new System.Windows.Forms.TextBox();
            this.lblIsim = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblEposta = new System.Windows.Forms.Label();
            this.lblGorev = new System.Windows.Forms.Label();
            this.lblIseGirisTarihi = new System.Windows.Forms.Label();
            this.lblMaas = new System.Windows.Forms.Label();
            this.dtIseGirisTarihi = new System.Windows.Forms.DateTimePicker();
            this.txtMaas = new System.Windows.Forms.TextBox();
            this.chkEtkin = new System.Windows.Forms.CheckBox();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSag = new System.Windows.Forms.Panel();
            this.panelUst = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonel)).BeginInit();
            this.panelContent.SuspendLayout();
            this.panelSag.SuspendLayout();
            this.panelUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPersonel
            // 
            this.dgvPersonel.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPersonel.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPersonel.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPersonel.ColumnHeadersHeight = 32;
            this.dgvPersonel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPersonel.EnableHeadersVisualStyles = false;
            this.dgvPersonel.GridColor = System.Drawing.Color.LightGray;
            this.dgvPersonel.Location = new System.Drawing.Point(0, 90);
            this.dgvPersonel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvPersonel.MultiSelect = false;
            this.dgvPersonel.Name = "dgvPersonel";
            this.dgvPersonel.ReadOnly = true;
            this.dgvPersonel.RowHeadersVisible = false;
            this.dgvPersonel.RowHeadersWidth = 51;
            this.dgvPersonel.RowTemplate.Height = 26;
            this.dgvPersonel.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPersonel.Size = new System.Drawing.Size(1160, 644);
            this.dgvPersonel.TabIndex = 0;
            // 
            // txtPersonelTelefon
            // 
            this.txtPersonelTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPersonelTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPersonelTelefon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.txtPersonelTelefon.Location = new System.Drawing.Point(14, 141);
            this.txtPersonelTelefon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPersonelTelefon.Name = "txtPersonelTelefon";
            this.txtPersonelTelefon.Size = new System.Drawing.Size(185, 27);
            this.txtPersonelTelefon.TabIndex = 2;
            // 
            // txtPersonelEposta
            // 
            this.txtPersonelEposta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPersonelEposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPersonelEposta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.txtPersonelEposta.Location = new System.Drawing.Point(14, 215);
            this.txtPersonelEposta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPersonelEposta.Name = "txtPersonelEposta";
            this.txtPersonelEposta.Size = new System.Drawing.Size(185, 27);
            this.txtPersonelEposta.TabIndex = 3;
            // 
            // txtPersonelGorev
            // 
            this.txtPersonelGorev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPersonelGorev.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPersonelGorev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.txtPersonelGorev.Location = new System.Drawing.Point(14, 289);
            this.txtPersonelGorev.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPersonelGorev.Name = "txtPersonelGorev";
            this.txtPersonelGorev.Size = new System.Drawing.Size(185, 27);
            this.txtPersonelGorev.TabIndex = 4;
            // 
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnPersonelEkle.FlatAppearance.BorderSize = 0;
            this.btnPersonelEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonelEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelEkle.ForeColor = System.Drawing.Color.White;
            this.btnPersonelEkle.Location = new System.Drawing.Point(36, 30);
            this.btnPersonelEkle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(130, 40);
            this.btnPersonelEkle.TabIndex = 5;
            this.btnPersonelEkle.Text = "Ekle";
            this.btnPersonelEkle.UseVisualStyleBackColor = false;
            // 
            // btnPersonelGuncelle
            // 
            this.btnPersonelGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.btnPersonelGuncelle.FlatAppearance.BorderSize = 0;
            this.btnPersonelGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonelGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnPersonelGuncelle.Location = new System.Drawing.Point(192, 30);
            this.btnPersonelGuncelle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPersonelGuncelle.Name = "btnPersonelGuncelle";
            this.btnPersonelGuncelle.Size = new System.Drawing.Size(140, 40);
            this.btnPersonelGuncelle.TabIndex = 6;
            this.btnPersonelGuncelle.Text = "Güncelle";
            this.btnPersonelGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnPersonelSil
            // 
            this.btnPersonelSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.btnPersonelSil.FlatAppearance.BorderSize = 0;
            this.btnPersonelSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonelSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelSil.ForeColor = System.Drawing.Color.White;
            this.btnPersonelSil.Location = new System.Drawing.Point(506, 30);
            this.btnPersonelSil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPersonelSil.Name = "btnPersonelSil";
            this.btnPersonelSil.Size = new System.Drawing.Size(125, 40);
            this.btnPersonelSil.TabIndex = 7;
            this.btnPersonelSil.Text = "Sil";
            this.btnPersonelSil.UseVisualStyleBackColor = false;
            // 
            // btnPersonelTemizle
            // 
            this.btnPersonelTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(202)))), ((int)(((byte)(109)))));
            this.btnPersonelTemizle.FlatAppearance.BorderSize = 0;
            this.btnPersonelTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonelTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.btnPersonelTemizle.Location = new System.Drawing.Point(350, 30);
            this.btnPersonelTemizle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPersonelTemizle.Name = "btnPersonelTemizle";
            this.btnPersonelTemizle.Size = new System.Drawing.Size(125, 40);
            this.btnPersonelTemizle.TabIndex = 8;
            this.btnPersonelTemizle.Text = "Temizle";
            this.btnPersonelTemizle.UseVisualStyleBackColor = false;
            // 
            // txtPersonelAdi
            // 
            this.txtPersonelAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPersonelAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPersonelAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.txtPersonelAdi.Location = new System.Drawing.Point(14, 67);
            this.txtPersonelAdi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPersonelAdi.Name = "txtPersonelAdi";
            this.txtPersonelAdi.Size = new System.Drawing.Size(185, 27);
            this.txtPersonelAdi.TabIndex = 1;
            // 
            // lblIsim
            // 
            this.lblIsim.AutoSize = true;
            this.lblIsim.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblIsim.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIsim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblIsim.Location = new System.Drawing.Point(11, 40);
            this.lblIsim.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblIsim.Name = "lblIsim";
            this.lblIsim.Size = new System.Drawing.Size(47, 24);
            this.lblIsim.TabIndex = 9;
            this.lblIsim.Text = "İsim";
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblTelefon.Location = new System.Drawing.Point(11, 114);
            this.lblTelefon.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(81, 24);
            this.lblTelefon.TabIndex = 10;
            this.lblTelefon.Text = "Telefon";
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEposta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblEposta.Location = new System.Drawing.Point(11, 188);
            this.lblEposta.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(81, 24);
            this.lblEposta.TabIndex = 11;
            this.lblEposta.Text = "E-posta";
            // 
            // lblGorev
            // 
            this.lblGorev.AutoSize = true;
            this.lblGorev.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGorev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblGorev.Location = new System.Drawing.Point(11, 262);
            this.lblGorev.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblGorev.Name = "lblGorev";
            this.lblGorev.Size = new System.Drawing.Size(66, 24);
            this.lblGorev.TabIndex = 12;
            this.lblGorev.Text = "Görev";
            // 
            // lblIseGirisTarihi
            // 
            this.lblIseGirisTarihi.AutoSize = true;
            this.lblIseGirisTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblIseGirisTarihi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblIseGirisTarihi.Location = new System.Drawing.Point(11, 336);
            this.lblIseGirisTarihi.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblIseGirisTarihi.Name = "lblIseGirisTarihi";
            this.lblIseGirisTarihi.Size = new System.Drawing.Size(140, 24);
            this.lblIseGirisTarihi.TabIndex = 13;
            this.lblIseGirisTarihi.Text = "İşe Giriş Tarihi";
            // 
            // lblMaas
            // 
            this.lblMaas.AutoSize = true;
            this.lblMaas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblMaas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblMaas.Location = new System.Drawing.Point(11, 410);
            this.lblMaas.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Size = new System.Drawing.Size(61, 24);
            this.lblMaas.TabIndex = 14;
            this.lblMaas.Text = "Maaş";
            // 
            // dtIseGirisTarihi
            // 
            this.dtIseGirisTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.dtIseGirisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtIseGirisTarihi.Location = new System.Drawing.Point(14, 363);
            this.dtIseGirisTarihi.Name = "dtIseGirisTarihi";
            this.dtIseGirisTarihi.Size = new System.Drawing.Size(185, 27);
            this.dtIseGirisTarihi.TabIndex = 5;
            // 
            // txtMaas
            // 
            this.txtMaas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.txtMaas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.txtMaas.Location = new System.Drawing.Point(14, 437);
            this.txtMaas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.Size = new System.Drawing.Size(185, 27);
            this.txtMaas.TabIndex = 6;
            // 
            // chkEtkin
            // 
            this.chkEtkin.AutoSize = true;
            this.chkEtkin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.chkEtkin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.chkEtkin.Location = new System.Drawing.Point(14, 485);
            this.chkEtkin.Name = "chkEtkin";
            this.chkEtkin.Size = new System.Drawing.Size(79, 24);
            this.chkEtkin.TabIndex = 7;
            this.chkEtkin.Text = "Aktif";
            this.chkEtkin.UseVisualStyleBackColor = true;
            // 
            // panelContent
            // 
            this.panelContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContent.Controls.Add(this.dgvPersonel);
            this.panelContent.Controls.Add(this.panelSag);
            this.panelContent.Controls.Add(this.panelUst);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1365, 736);
            this.panelContent.TabIndex = 13;
            // 
            // panelSag
            // 
            this.panelSag.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelSag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSag.Controls.Add(this.chkEtkin);
            this.panelSag.Controls.Add(this.dtIseGirisTarihi);
            this.panelSag.Controls.Add(this.txtMaas);
            this.panelSag.Controls.Add(this.txtPersonelAdi);
            this.panelSag.Controls.Add(this.lblMaas);
            this.panelSag.Controls.Add(this.lblGorev);
            this.panelSag.Controls.Add(this.lblIseGirisTarihi);
            this.panelSag.Controls.Add(this.txtPersonelTelefon);
            this.panelSag.Controls.Add(this.lblEposta);
            this.panelSag.Controls.Add(this.txtPersonelEposta);
            this.panelSag.Controls.Add(this.lblTelefon);
            this.panelSag.Controls.Add(this.txtPersonelGorev);
            this.panelSag.Controls.Add(this.lblIsim);
            this.panelSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSag.Location = new System.Drawing.Point(1160, 90);
            this.panelSag.Name = "panelSag";
            this.panelSag.Padding = new System.Windows.Forms.Padding(10, 20, 10, 10);
            this.panelSag.Size = new System.Drawing.Size(203, 644);
            this.panelSag.TabIndex = 1;
            // 
            // panelUst
            // 
            this.panelUst.BackColor = System.Drawing.Color.White;
            this.panelUst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelUst.Controls.Add(this.btnPersonelEkle);
            this.panelUst.Controls.Add(this.btnPersonelGuncelle);
            this.panelUst.Controls.Add(this.btnPersonelTemizle);
            this.panelUst.Controls.Add(this.btnPersonelSil);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1363, 90);
            this.panelUst.TabIndex = 0;
            // 
            // FormPersonelYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1365, 736);
            this.Controls.Add(this.panelContent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPersonelYonetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Personel Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonel)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelSag.ResumeLayout(false);
            this.panelSag.PerformLayout();
            this.panelUst.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPersonel;
        private System.Windows.Forms.TextBox txtPersonelTelefon;
        private System.Windows.Forms.TextBox txtPersonelEposta;
        private System.Windows.Forms.TextBox txtPersonelGorev;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.Button btnPersonelGuncelle;
        private System.Windows.Forms.Button btnPersonelSil;
        private System.Windows.Forms.Button btnPersonelTemizle;
        private System.Windows.Forms.TextBox txtPersonelAdi;
        private System.Windows.Forms.Label lblIsim;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.Label lblGorev;
        private System.Windows.Forms.Label lblIseGirisTarihi;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.DateTimePicker dtIseGirisTarihi;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.CheckBox chkEtkin;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelSag;
        private System.Windows.Forms.Panel panelUst;
    }
}