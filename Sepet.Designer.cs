using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace RestoranProjesi_1
{
    partial class Sepet
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblAraToplam;
        private System.Windows.Forms.Label lblKdv;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Button btnSepetiTemizle;
        private System.Windows.Forms.Button btnSiparisVer;
        private System.Windows.Forms.FlowLayoutPanel flowSepet;
        private System.Windows.Forms.Label lblNot;
        private System.Windows.Forms.TextBox txtNot;
        private System.Windows.Forms.ComboBox cmbOdemeTip;
        private System.Windows.Forms.Label lblOdemeTip;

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
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnSepetiTemizle = new System.Windows.Forms.Button();
            this.btnSiparisVer = new System.Windows.Forms.Button();
            this.txtNot = new System.Windows.Forms.TextBox();
            this.lblNot = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblKdv = new System.Windows.Forms.Label();
            this.lblAraToplam = new System.Windows.Forms.Label();
            this.flowSepet = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelBottom.Controls.Add(this.btnSepetiTemizle);
            this.panelBottom.Controls.Add(this.btnSiparisVer);
            this.panelBottom.Controls.Add(this.txtNot);
            this.panelBottom.Controls.Add(this.lblNot);
            this.panelBottom.Controls.Add(this.lblToplam);
            this.panelBottom.Controls.Add(this.lblKdv);
            this.panelBottom.Controls.Add(this.lblAraToplam);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 396);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.panelBottom.Size = new System.Drawing.Size(984, 135);
            this.panelBottom.TabIndex = 0;
            // 
            // btnSepetiTemizle
            // 
            this.btnSepetiTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSepetiTemizle.BackColor = System.Drawing.Color.White;
            this.btnSepetiTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepetiTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSepetiTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSepetiTemizle.Location = new System.Drawing.Point(825, 12);
            this.btnSepetiTemizle.Name = "btnSepetiTemizle";
            this.btnSepetiTemizle.Size = new System.Drawing.Size(147, 68);
            this.btnSepetiTemizle.TabIndex = 6;
            this.btnSepetiTemizle.Text = "Sepeti Temizle";
            this.btnSepetiTemizle.UseVisualStyleBackColor = false;
            this.btnSepetiTemizle.Click += new System.EventHandler(this.btnSepetiTemizle_Click);
            // 
            // btnSiparisVer
            // 
            this.btnSiparisVer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiparisVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnSiparisVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisVer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSiparisVer.ForeColor = System.Drawing.Color.White;
            this.btnSiparisVer.Location = new System.Drawing.Point(652, 12);
            this.btnSiparisVer.Name = "btnSiparisVer";
            this.btnSiparisVer.Size = new System.Drawing.Size(167, 68);
            this.btnSiparisVer.TabIndex = 5;
            this.btnSiparisVer.Text = "Siparişi Onayla";
            this.btnSiparisVer.UseVisualStyleBackColor = false;
            this.btnSiparisVer.Click += new System.EventHandler(this.btnSiparisVer_Click);
            // 
            // txtNot
            // 
            this.txtNot.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtNot.Location = new System.Drawing.Point(260, 24);
            this.txtNot.Multiline = true;
            this.txtNot.Name = "txtNot";
            this.txtNot.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNot.Size = new System.Drawing.Size(350, 38);
            this.txtNot.TabIndex = 4;
            // 
            // lblNot
            // 
            this.lblNot.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblNot.AutoSize = true;
            this.lblNot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNot.ForeColor = System.Drawing.Color.Black;
            this.lblNot.Location = new System.Drawing.Point(271, 3);
            this.lblNot.Name = "lblNot";
            this.lblNot.Size = new System.Drawing.Size(95, 20);
            this.lblNot.TabIndex = 3;
            this.lblNot.Text = "Sipariş Notu";
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToplam.Location = new System.Drawing.Point(20, 42);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(165, 20);
            this.lblToplam.TabIndex = 2;
            this.lblToplam.Text = "Genel Toplam: 0,00 TL";
            // 

            this.cmbOdemeTip = new System.Windows.Forms.ComboBox();
            this.cmbOdemeTip.Name = "cmbOdemeTip";
            this.cmbOdemeTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTip.Items.AddRange(new string[] {
    "Nakit", "Kredi Kartı", "Banka/Havale", "Çek", "Yemek Kartı"
});
            this.cmbOdemeTip.SelectedIndex = 0;
            this.cmbOdemeTip.Size = new System.Drawing.Size(150, 28); // Genişlik ve yükseklik
            this.cmbOdemeTip.Location = new System.Drawing.Point(20, 350); // Uygun konumu ayarla!

            
            // lblKdv
            // 
            this.lblKdv.AutoSize = true;
            this.lblKdv.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblKdv.Location = new System.Drawing.Point(20, 26);
            this.lblKdv.Name = "lblKdv";
            this.lblKdv.Size = new System.Drawing.Size(127, 19);
            this.lblKdv.TabIndex = 1;
            this.lblKdv.Text = "KDV (%10): 0,00 TL";
            // 

            this.lblOdemeTip = new System.Windows.Forms.Label();
            this.lblOdemeTip.Name = "lblOdemeTip";
            this.lblOdemeTip.Text = "Ödeme Tipi:";
            this.lblOdemeTip.Size = new System.Drawing.Size(100, 24);
            this.lblOdemeTip.Location = new System.Drawing.Point(20, 320);

            this.Controls.Add(this.lblOdemeTip);


            // lblAraToplam
            // 
            this.lblAraToplam.AutoSize = true;
            this.lblAraToplam.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAraToplam.Location = new System.Drawing.Point(20, 10);
            this.lblAraToplam.Name = "lblAraToplam";
            this.lblAraToplam.Size = new System.Drawing.Size(130, 19);
            this.lblAraToplam.TabIndex = 0;
            this.lblAraToplam.Text = "Ara Toplam: 0,00 TL";
            // 
            // flowSepet
            // 
            this.flowSepet.AutoScroll = true;
            this.flowSepet.BackColor = System.Drawing.Color.White;
            this.flowSepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSepet.Location = new System.Drawing.Point(0, 0);
            this.flowSepet.Name = "flowSepet";
            this.flowSepet.Padding = new System.Windows.Forms.Padding(20);
            this.flowSepet.Size = new System.Drawing.Size(984, 396);
            this.flowSepet.TabIndex = 1;
            this.flowSepet.Controls.Add(this.cmbOdemeTip);
            // 
            // Sepet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 531);
            this.Controls.Add(this.flowSepet);
            this.Controls.Add(this.panelBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.Name = "Sepet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sepet";
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}