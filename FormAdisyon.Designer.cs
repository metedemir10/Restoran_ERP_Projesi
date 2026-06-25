using System.Windows.Forms;

namespace RestoranProjesi_1
{
    partial class FormAdisyon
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblSiparisDurum = new System.Windows.Forms.Label();
            this.lblAcilisZamani = new System.Windows.Forms.Label();
            this.lblMasaKodu = new System.Windows.Forms.Label();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.splitLeft = new System.Windows.Forms.SplitContainer();
            this.flowUrunler = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvDetay = new System.Windows.Forms.DataGridView();
            this.btnSil = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.lblToplamText = new System.Windows.Forms.Label();
            this.panelOdeme = new System.Windows.Forms.Panel();
            this.txtParaUstu = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtOdenen = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKalan = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelNumpad = new System.Windows.Forms.Panel();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            this.btnAdisyonIptal = new System.Windows.Forms.Button();
            this.btnAraOdeme = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).BeginInit();
            this.splitLeft.Panel1.SuspendLayout();
            this.splitLeft.Panel2.SuspendLayout();
            this.splitLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panelOdeme.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
         
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.panelTop.Controls.Add(this.lblSiparisDurum);
            this.panelTop.Controls.Add(this.lblAcilisZamani);
            this.panelTop.Controls.Add(this.lblMasaKodu);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(1666, 60);
            this.panelTop.TabIndex = 0;
          
            this.lblSiparisDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSiparisDurum.AutoSize = true;
            this.lblSiparisDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSiparisDurum.ForeColor = System.Drawing.Color.White;
            this.lblSiparisDurum.Location = new System.Drawing.Point(1466, 20);
            this.lblSiparisDurum.Name = "lblSiparisDurum";
            this.lblSiparisDurum.Size = new System.Drawing.Size(108, 23);
            this.lblSiparisDurum.TabIndex = 2;
            this.lblSiparisDurum.Text = "Durum: Yeni";
           
            this.lblAcilisZamani.AutoSize = true;
            this.lblAcilisZamani.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAcilisZamani.ForeColor = System.Drawing.Color.White;
            this.lblAcilisZamani.Location = new System.Drawing.Point(160, 22);
            this.lblAcilisZamani.Name = "lblAcilisZamani";
            this.lblAcilisZamani.Size = new System.Drawing.Size(97, 20);
            this.lblAcilisZamani.TabIndex = 1;
            this.lblAcilisZamani.Text = "Açılış: - / - / -";
           
            this.lblMasaKodu.AutoSize = true;
            this.lblMasaKodu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMasaKodu.ForeColor = System.Drawing.Color.White;
            this.lblMasaKodu.Location = new System.Drawing.Point(15, 15);
            this.lblMasaKodu.Name = "lblMasaKodu";
            this.lblMasaKodu.Size = new System.Drawing.Size(98, 32);
            this.lblMasaKodu.TabIndex = 0;
            this.lblMasaKodu.Text = "Masa: -";
          
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 60);
            this.splitContainerMain.Name = "splitContainerMain";
          
            this.splitContainerMain.Panel1.Controls.Add(this.splitLeft);
            
            this.splitContainerMain.Panel2.Controls.Add(this.panelRight);
            this.splitContainerMain.Size = new System.Drawing.Size(1666, 820);
            this.splitContainerMain.SplitterDistance = 1145;
            this.splitContainerMain.TabIndex = 1;
            
            this.splitLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLeft.Location = new System.Drawing.Point(0, 0);
            this.splitLeft.Name = "splitLeft";
            this.splitLeft.Orientation = System.Windows.Forms.Orientation.Horizontal;
          
            this.splitLeft.Panel1.Controls.Add(this.flowUrunler);
           
            this.splitLeft.Panel2.Controls.Add(this.dgvDetay);
            this.splitLeft.Size = new System.Drawing.Size(1145, 820);
            this.splitLeft.SplitterDistance = 450;
            this.splitLeft.TabIndex = 0;
           
            this.flowUrunler.AutoScroll = true;
            this.flowUrunler.BackColor = System.Drawing.Color.White;
            this.flowUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowUrunler.Location = new System.Drawing.Point(0, 0);
            this.flowUrunler.Name = "flowUrunler";
            this.flowUrunler.Padding = new System.Windows.Forms.Padding(10);
            this.flowUrunler.Size = new System.Drawing.Size(1145, 450);
            this.flowUrunler.TabIndex = 0;
           
            this.dgvDetay.AllowUserToAddRows = false;
            this.dgvDetay.AllowUserToDeleteRows = false;
            this.dgvDetay.AllowUserToResizeRows = false;
            this.dgvDetay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetay.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetay.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDetay.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.dgvDetay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvDetay.ColumnHeadersHeight = 45;
            this.dgvDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDetay.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.btnSil});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle18.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDetay.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetay.EnableHeadersVisualStyles = false;
            this.dgvDetay.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.dgvDetay.Location = new System.Drawing.Point(0, 0);
            this.dgvDetay.MultiSelect = false;
            this.dgvDetay.Name = "dgvDetay";
            this.dgvDetay.ReadOnly = true;
            this.dgvDetay.RowHeadersVisible = false;
            this.dgvDetay.RowHeadersWidth = 51;
            this.dgvDetay.RowTemplate.Height = 40;
            this.dgvDetay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetay.Size = new System.Drawing.Size(1145, 366);
            this.dgvDetay.TabIndex = 0;
            this.dgvDetay.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetay_CellContentClick);
          
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.DarkBlue;
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.DarkBlue;
            this.btnSil.DefaultCellStyle = dataGridViewCellStyle17;
            this.btnSil.HeaderText = "Sil";
            this.btnSil.MinimumWidth = 6;
            this.btnSil.Name = "btnSil";
            this.btnSil.ReadOnly = true;
            this.btnSil.Text = "Sil";
            this.btnSil.UseColumnTextForButtonValue = true;
            
            this.panelRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelRight.Controls.Add(this.lblToplamTutar);
            this.panelRight.Controls.Add(this.lblToplamText);
            this.panelRight.Controls.Add(this.panelOdeme);
            this.panelRight.Controls.Add(this.panelButtons);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(10);
            this.panelRight.Size = new System.Drawing.Size(517, 820);
            this.panelRight.TabIndex = 0;
            this.panelRight.Paint += new System.Windows.Forms.PaintEventHandler(this.panelRight_Paint);
          
            this.lblToplamTutar.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblToplamTutar.Location = new System.Drawing.Point(10, 35);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(476, 70);
            this.lblToplamTutar.TabIndex = 3;
            this.lblToplamTutar.Text = "0,00 TL";
            this.lblToplamTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            this.lblToplamText.AutoSize = true;
            this.lblToplamText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblToplamText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.lblToplamText.Location = new System.Drawing.Point(12, 12);
            this.lblToplamText.Name = "lblToplamText";
            this.lblToplamText.Size = new System.Drawing.Size(122, 23);
            this.lblToplamText.TabIndex = 2;
            this.lblToplamText.Text = "Toplam Tutar:";
            
            this.panelOdeme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelOdeme.BackColor = System.Drawing.Color.White;
            this.panelOdeme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOdeme.Controls.Add(this.txtParaUstu);
            this.panelOdeme.Controls.Add(this.label3);
            this.panelOdeme.Controls.Add(this.txtOdenen);
            this.panelOdeme.Controls.Add(this.label2);
            this.panelOdeme.Controls.Add(this.txtKalan);
            this.panelOdeme.Controls.Add(this.label1);
            this.panelOdeme.Controls.Add(this.panelNumpad);
            this.panelOdeme.Location = new System.Drawing.Point(10, 115);
            this.panelOdeme.Name = "panelOdeme";
            this.panelOdeme.Size = new System.Drawing.Size(550, 412);
            this.panelOdeme.TabIndex = 4;
           
            this.txtParaUstu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtParaUstu.Location = new System.Drawing.Point(430, 203);
            this.txtParaUstu.Name = "txtParaUstu";
            this.txtParaUstu.ReadOnly = true;
            this.txtParaUstu.Size = new System.Drawing.Size(140, 30);
            this.txtParaUstu.TabIndex = 6;
            this.txtParaUstu.Text = "0,00";
            this.txtParaUstu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
           
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.label3.Location = new System.Drawing.Point(431, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Para üstü";
            
            this.txtOdenen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOdenen.Location = new System.Drawing.Point(430, 133);
            this.txtOdenen.Name = "txtOdenen";
            this.txtOdenen.Size = new System.Drawing.Size(140, 30);
            this.txtOdenen.TabIndex = 4;
            this.txtOdenen.Text = "0,00";
            this.txtOdenen.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtOdenen.TextChanged += new System.EventHandler(this.txtOdenen_TextChanged);
            
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.label2.Location = new System.Drawing.Point(430, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ödenen";
           
            this.txtKalan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKalan.Location = new System.Drawing.Point(430, 77);
            this.txtKalan.Name = "txtKalan";
            this.txtKalan.ReadOnly = true;
            this.txtKalan.Size = new System.Drawing.Size(140, 30);
            this.txtKalan.TabIndex = 2;
            this.txtKalan.Text = "0,00";
            this.txtKalan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
           
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.label1.Location = new System.Drawing.Point(431, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kalan";
           
            this.panelNumpad.BackColor = System.Drawing.Color.White;
            this.panelNumpad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelNumpad.Location = new System.Drawing.Point(10, 3);
            this.panelNumpad.Name = "panelNumpad";
            this.panelNumpad.Size = new System.Drawing.Size(415, 392);
            this.panelNumpad.TabIndex = 0;
          
            this.panelButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelButtons.Controls.Add(this.btnHesapKapat);
            this.panelButtons.Controls.Add(this.btnAdisyonIptal);
            this.panelButtons.Controls.Add(this.btnAraOdeme);
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Location = new System.Drawing.Point(10, 533);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(497, 277);
            this.panelButtons.TabIndex = 0;
            
            this.btnHesapKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnHesapKapat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHesapKapat.ForeColor = System.Drawing.Color.White;
            this.btnHesapKapat.Location = new System.Drawing.Point(20, 10);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(200, 70);
            this.btnHesapKapat.TabIndex = 0;
            this.btnHesapKapat.Text = "Hesap Kapat";
            this.btnHesapKapat.UseVisualStyleBackColor = false;
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);
        
            this.btnAdisyonIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(202)))), ((int)(((byte)(109)))));
            this.btnAdisyonIptal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdisyonIptal.ForeColor = System.Drawing.Color.Black;
            this.btnAdisyonIptal.Location = new System.Drawing.Point(240, 10);
            this.btnAdisyonIptal.Name = "btnAdisyonIptal";
            this.btnAdisyonIptal.Size = new System.Drawing.Size(200, 70);
            this.btnAdisyonIptal.TabIndex = 1;
            this.btnAdisyonIptal.Text = "Adisyon İptal";
            this.btnAdisyonIptal.UseVisualStyleBackColor = false;
            this.btnAdisyonIptal.Click += new System.EventHandler(this.btnAdisyonIptal_Click);
           
            this.btnAraOdeme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.btnAraOdeme.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAraOdeme.ForeColor = System.Drawing.Color.White;
            this.btnAraOdeme.Location = new System.Drawing.Point(20, 100);
            this.btnAraOdeme.Name = "btnAraOdeme";
            this.btnAraOdeme.Size = new System.Drawing.Size(200, 70);
            this.btnAraOdeme.TabIndex = 2;
            this.btnAraOdeme.Text = "Ara Ödeme";
            this.btnAraOdeme.UseVisualStyleBackColor = false;
            this.btnAraOdeme.Click += new System.EventHandler(this.btnAraOdeme_Click);
          
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(240, 100);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(200, 70);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
           
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1666, 880);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.panelTop);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAdisyon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Adisyon";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormAdisyon_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.splitLeft.Panel1.ResumeLayout(false);
            this.splitLeft.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).EndInit();
            this.splitLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelOdeme.ResumeLayout(false);
            this.panelOdeme.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblSiparisDurum;
        private System.Windows.Forms.Label lblAcilisZamani;
        private System.Windows.Forms.Label lblMasaKodu;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.SplitContainer splitLeft;
        private System.Windows.Forms.FlowLayoutPanel flowUrunler;
        private System.Windows.Forms.DataGridView dgvDetay;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Label lblToplamText;
        private System.Windows.Forms.Panel panelOdeme;
        private System.Windows.Forms.TextBox txtKalan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOdenen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtParaUstu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelNumpad;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnHesapKapat;
        private System.Windows.Forms.Button btnAdisyonIptal;
        private System.Windows.Forms.Button btnAraOdeme;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.DataGridViewButtonColumn btnSil;
    }
}