using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace RestoranProjesi_1
{
    public partial class FormSiparisYonetimi : BaseChildForm
    {
        private readonly string _connStr;
        private DataTable _dtMenu;   
        private DataTable _dtSepet;  

        private readonly string _imageFolder =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UrunResimleri");

        
        public Guid CurrentKullanicilarId { get; set; }

       
        public Guid? CurrentMasalarId { get; set; }

        public FormSiparisYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";

            
            CurrentKullanicilarId = Guid.Parse("2C2E9210-ECCF-44DB-BBD0-872923BE15B0");

           
            CurrentMasalarId = Guid.Parse("DFB0EEC5-8A84-4C87-AAFA-1040A33E0918");

            this.Load += FormSiparisYonetimi_Load;

            dgvSiparisler.SelectionChanged += dgvSiparisler_SelectionChanged;
            dgvSiparisler.DoubleClick += dgvSiparisler_DoubleClick;

            dgvSiparisKalemleri.SelectionChanged += dgvSepet_SelectionChanged;
            dgvSiparisKalemleri.KeyDown += dgvSepet_KeyDown;

            btnSepeteEkle.Click -= btnSepeteEkle_Click;
            btnSepeteEkle.Click += btnSepeteEkle_Click;

            btnSepettenCikar.Click -= btnSepettenCikar_Click;
            btnSepettenCikar.Click += btnSepettenCikar_Click;

            btnSiparisTamamla.Click -= btnSiparisTamamla_Click;
            btnSiparisTamamla.Click += btnSiparisTamamla_Click;
        }

        private void FormSiparisYonetimi_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeSepetTable();
                LoadMenuUrunleri();
                BindSepetGrid();
                UpdateSepetTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void LoadMenuUrunleri()
        {
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Veritabanı bağlantısı yok!");
                return;
            }

            _dtMenu = new DataTable();

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_MenuUrunleriAktifListele", conn))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.Fill(_dtMenu);
                }

               
                if (!dgvSiparisler.Columns.Contains("MenuUrunleriId"))
                {
                    var idCol = new DataGridViewTextBoxColumn
                    {
                        Name = "MenuUrunleriId",
                        DataPropertyName = "MenuUrunleriId",
                        Visible = false
                    };
                    dgvSiparisler.Columns.Insert(0, idCol);
                }
                else
                {
                    var c = dgvSiparisler.Columns["MenuUrunleriId"];
                    if (string.IsNullOrWhiteSpace(c.DataPropertyName)) c.DataPropertyName = "MenuUrunleriId";
                    c.Visible = false;
                }

                if (dgvSiparisler.Columns.Contains("MenuKategorileriId"))
                    dgvSiparisler.Columns["MenuKategorileriId"].Visible = false;

                if (dgvSiparisler.Columns.Contains("Aciklama"))
                    dgvSiparisler.Columns["Aciklama"].Visible = false;

                if (dgvSiparisler.Columns.Contains("StokKodu"))
                    dgvSiparisler.Columns["StokKodu"].Visible = false;

                if (dgvSiparisler.Columns.Contains("ResimYolu"))
                    dgvSiparisler.Columns["ResimYolu"].Visible = false;

              
                DataGridViewColumn adCol = dgvSiparisler.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(x => string.Equals(x.DataPropertyName, "Ad", StringComparison.OrdinalIgnoreCase)
                                         || string.Equals(x.Name, "Ad", StringComparison.OrdinalIgnoreCase));
                if (adCol == null && _dtMenu.Columns.Contains("Ad"))
                {
                    if (!dgvSiparisler.Columns.Contains("Ad"))
                    {
                        var newAd = new DataGridViewTextBoxColumn
                        {
                            Name = "Ad",
                            DataPropertyName = "Ad",
                            HeaderText = "Ürün",
                            ReadOnly = true
                        };
                        dgvSiparisler.Columns.Add(newAd);
                        adCol = newAd;
                    }
                    else
                    {
                        adCol = dgvSiparisler.Columns["Ad"];
                        adCol.DataPropertyName = "Ad";
                    }
                }
                if (adCol != null) adCol.HeaderText = "Ürün";

                
                var fiyatCol = dgvSiparisler.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(x => string.Equals(x.DataPropertyName, "Fiyat", StringComparison.OrdinalIgnoreCase)
                                         || string.Equals(x.Name, "Fiyat", StringComparison.OrdinalIgnoreCase));
                if (fiyatCol != null)
                {
                    fiyatCol.DataPropertyName = "Fiyat";
                    fiyatCol.HeaderText = "Fiyat";
                    fiyatCol.DefaultCellStyle.Format = "0.00";
                }
                else if (_dtMenu.Columns.Contains("Fiyat") && !dgvSiparisler.Columns.Contains("Fiyat"))
                {
                    var newFiyat = new DataGridViewTextBoxColumn
                    {
                        Name = "Fiyat",
                        DataPropertyName = "Fiyat",
                        HeaderText = "Fiyat",
                        ReadOnly = true
                    };
                    newFiyat.DefaultCellStyle.Format = "0.00";
                    dgvSiparisler.Columns.Add(newFiyat);
                }

                dgvSiparisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSiparisler.ReadOnly = true;

                if (_dtMenu.Rows.Count == 0)
                    MessageBox.Show("Menüde aktif ürün bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException sx)
            {
                MessageBox.Show($"SQL Hatası: {sx.Message}", "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Menu yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeSepetTable()
        {
            _dtSepet = new DataTable();
            _dtSepet.Columns.Add("MenuUrunleriId", typeof(Guid)); 
            _dtSepet.Columns.Add("Ad", typeof(string));
            _dtSepet.Columns.Add("Fiyat", typeof(decimal));
            _dtSepet.Columns.Add("Miktar", typeof(int));
        }

        private void BindSepetGrid()
        {
            dgvSiparisKalemleri.AutoGenerateColumns = true;
            dgvSiparisKalemleri.DataSource = _dtSepet;
            dgvSiparisKalemleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void dgvSiparisler_DoubleClick(object sender, EventArgs e)
        {
            btnSepeteEkle_Click(sender, e);
        }

        
        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            int adet = 1;
            if (nudAdet != null)
                adet = (int)nudAdet.Value;
            if (adet < 1) adet = 1;

            var rows = dgvSiparisler.SelectedRows.Cast<DataGridViewRow>().ToList();
            if (rows.Count == 0 && dgvSiparisler.CurrentRow != null)
                rows.Add(dgvSiparisler.CurrentRow);

            if (rows.Count == 0)
            {
                MessageBox.Show("Lütfen sepete eklemek istediğiniz ürünü seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var row in rows)
            {
                for (int i = 0; i < adet; i++)
                    AddMenuItemToSepet(row);
            }

            UpdateSepetTotals();
        }

        
        private void dgvSiparisler_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvSiparisler.SelectedRows.Count == 0)
                {
                    if (pbUrunResim.Image != null)
                    {
                        pbUrunResim.Image.Dispose();
                        pbUrunResim.Image = null;
                    }
                    return;
                }

                var row = dgvSiparisler.SelectedRows[0];
                string yol = null;

                if (dgvSiparisler.Columns.Contains("ResimYolu"))
                {
                    var val = row.Cells["ResimYolu"].Value;
                    if (val != null && val != DBNull.Value)
                        yol = val.ToString();
                }

                if (!string.IsNullOrWhiteSpace(yol) && System.IO.File.Exists(yol))
                {
                    if (pbUrunResim.Image != null)
                    {
                        pbUrunResim.Image.Dispose();
                        pbUrunResim.Image = null;
                    }
                    pbUrunResim.Image = Image.FromFile(yol);
                }
                else
                {
                    if (pbUrunResim.Image != null)
                    {
                        pbUrunResim.Image.Dispose();
                        pbUrunResim.Image = null;
                    }
                }
            }
            catch
            {
            }
        }

        private void dgvSepet_SelectionChanged(object sender, EventArgs e) { }

        private void AddSelectedMenuItemsToSepet() { }

        private bool AddMenuItemToSepet(DataGridViewRow menuRow)
        {
            if (menuRow == null) return false;

            object menuUrunleriIdObj = null;
            object adObj = null;
            object fiyatObj = null;

            if (menuRow.DataBoundItem is DataRowView drv)
            {
                var table = drv.Row.Table;
                if (table.Columns.Contains("MenuUrunleriId")) menuUrunleriIdObj = drv["MenuUrunleriId"];
                if (table.Columns.Contains("Ad")) adObj = drv["Ad"];
                if (table.Columns.Contains("Fiyat")) fiyatObj = drv["Fiyat"];
            }

            if (menuUrunleriIdObj == null || menuUrunleriIdObj == DBNull.Value)
            {
                var col = menuRow.Cells
                    .Cast<DataGridViewCell>()
                    .FirstOrDefault(c =>
                        string.Equals(c.OwningColumn.Name, "MenuUrunleriId", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(c.OwningColumn.DataPropertyName, "MenuUrunleriId", StringComparison.OrdinalIgnoreCase));

                if (col != null) menuUrunleriIdObj = col.Value;
            }

            if (adObj == null || adObj == DBNull.Value)
            {
                var col = menuRow.Cells
                    .Cast<DataGridViewCell>()
                    .FirstOrDefault(c =>
                        string.Equals(c.OwningColumn.Name, "Ad", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(c.OwningColumn.DataPropertyName, "Ad", StringComparison.OrdinalIgnoreCase));

                if (col != null) adObj = col.Value;
            }

            if (fiyatObj == null || fiyatObj == DBNull.Value)
            {
                var col = menuRow.Cells
                    .Cast<DataGridViewCell>()
                    .FirstOrDefault(c =>
                        string.Equals(c.OwningColumn.Name, "Fiyat", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(c.OwningColumn.DataPropertyName, "Fiyat", StringComparison.OrdinalIgnoreCase));

                if (col != null) fiyatObj = col.Value;
            }

           
            Guid menuUrunId = Guid.Empty;
            if (menuUrunleriIdObj != null && menuUrunleriIdObj != DBNull.Value)
            {
                if (menuUrunleriIdObj is Guid g)
                    menuUrunId = g;
                else
                    Guid.TryParse(menuUrunleriIdObj.ToString(), out menuUrunId);
            }

            string ad = adObj?.ToString() ?? "Ürün";
            decimal fiyat = 0;
            if (fiyatObj != null && decimal.TryParse(fiyatObj.ToString(), out var f)) fiyat = f;

            var existing = _dtSepet.AsEnumerable()
                .FirstOrDefault(r => r.Field<Guid>("MenuUrunleriId") == menuUrunId);

            if (existing != null)
            {
                existing.SetField("Miktar", existing.Field<int>("Miktar") + 1);
            }
            else
            {
                var newRow = _dtSepet.NewRow();
                newRow["MenuUrunleriId"] = menuUrunId;
                newRow["Ad"] = ad;
                newRow["Fiyat"] = fiyat;
                newRow["Miktar"] = 1;
                _dtSepet.Rows.Add(newRow);
            }

            return true;
        }

        private void btnSepettenCikar_Click(object sender, EventArgs e)
        {
            if (dgvSiparisKalemleri.SelectedRows.Count == 0) return;
            foreach (DataGridViewRow row in dgvSiparisKalemleri.SelectedRows)
            {
                if (row.DataBoundItem is DataRowView drv)
                {
                    drv.Row.Delete();
                }
            }
            UpdateSepetTotals();
        }

        private void dgvSepet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (dgvSiparisKalemleri.SelectedRows.Count == 0) return;
                foreach (DataGridViewRow row in dgvSiparisKalemleri.SelectedRows)
                {
                    if (row.DataBoundItem is DataRowView drv)
                    {
                        drv.Row.Delete();
                    }
                }
                UpdateSepetTotals();
            }
        }

        private void UpdateSepetTotals()
        {
            decimal toplam = 0;
            foreach (DataRow r in _dtSepet.Rows)
            {
                var fiyat = r.Field<decimal>("Fiyat");
                var miktar = r.Field<int>("Miktar");
                toplam += fiyat * miktar;
            }

            var ctrls = this.Controls.Find("lblSepetToplam", true);
            if (ctrls.Length > 0 && ctrls[0] is Label lbl) lbl.Text = $"Toplam: {toplam:0.00} TL";
        }

        private void btnSiparisTamamla_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dtSepet == null || _dtSepet.Rows.Count == 0)
                {
                    MessageBox.Show("Sepet boş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show("Siparişi kaydetmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                Guid siparisId = SaveSepetiSiparisOlarakKaydet();
                MessageBox.Show($"Sipariş kaydedildi. Sipariş No: {siparisId}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _dtSepet.Rows.Clear();
                BindSepetGrid();
                UpdateSepetTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş kaydedilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public Guid SaveSepetiSiparisOlarakKaydet()
        {
            if (_dtSepet == null || _dtSepet.Rows.Count == 0)
                throw new InvalidOperationException("Sepet boş.");
            if (string.IsNullOrWhiteSpace(_connStr))
                throw new InvalidOperationException("Bağlantı dizesi yok.");

            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        decimal toplam = 0;
                        foreach (DataRow r in _dtSepet.Rows)
                            toplam += r.Field<decimal>("Fiyat") * r.Field<int>("Miktar");

                        if (!CurrentMasalarId.HasValue)
                            throw new InvalidOperationException("Masa seçili değil (MasaId GUID gerekli).");

                        Guid masaIdToUse = CurrentMasalarId.Value;
                        Guid siparisId = Guid.NewGuid();

                        using (var cmd = new MySqlCommand("sp_SiparisEkle", conn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@SiparisId", siparisId);
                            cmd.Parameters.AddWithValue("@KullanicilarId", CurrentKullanicilarId);
                            cmd.Parameters.AddWithValue("@MasaId", masaIdToUse);
                            cmd.Parameters.AddWithValue("@Durum", "Yeni");
                            cmd.Parameters.AddWithValue("@Toplam", toplam);

                            cmd.ExecuteNonQuery();
                        }

                        foreach (DataRow r in _dtSepet.Rows)
                        {
                            Guid menuUrunId = r.Field<Guid>("MenuUrunleriId");
                            string urunAdi = r.Field<string>("Ad");
                            decimal fiyat = r.Field<decimal>("Fiyat");
                            int miktar = r.Field<int>("Miktar");

                            using (var cmd = new MySqlCommand("sp_SiparisKalemEkle", conn, tran))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@SiparisId", siparisId);
                                cmd.Parameters.AddWithValue("@MenuUrunleriId", menuUrunId);
                                cmd.Parameters.AddWithValue("@UrunAdi", (object)urunAdi ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                                cmd.Parameters.AddWithValue("@Miktar", miktar);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return siparisId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e) { }
    }
}