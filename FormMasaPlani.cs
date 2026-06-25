using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormMasaPlani : BaseChildForm
    {
        private readonly string _connStr;

        public FormMasaPlani()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? string.Empty;
        }

        private void FormMasaPlani_Load(object sender, EventArgs e)
        {
            cmbBolum.Items.Clear();
            cmbBolum.Items.Add("Tümü");
            cmbBolum.Items.Add("Salon");
            cmbBolum.Items.Add("Bahçe");
            cmbBolum.Items.Add("Teras");
            cmbBolum.SelectedIndex = 0;

            MasalariYukle();
        }

        private void cmbBolum_SelectedIndexChanged(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        private void MasalariYukle()
        {
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Veritabanı bağlantı bilgisi bulunamadı (RestoranDB).",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string seciliBolum = cmbBolum.SelectedItem?.ToString();
            if (seciliBolum == "Tümü") seciliBolum = null;

            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_MasaPlaniListele", con))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@p_Bolum", (object)seciliBolum ?? DBNull.Value);
                    da.SelectCommand.Parameters.AddWithValue("@p_Bugun", DateTime.Today);

                    var dt = new DataTable();
                    da.Fill(dt);

                    MasalariKartOlarakCiz(dt);
                    OzetiGuncelle(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masa planı yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MasalariKartOlarakCiz(DataTable dt)
        {
            flpMasalar.SuspendLayout();
            flpMasalar.Controls.Clear();

            foreach (DataRow row in dt.Rows)
            {
               
                int masaId = Convert.ToInt32(row["MasalarId"]);
                string kod = row["Kod"]?.ToString();
                string masaDurum = row["MasaDurum"]?.ToString();
                bool aktif = row["Aktif"] != DBNull.Value && Convert.ToBoolean(row["Aktif"]);
                int rezerveCount = Convert.ToInt32(row["RezerveCount"]);
                decimal toplamTutar = row["ToplamTutar"] != DBNull.Value ? Convert.ToDecimal(row["ToplamTutar"]) : 0m;
                DateTime? acilisZamani = row["AcilisZamani"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["AcilisZamani"]) : null;

                var pnl = new Panel
                {
                    Width = 220,
                    Height = 120,
                    Margin = new Padding(12),
                    Cursor = Cursors.Hand,
                    Tag = masaId,
                    BorderStyle = BorderStyle.FixedSingle
                };

                if (!aktif || string.Equals(masaDurum, "Kapalı", StringComparison.OrdinalIgnoreCase))
                {
                    pnl.BackColor = Color.FromArgb(18, 30, 81);
                }
                else if (toplamTutar > 0)
                {
                    pnl.BackColor = Color.FromArgb(239, 202, 109);
                }
                else if (rezerveCount > 0)
                {
                    pnl.BackColor = Color.FromArgb(18, 88, 122);
                }
                else
                {
                    pnl.BackColor = Color.FromArgb(23, 158, 172);
                }

                var lblKod = new Label
                {
                    Text = kod,
                    Dock = DockStyle.Top,
                    Height = 32,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    BackColor = Color.Transparent
                };


                string tutarText = "";
                if (toplamTutar > 0)
                    tutarText = $"₺ {toplamTutar:n2}";
                else if (rezerveCount > 0)
                    tutarText = "REZERVE";
                else
                    tutarText = "Boş";

                var lblTutar = new Label
                {
                    Text = tutarText,
                    Dock = DockStyle.Top,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Regular),
                    BackColor = Color.Transparent
                };

                string sureText = "-";
                if (acilisZamani.HasValue)
                {
                    TimeSpan ts = DateTime.Now - acilisZamani.Value;
                    sureText = $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}";
                }

                var lblSure = new Label
                {
                    Text = sureText,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Italic),
                    BackColor = Color.Transparent
                };

                pnl.Click += MasaKart_Click;
                lblKod.Click += MasaKart_Click;
                lblTutar.Click += MasaKart_Click;
                lblSure.Click += MasaKart_Click;

                pnl.Controls.Add(lblSure);
                pnl.Controls.Add(lblTutar);
                pnl.Controls.Add(lblKod);
                flpMasalar.Controls.Add(pnl);
            }
            flpMasalar.ResumeLayout();
        }

        private void OzetiGuncelle(DataTable dt)
        {
            int toplam = dt.Rows.Count;
            int bos = 0; int dolu = 0; int rezerve = 0;

            foreach (DataRow row in dt.Rows)
            {
                int rezerveSayisi = Convert.ToInt32(row["RezerveCount"]);
                decimal tutar = row["ToplamTutar"] != DBNull.Value ? Convert.ToDecimal(row["ToplamTutar"]) : 0m;


                if (tutar > 0)
                {
                    dolu++;
                }
                else if (rezerveSayisi > 0)
                {
                    rezerve++;
                }
                else
                {
                    bos++;
                }
            }

            lblToplamMasa.Text = $"Toplam: {toplam} Adet";
            lblBosMasa.Text = $"Boş: {bos} Adet";
            lblDoluMasa.Text = $"Dolu: {dolu} Adet";
            lblRezerveMasa.Text = $"Rezerve: {rezerve} Adet";
        }

        private void MasaKart_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            if (ctrl == null) return;

            Panel pnl = ctrl as Panel ?? ctrl.Parent as Panel;
            if (pnl == null || pnl.Tag == null) return;

            
            int masaId = (int)pnl.Tag;
            int? mevcutSiparisId = null;

            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_AcikSiparisIdAl", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_MasaId", masaId);
                    con.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        mevcutSiparisId = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                return;
            }

            using (FormAdisyon frm = new FormAdisyon(masaId, mevcutSiparisId))
            {
                frm.ShowDialog();
            }

            MasalariYukle();
        }
    }
}