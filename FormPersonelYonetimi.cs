using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormPersonelYonetimi : BaseChildForm
    {
        private readonly string _connStr;

        public FormPersonelYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";

            this.Load += FormPersonelYonetimi_Load;
            dgvPersonel.SelectionChanged += dgvPersonel_SelectionChanged;
            btnPersonelEkle.Click += btnPersonelEkle_Click;
            btnPersonelGuncelle.Click += btnPersonelGüncelle_Click;
            btnPersonelSil.Click += btnPersonelSil_Click;
            btnPersonelTemizle.Click += btnPersonelTemizle_Click;
        }

        private void FormPersonelYonetimi_Load(object sender, EventArgs e)
        {
            ApplyGridStyle();
            ApplyButtonStyle();
            ApplyRightPanelStyle();
            LoadPersoneller();
        }

        #region Stil

        private void ApplyGridStyle()
        {
            var g = dgvPersonel;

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
            g.ColumnHeadersHeight = 32;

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
            StyleButton(btnPersonelEkle, Color.FromArgb(23, 158, 172), Color.White);
            StyleButton(btnPersonelGuncelle, Color.FromArgb(18, 88, 122), Color.White);
            StyleButton(btnPersonelTemizle, Color.FromArgb(239, 202, 109), Color.FromArgb(18, 30, 81));
            StyleButton(btnPersonelSil, Color.FromArgb(18, 30, 81), Color.White);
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

            lblIsim.Font = labelFont;
            lblIsim.ForeColor = labelColor;
            lblTelefon.Font = labelFont;
            lblTelefon.ForeColor = labelColor;
            lblEposta.Font = labelFont;
            lblEposta.ForeColor = labelColor;
            lblGorev.Font = labelFont;
            lblGorev.ForeColor = labelColor;
            lblIseGirisTarihi.Font = labelFont;
            lblIseGirisTarihi.ForeColor = labelColor;
            lblMaas.Font = labelFont;
            lblMaas.ForeColor = labelColor;
            chkEtkin.Font = textFont;
            chkEtkin.ForeColor = labelColor;

            txtPersonelAdi.Font = textFont;
            txtPersonelAdi.ForeColor = labelColor;
            txtPersonelTelefon.Font = textFont;
            txtPersonelTelefon.ForeColor = labelColor;
            txtPersonelEposta.Font = textFont;
            txtPersonelEposta.ForeColor = labelColor;
            txtPersonelGorev.Font = textFont;
            txtPersonelGorev.ForeColor = labelColor;
            dtIseGirisTarihi.Font = textFont;
            txtMaas.Font = textFont;
            txtMaas.ForeColor = labelColor;

            panelSag.BackColor = Color.WhiteSmoke;
        }

        #endregion

        #region Veri

        private void LoadPersoneller()
        {
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Veritabanı bağlantısı yok!");
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_PersonelListele", conn))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvPersonel.DataSource = dt;

                    
                    if (dgvPersonel.Columns.Contains("PersonellerId"))
                        dgvPersonel.Columns["PersonellerId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personeller yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            string adSoyad = txtPersonelAdi.Text.Trim();
            string gorev = txtPersonelGorev.Text.Trim();
            string telefon = txtPersonelTelefon.Text.Trim();
            string eposta = txtPersonelEposta.Text.Trim();
            DateTime iseGiris = dtIseGirisTarihi.Value.Date;
            bool etkin = chkEtkin.Checked;
            decimal? maas = null;
            if (decimal.TryParse(txtMaas.Text.Replace(".", ","), out var m)) maas = m;

            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(gorev))
            {
                MessageBox.Show("Ad-Soyad ve Görev zorunludur!");
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_PersonelEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                    cmd.Parameters.AddWithValue("@Pozisyon", gorev);
                    cmd.Parameters.AddWithValue("@Telefon", (object)telefon ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Eposta", (object)eposta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IseGirisTarihi", iseGiris);
                    cmd.Parameters.AddWithValue("@EtkinMi", etkin);
                    cmd.Parameters.AddWithValue("@Maas", (object)maas ?? DBNull.Value);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Personel eklendi." : "Kayıt başarısız.");
                    LoadPersoneller();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel eklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPersonelGüncelle_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellemek için satır seçiniz!");
                return;
            }

            var id = dgvPersonel.SelectedRows[0].Cells["PersonellerId"].Value;
            string adSoyad = txtPersonelAdi.Text.Trim();
            string gorev = txtPersonelGorev.Text.Trim();
            string telefon = txtPersonelTelefon.Text.Trim();
            string eposta = txtPersonelEposta.Text.Trim();
            DateTime iseGiris = dtIseGirisTarihi.Value.Date;
            bool etkin = chkEtkin.Checked;
            decimal? maas = null;
            if (decimal.TryParse(txtMaas.Text.Replace(".", ","), out var m)) maas = m;

            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(gorev))
            {
                MessageBox.Show("Ad-Soyad ve Görev zorunludur!");
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_PersonelGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PersonellerId", id);
                    cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                    cmd.Parameters.AddWithValue("@Pozisyon", gorev);
                    cmd.Parameters.AddWithValue("@Telefon", (object)telefon ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Eposta", (object)eposta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IseGirisTarihi", iseGiris);
                    cmd.Parameters.AddWithValue("@EtkinMi", etkin);
                    cmd.Parameters.AddWithValue("@Maas", (object)maas ?? DBNull.Value);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Güncelleme başarılı." : "Güncelleme başarısız.");
                    LoadPersoneller();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPersonelSil_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silmek için satır seçiniz!");
                return;
            }
            var id = dgvPersonel.SelectedRows[0].Cells["PersonellerId"].Value;
            var dr = MessageBox.Show("Personel silinsin mi?", "Sil", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_PersonelSil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PersonellerId", id);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Silme başarılı." : "Silme başarısız.");
                    LoadPersoneller();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel silinirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPersonelTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvPersonel_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0) return;

            var row = dgvPersonel.SelectedRows[0];
            txtPersonelAdi.Text = row.Cells["AdSoyad"].Value?.ToString() ?? "";
            txtPersonelGorev.Text = row.Cells["Pozisyon"].Value?.ToString() ?? "";
            txtPersonelTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
            txtPersonelEposta.Text = row.Cells["Eposta"].Value?.ToString() ?? "";

            if (row.Cells["IseGirisTarihi"].Value != DBNull.Value)
                dtIseGirisTarihi.Value = Convert.ToDateTime(row.Cells["IseGirisTarihi"].Value);
            else
                dtIseGirisTarihi.Value = DateTime.Today;

            if (row.Cells["EtkinMi"].Value != DBNull.Value)
                chkEtkin.Checked = Convert.ToBoolean(row.Cells["EtkinMi"].Value);
            else
                chkEtkin.Checked = true;

            if (row.Cells["Maas"].Value != DBNull.Value)
                txtMaas.Text = Convert.ToDecimal(row.Cells["Maas"].Value).ToString("0.##");
            else
                txtMaas.Text = "";
        }

        private void Temizle()
        {
            txtPersonelAdi.Text = "";
            txtPersonelGorev.Text = "";
            txtPersonelTelefon.Text = "";
            txtPersonelEposta.Text = "";
            dtIseGirisTarihi.Value = DateTime.Today;
            chkEtkin.Checked = true;
            txtMaas.Text = "";
            dgvPersonel.ClearSelection();
        }

        #endregion
    }
}