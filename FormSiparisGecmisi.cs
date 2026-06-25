using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormSiparisGecmisi : Form
    {
        private readonly string _kullaniciAdi;
        private readonly string _connStr;

        private readonly string _imageFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UrunResimleri");

        public FormSiparisGecmisi(string kullaniciAdi)
        {
            InitializeComponent();

            _kullaniciAdi = kullaniciAdi;
            var csSetting = ConfigurationManager.ConnectionStrings["RestoranDB"];
            _connStr = csSetting?.ConnectionString ?? "";

            this.Load += FormSiparisGecmisi_Load;
            btnYenile.Click += BtnYenile_Click;
        }

        private void FormSiparisGecmisi_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Now.Date.AddDays(-30);
            dtpBitis.Value = DateTime.Now.Date.AddDays(1).AddSeconds(-1);

            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Tümü");
            cmbDurum.Items.Add("Açik");
            cmbDurum.Items.Add("Kapali");
            cmbDurum.SelectedIndex = 0;

            YukleSiparisler();
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            YukleSiparisler();
        }

        private void YukleSiparisler()
        {
            flowSiparisler.SuspendLayout();
            flowSiparisler.Controls.Clear();
            lblDetayBaslik.Text = "Sipariş Detayları";
            flowKalemler.Controls.Clear();

            if (string.IsNullOrWhiteSpace(_connStr))
            {
                MessageBox.Show("Bağlantı dizesi bulunamadı.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_KullaniciSiparisGecmisi", conn))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.Add("@KullaniciAdi", MySqlDbType.VarChar, 50).Value = _kullaniciAdi;
                    da.SelectCommand.Parameters.Add("@Bas", MySqlDbType.Date).Value = dtpBaslangic.Value;
                    da.SelectCommand.Parameters.Add("@Bit", MySqlDbType.DateTime).Value = dtpBitis.Value;
                    if (cmbDurum.SelectedIndex > 0)
                        da.SelectCommand.Parameters.Add("@Durum", MySqlDbType.VarChar, 50).Value = cmbDurum.SelectedItem.ToString();
                    else
                        da.SelectCommand.Parameters.Add("@Durum", MySqlDbType.VarChar, 50).Value = DBNull.Value;

                    var dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        var kart = CreateSiparisKart(row);
                        flowSiparisler.Controls.Add(kart);
                    }

                    if (dt.Rows.Count == 0)
                    {
                        var lbl = new Label
                        {
                            AutoSize = true,
                            Text = "Bu kriterlere uygun sipariş bulunamadı.",
                            Font = new Font("Segoe UI", 10, FontStyle.Italic),
                            ForeColor = Color.DimGray,
                            Margin = new Padding(10, 20, 10, 10)
                        };
                        flowSiparisler.Controls.Add(lbl);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                flowSiparisler.ResumeLayout();
            }
        }

        private Control CreateSiparisKart(DataRow row)
        {
            Guid siparisId = (Guid)row["SiparisId"];
            string durum = row["Durum"]?.ToString();
            decimal toplam = row["Toplam"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Toplam"]);
            DateTime acilis = row["AcilisZamani"] == DBNull.Value
                ? DateTime.MinValue
                : (DateTime)row["AcilisZamani"];
            DateTime? kapanis = row["KapanisZamani"] == DBNull.Value
                ? (DateTime?)null
                : (DateTime)row["KapanisZamani"];

            string ilkUrunAdi = "";
            string ilkResimDosyasi = null;
            int urunSayisi = 0;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_SiparisIlkUrunVeSayisi", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SiparisId", MySqlDbType.Guid).Value = siparisId;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ilkUrunAdi = reader["UrunAdi"]?.ToString();
                            ilkResimDosyasi = reader["ResimYolu"] as string;
                        }

                        if (reader.NextResult() && reader.Read())
                        {
                            urunSayisi = Convert.ToInt32(reader[0]);
                        }
                    }
                }
            }
            catch
            {

            }

            var panel = new Panel
            {
                Width = 230,
                Height = 210,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Tag = siparisId,
                Cursor = Cursors.Hand
            };

            var pic = new PictureBox
            {
                Width = 190,
                Height = 90,
                Location = new Point(20, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };

            if (!string.IsNullOrWhiteSpace(ilkResimDosyasi))
            {
                string tamYol = Path.Combine(_imageFolder, ilkResimDosyasi);
                if (File.Exists(tamYol))
                {
                    try
                    {
                        using (var fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read))
                        using (var ms = new System.IO.MemoryStream())
                        {
                            fs.CopyTo(ms);
                            ms.Position = 0;
                            pic.Image = Image.FromStream(ms);
                        }
                    }
                    catch { }
                }
            }

            string urunOzet;
            if (string.IsNullOrWhiteSpace(ilkUrunAdi))
                urunOzet = "Ürünler yüklenemedi";
            else if (urunSayisi <= 1)
                urunOzet = ilkUrunAdi;
            else
                urunOzet = $"{ilkUrunAdi} + {urunSayisi - 1} ürün";

            var lblUrunOzet = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 26,
                Location = new Point(5, 105),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = urunOzet
            };

            var lblDurum = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 18,
                Location = new Point(5, 131),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                Text = $"Durum: {durum}"
            };

            var lblTarih = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 18,
                Location = new Point(5, 149),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                Text = $"{acilis:dd.MM.yyyy HH:mm}"
            };

            var lblToplam = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 22,
                Location = new Point(5, 167),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(18, 88, 122),
                Text = $"{toplam:n2} TL"
            };

            var lblDetay = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 18,
                Location = new Point(5, 189),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8, FontStyle.Underline),
                ForeColor = Color.FromArgb(23, 158, 172),
                Text = "Detayları Gör"
            };

            panel.Controls.Add(pic);
            panel.Controls.Add(lblUrunOzet);
            panel.Controls.Add(lblDurum);
            panel.Controls.Add(lblTarih);
            panel.Controls.Add(lblToplam);
            panel.Controls.Add(lblDetay);

            panel.Click += SiparisKart_Click;
            foreach (Control c in panel.Controls)
                c.Click += (s, e) => SiparisKart_Click(panel, e);

            return panel;
        }

        private void SiparisKart_Click(object sender, EventArgs e)
        {
            if (sender is Panel pnl && pnl.Tag is Guid id)
            {
                YukleSiparisKalemleri(id);
            }
        }

        private void YukleSiparisKalemleri(Guid siparisId)
        {
            flowKalemler.SuspendLayout();
            flowKalemler.Controls.Clear();
            lblDetayBaslik.Text = $"Sipariş Detayları - {siparisId.ToString().Substring(0, 8)}...";

            if (string.IsNullOrWhiteSpace(_connStr))
            {
                flowKalemler.ResumeLayout();
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_SiparisKalemleriGetir", conn))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.Add("@SiparisId", MySqlDbType.Guid).Value = siparisId;

                    var dt = new DataTable();
                    conn.Open();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        flowKalemler.Controls.Add(CreateKalemKart(row));
                    }

                    if (dt.Rows.Count == 0)
                    {
                        var lbl = new Label
                        {
                            AutoSize = true,
                            Text = "Bu siparişe ait ürün bulunamadı.",
                            Font = new Font("Segoe UI", 9, FontStyle.Italic),
                            ForeColor = Color.DimGray,
                            Margin = new Padding(10, 10, 10, 10)
                        };
                        flowKalemler.Controls.Add(lbl);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş kalemleri yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                flowKalemler.ResumeLayout();
            }
        }

        private Control CreateKalemKart(DataRow row)
        {
            string urunAdi = row["UrunAdi"]?.ToString();
            decimal fiyat = row["Fiyat"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Fiyat"]);
            int miktar = row["Miktar"] == DBNull.Value ? 0 : Convert.ToInt32(row["Miktar"]);
            decimal satirToplam = row["SatirToplam"] == DBNull.Value ? 0m : Convert.ToDecimal(row["SatirToplam"]);

            var panel = new Panel
            {
                Width = 260,
                Height = 100,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            var lblUrun = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 26,
                Location = new Point(5, 5),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = urunAdi
            };

            var lblMiktar = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 18,
                Location = new Point(5, 31),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                Text = $"Adet: {miktar}"
            };

            var lblFiyat = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 18,
                Location = new Point(5, 49),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                Text = $"Birim: {fiyat:n2} TL"
            };

            var lblToplam = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 22,
                Location = new Point(5, 68),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(18, 88, 122),
                Text = $"Tutar: {satirToplam:n2} TL"
            };

            panel.Controls.Add(lblUrun);
            panel.Controls.Add(lblMiktar);
            panel.Controls.Add(lblFiyat);
            panel.Controls.Add(lblToplam);

            return panel;
        }
    }
}