using System.Windows.Forms;

namespace RestoranProjesi_1
{
    partial class UrunDetay
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox picUrun;
        private Label lblAd;
        private Label lblFiyat;
        private GroupBox grpGramaj;
        private Button btnPorsiyon;
        private Button btn500gr;
        private Button btn750gr;
        private Button btn1kg;
        private Button btn15kg;
        private TextBox txtAdet;
        private Button btnEksi;
        private Button btnArtı;
        private Button btnSepeteEkle;
        private Button btnKapat;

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
            this.picUrun = new System.Windows.Forms.PictureBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.grpGramaj = new System.Windows.Forms.GroupBox();
            this.btnPorsiyon = new System.Windows.Forms.Button();
            this.btn15kg = new System.Windows.Forms.Button();
            this.btn1kg = new System.Windows.Forms.Button();
            this.btn750gr = new System.Windows.Forms.Button();
            this.btn500gr = new System.Windows.Forms.Button();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.btnEksi = new System.Windows.Forms.Button();
            this.btnArtı = new System.Windows.Forms.Button();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            
            ((System.ComponentModel.ISupportInitialize)(this.picUrun)).BeginInit();
            this.grpGramaj.SuspendLayout();
            this.SuspendLayout();
            // 
            // picUrun
            // 
            this.picUrun.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picUrun.Location = new System.Drawing.Point(20, 20);
            this.picUrun.Name = "picUrun";
            this.picUrun.Size = new System.Drawing.Size(200, 160);
            this.picUrun.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUrun.TabIndex = 0;
            this.picUrun.TabStop = false;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAd.Location = new System.Drawing.Point(240, 20);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(93, 25);
            this.lblAd.TabIndex = 1;
            this.lblAd.Text = "Ürün Adı";
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.lblFiyat.Location = new System.Drawing.Point(240, 55);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(76, 25);
            this.lblFiyat.TabIndex = 2;
            this.lblFiyat.Text = "0,00 TL";
            // 
            // grpGramaj
            // 
            this.grpGramaj.Controls.Add(this.btnPorsiyon);
            this.grpGramaj.Controls.Add(this.btn15kg);
            this.grpGramaj.Controls.Add(this.btn1kg);
            this.grpGramaj.Controls.Add(this.btn750gr);
            this.grpGramaj.Controls.Add(this.btn500gr);
            this.grpGramaj.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpGramaj.Location = new System.Drawing.Point(244, 110);
            this.grpGramaj.Name = "grpGramaj";
            this.grpGramaj.Size = new System.Drawing.Size(420, 80);
            this.grpGramaj.TabIndex = 3;
            this.grpGramaj.TabStop = false;
            this.grpGramaj.Text = "Gramaj / Porsiyon Seçiniz";
            // 
            // btnPorsiyon
            // 
            this.btnPorsiyon.Location = new System.Drawing.Point(12, 32);
            this.btnPorsiyon.Name = "btnPorsiyon";
            this.btnPorsiyon.Size = new System.Drawing.Size(80, 30);
            this.btnPorsiyon.TabIndex = 4;
            this.btnPorsiyon.Text = "Porsiyon";
            this.btnPorsiyon.UseVisualStyleBackColor = true;
            this.btnPorsiyon.Click += new System.EventHandler(this.btnPorsiyon_Click);
            // 
            // btn15kg
            // 
            this.btn15kg.Location = new System.Drawing.Point(336, 32);
            this.btn15kg.Name = "btn15kg";
            this.btn15kg.Size = new System.Drawing.Size(70, 30);
            this.btn15kg.TabIndex = 3;
            this.btn15kg.Text = "1.5 kg";
            this.btn15kg.UseVisualStyleBackColor = true;
            this.btn15kg.Click += new System.EventHandler(this.btn15kg_Click);
            // 
            // btn1kg
            // 
            this.btn1kg.Location = new System.Drawing.Point(260, 32);
            this.btn1kg.Name = "btn1kg";
            this.btn1kg.Size = new System.Drawing.Size(70, 30);
            this.btn1kg.TabIndex = 2;
            this.btn1kg.Text = "1 kg";
            this.btn1kg.UseVisualStyleBackColor = true;
            this.btn1kg.Click += new System.EventHandler(this.btn1kg_Click);
            // 
            // btn750gr
            // 
            this.btn750gr.Location = new System.Drawing.Point(184, 32);
            this.btn750gr.Name = "btn750gr";
            this.btn750gr.Size = new System.Drawing.Size(70, 30);
            this.btn750gr.TabIndex = 1;
            this.btn750gr.Text = "750 gr";
            this.btn750gr.UseVisualStyleBackColor = true;
            this.btn750gr.Click += new System.EventHandler(this.btn750gr_Click);
            // 
            // btn500gr
            // 
            this.btn500gr.Location = new System.Drawing.Point(108, 32);
            this.btn500gr.Name = "btn500gr";
            this.btn500gr.Size = new System.Drawing.Size(70, 30);
            this.btn500gr.TabIndex = 0;
            this.btn500gr.Text = "500 gr";
            this.btn500gr.UseVisualStyleBackColor = true;
            this.btn500gr.Click += new System.EventHandler(this.btn500gr_Click);
            // 
            // txtAdet
            // 
            this.txtAdet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAdet.Location = new System.Drawing.Point(244, 210);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.ReadOnly = true;
            this.txtAdet.Size = new System.Drawing.Size(60, 30);
            this.txtAdet.TabIndex = 5;
            this.txtAdet.Text = "1";
            this.txtAdet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnEksi
            // 
            this.btnEksi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEksi.Location = new System.Drawing.Point(210, 210);
            this.btnEksi.Name = "btnEksi";
            this.btnEksi.Size = new System.Drawing.Size(28, 30);
            this.btnEksi.TabIndex = 6;
            this.btnEksi.Text = "-";
            this.btnEksi.UseVisualStyleBackColor = true;
            this.btnEksi.Click += new System.EventHandler(this.btnEksi_Click);
            // 
            // btnArtı
            // 
            this.btnArtı.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnArtı.Location = new System.Drawing.Point(310, 210);
            this.btnArtı.Name = "btnArtı";
            this.btnArtı.Size = new System.Drawing.Size(28, 30);
            this.btnArtı.TabIndex = 7;
            this.btnArtı.Text = "+";
            this.btnArtı.UseVisualStyleBackColor = true;
            this.btnArtı.Click += new System.EventHandler(this.btnArtı_Click);
            // 
            // btnSepeteEkle
            // 
            this.btnSepeteEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnSepeteEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepeteEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSepeteEkle.ForeColor = System.Drawing.Color.White;
            this.btnSepeteEkle.Location = new System.Drawing.Point(360, 205);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(200, 40);
            this.btnSepeteEkle.TabIndex = 8;
            this.btnSepeteEkle.Text = "SEPETE EKLE";
            this.btnSepeteEkle.UseVisualStyleBackColor = false;
            this.btnSepeteEkle.Click += new System.EventHandler(this.btnSepeteEkle_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Location = new System.Drawing.Point(550, 10);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(25, 25);
            this.btnKapat.TabIndex = 9;
            this.btnKapat.Text = "X";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            
            // UrunDetay
            // 
            this.AcceptButton = this.btnSepeteEkle;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(700, 260);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnSepeteEkle);
            this.Controls.Add(this.btnArtı);
            this.Controls.Add(this.btnEksi);
            this.Controls.Add(this.txtAdet);
            
            this.Controls.Add(this.grpGramaj);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.picUrun);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UrunDetay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ürün Detay";
            ((System.ComponentModel.ISupportInitialize)(this.picUrun)).EndInit();
            this.grpGramaj.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

       
    }
}