using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormMusteriYonetimi : BaseChildForm
    {
        private readonly string _connStr;

        public FormMusteriYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";
            this.Load += FormMusteriYonetimi_Load;
        }

        private void FormMusteriYonetimi_Load(object sender, EventArgs e)
        {
            LoadMusteriler();
            StyleGrid();

            pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            if (Properties.Resources.indir != null)
            {
                pbAvatar.Image = Properties.Resources.indir;
            }
        }

        private void StyleGrid()
        {
            dgvMusteriler.EnableHeadersVisualStyles = false;
            dgvMusteriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 88, 122);
            dgvMusteriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMusteriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvMusteriler.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgvMusteriler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(23, 158, 172);
            dgvMusteriler.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvMusteriler.RowTemplate.Height = 28;
            dgvMusteriler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
        }

        private void LoadMusteriler()
        {
            if (string.IsNullOrWhiteSpace(_connStr)) return;

            
            string query = "SELECT KullaniciID, KullaniciAdi, Email, AdSoyad, Telefon FROM kullanicilar WHERE Rol = 'musteri'";

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand(query, conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvMusteriler.DataSource = dt;

                    
                    if (dgvMusteriler.Columns.Contains("KullaniciID"))
                        dgvMusteriler.Columns["KullaniciID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenirken hata: " + ex.Message);
            }
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            string adsoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string eposta = txtEposta.Text.Trim(); 

            if (string.IsNullOrWhiteSpace(adsoyad))
            {
                MessageBox.Show("Ad Soyad girin.");
                return;
            }

            
            string kullaniciAdi = "musteri_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string sifre = "musteri123";
            string rol = "musteri";

            
            string insertQuery = "INSERT INTO kullanicilar (KullaniciAdi, Sifre, Rol, Email, AdSoyad, Telefon) VALUES (@KullaniciAdi, @Sifre, @Rol, @Email, @AdSoyad, @Telefon)";

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@Sifre", sifre);
                    cmd.Parameters.AddWithValue("@Rol", rol);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);
                    cmd.Parameters.AddWithValue("@AdSoyad", adsoyad);
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Müşteri başarıyla eklendi.\n\nKullanıcı Adı: " + kullaniciAdi, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMusteriler();
                        Temizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri eklenirken hata: " + ex.Message);
            }
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek satırı seçin.");
                return;
            }

            
            var idObj = dgvMusteriler.SelectedRows[0].Cells["KullaniciID"].Value;
            if (idObj == null)
            {
                MessageBox.Show("Seçili satırın ID'si yok.");
                return;
            }

            int id = Convert.ToInt32(idObj);
            string adsoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            
            string updateQuery = "UPDATE kullanicilar SET AdSoyad = @AdSoyad, Email = @Email, Telefon = @Telefon WHERE KullaniciID = @Id";

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@AdSoyad", adsoyad);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(eposta) ? (object)DBNull.Value : eposta);
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Müşteri bilgileri güncellendi." : "Güncelleme başarısız.");
                }

                LoadMusteriler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek satırı seçin.");
                return;
            }

            
            var idObj = dgvMusteriler.SelectedRows[0].Cells["KullaniciID"].Value;
            if (idObj == null)
            {
                MessageBox.Show("Seçili satırın ID'si yok.");
                return;
            }

            int id = Convert.ToInt32(idObj);

            if (MessageBox.Show("Bu müşteriyi tamamen silmek istediğinize emin misiniz?", "Müşteri Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            
            string deleteQuery = "DELETE FROM kullanicilar WHERE KullaniciID = @Id";

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Müşteri başarıyla silindi." : "Silme işlemi başarısız.");
                }

                LoadMusteriler();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

        private void btnMusteriTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count == 0) return;

            var row = dgvMusteriler.SelectedRows[0];

         
            txtAdSoyad.Text = row.Cells["AdSoyad"].Value?.ToString() ?? "";
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";

            if (dgvMusteriler.Columns.Contains("Email"))
                txtEposta.Text = row.Cells["Email"].Value?.ToString() ?? "";

            txtAdres.Text = ""; 
        }

        private void Temizle()
        {
            txtAdSoyad.Text = "";
            txtTelefon.Text = "";
            txtEposta.Text = "";
            txtAdres.Text = "";
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pbAvatar_Click(object sender, EventArgs e) { }
    }
}