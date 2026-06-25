    using System.Windows.Forms;

    namespace RestoranProjesi_1
    {
        partial class FormMasaPlani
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblBolum = new System.Windows.Forms.Label();
            this.cmbBolum = new System.Windows.Forms.ComboBox();
            this.flpMasalar = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblRezerveMasa = new System.Windows.Forms.Label();
            this.lblDoluMasa = new System.Windows.Forms.Label();
            this.lblBosMasa = new System.Windows.Forms.Label();
            this.lblToplamMasa = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.panelTop.Controls.Add(this.lblBolum);
            this.panelTop.Controls.Add(this.cmbBolum);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(1365, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblBolum
            // 
            this.lblBolum.AutoSize = true;
            this.lblBolum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBolum.ForeColor = System.Drawing.Color.White;
            this.lblBolum.Location = new System.Drawing.Point(15, 18);
            this.lblBolum.Name = "lblBolum";
            this.lblBolum.Size = new System.Drawing.Size(67, 23);
            this.lblBolum.TabIndex = 1;
            this.lblBolum.Text = "Bölüm:";
            // 
            // cmbBolum
            // 
            this.cmbBolum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBolum.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBolum.FormattingEnabled = true;
            this.cmbBolum.Location = new System.Drawing.Point(90, 14);
            this.cmbBolum.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbBolum.Name = "cmbBolum";
            this.cmbBolum.Size = new System.Drawing.Size(200, 31);
            this.cmbBolum.TabIndex = 0;
            this.cmbBolum.SelectedIndexChanged += new System.EventHandler(this.cmbBolum_SelectedIndexChanged);
            // 
            // flpMasalar
            // 
            this.flpMasalar.AutoScroll = true;
            this.flpMasalar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.flpMasalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMasalar.Location = new System.Drawing.Point(0, 60);
            this.flpMasalar.Margin = new System.Windows.Forms.Padding(10);
            this.flpMasalar.Name = "flpMasalar";
            this.flpMasalar.Padding = new System.Windows.Forms.Padding(20);
            this.flpMasalar.Size = new System.Drawing.Size(1365, 616);
            this.flpMasalar.TabIndex = 1;
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.White;
            this.panelSummary.Controls.Add(this.lblRezerveMasa);
            this.panelSummary.Controls.Add(this.lblDoluMasa);
            this.panelSummary.Controls.Add(this.lblBosMasa);
            this.panelSummary.Controls.Add(this.lblToplamMasa);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSummary.Location = new System.Drawing.Point(0, 676);
            this.panelSummary.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Padding = new System.Windows.Forms.Padding(10);
            this.panelSummary.Size = new System.Drawing.Size(1365, 60);
            this.panelSummary.TabIndex = 2;
            // 
            // lblRezerveMasa
            // 
            this.lblRezerveMasa.AutoSize = true;
            this.lblRezerveMasa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRezerveMasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.lblRezerveMasa.Location = new System.Drawing.Point(410, 20);
            this.lblRezerveMasa.Name = "lblRezerveMasa";
            this.lblRezerveMasa.Size = new System.Drawing.Size(120, 20);
            this.lblRezerveMasa.TabIndex = 3;
            this.lblRezerveMasa.Text = "Rezerve: 0 Adet";
            // 
            // lblDoluMasa
            // 
            this.lblDoluMasa.AutoSize = true;
            this.lblDoluMasa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDoluMasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(202)))), ((int)(((byte)(109)))));
            this.lblDoluMasa.Location = new System.Drawing.Point(280, 20);
            this.lblDoluMasa.Name = "lblDoluMasa";
            this.lblDoluMasa.Size = new System.Drawing.Size(97, 20);
            this.lblDoluMasa.TabIndex = 2;
            this.lblDoluMasa.Text = "Dolu: 0 Adet";
            // 
            // lblBosMasa
            // 
            this.lblBosMasa.AutoSize = true;
            this.lblBosMasa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBosMasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.lblBosMasa.Location = new System.Drawing.Point(150, 20);
            this.lblBosMasa.Name = "lblBosMasa";
            this.lblBosMasa.Size = new System.Drawing.Size(90, 20);
            this.lblBosMasa.TabIndex = 1;
            this.lblBosMasa.Text = "Boş: 0 Adet";
            // 
            // lblToplamMasa
            // 
            this.lblToplamMasa.AutoSize = true;
            this.lblToplamMasa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToplamMasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblToplamMasa.Location = new System.Drawing.Point(15, 20);
            this.lblToplamMasa.Name = "lblToplamMasa";
            this.lblToplamMasa.Size = new System.Drawing.Size(116, 20);
            this.lblToplamMasa.TabIndex = 0;
            this.lblToplamMasa.Text = "Toplam: 0 Adet";
            // 
            // FormMasaPlani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1365, 736);
            this.Controls.Add(this.flpMasalar);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelTop);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMasaPlani";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Masa Planı";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormMasaPlani_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);

            }

            #endregion

            private System.Windows.Forms.Panel panelTop;
            private System.Windows.Forms.Label lblBolum;
            private System.Windows.Forms.ComboBox cmbBolum;
            private System.Windows.Forms.FlowLayoutPanel flpMasalar;
            private System.Windows.Forms.Panel panelSummary;
            private System.Windows.Forms.Label lblRezerveMasa;
            private System.Windows.Forms.Label lblDoluMasa;
            private System.Windows.Forms.Label lblBosMasa;
            private System.Windows.Forms.Label lblToplamMasa;
        }
    }