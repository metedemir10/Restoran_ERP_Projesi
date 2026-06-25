namespace RestoranProjesi_1
{
    partial class FormRaporlama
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.panelUst = new System.Windows.Forms.Panel();
            this.btnGetir = new System.Windows.Forms.Button();
            this.lblBitis = new System.Windows.Forms.Label();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.lblRaporTuru = new System.Windows.Forms.Label();
            this.dtBitis = new System.Windows.Forms.DateTimePicker();
            this.dtBaslangic = new System.Windows.Forms.DateTimePicker();
            this.cmbRaporTuru = new System.Windows.Forms.ComboBox();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.chartRapor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelAlt = new System.Windows.Forms.Panel();
            this.lblEkBilgi = new System.Windows.Forms.Label();
            this.lblSatirSayisi = new System.Windows.Forms.Label();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRapor)).BeginInit();
            this.panelAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelUst
            // 
            this.panelUst.BackColor = System.Drawing.Color.White;
            this.panelUst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelUst.Controls.Add(this.btnGetir);
            this.panelUst.Controls.Add(this.lblBitis);
            this.panelUst.Controls.Add(this.lblBaslangic);
            this.panelUst.Controls.Add(this.lblRaporTuru);
            this.panelUst.Controls.Add(this.dtBitis);
            this.panelUst.Controls.Add(this.dtBaslangic);
            this.panelUst.Controls.Add(this.cmbRaporTuru);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1365, 80);
            this.panelUst.TabIndex = 0;
            // 
            // btnGetir
            // 
            this.btnGetir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnGetir.FlatAppearance.BorderSize = 0;
            this.btnGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnGetir.ForeColor = System.Drawing.Color.White;
            this.btnGetir.Location = new System.Drawing.Point(570, 27);
            this.btnGetir.Name = "btnGetir";
            this.btnGetir.Size = new System.Drawing.Size(120, 36);
            this.btnGetir.TabIndex = 3;
            this.btnGetir.Text = "Rapor Getir";
            this.btnGetir.UseVisualStyleBackColor = false;
            this.btnGetir.Click += new System.EventHandler(this.btnGetir_Click);
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblBitis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblBitis.Location = new System.Drawing.Point(417, 12);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(41, 18);
            this.lblBitis.TabIndex = 5;
            this.lblBitis.Text = "Bitiş";
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblBaslangic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblBaslangic.Location = new System.Drawing.Point(267, 12);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(81, 18);
            this.lblBaslangic.TabIndex = 4;
            this.lblBaslangic.Text = "Başlangıç";
            // 
            // lblRaporTuru
            // 
            this.lblRaporTuru.AutoSize = true;
            this.lblRaporTuru.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblRaporTuru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblRaporTuru.Location = new System.Drawing.Point(17, 12);
            this.lblRaporTuru.Name = "lblRaporTuru";
            this.lblRaporTuru.Size = new System.Drawing.Size(93, 18);
            this.lblRaporTuru.TabIndex = 3;
            this.lblRaporTuru.Text = "Rapor Türü";
            // 
            // dtBitis
            // 
            this.dtBitis.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtBitis.Location = new System.Drawing.Point(420, 35);
            this.dtBitis.Name = "dtBitis";
            this.dtBitis.Size = new System.Drawing.Size(120, 24);
            this.dtBitis.TabIndex = 2;
            // 
            // dtBaslangic
            // 
            this.dtBaslangic.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtBaslangic.Location = new System.Drawing.Point(270, 35);
            this.dtBaslangic.Name = "dtBaslangic";
            this.dtBaslangic.Size = new System.Drawing.Size(120, 24);
            this.dtBaslangic.TabIndex = 1;
            // 
            // cmbRaporTuru
            // 
            this.cmbRaporTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaporTuru.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.cmbRaporTuru.FormattingEnabled = true;
            this.cmbRaporTuru.Location = new System.Drawing.Point(20, 35);
            this.cmbRaporTuru.Name = "cmbRaporTuru";
            this.cmbRaporTuru.Size = new System.Drawing.Size(220, 26);
            this.cmbRaporTuru.TabIndex = 0;
            // 
            // dgvRapor
            // 
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRapor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRapor.ColumnHeadersHeight = 32;
            this.dgvRapor.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvRapor.EnableHeadersVisualStyles = false;
            this.dgvRapor.GridColor = System.Drawing.Color.LightGray;
            this.dgvRapor.Location = new System.Drawing.Point(0, 80);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.RowHeadersWidth = 51;
            this.dgvRapor.RowTemplate.Height = 26;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(1365, 350);
            this.dgvRapor.TabIndex = 1;
            // 
            // chartRapor
            // 
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.Name = "Default";
            this.chartRapor.ChartAreas.Add(chartArea1);
            this.chartRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartRapor.Legends.Add(legend1);
            this.chartRapor.Location = new System.Drawing.Point(0, 430);
            this.chartRapor.Name = "chartRapor";
            this.chartRapor.Size = new System.Drawing.Size(1365, 256);
            this.chartRapor.TabIndex = 3;
            this.chartRapor.Text = "chartRapor";
            // 
            // panelAlt
            // 
            this.panelAlt.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelAlt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAlt.Controls.Add(this.lblEkBilgi);
            this.panelAlt.Controls.Add(this.lblSatirSayisi);
            this.panelAlt.Controls.Add(this.lblToplamTutar);
            this.panelAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelAlt.Location = new System.Drawing.Point(0, 686);
            this.panelAlt.Name = "panelAlt";
            this.panelAlt.Size = new System.Drawing.Size(1365, 50);
            this.panelAlt.TabIndex = 2;
            // 
            // lblEkBilgi
            // 
            this.lblEkBilgi.AutoSize = true;
            this.lblEkBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblEkBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblEkBilgi.Location = new System.Drawing.Point(480, 16);
            this.lblEkBilgi.Name = "lblEkBilgi";
            this.lblEkBilgi.Size = new System.Drawing.Size(93, 18);
            this.lblEkBilgi.TabIndex = 2;
            this.lblEkBilgi.Text = "Ortalama: -";
            // 
            // lblSatirSayisi
            // 
            this.lblSatirSayisi.AutoSize = true;
            this.lblSatirSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSatirSayisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblSatirSayisi.Location = new System.Drawing.Point(250, 16);
            this.lblSatirSayisi.Name = "lblSatirSayisi";
            this.lblSatirSayisi.Size = new System.Drawing.Size(109, 18);
            this.lblSatirSayisi.TabIndex = 1;
            this.lblSatirSayisi.Text = "Satır Sayısı: -";
            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.AutoSize = true;
            this.lblToplamTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(30)))), ((int)(((byte)(81)))));
            this.lblToplamTutar.Location = new System.Drawing.Point(20, 16);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(124, 18);
            this.lblToplamTutar.TabIndex = 0;
            this.lblToplamTutar.Text = "Toplam Tutar: -";
            // 
            // FormRaporlama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1365, 736);
            this.Controls.Add(this.chartRapor);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.panelAlt);
            this.Controls.Add(this.panelUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormRaporlama";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Raporlama";
            this.Load += new System.EventHandler(this.FormRaporlama_Load);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRapor)).EndInit();
            this.panelAlt.ResumeLayout(false);
            this.panelAlt.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.ComboBox cmbRaporTuru;
        private System.Windows.Forms.DateTimePicker dtBaslangic;
        private System.Windows.Forms.DateTimePicker dtBitis;
        private System.Windows.Forms.Label lblRaporTuru;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.Button btnGetir;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Panel panelAlt;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Label lblSatirSayisi;
        private System.Windows.Forms.Label lblEkBilgi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRapor;
    }
}