using System.Windows.Forms;
using System.Drawing;

namespace RestoranProjesi_1
{
    partial class RezervasyonDetayForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbMasa;
        private ComboBox cmbKullanici;
        private ComboBox cmbDurum;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private TextBox txtNotlar;
        private Button btnKaydet;
        private Button btnVazgec;
        private Label lblMasa;
        private Label lblKullanici;
        private Label lblDurum;
        private Label lblBaslangic;
        private Label lblBitis;
        private Label lblNotlar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbMasa = new ComboBox();
            this.cmbKullanici = new ComboBox();
            this.cmbDurum = new ComboBox();
            this.dtBaslangic = new DateTimePicker();
            this.dtBitis = new DateTimePicker();
            this.txtNotlar = new TextBox();
            this.btnKaydet = new Button();
            this.btnVazgec = new Button();
            this.lblMasa = new Label();
            this.lblKullanici = new Label();
            this.lblDurum = new Label();
            this.lblBaslangic = new Label();
            this.lblBitis = new Label();
            this.lblNotlar = new Label();
            this.SuspendLayout();

            // Genel Stil Ayarları
            Font labelFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            Color darkBlue = Color.FromArgb(18, 88, 122);
            Color teal = Color.FromArgb(23, 158, 172);

            // lblMasa
            this.lblMasa.Text = "Masa:";
            this.lblMasa.Font = labelFont;
            this.lblMasa.ForeColor = darkBlue;
            this.lblMasa.Location = new Point(25, 25);
            this.lblMasa.AutoSize = true;

            // cmbMasa
            this.cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMasa.Font = new Font("Segoe UI", 10F);
            this.cmbMasa.Location = new Point(130, 22);
            this.cmbMasa.Width = 200;

            // lblKullanici
            this.lblKullanici.Text = "Kullanıcı:";
            this.lblKullanici.Font = labelFont;
            this.lblKullanici.ForeColor = darkBlue;
            this.lblKullanici.Location = new Point(25, 65);
            this.lblKullanici.AutoSize = true;

            // cmbKullanici
            this.cmbKullanici.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKullanici.Font = new Font("Segoe UI", 10F);
            this.cmbKullanici.Location = new Point(130, 62);
            this.cmbKullanici.Width = 200;

            // lblDurum
            this.lblDurum.Text = "Durum:";
            this.lblDurum.Font = labelFont;
            this.lblDurum.ForeColor = darkBlue;
            this.lblDurum.Location = new Point(25, 105);
            this.lblDurum.AutoSize = true;

            // cmbDurum
            this.cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDurum.Font = new Font("Segoe UI", 10F);
            this.cmbDurum.Location = new Point(130, 102);
            this.cmbDurum.Width = 200;

            // lblBaslangic
            this.lblBaslangic.Text = "Başlangıç:";
            this.lblBaslangic.Font = labelFont;
            this.lblBaslangic.ForeColor = darkBlue;
            this.lblBaslangic.Location = new Point(25, 145);
            this.lblBaslangic.AutoSize = true;

            // dtBaslangic
            this.dtBaslangic.Font = new Font("Segoe UI", 10F);
            this.dtBaslangic.Location = new Point(130, 142);
            this.dtBaslangic.Width = 200;

            // lblBitis
            this.lblBitis.Text = "Bitiş:";
            this.lblBitis.Font = labelFont;
            this.lblBitis.ForeColor = darkBlue;
            this.lblBitis.Location = new Point(25, 185);
            this.lblBitis.AutoSize = true;

            // dtBitis
            this.dtBitis.Font = new Font("Segoe UI", 10F);
            this.dtBitis.Location = new Point(130, 182);
            this.dtBitis.Width = 200;

            // lblNotlar
            this.lblNotlar.Text = "Notlar:";
            this.lblNotlar.Font = labelFont;
            this.lblNotlar.ForeColor = darkBlue;
            this.lblNotlar.Location = new Point(25, 225);
            this.lblNotlar.AutoSize = true;

            // txtNotlar
            this.txtNotlar.Font = new Font("Segoe UI", 10F);
            this.txtNotlar.Location = new Point(130, 222);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Width = 200;
            this.txtNotlar.Height = 80;
            this.txtNotlar.BorderStyle = BorderStyle.FixedSingle;

            // btnKaydet
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Font = labelFont;
            this.btnKaydet.BackColor = teal;
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Location = new Point(130, 320);
            this.btnKaydet.Width = 95;
            this.btnKaydet.Height = 35;
            this.btnKaydet.Cursor = Cursors.Hand;

            // btnVazgec
            this.btnVazgec.Text = "Vazgeç";
            this.btnVazgec.Font = labelFont;
            this.btnVazgec.BackColor = Color.FromArgb(18, 30, 81); // Sil butonu ile aynı koyu lacivert
            this.btnVazgec.ForeColor = Color.White;
            this.btnVazgec.FlatStyle = FlatStyle.Flat;
            this.btnVazgec.FlatAppearance.BorderSize = 0;
            this.btnVazgec.Location = new Point(235, 320);
            this.btnVazgec.Width = 95;
            this.btnVazgec.Height = 35;
            this.btnVazgec.Cursor = Cursors.Hand;

            // RezervasyonDetayForm Genel
            this.ClientSize = new Size(365, 390);
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Rezervasyon İşlemi";

            this.Controls.Add(this.lblMasa); this.Controls.Add(this.cmbMasa);
            this.Controls.Add(this.lblKullanici); this.Controls.Add(this.cmbKullanici);
            this.Controls.Add(this.lblDurum); this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.lblBaslangic); this.Controls.Add(this.dtBaslangic);
            this.Controls.Add(this.lblBitis); this.Controls.Add(this.dtBitis);
            this.Controls.Add(this.lblNotlar); this.Controls.Add(this.txtNotlar);
            this.Controls.Add(this.btnKaydet); this.Controls.Add(this.btnVazgec);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}