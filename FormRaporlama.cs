using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RestoranProjesi_1
{
    public partial class FormRaporlama : BaseChildForm
    {
        private readonly string _connStr;

        public FormRaporlama()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";
        }

        private void FormRaporlama_Load(object sender, EventArgs e)
        {
            cmbRaporTuru.Items.Clear();
            cmbRaporTuru.Items.Add("Günlük Ciro / Sipariş Özeti");
            cmbRaporTuru.Items.Add("Ürün Bazlı Satış Raporu");
            cmbRaporTuru.SelectedIndex = 0;

            dtBitis.Value = DateTime.Today;
            dtBaslangic.Value = DateTime.Today.AddDays(-7);

            ApplyGridStyle();
            ClearSummary();
            ClearChart();
        }

        private void ApplyGridStyle()
        {
            var g = dgvRapor;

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
        }

        private void ClearSummary()
        {
            lblToplamTutar.Text = "Toplam Tutar: -";
            lblSatirSayisi.Text = "Satır Sayısı: -";
            lblEkBilgi.Text = "Ortalama: -";
        }

        private void ClearChart()
        {
            chartRapor.Series.Clear();
            chartRapor.ChartAreas.Clear();

            var area = new ChartArea("Default");
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.BackColor = Color.White;

            chartRapor.ChartAreas.Add(area);
            chartRapor.BackColor = Color.White;
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Veritabanı bağlantısı yok!", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearChart();
            ClearSummary();

            if (cmbRaporTuru.SelectedIndex == 0)
                GetGunlukCiroRaporu();
            else
                GetUrunBazliSatisRaporu();
        }

        
        private void GetGunlukCiroRaporu()
        {
            using (var conn = new MySqlConnection(_connStr))
            using (var da = new MySqlDataAdapter("sp_GunlukCiroRaporu", conn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@baslangic", dtBaslangic.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@bitis", dtBitis.Value.Date);

                var dt = new DataTable();
                da.Fill(dt);
                dgvRapor.DataSource = dt;

                decimal toplamTutar = 0;
                int toplamSiparis = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["ToplamTutar"] != DBNull.Value)
                        toplamTutar += Convert.ToDecimal(row["ToplamTutar"]);
                    if (row["SiparisSayisi"] != DBNull.Value)
                        toplamSiparis += Convert.ToInt32(row["SiparisSayisi"]);
                }

                lblToplamTutar.Text = $"Toplam Tutar: {toplamTutar:C2}";
                lblSatirSayisi.Text = $"Gün Sayısı: {dt.Rows.Count}";
                lblEkBilgi.Text = $"Toplam Sipariş: {toplamSiparis}";
                FillChartForGunlukCiro(dt);
            }
        }

       
        private void GetUrunBazliSatisRaporu()
        {
            using (var conn = new MySqlConnection(_connStr))
            using (var da = new MySqlDataAdapter("sp_UrunBazliSatisRaporu", conn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@baslangic", dtBaslangic.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@bitis", dtBitis.Value.Date);

                var dt = new DataTable();
                da.Fill(dt);
                dgvRapor.DataSource = dt;

                decimal toplamTutar = 0;
                int toplamAdet = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["ToplamTutar"] != DBNull.Value)
                        toplamTutar += Convert.ToDecimal(row["ToplamTutar"]);
                    if (row["ToplamAdet"] != DBNull.Value)
                        toplamAdet += Convert.ToInt32(row["ToplamAdet"]);
                }

                lblToplamTutar.Text = $"Toplam Tutar: {toplamTutar:C2}";
                lblSatirSayisi.Text = $"Ürün Sayısı: {dt.Rows.Count}";
                lblEkBilgi.Text = $"Toplam Adet: {toplamAdet}";
                FillChartForUrunBazli(dt);
            }
        }

        private void FillChartForUrunBazli(DataTable dt)
        {
            var series = new Series("Satış")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            int max = Math.Min(10, dt.Rows.Count); 
            for (int i = 0; i < max; i++)
            {
                var row = dt.Rows[i];
                string urunAdi = row["UrunAdi"].ToString();
                decimal adet = row["ToplamAdet"] != DBNull.Value
                    ? Convert.ToDecimal(row["ToplamAdet"])
                    : 0;

                series.Points.AddXY(urunAdi, adet);
            }

            chartRapor.Series.Add(series);
        }

        private void FillChartForGunlukCiro(DataTable dt)
        {
            var series = new Series("Ciro")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                IsValueShownAsLabel = false
            };

            foreach (DataRow row in dt.Rows)
            {
                string tarih = Convert.ToDateTime(row["Tarih"]).ToString("dd.MM");
                decimal tutar = row["ToplamTutar"] != DBNull.Value
                    ? Convert.ToDecimal(row["ToplamTutar"])
                    : 0;

                series.Points.AddXY(tarih, tutar);
            }

            chartRapor.Series.Add(series);
        }
    }
}