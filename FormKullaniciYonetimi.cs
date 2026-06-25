using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormKullaniciYonetimi : BaseChildForm
    {
       

        private readonly string _connStr;

        public FormKullaniciYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? string.Empty;

          
            this.Load += FormKullaniciYonetimi_Load;
        }

        private void FormKullaniciYonetimi_Load(object sender, EventArgs e)
        {
            LoadKullanicilar();

            if (cmbRol.Items.Count == 0)
            {
                cmbRol.Items.AddRange(new string[] { "musteri", "personel", "yonetici" });
            }

            
            ApplyGridStyle();
            ApplyButtonStyle();
            ApplyRightPanelStyle();
        }

        #region Stil Ayarları

        private void ApplyGridStyle()
        {
            var g = dgvKullanicilar;

            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.ReadOnly = true;

            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;

            
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 88, 122);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Bold);
            g.ColumnHeadersHeight = 34;

            
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.Black;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(23, 158, 172);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);

            
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 26;
            g.GridColor = Color.LightGray;
        }

        private void ApplyButtonStyle()
        {
            
            StyleButton(btnEkle, Color.FromArgb(23, 158, 172), Color.White);

            
            StyleButton(btnGuncelle, Color.FromArgb(18, 88, 122), Color.White);

            
            StyleButton(btnTemizle, Color.FromArgb(239, 202, 109), Color.FromArgb(18, 30, 81));

            
            StyleButton(btnSil, Color.FromArgb(18, 30, 81), Color.White);
        }

        private void StyleButton(Button btn, Color back, Color fore)
        {
            btn.BackColor = back;
            btn.ForeColor = fore;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
        }

        private void ApplyRightPanelStyle()
        {
           
            Font labelFont = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            Font textFont = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            Color labelColor = Color.FromArgb(18, 30, 81);

            lblKullaniciAdi.Font = labelFont;
            lblKullaniciAdi.ForeColor = labelColor;

            lblSifre.Font = labelFont;
            lblSifre.ForeColor = labelColor;

            lblAdSoyad.Font = labelFont;
            lblAdSoyad.ForeColor = labelColor;

            lblEposta.Font = labelFont;
            lblEposta.ForeColor = labelColor;

            lblRol.Font = labelFont;
            lblRol.ForeColor = labelColor;

            lblEtkin.Font = labelFont;
            lblEtkin.ForeColor = labelColor;

            txtKullaniciAdi.Font = textFont;
            txtKullaniciAdi.ForeColor = labelColor;

            txtSifre.Font = textFont;
            txtSifre.ForeColor = labelColor;

            txtAdSoyad.Font = textFont;
            txtAdSoyad.ForeColor = labelColor;

            txtEposta.Font = textFont;
            txtEposta.ForeColor = labelColor;

            cmbRol.Font = textFont;
            cmbRol.ForeColor = labelColor;

            chkEtkin.Font = textFont;
            chkEtkin.ForeColor = labelColor;

           
            panelSag.BackColor = Color.WhiteSmoke;
        }

        #endregion

        #region Veri Yükleme / CRUD

        private void LoadKullanicilar()
        {
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Connection string yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_KullanicilariListele", conn))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvKullanicilar.DataSource = dt;

                    
                    if (dgvKullanicilar.Columns.Contains("KullanicilarId"))
                        dgvKullanicilar.Columns["KullanicilarId"].Visible = false;

                    if (dgvKullanicilar.Columns.Contains("KullaniciAdi"))
                        dgvKullanicilar.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
                    if (dgvKullanicilar.Columns.Contains("AdSoyad"))
                        dgvKullanicilar.Columns["AdSoyad"].HeaderText = "Ad-Soyad";
                    if (dgvKullanicilar.Columns.Contains("Eposta"))
                        dgvKullanicilar.Columns["Eposta"].HeaderText = "E-posta";
                    if (dgvKullanicilar.Columns.Contains("Rol"))
                        dgvKullanicilar.Columns["Rol"].HeaderText = "Rol";
                    if (dgvKullanicilar.Columns.Contains("EtkinMi"))
                        dgvKullanicilar.Columns["EtkinMi"].HeaderText = "Etkin";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcılar yüklenirken hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string adsoyad = txtAdSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();
            string rol = cmbRol.SelectedItem?.ToString() ?? "musteri";
            bool etkin = chkEtkin.Checked;

            if (string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre zorunlu.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hash = HashPassword(sifre);

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    
                    using (var chk = new MySqlCommand("sp_KullaniciVarMi", conn))
                    {
                        chk.CommandType = CommandType.StoredProcedure;
                        chk.Parameters.AddWithValue("@KullaniciAdi", kadi);
                        chk.Parameters.AddWithValue("@Eposta",
                            string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);

                        int cnt = (int)chk.ExecuteScalar();
                        if (cnt > 0)
                        {
                            MessageBox.Show("Aynı kullanıcı adı veya e-posta mevcut.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new MySqlCommand("sp_KullaniciEkle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@KullaniciAdi", kadi);
                        cmd.Parameters.AddWithValue("@Sifre", hash);
                        cmd.Parameters.AddWithValue("@AdSoyad",
                            string.IsNullOrWhiteSpace(adsoyad) ? (object)DBNull.Value : adsoyad);
                        cmd.Parameters.AddWithValue("@Eposta",
                            string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);
                        cmd.Parameters.AddWithValue("@Rol", rol);
                        cmd.Parameters.AddWithValue("@EtkinMi", etkin);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Kullanıcı eklendi.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadKullanicilar();
                            Temizle();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek satırı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var idObj = dgvKullanicilar.SelectedRows[0].Cells["KullanicilarId"].Value;
            if (idObj == null)
            {
                MessageBox.Show("Seçili satırın ID'si yok.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Guid id = Guid.Parse(idObj.ToString());
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string adsoyad = txtAdSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();
            string rol = cmbRol.SelectedItem?.ToString() ?? "musteri";
            bool etkin = chkEtkin.Checked;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();

                    using (var chk = new MySqlCommand("sp_BaskaKullaniciVarMi", conn))
                    {
                        chk.CommandType = CommandType.StoredProcedure;
                        chk.Parameters.AddWithValue("@KullaniciAdi", kadi);
                        chk.Parameters.AddWithValue("@Eposta",
                            string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);
                        chk.Parameters.AddWithValue("@KullanicilarId", id);

                        int cnt = (int)chk.ExecuteScalar();
                        if (cnt > 0)
                        {
                            MessageBox.Show("Aynı kullanıcı adı veya e-posta başka kayıtta mevcut.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    if (!string.IsNullOrEmpty(sifre))
                    {
                        string hash = HashPassword(sifre);
                        using (var cmd = new MySqlCommand("sp_KullaniciGuncelle_Sifreli", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@KullanicilarId", id);
                            cmd.Parameters.AddWithValue("@KullaniciAdi", kadi);
                            cmd.Parameters.AddWithValue("@Sifre", hash);
                            cmd.Parameters.AddWithValue("@AdSoyad",
                                string.IsNullOrWhiteSpace(adsoyad) ? (object)DBNull.Value : adsoyad);
                            cmd.Parameters.AddWithValue("@Eposta",
                                string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);
                            cmd.Parameters.AddWithValue("@Rol", rol);
                            cmd.Parameters.AddWithValue("@EtkinMi", etkin);

                            int rows = cmd.ExecuteNonQuery();
                            MessageBox.Show(rows > 0 ? "Güncellendi." : "Güncelleme başarısız.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        using (var cmd = new MySqlCommand("sp_KullaniciGuncelle_Sifresiz", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@KullanicilarId", id);
                            cmd.Parameters.AddWithValue("@KullaniciAdi", kadi);
                            cmd.Parameters.AddWithValue("@AdSoyad",
                                string.IsNullOrWhiteSpace(adsoyad) ? (object)DBNull.Value : adsoyad);
                            cmd.Parameters.AddWithValue("@Eposta",
                                string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);
                            cmd.Parameters.AddWithValue("@Rol", rol);
                            cmd.Parameters.AddWithValue("@EtkinMi", etkin);

                            int rows = cmd.ExecuteNonQuery();
                            MessageBox.Show(rows > 0 ? "Güncellendi." : "Güncelleme başarısız.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                LoadKullanicilar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek satırı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var idObj = dgvKullanicilar.SelectedRows[0].Cells["KullanicilarId"].Value;
            if (idObj == null)
            {
                MessageBox.Show("Seçili satırın ID'si yok.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Guid id = Guid.Parse(idObj.ToString());

            var dr = MessageBox.Show("Kullanıcıyı silmek istediğinize emin misiniz?", "Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_KullaniciSil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KullanicilarId", id);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Silindi." : "Silme başarısız.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadKullanicilar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0) return;

            var row = dgvKullanicilar.SelectedRows[0];

            txtKullaniciAdi.Text = row.Cells["KullaniciAdi"].Value?.ToString() ?? string.Empty;
            txtAdSoyad.Text = row.Cells["AdSoyad"].Value?.ToString() ?? string.Empty;
            txtEposta.Text = row.Cells["Eposta"].Value?.ToString() ?? string.Empty;

            var rolCell = row.Cells["Rol"].Value?.ToString();
            if (!string.IsNullOrEmpty(rolCell) && cmbRol.Items.Contains(rolCell))
                cmbRol.SelectedItem = rolCell;
            else
                cmbRol.SelectedIndex = -1;

            chkEtkin.Checked = row.Cells["EtkinMi"].Value != DBNull.Value &&
                               Convert.ToBoolean(row.Cells["EtkinMi"].Value);

            txtSifre.Text = string.Empty;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtKullaniciAdi.Text = string.Empty;
            txtSifre.Text = string.Empty;
            txtAdSoyad.Text = string.Empty;
            txtEposta.Text = string.Empty;
            cmbRol.SelectedIndex = -1;
            chkEtkin.Checked = false;
            dgvKullanicilar.ClearSelection();
        }

        private string HashPassword(string plain)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(plain);
                var hashed = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hashed);
            }
        }

        #endregion
    }
}