using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace RestoranProjesi_1
{
    public partial class AnaForm : Form
    {
        private readonly string _kullaniciAdi;
        private readonly string _kullaniciRol;

        private FormMusteriYonetimi frmMusteri;
        private FormMenuYonetimi frmMenu;
        private FormSiparisYonetimi frmSiparis;
        private FormKullaniciYonetimi frmKullanici;
        private FormRaporlama frmRaporlama;
        private FormPersonelYonetimi frmPersonel;
        private FormAdisyon frmAdisyon;
        private RezervasyonYonetimi frmRezervasyon;
        private OdemeYonetimi frmOdeme; 
        private ToolStrip toolStripNav;

        public AnaForm(string kullaniciAdi, string kullaniciRol)
        {
            InitializeComponent();

            _kullaniciAdi = kullaniciAdi;
            _kullaniciRol = kullaniciRol?.ToLowerInvariant();

            this.KeyPreview = true;
            SetWelcomeLabel();
            UygunYetkileriAyarla();
        }

        public AnaForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void SetWelcomeLabel()
        {
            if (!string.IsNullOrEmpty(_kullaniciAdi) && this.Controls.ContainsKey("lblHosgeldin"))
            {
                var lbl = this.Controls["lblHosgeldin"] as Label;
                if (lbl != null) lbl.Text = $"Hoşgeldiniz, {_kullaniciAdi}";
            }
        }

       

        private void UygunYetkileriAyarla()
        {
            if (string.IsNullOrEmpty(_kullaniciRol)) return;

            
            if (_kullaniciRol == "musteri")
            {
                SetButtonsForRole(
                    musteriAktif: false,
                    menuAktif: false,
                    adisyonAktif: false,
                    kullaniciAktif: false,
                    raporAktif: false,
                    personelAktif: false,
                    masaAktif: false,
                      rezervasyonAktif: true, 
                    odemeAktif: false    
                );
            }
            
            else if (_kullaniciRol == "personel")
            {
                SetButtonsForRole(
                    musteriAktif: false,
                    menuAktif: false,
                    adisyonAktif: true,
                    kullaniciAktif: false,
                    raporAktif: false,
                    personelAktif: false,
                    masaAktif: true,
                    rezervasyonAktif: true, 
                    odemeAktif: false  

                );
            }
            
            else
            {
                SetButtonsForRole(
                    musteriAktif: true,
                    menuAktif: true,
                    adisyonAktif: true,
                    kullaniciAktif: true,
                    raporAktif: true,
                    personelAktif: true,
                    masaAktif: true,
                      rezervasyonAktif: true, 
                     odemeAktif: true   
                );
            }
        }

        private void SetButtonsForRole(
    bool musteriAktif,
    bool menuAktif,
    bool adisyonAktif,
    bool kullaniciAktif,
    bool raporAktif,
    bool personelAktif,
    bool masaAktif,
    bool rezervasyonAktif,
     bool odemeAktif )      
        {
            SetButtonState(btnMusteri, musteriAktif);
            SetButtonState(btnMenu, menuAktif);
            SetButtonState(btnAdisyon, adisyonAktif);
            SetButtonState(btnKullanici, kullaniciAktif);
            SetButtonState(btnRapor, raporAktif);
            SetButtonState(btnPersonel, personelAktif);
            SetButtonState(btnMasaYonetimi, masaAktif);
            SetButtonState(btnRezervasyon, rezervasyonAktif);
            SetButtonState(btnOdeme, odemeAktif); 

            
            if (btnCikis != null)
            {
                btnCikis.Enabled = true;
                btnCikis.BackColor = Color.FromArgb(18, 30, 81);
                btnCikis.ForeColor = Color.White;
            }

            
            if (musteriMenuItem != null) musteriMenuItem.Enabled = musteriAktif;
            if (menuMenuItem != null) menuMenuItem.Enabled = menuAktif;
            if (adisyonMenuItem != null) adisyonMenuItem.Enabled = adisyonAktif;
            if (kullaniciMenuItem != null) kullaniciMenuItem.Enabled = kullaniciAktif;
            if (raporMenuItem != null) raporMenuItem.Enabled = raporAktif;
            if (personelMenuItem != null) personelMenuItem.Enabled = personelAktif;
            if (toolStripMenuItem1 != null) toolStripMenuItem1.Enabled = masaAktif;
            if (cikisMenuItem2 != null) cikisMenuItem2.Enabled = true;
            if (odemeMenuItem != null) odemeMenuItem.Enabled = odemeAktif; 
        }

        private void SetButtonState(Button btn, bool aktif)
        {
            if (btn == null) return;

            btn.Enabled = aktif;

            if (aktif)
            {
                
                if (btn == btnCikis)
                {
                    btn.BackColor = Color.FromArgb(18, 30, 81);
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.FromArgb(18, 88, 122);
                }
            }
            else
            {
                
                btn.BackColor = Color.Gainsboro;
                btn.ForeColor = Color.Gray;
            }
        }

      

        private void DisableControls(params string[] controlNames)
        {
            foreach (var name in controlNames)
            {
                if (this.Controls.ContainsKey(name))
                {
                    var ctrl = this.Controls[name];
                    ctrl.Enabled = false;
                }
            }
        }

        private void btnKullanici_Click(object sender, EventArgs e)
        {
            if (!btnKullanici.Enabled) return;
            try { ShowOrActivateForm(ref frmKullanici); }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı yönetimi açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            if (!btnMusteri.Enabled) return;
            try { ShowOrActivateForm(ref frmMusteri); }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteri yönetimi açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (!btnMenu.Enabled) return;
            try { ShowOrActivateForm(ref frmMenu); }
            catch (Exception ex)
            {
                MessageBox.Show($"Menü yönetimi açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            if (!btnPersonel.Enabled) return;
            try { ShowOrActivateForm(ref frmPersonel); }
            catch (Exception ex)
            {
                MessageBox.Show($"Personel yönetimi açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            if (!btnRapor.Enabled) return;
            try { ShowOrActivateForm(ref frmRaporlama); }
            catch (Exception ex)
            {
                MessageBox.Show($"Raporlama açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            var sonuc = MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
                Application.Exit();
        }

        private void btnMasaYonetimi_Click(object sender, EventArgs e)
        {
            if (!btnMasaYonetimi.Enabled) return;
            ShowMasaPlani();
        }

        private void btnAdisyon_Click(object sender, EventArgs e)
        {
            if (!btnAdisyon.Enabled) return;
            ShowAdisyon();
        }
        private void btnOdeme_Click(object sender, EventArgs e)
        {
            if (!btnOdeme.Enabled) return;
            try { ShowOrActivateForm(ref frmOdeme); }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödeme yönetimi açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AnaForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetWelcomeLabel();
                UygunYetkileriAyarla();
            }
            catch { }

            InitToolStripNav();
        }

        private void CloseAllChildForms()
        {
            var forms = new Form[] { frmMusteri, frmMenu, frmSiparis, frmKullanici, frmRaporlama, frmPersonel, frmAdisyon, frmRezervasyon };

            foreach (var f in forms)
            {
                try
                {
                    if (f != null && !f.IsDisposed)
                    {
                        f.FormClosed -= ChildFormClosed;
                        f.Close();
                        f.Dispose();
                    }
                }
                catch { }
            }

            frmMusteri = null;
            frmMenu = null;
            frmSiparis = null;
            frmKullanici = null;
            frmRaporlama = null;
            frmPersonel = null;
            frmAdisyon = null;
            frmRezervasyon = null;
        }

        private void ShowOrActivateForm<T>(ref T formField) where T : Form, new()
        {
            CloseAllChildForms();

            formField = new T();
            formField.StartPosition = FormStartPosition.CenterParent;
            formField.FormClosed += ChildFormClosed;
            formField.Show(this);
        }

        private void ChildFormClosed(object sender, FormClosedEventArgs e)
        {
            try { this.Activate(); } catch { }

            var f = sender as Form;
            if (object.ReferenceEquals(f, frmMusteri)) frmMusteri = null;
            else if (object.ReferenceEquals(f, frmMenu)) frmMenu = null;
            else if (object.ReferenceEquals(f, frmSiparis)) frmSiparis = null;
            else if (object.ReferenceEquals(f, frmKullanici)) frmKullanici = null;
            else if (object.ReferenceEquals(f, frmRaporlama)) frmRaporlama = null;
            else if (object.ReferenceEquals(f, frmPersonel)) frmPersonel = null;
            else if (object.ReferenceEquals(f, frmAdisyon)) frmAdisyon = null;
            else if (object.ReferenceEquals(f, frmRezervasyon)) frmRezervasyon = null;
            else if (object.ReferenceEquals(f, frmOdeme)) frmOdeme = null;
        }

        private void ShowMusteri() => ShowOrActivateForm(ref frmMusteri);
        private void ShowMenu() => ShowOrActivateForm(ref frmMenu);
        private void ShowSiparis() => ShowOrActivateForm(ref frmSiparis);
        private void ShowKullanici() => ShowOrActivateForm(ref frmKullanici);
        private void ShowRaporlama() => ShowOrActivateForm(ref frmRaporlama);
        private void ShowPersonel() => ShowOrActivateForm(ref frmPersonel);

        private void ShowAdisyon()
        {
            try
            {
                using (var frm = new FormAdisyon(0, null))
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Adisyon ekranı açılırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowMasaPlani()
        {
            try
            {
                using (var frm = new FormMasaPlani())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masa planı açılırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void HandleFunctionKey(Keys key)
        {
            switch (key)
            {
                case Keys.F1: if (btnMusteri.Enabled) ShowMusteri(); break;
                case Keys.F2: if (btnMenu.Enabled) ShowMenu(); break;
                case Keys.F3: if (btnAdisyon.Enabled) ShowAdisyon(); break;
                case Keys.F4: if (btnKullanici.Enabled) ShowKullanici(); break;
                case Keys.F5: if (btnRapor.Enabled) ShowRaporlama(); break;
                case Keys.F6: if (btnPersonel.Enabled) ShowPersonel(); break;
                case Keys.F7: if (btnMasaYonetimi.Enabled) ShowMasaPlani(); break;
                case Keys.F8: if (btnRezervasyon.Enabled) btnRezervasyon_Click(null, null); break;
                case Keys.F9: if (btnOdeme.Enabled) btnOdeme_Click(null, null); break; 
                case Keys.F12: this.Close(); break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData >= Keys.F1 && keyData <= Keys.F12)
            {
                HandleFunctionKey(keyData);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void musteriMenuItem_Click(object sender, EventArgs e) { if (musteriMenuItem.Enabled) ShowMusteri(); }
        private void menuMenuItem_Click(object sender, EventArgs e) { if (menuMenuItem.Enabled) ShowMenu(); }
        private void siparisMenuItem_Click(object sender, EventArgs e) { }
        private void kullaniciMenuItem_Click(object sender, EventArgs e) { if (kullaniciMenuItem.Enabled) ShowKullanici(); }
        private void raporMenuItem_Click(object sender, EventArgs e) { if (raporMenuItem.Enabled) ShowRaporlama(); }
        private void personelMenuItem_Click(object sender, EventArgs e) { if (personelMenuItem.Enabled) ShowPersonel(); }
        private void cikisMenuItem_Click(object sender, EventArgs e) => Application.Exit();

        private void AnaForm_KeyDown_1(object sender, KeyEventArgs e)
        {
            try { AnaForm_KeyDown(sender, e); }
            catch { HandleFunctionKey(e.KeyCode); }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }
        private void AnaForm_KeyDown(object sender, KeyEventArgs e)
        {
            HandleFunctionKey(e.KeyCode);
            e.Handled = true;
        }

        private void panelTop_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }

        private void InitToolStripNav()
        {
            if (flowLayoutPanel1 == null) return;
            if (toolStripNav != null) return;

            toolStripNav = new ToolStrip
            {
                Name = "toolStripNav",
                GripStyle = ToolStripGripStyle.Hidden,
                AutoSize = false,
                Height = flowLayoutPanel1.Height,
                BackColor = flowLayoutPanel1.BackColor,
                Renderer = new ToolStripProfessionalRenderer(),
                LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow,
                Padding = new Padding(0),
                Margin = new Padding(0),
                ForeColor = Color.White,
                Dock = DockStyle.Left
            };

            
            this.Resize += (s, e) =>
            {
                if (flowLayoutPanel1 != null && toolStripNav != null)
                {
                    toolStripNav.Height = flowLayoutPanel1.Height;
                }
            };
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void btnRezervasyon_Click(object sender, EventArgs e)
        {
            if (!btnRezervasyon.Enabled) return;
            try { ShowOrActivateForm(ref frmRezervasyon); }
            catch (Exception ex)
            {
                MessageBox.Show($"Rezervasyon yönetimi açılamadı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}