using System.Windows.Forms;

namespace RestoranProjesi_1
{
    partial class MusteriPaneli
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Button btnCikis;

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel flowUrunler;

        private System.Windows.Forms.Panel panelRightButtons;
        private System.Windows.Forms.Button btnSiparisVer;
        private System.Windows.Forms.Button btnSiparisGecmisi;
        private System.Windows.Forms.Button btnProfil;
        private System.Windows.Forms.Button btnSepet;   // YENİ
        private System.Windows.Forms.Button btnRezervasyon;
       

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
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.flowUrunler = new System.Windows.Forms.FlowLayoutPanel();
            this.panelRightButtons = new System.Windows.Forms.Panel();
            this.btnProfil = new System.Windows.Forms.Button();
            this.btnSiparisGecmisi = new System.Windows.Forms.Button();
            this.btnSepet = new System.Windows.Forms.Button();
            this.btnSiparisVer = new System.Windows.Forms.Button();
            this.btnRezervasyon = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelRightButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.panelTop.Controls.Add(this.btnCikis);
            this.panelTop.Controls.Add(this.lblHosgeldin);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1184, 60);
            this.panelTop.TabIndex = 0;
            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(1060, 12);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(100, 36);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.White;
            this.lblHosgeldin.Location = new System.Drawing.Point(20, 18);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(104, 23);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Hoşgeldiniz";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkRed;
            this.lblStatus.Location = new System.Drawing.Point(12, 70);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 18);
            this.lblStatus.TabIndex = 1;
            // 
            // flowUrunler
            // 
            this.flowUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowUrunler.AutoScroll = true;
            this.flowUrunler.BackColor = System.Drawing.Color.White;
            this.flowUrunler.Location = new System.Drawing.Point(12, 100);
            this.flowUrunler.Name = "flowUrunler";
            this.flowUrunler.Padding = new System.Windows.Forms.Padding(10);
            this.flowUrunler.Size = new System.Drawing.Size(860, 499);
            this.flowUrunler.TabIndex = 2;
            // 
            // panelRightButtons
            // 
            this.panelRightButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRightButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelRightButtons.Controls.Add(this.btnProfil);
            this.panelRightButtons.Controls.Add(this.btnSiparisGecmisi);
            this.panelRightButtons.Controls.Add(this.btnSepet);
            this.panelRightButtons.Controls.Add(this.btnSiparisVer);
            this.panelRightButtons.Controls.Add(this.btnRezervasyon);
            this.panelRightButtons.Location = new System.Drawing.Point(890, 80);
            this.panelRightButtons.Name = "panelRightButtons";
            this.panelRightButtons.Padding = new System.Windows.Forms.Padding(10);
            this.panelRightButtons.Size = new System.Drawing.Size(282, 519);
            this.panelRightButtons.TabIndex = 3;
            // 
            // btnProfil
            // 
            this.btnProfil.BackColor = System.Drawing.Color.White;
            this.btnProfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnProfil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.btnProfil.Location = new System.Drawing.Point(25, 317);
            this.btnProfil.Name = "btnProfil";
            this.btnProfil.Size = new System.Drawing.Size(230, 55);
            this.btnProfil.TabIndex = 3;
            this.btnProfil.Text = "Profil";
            this.btnProfil.UseVisualStyleBackColor = false;
            // 
            // btnSiparisGecmisi
            // 
            this.btnSiparisGecmisi.BackColor = System.Drawing.Color.White;
            this.btnSiparisGecmisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisGecmisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSiparisGecmisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.btnSiparisGecmisi.Location = new System.Drawing.Point(25, 175);
            this.btnSiparisGecmisi.Name = "btnSiparisGecmisi";
            this.btnSiparisGecmisi.Size = new System.Drawing.Size(230, 55);
            this.btnSiparisGecmisi.TabIndex = 2;
            this.btnSiparisGecmisi.Text = "Sipariş Geçmişi";
            this.btnSiparisGecmisi.UseVisualStyleBackColor = false;
            // 
            // btnSepet
            // 
            this.btnSepet.BackColor = System.Drawing.Color.White;
            this.btnSepet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSepet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.btnSepet.Location = new System.Drawing.Point(25, 100);
            this.btnSepet.Name = "btnSepet";
            this.btnSepet.Size = new System.Drawing.Size(230, 55);
            this.btnSepet.TabIndex = 1;
            this.btnSepet.Text = "Sepet";
            this.btnSepet.UseVisualStyleBackColor = false;
            // 
            // btnSiparisVer
            // 
            this.btnSiparisVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnSiparisVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSiparisVer.ForeColor = System.Drawing.Color.White;
            this.btnSiparisVer.Location = new System.Drawing.Point(25, 25);
            this.btnSiparisVer.Name = "btnSiparisVer";
            this.btnSiparisVer.Size = new System.Drawing.Size(230, 55);
            this.btnSiparisVer.TabIndex = 0;
            this.btnSiparisVer.Text = "Sepete Ekle";
            this.btnSiparisVer.UseVisualStyleBackColor = false;
            // 
            // btnRezervasyon
            // 
            this.btnRezervasyon.BackColor = this.btnSepet.BackColor;
            this.btnRezervasyon.FlatStyle = this.btnSepet.FlatStyle;
            this.btnRezervasyon.Font = this.btnSepet.Font;
            this.btnRezervasyon.ForeColor = this.btnSepet.ForeColor;
            this.btnRezervasyon.Location = new System.Drawing.Point(25, 246);
            this.btnRezervasyon.Name = "btnRezervasyon";
            this.btnRezervasyon.Size = this.btnSepet.Size;
            this.btnRezervasyon.TabIndex = 4;
            this.btnRezervasyon.Text = "Rezervasyon Yap";
            this.btnRezervasyon.UseVisualStyleBackColor = true;
            this.btnRezervasyon.Click += new System.EventHandler(this.btnRezervasyon_Click);
            // 
            // MusteriPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 611);
            this.Controls.Add(this.panelRightButtons);
            this.Controls.Add(this.flowUrunler);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panelTop);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MusteriPaneli";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Müşteri Paneli";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MusteriPaneli_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelRightButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}