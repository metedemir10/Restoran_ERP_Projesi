using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormProfil : Form
    {
        private readonly string _kullaniciAdi;
        private readonly string _connStr;
        private int _kullaniciId; 

        private string _ilkAdSoyad;
        private string _ilkTelefon;
        private string _ilkEmail;

        public FormProfil(string kullaniciAdi)
        {
            InitializeComponent();

            _kullaniciAdi = kullaniciAdi;
            var csSetting = ConfigurationManager.ConnectionStrings["RestoranDB"];
            _connStr = csSetting?.ConnectionString ?? "";

            this.Load += FormProfil_Load;
            this.Resize += FormProfil_Resize;

            btnKaydet.Click += BtnKaydet_Click;
            btnIptal.Click += (s, e) => this.Close();
            btnSifirla.Click += BtnSifirla_Click;
            chkSifreGoster.CheckedChanged += ChkSifreGoster_CheckedChanged;
        }

        private void FormProfil_Load(object sender, EventArgs e)
        {
            if (!panelContent.Controls.Contains(grpKisisel))
            {
                panelContent.Controls.Add(grpKisisel);
                panelContent.Controls.Add(grpSifre);
                panelContent.Controls.Add(btnKaydet);
                panelContent.Controls.Add(btnIptal);
                panelContent.Controls.Add(btnSifirla);
                panelContent.Controls.Add(lblStatus);
            }

            txtKullaniciAdi.Text = _kullaniciAdi;
            txtKullaniciAdi.ReadOnly = false;

            YukleKullaniciBilgileri();
            MerkezeHizala();
        }

        private void FormProfil_Resize(object sender, EventArgs e)
        {
            MerkezeHizala();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message ?? string.Empty;
        }

        private void YukleKullaniciBilgileri()
        {
            if (string.IsNullOrWhiteSpace(_connStr) || string.IsNullOrWhiteSpace(_kullaniciAdi))
                return;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_ProfilGetir", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KullaniciAdi", _kullaniciAdi);
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show("Kullanıcı kaydı bulunamadı.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                       
                        _kullaniciId = Convert.ToInt32(dr["KullanicilarId"]);

                        txtAd.Text = dr["AdSoyad"]?.ToString();
                        txtTelefon.Text = dr["Telefon"]?.ToString();
                        txtEmail.Text = dr["Eposta"]?.ToString();

                        txtEskiSifre.Text = "";
                        txtYeniSifre.Text = "";
                        txtYeniSifreTekrar.Text = "";

                        _ilkAdSoyad = txtAd.Text;
                        _ilkTelefon = txtTelefon.Text;
                        _ilkEmail = txtEmail.Text;

                        SetStatus("");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil bilgileri yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Profil bilgileri yüklenemedi.");
            }
        }

        private void MerkezeHizala()
        {
            if (panelContent == null) return;

            int contentWidth = grpKisisel.Width + grpSifre.Width + 40;
            int contentHeight = grpKisisel.Height;

            int centerX = panelContent.ClientSize.Width / 2;
            int centerY = panelContent.ClientSize.Height / 2;

            grpKisisel.Left = centerX - (contentWidth / 2);
            grpKisisel.Top = centerY - (contentHeight / 2) - 40;

            grpSifre.Left = grpKisisel.Right + 40;
            grpSifre.Top = grpKisisel.Top;

            int buttonsY = grpKisisel.Bottom + 25;

            btnSifirla.Top = buttonsY;
            btnKaydet.Top = buttonsY;
            btnIptal.Top = buttonsY;

            int buttonsTotalWidth =
                btnSifirla.Width + 20 + btnKaydet.Width + 20 + btnIptal.Width;
            int buttonsStartX = centerX - buttonsTotalWidth / 2;

            btnSifirla.Left = buttonsStartX;
            btnKaydet.Left = btnSifirla.Right + 20;
            btnIptal.Left = btnKaydet.Right + 20;

            lblStatus.Left = 20;
            lblStatus.Top = panelContent.ClientSize.Height - lblStatus.Height - 10;
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            txtAd.Text = _ilkAdSoyad;
            txtTelefon.Text = _ilkTelefon;
            txtEmail.Text = _ilkEmail;

            txtEskiSifre.Text = "";
            txtYeniSifre.Text = "";
            txtYeniSifreTekrar.Text = "";

            SetStatus("Değişiklikler temizlendi.");
        }

        private void ChkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            char ch = chkSifreGoster.Checked ? '\0' : '•';
            txtEskiSifre.PasswordChar = ch;
            txtYeniSifre.PasswordChar = ch;
            txtYeniSifreTekrar.PasswordChar = ch;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Bağlantı dizesi bulunamadı.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        using (var cmd = new MySqlCommand("sp_ProfilGuncelle", conn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@KullanicilarId", _kullaniciId);
                            cmd.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text.Trim());
                            cmd.Parameters.AddWithValue("@AdSoyad", txtAd.Text.Trim());
                            cmd.Parameters.AddWithValue("@Telefon", (object)txtTelefon.Text.Trim() ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Eposta", (object)txtEmail.Text.Trim() ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        bool sifreDegistirmekIstiyor =
                            !string.IsNullOrWhiteSpace(txtEskiSifre.Text) ||
                            !string.IsNullOrWhiteSpace(txtYeniSifre.Text) ||
                            !string.IsNullOrWhiteSpace(txtYeniSifreTekrar.Text);

                        if (sifreDegistirmekIstiyor)
                        {
                            if (!DegistirSifre(conn, tran))
                            {
                                tran.Rollback();
                                return;
                            }
                        }
                        tran.Commit();
                    }
                }

                MessageBox.Show("Profil bilgileriniz güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetStatus("Profil başarıyla güncellendi.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil kaydedilemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Profil kaydedilirken hata oluştu.");
            }
        }

        private bool DegistirSifre(MySqlConnection conn, MySqlTransaction tran)
        {
            string mevcutSifre = null;
            using (var cmdGet = new MySqlCommand("sp_KullaniciSifreGetir", conn, tran))
            {
                cmdGet.CommandType = CommandType.StoredProcedure;
                cmdGet.Parameters.AddWithValue("@KullanicilarId", _kullaniciId);
                var result = cmdGet.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    mevcutSifre = result.ToString();
            }

            if (mevcutSifre == null)
            {
                MessageBox.Show("Mevcut şifre alınamadı.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!string.Equals(mevcutSifre, txtEskiSifre.Text))
            {
                MessageBox.Show("Eski şifrenizi yanlış girdiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEskiSifre.Focus();
                return false;
            }

            using (var cmdUpdate = new MySqlCommand("sp_KullaniciSifreGuncelle", conn, tran))
            {
                cmdUpdate.CommandType = CommandType.StoredProcedure;
                cmdUpdate.Parameters.AddWithValue("@KullanicilarId", _kullaniciId);
                cmdUpdate.Parameters.AddWithValue("@YeniSifre", txtYeniSifre.Text.Trim());
                cmdUpdate.ExecuteNonQuery();
            }
            return true;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Ad Soyad alanı boş olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAd.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) &&
                !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            bool sifreDegistirmekIstiyor =
                !string.IsNullOrWhiteSpace(txtEskiSifre.Text) ||
                !string.IsNullOrWhiteSpace(txtYeniSifre.Text) ||
                !string.IsNullOrWhiteSpace(txtYeniSifreTekrar.Text);

            if (sifreDegistirmekIstiyor)
            {
                if (string.IsNullOrWhiteSpace(txtEskiSifre.Text))
                {
                    MessageBox.Show("Şifre değiştirmek için eski şifrenizi girin.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEskiSifre.Focus();
                    return false;
                }

                if (txtYeniSifre.Text.Length < 4)
                {
                    MessageBox.Show("Yeni şifre en az 4 karakter olmalıdır.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYeniSifre.Focus();
                    return false;
                }

                if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
                {
                    MessageBox.Show("Yeni şifre ve tekrarı aynı olmalıdır.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYeniSifreTekrar.Focus();
                    return false;
                }
            }

            return true;
        }
    }
}