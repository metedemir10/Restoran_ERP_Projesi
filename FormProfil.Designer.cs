using System.Windows.Forms;

namespace RestoranProjesi_1
{
    partial class FormProfil
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private Label lblBaslik;

        private Panel panelContent;

        private GroupBox grpKisisel;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEmail;
        private TextBox txtEmail;

        private GroupBox grpSifre;
        private Label lblEskiSifre;
        private TextBox txtEskiSifre;
        private Label lblYeniSifre;
        private TextBox txtYeniSifre;
        private Label lblYeniSifreTekrar;
        private TextBox txtYeniSifreTekrar;
        private CheckBox chkSifreGoster;

        private Button btnKaydet;
        private Button btnIptal;
        private Button btnSifirla;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.grpKisisel = new System.Windows.Forms.GroupBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.grpSifre = new System.Windows.Forms.GroupBox();
            this.chkSifreGoster = new System.Windows.Forms.CheckBox();
            this.lblEskiSifre = new System.Windows.Forms.Label();
            this.txtEskiSifre = new System.Windows.Forms.TextBox();
            this.lblYeniSifre = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.lblYeniSifreTekrar = new System.Windows.Forms.Label();
            this.txtYeniSifreTekrar = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.grpKisisel.SuspendLayout();
            this.grpSifre.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.panelTop.Controls.Add(this.lblBaslik);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(900, 50);
            this.panelTop.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 13);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(110, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Profil Bilgileri";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 50);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(0, 20, 0, 40);
            this.panelContent.Size = new System.Drawing.Size(900, 550);
            this.panelContent.TabIndex = 1;
            // 
            // grpKisisel
            // 
            this.grpKisisel.Controls.Add(this.lblKullaniciAdi);
            this.grpKisisel.Controls.Add(this.txtKullaniciAdi);
            this.grpKisisel.Controls.Add(this.lblAd);
            this.grpKisisel.Controls.Add(this.txtAd);
            this.grpKisisel.Controls.Add(this.lblTelefon);
            this.grpKisisel.Controls.Add(this.txtTelefon);
            this.grpKisisel.Controls.Add(this.lblEmail);
            this.grpKisisel.Controls.Add(this.txtEmail);
            this.grpKisisel.Location = new System.Drawing.Point(0, 0); // MerkezeHizala ile konum verilecek
            this.grpKisisel.Name = "grpKisisel";
            this.grpKisisel.Size = new System.Drawing.Size(320, 200);
            this.grpKisisel.TabIndex = 2;
            this.grpKisisel.TabStop = false;
            this.grpKisisel.Text = "Kişisel Bilgiler";
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(10, 30);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(82, 16);
            this.lblKullaniciAdi.TabIndex = 0;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(110, 27);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.ReadOnly = true;
            this.txtKullaniciAdi.Size = new System.Drawing.Size(190, 22);
            this.txtKullaniciAdi.TabIndex = 1;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(10, 70);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(67, 16);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Ad Soyad:";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(110, 67);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(190, 22);
            this.txtAd.TabIndex = 3;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(10, 110);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(55, 16);
            this.lblTelefon.TabIndex = 4;
            this.lblTelefon.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(110, 107);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(190, 22);
            this.txtTelefon.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(10, 150);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(45, 16);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "E-mail:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(110, 147);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(190, 22);
            this.txtEmail.TabIndex = 7;
            // 
            // grpSifre
            // 
            this.grpSifre.Controls.Add(this.chkSifreGoster);
            this.grpSifre.Controls.Add(this.lblEskiSifre);
            this.grpSifre.Controls.Add(this.txtEskiSifre);
            this.grpSifre.Controls.Add(this.lblYeniSifre);
            this.grpSifre.Controls.Add(this.txtYeniSifre);
            this.grpSifre.Controls.Add(this.lblYeniSifreTekrar);
            this.grpSifre.Controls.Add(this.txtYeniSifreTekrar);
            this.grpSifre.Location = new System.Drawing.Point(0, 0); // MerkezeHizala ile konum verilecek
            this.grpSifre.Name = "grpSifre";
            this.grpSifre.Size = new System.Drawing.Size(320, 200);
            this.grpSifre.TabIndex = 3;
            this.grpSifre.TabStop = false;
            this.grpSifre.Text = "Şifre Değiştir (isteğe bağlı)";
            // 
            // chkSifreGoster
            // 
            this.chkSifreGoster.AutoSize = true;
            this.chkSifreGoster.Location = new System.Drawing.Point(170, 160);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new System.Drawing.Size(106, 20);
            this.chkSifreGoster.TabIndex = 6;
            this.chkSifreGoster.Text = "Şifreyi göster";
            this.chkSifreGoster.UseVisualStyleBackColor = true;
            // 
            // lblEskiSifre
            // 
            this.lblEskiSifre.AutoSize = true;
            this.lblEskiSifre.Location = new System.Drawing.Point(10, 40);
            this.lblEskiSifre.Name = "lblEskiSifre";
            this.lblEskiSifre.Size = new System.Drawing.Size(64, 16);
            this.lblEskiSifre.TabIndex = 0;
            this.lblEskiSifre.Text = "Eski Şifre:";
            // 
            // txtEskiSifre
            // 
            this.txtEskiSifre.Location = new System.Drawing.Point(130, 37);
            this.txtEskiSifre.Name = "txtEskiSifre";
            this.txtEskiSifre.PasswordChar = '•';
            this.txtEskiSifre.Size = new System.Drawing.Size(160, 22);
            this.txtEskiSifre.TabIndex = 1;
            // 
            // lblYeniSifre
            // 
            this.lblYeniSifre.AutoSize = true;
            this.lblYeniSifre.Location = new System.Drawing.Point(10, 80);
            this.lblYeniSifre.Name = "lblYeniSifre";
            this.lblYeniSifre.Size = new System.Drawing.Size(68, 16);
            this.lblYeniSifre.TabIndex = 2;
            this.lblYeniSifre.Text = "Yeni Şifre:";
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(130, 77);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.PasswordChar = '•';
            this.txtYeniSifre.Size = new System.Drawing.Size(160, 22);
            this.txtYeniSifre.TabIndex = 3;
            // 
            // lblYeniSifreTekrar
            // 
            this.lblYeniSifreTekrar.AutoSize = true;
            this.lblYeniSifreTekrar.Location = new System.Drawing.Point(10, 120);
            this.lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
            this.lblYeniSifreTekrar.Size = new System.Drawing.Size(113, 16);
            this.lblYeniSifreTekrar.TabIndex = 4;
            this.lblYeniSifreTekrar.Text = "Yeni Şifre (tekrar):";
            // 
            // txtYeniSifreTekrar
            // 
            this.txtYeniSifreTekrar.Location = new System.Drawing.Point(130, 117);
            this.txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            this.txtYeniSifreTekrar.PasswordChar = '•';
            this.txtYeniSifreTekrar.Size = new System.Drawing.Size(160, 22);
            this.txtYeniSifreTekrar.TabIndex = 5;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(158)))), ((int)(((byte)(172)))));
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(0, 0); // MerkezeHizala ile konum verilecek
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(100, 32);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.White;
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIptal.Location = new System.Drawing.Point(0, 0); // MerkezeHizala ile konum verilecek
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(100, 32);
            this.btnIptal.TabIndex = 5;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            // 
            // btnSifirla
            // 
            this.btnSifirla.BackColor = System.Drawing.Color.White;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnSifirla.Location = new System.Drawing.Point(0, 0); // MerkezeHizala ile konum verilecek
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(130, 28);
            this.btnSifirla.TabIndex = 6;
            this.btnSifirla.Text = "Değişiklikleri Sil";
            this.btnSifirla.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.DarkRed;
            this.lblStatus.Location = new System.Drawing.Point(0, 0); // MerkezeHizala ile konum verilecek
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 16);
            this.lblStatus.TabIndex = 7;
            // 
            // FormProfil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.Name = "FormProfil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Profil Bilgileri";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.grpKisisel.ResumeLayout(false);
            this.grpKisisel.PerformLayout();
            this.grpSifre.ResumeLayout(false);
            this.grpSifre.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}