using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    partial class OdemeYonetimi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSagFiltre = new System.Windows.Forms.Panel();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtTutarMax = new System.Windows.Forms.TextBox();
            this.lblTutarMax = new System.Windows.Forms.Label();
            this.txtTutarMin = new System.Windows.Forms.TextBox();
            this.lblTutarMin = new System.Windows.Forms.Label();
            this.cmbTip = new System.Windows.Forms.ComboBox();
            this.lblTip = new System.Windows.Forms.Label();
            this.dtBitis = new System.Windows.Forms.DateTimePicker();
            this.lblTarihBit = new System.Windows.Forms.Label();
            this.dtBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblTarihBas = new System.Windows.Forms.Label();
            this.lblFiltreBaslik = new System.Windows.Forms.Label();
            this.panelUstMenu = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).BeginInit();
            this.panelContent.SuspendLayout();
            this.panelSagFiltre.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdemeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdemeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOdemeler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOdemeler.ColumnHeadersHeight = 32;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOdemeler.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOdemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOdemeler.EnableHeadersVisualStyles = false;
            this.dgvOdemeler.GridColor = System.Drawing.Color.LightGray;
            this.dgvOdemeler.Location = new System.Drawing.Point(0, 50);
            this.dgvOdemeler.MultiSelect = false;
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.ReadOnly = true;
            this.dgvOdemeler.RowHeadersVisible = false;
            this.dgvOdemeler.RowHeadersWidth = 51;
            this.dgvOdemeler.RowTemplate.Height = 30;
            this.dgvOdemeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdemeler.Size = new System.Drawing.Size(1060, 684);
            this.dgvOdemeler.TabIndex = 0;
            // 
            // panelContent
            // 
            this.panelContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContent.Controls.Add(this.dgvOdemeler);
            this.panelContent.Controls.Add(this.panelSagFiltre);
            this.panelContent.Controls.Add(this.panelUstMenu);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1265, 736);
            this.panelContent.TabIndex = 0;
            // 
            // panelSagFiltre
            // 
            this.panelSagFiltre.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelSagFiltre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSagFiltre.Controls.Add(this.btnTemizle);
            this.panelSagFiltre.Controls.Add(this.btnAra);
            this.panelSagFiltre.Controls.Add(this.txtTutarMax);
            this.panelSagFiltre.Controls.Add(this.lblTutarMax);
            this.panelSagFiltre.Controls.Add(this.txtTutarMin);
            this.panelSagFiltre.Controls.Add(this.lblTutarMin);
            this.panelSagFiltre.Controls.Add(this.cmbTip);
            this.panelSagFiltre.Controls.Add(this.lblTip);
            this.panelSagFiltre.Controls.Add(this.dtBitis);
            this.panelSagFiltre.Controls.Add(this.lblTarihBit);
            this.panelSagFiltre.Controls.Add(this.dtBaslangic);
            this.panelSagFiltre.Controls.Add(this.lblTarihBas);
            this.panelSagFiltre.Controls.Add(this.lblFiltreBaslik);
            this.panelSagFiltre.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSagFiltre.Location = new System.Drawing.Point(1060, 50);
            this.panelSagFiltre.Name = "panelSagFiltre";
            this.panelSagFiltre.Padding = new System.Windows.Forms.Padding(10, 20, 10, 10);
            this.panelSagFiltre.Size = new System.Drawing.Size(203, 684);
            this.panelSagFiltre.TabIndex = 1;
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(202)))), ((int)(((byte)(109)))));
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.btnTemizle.Location = new System.Drawing.Point(15, 408);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(175, 39);
            this.btnTemizle.TabIndex = 0;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(16, 462);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(175, 45);
            this.btnAra.TabIndex = 0;
            this.btnAra.Text = "SORGULA";
            this.btnAra.UseVisualStyleBackColor = false;
            // 
            // txtTutarMax
            // 
            this.txtTutarMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTutarMax.Location = new System.Drawing.Point(14, 367);
            this.txtTutarMax.Name = "txtTutarMax";
            this.txtTutarMax.Size = new System.Drawing.Size(175, 22);
            this.txtTutarMax.TabIndex = 1;
            // 
            // lblTutarMax
            // 
            this.lblTutarMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTutarMax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblTutarMax.Location = new System.Drawing.Point(11, 340);
            this.lblTutarMax.Name = "lblTutarMax";
            this.lblTutarMax.Size = new System.Drawing.Size(100, 23);
            this.lblTutarMax.TabIndex = 2;
            this.lblTutarMax.Text = "Max. Tutar";
            // 
            // txtTutarMin
            // 
            this.txtTutarMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTutarMin.Location = new System.Drawing.Point(14, 297);
            this.txtTutarMin.Name = "txtTutarMin";
            this.txtTutarMin.Size = new System.Drawing.Size(175, 22);
            this.txtTutarMin.TabIndex = 3;
            // 
            // lblTutarMin
            // 
            this.lblTutarMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTutarMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblTutarMin.Location = new System.Drawing.Point(11, 270);
            this.lblTutarMin.Name = "lblTutarMin";
            this.lblTutarMin.Size = new System.Drawing.Size(100, 23);
            this.lblTutarMin.TabIndex = 4;
            this.lblTutarMin.Text = "Min. Tutar";
            // 
            // cmbTip
            // 
            this.cmbTip.Location = new System.Drawing.Point(14, 227);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(175, 24);
            this.cmbTip.TabIndex = 5;
            // 
            // lblTip
            // 
            this.lblTip.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblTip.Location = new System.Drawing.Point(11, 200);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(100, 23);
            this.lblTip.TabIndex = 6;
            this.lblTip.Text = "Yöntem";
            // 
            // dtBitis
            // 
            this.dtBitis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.dtBitis.Location = new System.Drawing.Point(14, 157);
            this.dtBitis.Name = "dtBitis";
            this.dtBitis.Size = new System.Drawing.Size(175, 26);
            this.dtBitis.TabIndex = 7;
            // 
            // lblTarihBit
            // 
            this.lblTarihBit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTarihBit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblTarihBit.Location = new System.Drawing.Point(11, 130);
            this.lblTarihBit.Name = "lblTarihBit";
            this.lblTarihBit.Size = new System.Drawing.Size(100, 23);
            this.lblTarihBit.TabIndex = 8;
            this.lblTarihBit.Text = "Bitiş";
            // 
            // dtBaslangic
            // 
            this.dtBaslangic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.dtBaslangic.Location = new System.Drawing.Point(14, 87);
            this.dtBaslangic.Name = "dtBaslangic";
            this.dtBaslangic.Size = new System.Drawing.Size(175, 26);
            this.dtBaslangic.TabIndex = 9;
            // 
            // lblTarihBas
            // 
            this.lblTarihBas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTarihBas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblTarihBas.Location = new System.Drawing.Point(11, 60);
            this.lblTarihBas.Name = "lblTarihBas";
            this.lblTarihBas.Size = new System.Drawing.Size(100, 23);
            this.lblTarihBas.TabIndex = 10;
            this.lblTarihBas.Text = "Başlangıç";
            // 
            // lblFiltreBaslik
            // 
            this.lblFiltreBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblFiltreBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblFiltreBaslik.Location = new System.Drawing.Point(11, 20);
            this.lblFiltreBaslik.Name = "lblFiltreBaslik";
            this.lblFiltreBaslik.Size = new System.Drawing.Size(120, 23);
            this.lblFiltreBaslik.TabIndex = 11;
            this.lblFiltreBaslik.Text = "FİLTRELE";
            // 
            // panelUstMenu
            // 
            this.panelUstMenu.BackColor = System.Drawing.Color.White;
            this.panelUstMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelUstMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUstMenu.Location = new System.Drawing.Point(0, 0);
            this.panelUstMenu.Name = "panelUstMenu";
            this.panelUstMenu.Size = new System.Drawing.Size(1263, 50);
            this.panelUstMenu.TabIndex = 2;
            // 
            // OdemeYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(1265, 736);
            this.Controls.Add(this.panelContent);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OdemeYonetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödeme Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelSagFiltre.ResumeLayout(false);
            this.panelSagFiltre.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOdemeler;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelSagFiltre;
        private System.Windows.Forms.Panel panelUstMenu;
        
        private System.Windows.Forms.Button btnTemizle;
        
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtTutarMax;
        private System.Windows.Forms.Label lblTutarMax;
        private System.Windows.Forms.TextBox txtTutarMin;
        private System.Windows.Forms.Label lblTutarMin;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.DateTimePicker dtBitis;
        private System.Windows.Forms.Label lblTarihBit;
        private System.Windows.Forms.DateTimePicker dtBaslangic;
        private System.Windows.Forms.Label lblTarihBas;
        private System.Windows.Forms.Label lblFiltreBaslik;
    }
}