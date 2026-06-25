// FormSiparisGecmisi.Designer.cs
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    partial class FormSiparisGecmisi
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelFiltre;
        private Label lblBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnYenile;

        private SplitContainer splitAna;
        private FlowLayoutPanel flowSiparisler;
        private FlowLayoutPanel flowKalemler;
        private Label lblDetayBaslik;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelFiltre = new System.Windows.Forms.Panel();
            this.btnYenile = new System.Windows.Forms.Button();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.splitAna = new System.Windows.Forms.SplitContainer();
            this.flowSiparisler = new System.Windows.Forms.FlowLayoutPanel();
            this.flowKalemler = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.panelFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).BeginInit();
            this.splitAna.Panel1.SuspendLayout();
            this.splitAna.Panel2.SuspendLayout();
            this.splitAna.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFiltre
            // 
            this.panelFiltre.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFiltre.Controls.Add(this.btnYenile);
            this.panelFiltre.Controls.Add(this.cmbDurum);
            this.panelFiltre.Controls.Add(this.lblDurum);
            this.panelFiltre.Controls.Add(this.dtpBitis);
            this.panelFiltre.Controls.Add(this.lblBitis);
            this.panelFiltre.Controls.Add(this.dtpBaslangic);
            this.panelFiltre.Controls.Add(this.lblBaslangic);
            this.panelFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltre.Location = new System.Drawing.Point(0, 0);
            this.panelFiltre.Name = "panelFiltre";
            this.panelFiltre.Padding = new System.Windows.Forms.Padding(10);
            this.panelFiltre.Size = new System.Drawing.Size(1000, 60);
            this.panelFiltre.TabIndex = 0;
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.Location = new System.Drawing.Point(900, 16);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(80, 28);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Location = new System.Drawing.Point(555, 18);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(130, 24);
            this.cmbDurum.TabIndex = 5;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(500, 22);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(49, 16);
            this.lblDurum.TabIndex = 4;
            this.lblDurum.Text = "Durum:";
            // 
            // dtpBitis
            // 
            this.dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBitis.Location = new System.Drawing.Point(305, 18);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(180, 22);
            this.dtpBitis.TabIndex = 3;
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(255, 22);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(34, 16);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş:";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBaslangic.Location = new System.Drawing.Point(95, 18);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(150, 22);
            this.dtpBaslangic.TabIndex = 1;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(12, 22);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(72, 16);
            this.lblBaslangic.TabIndex = 0;
            this.lblBaslangic.Text = "Başlangıç:";
            // 
            // splitAna
            // 
            this.splitAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAna.Location = new System.Drawing.Point(0, 60);
            this.splitAna.Name = "splitAna";
            this.splitAna.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitAna.Panel1
            // 
            this.splitAna.Panel1.Controls.Add(this.flowSiparisler);
            // 
            // splitAna.Panel2
            // 
            this.splitAna.Panel2.Controls.Add(this.flowKalemler);
            this.splitAna.Panel2.Controls.Add(this.lblDetayBaslik);
            this.splitAna.Size = new System.Drawing.Size(1000, 540);
            this.splitAna.SplitterDistance = 300;
            this.splitAna.TabIndex = 1;
            // 
            // flowSiparisler
            // 
            this.flowSiparisler.AutoScroll = true;
            this.flowSiparisler.BackColor = System.Drawing.Color.White;
            this.flowSiparisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSiparisler.Location = new System.Drawing.Point(0, 0);
            this.flowSiparisler.Name = "flowSiparisler";
            this.flowSiparisler.Padding = new System.Windows.Forms.Padding(10);
            this.flowSiparisler.Size = new System.Drawing.Size(1000, 300);
            this.flowSiparisler.TabIndex = 0;
            // 
            // flowKalemler
            // 
            this.flowKalemler.AutoScroll = true;
            this.flowKalemler.BackColor = System.Drawing.Color.White;
            this.flowKalemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowKalemler.Location = new System.Drawing.Point(0, 25);
            this.flowKalemler.Name = "flowKalemler";
            this.flowKalemler.Padding = new System.Windows.Forms.Padding(10);
            this.flowKalemler.Size = new System.Drawing.Size(1000, 211);
            this.flowKalemler.TabIndex = 1;
            // 
            // lblDetayBaslik
            // 
            this.lblDetayBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblDetayBaslik.Size = new System.Drawing.Size(1000, 25);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Text = "Sipariş Detayları";
            this.lblDetayBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormSiparisGecmisi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.splitAna);
            this.Controls.Add(this.panelFiltre);
            this.Name = "FormSiparisGecmisi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sipariş Geçmişi";
            this.panelFiltre.ResumeLayout(false);
            this.panelFiltre.PerformLayout();
            this.splitAna.Panel1.ResumeLayout(false);
            this.splitAna.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).EndInit();
            this.splitAna.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}