using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormMenuYonetimi : BaseChildForm
    {
        private readonly string _connStr;
        private readonly string _imageFolder =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UrunResimleri");

        private string _seciliResimDosyasi;

        
        private class KategoriItem
        {
            public string Id { get; set; }
            public string Ad { get; set; }
            public override string ToString() => Ad;
        }

        public FormMenuYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";
            this.Load += FormMenuYonetimi_Load;
        }

        private void FormMenuYonetimi_Load(object sender, EventArgs e)
        {
            if (!System.IO.Directory.Exists(_imageFolder))
                System.IO.Directory.CreateDirectory(_imageFolder);

            LoadKategoriler();
            LoadMenuUrunleri();
            StyleGrid();
        }

        private void StyleGrid()
        {
            dgvMenuAdmin.EnableHeadersVisualStyles = false;
            dgvMenuAdmin.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 88, 122);
            dgvMenuAdmin.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMenuAdmin.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvMenuAdmin.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgvMenuAdmin.DefaultCellStyle.SelectionBackColor = Color.FromArgb(23, 158, 172);
            dgvMenuAdmin.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvMenuAdmin.RowTemplate.Height = 28;
            dgvMenuAdmin.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
        }

        private void LoadKategoriler()
        {
            if (string.IsNullOrWhiteSpace(_connStr)) return;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_MenuKategorileriListele", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        var list = new List<KategoriItem>();
                        while (rdr.Read())
                        {
                            list.Add(new KategoriItem
                            {
                                
                                Id = rdr.GetValue(0).ToString(),
                                Ad = rdr.GetValue(1).ToString()
                            });
                        }

                        cmbKategori.DataSource = list;
                        cmbKategori.DisplayMember = nameof(KategoriItem.Ad);
                        cmbKategori.ValueMember = nameof(KategoriItem.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadMenuUrunleri()
        {
            if (string.IsNullOrWhiteSpace(_connStr)) return;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_MenuUrunleriListele", conn))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvMenuAdmin.DataSource = dt;

                    if (dgvMenuAdmin.Columns.Contains("MenuUrunlerId"))
                        dgvMenuAdmin.Columns["MenuUrunlerId"].Visible = false;

                    if (dgvMenuAdmin.Columns.Contains("MenuKategorileriId"))
                        dgvMenuAdmin.Columns["MenuKategorileriId"].Visible = false;

                    if (dgvMenuAdmin.Columns.Contains("StokKodu"))
                        dgvMenuAdmin.Columns["StokKodu"].Visible = false;

                    if (dgvMenuAdmin.Columns.Contains("ResimYolu"))
                        dgvMenuAdmin.Columns["ResimYolu"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata: " + ex.Message);
            }

            if (dgvMenuAdmin.Columns.Contains("Ad"))
                dgvMenuAdmin.Columns["Ad"].HeaderText = "Ürün Adı";

            if (dgvMenuAdmin.Columns.Contains("Fiyat"))
                dgvMenuAdmin.Columns["Fiyat"].HeaderText = "Fiyat";

            if (dgvMenuAdmin.Columns.Contains("Stok"))
                dgvMenuAdmin.Columns["Stok"].HeaderText = "Stok";

            if (dgvMenuAdmin.Columns.Contains("EtkinMi"))
                dgvMenuAdmin.Columns["EtkinMi"].HeaderText = "Aktif";
        }

        private void TemizleUrunFormu()
        {
            txtUrunAdi.Text = "";
            txtFiyat.Text = "";
            txtStok.Text = "";
            chkAktif.Checked = true;
            if (cmbKategori.Items.Count > 0)
                cmbKategori.SelectedIndex = 0;

            _seciliResimDosyasi = null;
            if (pbUrunResim.Image != null)
            {
                pbUrunResim.Image.Dispose();
                pbUrunResim.Image = null;
            }
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            string ad = txtUrunAdi.Text.Trim();
            string fiyatText = txtFiyat.Text.Trim();
            string stokText = txtStok.Text.Trim();
            bool aktif = chkAktif.Checked;

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Ürün adı girin.");
                return;
            }

            if (!decimal.TryParse(
                    fiyatText.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal fiyat))
            {
                MessageBox.Show("Geçerli bir fiyat girin.");
                return;
            }

            if (cmbKategori.SelectedItem == null)
            {
                MessageBox.Show("Bir kategori seçin.");
                return;
            }

            var seciliKategori = (KategoriItem)cmbKategori.SelectedItem;
            string kategoriId = seciliKategori.Id;

            int stokMiktar = 0;
            int.TryParse(stokText, out stokMiktar);

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_MenuUrunEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_KategoriID", kategoriId);
                    cmd.Parameters.AddWithValue("@p_UrunAdi", ad);
                    cmd.Parameters.AddWithValue("@p_Fiyat", fiyat);
                    cmd.Parameters.AddWithValue("@p_Stok", stokMiktar);
                    cmd.Parameters.AddWithValue("@p_Aktif", aktif ? 1 : 0);
                    cmd.Parameters.AddWithValue("@p_ResimYolu", string.IsNullOrEmpty(_seciliResimDosyasi) ? (object)DBNull.Value : _seciliResimDosyasi);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Ürün eklendi.");
                        LoadMenuUrunleri();
                        TemizleUrunFormu();
                    }
                    else
                    {
                        MessageBox.Show("Ürün eklenemedi.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenirken hata: " + ex.Message);
            }
        }

        private void btnUrunGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMenuAdmin.SelectedRows.Count == 0)
            {
                MessageBox.Show("Güncellenecek ürünü seçin.");
                return;
            }

            var idObj = dgvMenuAdmin.SelectedRows[0].Cells["MenuUrunlerId"].Value;
            if (idObj == null || idObj == DBNull.Value)
            {
                MessageBox.Show("Seçili satırın ID'si yok.");
                return;
            }

            string ad = txtUrunAdi.Text.Trim();
            string fiyatText = txtFiyat.Text.Trim();
            string stokText = txtStok.Text.Trim();
            bool aktif = chkAktif.Checked;

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Ürün adı girin.");
                return;
            }

            if (!decimal.TryParse(
                    fiyatText.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal fiyat))
            {
                MessageBox.Show("Geçerli bir fiyat girin.");
                return;
            }

            if (cmbKategori.SelectedItem == null)
            {
                MessageBox.Show("Bir kategori seçin.");
                return;
            }

            var seciliKategori = (KategoriItem)cmbKategori.SelectedItem;
            string kategoriId = seciliKategori.Id;

            
            string urunId = idObj.ToString();

            int stokMiktar = 0;
            int.TryParse(stokText, out stokMiktar);

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_MenuUrunGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_UrunID", urunId);
                    cmd.Parameters.AddWithValue("@p_KategoriID", kategoriId);
                    cmd.Parameters.AddWithValue("@p_UrunAdi", ad);
                    cmd.Parameters.AddWithValue("@p_Fiyat", fiyat);
                    cmd.Parameters.AddWithValue("@p_Stok", stokMiktar);
                    cmd.Parameters.AddWithValue("@p_Aktif", aktif ? 1 : 0);
                    cmd.Parameters.AddWithValue("@p_ResimYolu", string.IsNullOrEmpty(_seciliResimDosyasi) ? (object)DBNull.Value : _seciliResimDosyasi);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Ürün güncellendi." : "Güncelleme başarısız.");
                }

                LoadMenuUrunleri();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün güncellenirken hata: " + ex.Message);
            }
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvMenuAdmin.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pasif yapılacak ürünü seçin.");
                return;
            }

            var idObj = dgvMenuAdmin.SelectedRows[0].Cells["MenuUrunlerId"].Value;
            if (idObj == null || idObj == DBNull.Value)
            {
                MessageBox.Show("Seçili satırın ID'si yok.");
                return;
            }

            if (MessageBox.Show(
                    "Bu ürünü pasif yapmak istediğinize emin misiniz?\n" +
                    "(Siparişler korunacak, EtkinMi = 0 yapılacak.)",
                    "Ürün Pasifleştirme",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                
                string urunId = idObj.ToString();

                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_MenuUrunPasifYap", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_UrunID", urunId);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Ürün pasif hale getirildi." : "İşlem başarısız.");
                }

                LoadMenuUrunleri();
                TemizleUrunFormu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün pasifleştirilirken hata: " + ex.Message);
            }
        }

        private void dgvMenuUrunleri_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenuAdmin.SelectedRows.Count == 0) return;

            var row = dgvMenuAdmin.SelectedRows[0];

            if (dgvMenuAdmin.Columns.Contains("Ad"))
                txtUrunAdi.Text = row.Cells["Ad"].Value?.ToString() ?? "";

            if (dgvMenuAdmin.Columns.Contains("Fiyat"))
                txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString() ?? "";

            if (dgvMenuAdmin.Columns.Contains("Stok"))
                txtStok.Text = row.Cells["Stok"].Value?.ToString() ?? "0";

            if (dgvMenuAdmin.Columns.Contains("EtkinMi"))
                chkAktif.Checked = row.Cells["EtkinMi"].Value != DBNull.Value &&
                                   Convert.ToBoolean(row.Cells["EtkinMi"].Value);

           
            if (dgvMenuAdmin.Columns.Contains("MenuKategorileriId") && row.Cells["MenuKategorileriId"].Value != DBNull.Value)
            {
                string urunKategoriId = row.Cells["MenuKategorileriId"].Value.ToString();
                for (int i = 0; i < cmbKategori.Items.Count; i++)
                {
                    var item = (KategoriItem)cmbKategori.Items[i];
                    if (item.Id == urunKategoriId)
                    {
                        cmbKategori.SelectedIndex = i;
                        break;
                    }
                }
            }

            _seciliResimDosyasi = null;
            if (pbUrunResim.Image != null)
            {
                pbUrunResim.Image.Dispose();
                pbUrunResim.Image = null;
            }

            if (dgvMenuAdmin.Columns.Contains("ResimYolu"))
            {
                var yolObj = row.Cells["ResimYolu"].Value;
                if (yolObj != null && yolObj != DBNull.Value)
                {
                    string dosyaAdi = yolObj.ToString();
                    _seciliResimDosyasi = dosyaAdi;

                    string tamYol = System.IO.Path.Combine(_imageFolder, dosyaAdi);
                    if (System.IO.File.Exists(tamYol))
                    {
                        try
                        {
                            pbUrunResim.Image = Image.FromFile(tamYol);
                        }
                        catch
                        {
                            pbUrunResim.Image = null;
                        }
                    }
                }
            }
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Ürün resmi seç";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.InitialDirectory = _imageFolder;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string kaynakYol = ofd.FileName;
                        string dosyaAdi = System.IO.Path.GetFileName(kaynakYol);
                        string hedefYol = System.IO.Path.Combine(_imageFolder, dosyaAdi);

                        if (!System.IO.File.Exists(hedefYol))
                        {
                            System.IO.File.Copy(kaynakYol, hedefYol, true);
                        }

                        _seciliResimDosyasi = dosyaAdi;

                        if (pbUrunResim.Image != null)
                        {
                            pbUrunResim.Image.Dispose();
                            pbUrunResim.Image = null;
                        }

                        pbUrunResim.Image = Image.FromFile(hedefYol);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Resim kopyalanırken hata: " + ex.Message);
                    }
                }
            }
        }
    }
}