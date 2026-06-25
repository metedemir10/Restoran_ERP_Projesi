using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormAdisyon : BaseChildForm
    {
        private readonly string _connStr;
       
        private readonly int _masaId;
        private int _siparisId;

        private readonly string _imageFolder =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UrunResimleri");

        private class MenuUrunBilgi
        {
           
            public Guid MenuUrunleriId { get; set; }
            public string Ad { get; set; }
            public decimal Fiyat { get; set; }
            public string ResimDosyasi { get; set; }
            public string KategoriAd { get; set; }
        }

        public FormAdisyon(int masaId, int? siparisId)
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? string.Empty;
            _masaId = masaId;
            if (siparisId.HasValue)
                _siparisId = siparisId.Value;
        }

        private void FormAdisyon_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_connStr)) return;

            MenuUrunleriniKategoriliYukle();

            if (_masaId != 0)
            {
                MasaBilgisiYukle();
                if (_siparisId == 0)
                    _siparisId = MevcutAcikSiparisIdAl(_masaId);
            }
            else
            {
                lblMasaKodu.Text = "PAKET / GEL-AL";
                lblSiparisDurum.Text = "Durum: Yeni Paket";
            }

            if (_siparisId == 0)
                YeniSiparisOlustur();

            InitDetayGridKolonlari();
            SiparisBilgisiYukle();
            SiparisKalemleriniYukle();
            TasarimNumpadOlustur();

            decimal toplam = 0m;
            decimal.TryParse(lblToplamTutar.Text.Replace("TL", "").Trim(), out toplam);
            txtKalan.Text = toplam.ToString("n2");
            txtOdenen.Text = "0,00";
            txtParaUstu.Text = "0,00";
        }

        private int MevcutAcikSiparisIdAl(int masaId)
        {
            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_AcikSiparisIdAl", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_MasaId", masaId);
                con.Open();

                var result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value) return 0;

                return Convert.ToInt32(result);
            }
        }

        private void YeniSiparisOlustur()
        {
            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_YeniSiparisOlustur", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_MasaId", _masaId != 0 ? (object)_masaId : DBNull.Value);

                    var outParam = new MySqlParameter("@p_YeniSiparisId", MySqlDbType.Int32);
                    outParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    _siparisId = Convert.ToInt32(outParam.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş oluşturma hatası: " + ex.Message);
            }
        }

        private void MenuUrunleriniKategoriliYukle()
        {
            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmdKat = new MySqlCommand("sp_MenuKategorileriAktifGetir", con))
                {
                    cmdKat.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (var drKat = cmdKat.ExecuteReader())
                    {
                        flowUrunler.Controls.Clear();

                        while (drKat.Read())
                        {
                            
                            Guid katId;

                            if (!Guid.TryParse(drKat["Id"]?.ToString(), out katId))
                                continue;

                            string katAd = drKat["KategoriAdi"]?.ToString();
                            if (string.IsNullOrEmpty(katAd)) katAd = drKat["Ad"]?.ToString() ?? "";

                            var lblKategori = new Label
                            {
                                Text = katAd,
                                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                                AutoSize = false,
                                Height = 35,
                                Width = flowUrunler.Width - 30,
                                Margin = new Padding(10, 18, 10, 2),
                                TextAlign = ContentAlignment.MiddleLeft,
                                ForeColor = Color.FromArgb(18, 88, 122),
                                BackColor = Color.Transparent
                            };
                            flowUrunler.Controls.Add(lblKategori);

                            var panelKat = new FlowLayoutPanel
                            {
                                AutoSize = true,
                                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                                WrapContents = true,
                                FlowDirection = FlowDirection.LeftToRight,
                                Margin = new Padding(8, 4, 8, 12),
                                BackColor = Color.Transparent
                            };
                            flowUrunler.Controls.Add(panelKat);

                            KategoriUrunleriniDoldur(katId, panelKat);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Menü/kategori yükleme hatası: " + ex.Message);
            }
        }

        private void KategoriUrunleriniDoldur(Guid katId, FlowLayoutPanel panelKategori)
        {
            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_KategoriUrunleriniGetir", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                  
                    cmd.Parameters.AddWithValue("@p_KatId", katId.ToString());
                    con.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Guid urunId;

                            if (!Guid.TryParse(dr["MenuUrunleriId"]?.ToString(), out urunId))
                                continue;

                            string katAd = "";
                            try { katAd = dr["KategoriAd"]?.ToString() ?? ""; } catch { }

                            var info = new MenuUrunBilgi
                            {
                                MenuUrunleriId = urunId,
                                Ad = dr["Ad"]?.ToString() ?? "",
                                Fiyat = dr["Fiyat"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Fiyat"]),
                                ResimDosyasi = dr["ResimYolu"] == DBNull.Value ? null : dr["ResimYolu"].ToString(),
                                KategoriAd = katAd
                            };

                            var kart = CreateUrunKart(info);
                            panelKategori.Controls.Add(kart);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori ürünleri yüklenemedi: " + ex.Message);
            }
        }

        private Control CreateUrunKart(MenuUrunBilgi info)
        {
            var panel = new Panel
            {
                Width = 140,
                Height = 140,
                BackColor = Color.White,
                Margin = new Padding(12),
                Tag = info,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            var pic = new PictureBox
            {
                Width = 120,
                Height = 65,
                Location = new Point(10, 7),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };

            if (!string.IsNullOrWhiteSpace(info.ResimDosyasi))
            {
                string tamYol = System.IO.Path.Combine(_imageFolder, info.ResimDosyasi);
                if (System.IO.File.Exists(tamYol))
                {
                    try
                    {
                        using (Image img = Image.FromFile(tamYol))
                        {
                            pic.Image = new Bitmap(img, new Size(120, 65));
                        }
                    }
                    catch { }
                }
            }

            var lblAd = new Label
            {
                AutoSize = false,
                Width = panel.Width - 8,
                Height = 35,
                Location = new Point(2, 78),
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = info.Ad
            };

            var lblFiyat = new Label
            {
                AutoSize = false,
                Width = panel.Width - 8,
                Height = 22,
                Location = new Point(2, 113),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(18, 88, 122),
                Text = $"{info.Fiyat:n2} TL"
            };

            panel.Controls.Add(pic);
            panel.Controls.Add(lblAd);
            panel.Controls.Add(lblFiyat);

            panel.Click += UrunKart_Click;
            pic.Click += (s, e) => UrunKart_Click(panel, e);
            lblAd.Click += (s, e) => UrunKart_Click(panel, e);

            return panel;
        }

        private void UrunKart_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            while (ctrl != null && !(ctrl is Panel && ctrl.Tag is MenuUrunBilgi))
                ctrl = ctrl.Parent;

            if (ctrl == null) return;

            var info = (MenuUrunBilgi)ctrl.Tag;
            bool baklavaMi = string.Equals(info.KategoriAd, "Baklavalar", StringComparison.OrdinalIgnoreCase);

            using (var frm = new UrunDetay(info.Ad, info.Fiyat, info.ResimDosyasi, baklavaMi))
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.Sonuc != null)
                {
                    string gorunenAd = info.Ad;
                    if (frm.Sonuc.BirimAciklama != null && frm.Sonuc.BirimAciklama != "Porsiyon")
                        gorunenAd += " (" + frm.Sonuc.BirimAciklama + ")";

                    SiparisKalemiEkle(
                        info.MenuUrunleriId,
                        gorunenAd,
                        Math.Round(info.Fiyat * frm.Sonuc.BirimCarpani, 2),
                        frm.Sonuc.Adet
                    );
                }
            }
        }

        private void SiparisKalemiEkle(Guid urunId, string ad, decimal birimFiyat, int miktar)
        {
            using (var con = new MySqlConnection(_connStr))
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    try
                    {
                        var cmdEkle = new MySqlCommand("sp_SiparisKalemiEkle", con, trans);
                        cmdEkle.CommandType = CommandType.StoredProcedure;
                        cmdEkle.Parameters.AddWithValue("@SiparisKalemId", Guid.NewGuid().ToString());
                        cmdEkle.Parameters.AddWithValue("@SiparisId", _siparisId);
                        cmdEkle.Parameters.AddWithValue("@MenuUrunleriId", urunId.ToString());
                        cmdEkle.Parameters.AddWithValue("@UrunAdi", ad);
                        cmdEkle.Parameters.AddWithValue("@Fiyat", birimFiyat);
                        cmdEkle.Parameters.AddWithValue("@Miktar", miktar);
                        cmdEkle.ExecuteNonQuery();
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                    }
                }
            }
            SiparisKalemleriniYukle();
        }

        private void InitDetayGridKolonlari()
        {
            dgvDetay.AutoGenerateColumns = false;
            dgvDetay.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "SiparisKalemId",
                DataPropertyName = "SiparisKalemId",
                Visible = false
            };
            dgvDetay.Columns.Add(colId);

            dgvDetay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UrunAdi",
                HeaderText = "Ürün",
                DataPropertyName = "UrunAdi",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvDetay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fiyat",
                HeaderText = "Fiyat",
                DataPropertyName = "Fiyat",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "n2" }
            });

            dgvDetay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Miktar",
                HeaderText = "Miktar",
                DataPropertyName = "Miktar",
                Width = 60
            });

            dgvDetay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tutar",
                HeaderText = "Tutar",
                DataPropertyName = "Tutar",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "n2" }
            });

            var colSil = new DataGridViewButtonColumn
            {
                Name = "Sil",
                HeaderText = "",
                Text = "Sil",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvDetay.Columns.Add(colSil);

            dgvDetay.CellContentClick -= dgvDetay_CellContentClick;
            dgvDetay.CellContentClick += dgvDetay_CellContentClick;
        }

        private void SiparisKalemleriniYukle()
        {
            using (var con = new MySqlConnection(_connStr))
            using (var da = new MySqlDataAdapter("sp_SiparisKalemleriniGetir", con))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@p_SiparisId", _siparisId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDetay.DataSource = dt;
                SiparisBilgisiYukle();
            }
        }

        private void SiparisBilgisiYukle()
        {
            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_SiparisBilgisiGetir", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_SiparisId", _siparisId);
                con.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblSiparisDurum.Text = $"Durum: {dr["Durum"]}";
                        decimal toplam = dr["Toplam"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Toplam"]);
                        lblToplamTutar.Text = $"{toplam:n2} TL";

                        if (dr["SiparisTarihi"] != DBNull.Value)
                        {
                            DateTime tarih = Convert.ToDateTime(dr["SiparisTarihi"]);
                            lblAcilisZamani.Text = $"Açılış: {tarih:dd.MM.yyyy HH:mm}";
                        }
                        txtKalan.Text = toplam.ToString("n2");
                    }
                }
            }
        }

        private void MasaBilgisiYukle()
        {
            using (var con = new MySqlConnection(_connStr))
            {
                con.Open();
                var cmd = new MySqlCommand("sp_MasaKoduGetir", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MasaId", _masaId);

                var kod = cmd.ExecuteScalar();
                lblMasaKodu.Text = $"Masa: {(kod == null || kod == DBNull.Value ? "-" : kod.ToString())}";
            }
        }

        public (string odemeTipi, string paraBirimi) ShowOdemeDialog(decimal tutar)
        {
            Form f = new Form
            {
                Width = 320,
                Height = 210,
                Text = "Ödeme Bilgisi",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent
            };

            Label lbl = new Label { Left = 24, Top = 14, Width = 260, Text = $"Tutar: {tutar:N2}" };

            Label lblTip = new Label { Left = 24, Top = 50, Width = 80, Text = "Yöntem:" };
            ComboBox cmbTip = new ComboBox { Left = 110, Top = 46, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTip.Items.AddRange(new string[] { "Nakit", "Kredi Kartı", "Banka Havale", "Çek", "Yemek Kartı" });
            cmbTip.SelectedIndex = 0;

            Label lblBirim = new Label { Left = 24, Top = 85, Width = 80, Text = "Para birimi:" };
            ComboBox cmbBirim = new ComboBox { Left = 110, Top = 82, Width = 80, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBirim.Items.AddRange(new string[] { "₺", "$", "€" });
            cmbBirim.SelectedIndex = 0;

            Button btnOK = new Button { Text = "Tamam", Left = 70, Width = 80, Top = 120, DialogResult = DialogResult.OK };
            Button btnCancel = new Button { Text = "İptal", Left = 170, Width = 80, Top = 120, DialogResult = DialogResult.Cancel };

            f.Controls.AddRange(new Control[] { lbl, lblTip, cmbTip, lblBirim, cmbBirim, btnOK, btnCancel });

            f.AcceptButton = btnOK;
            f.CancelButton = btnCancel;

            var result = f.ShowDialog();
            if (result == DialogResult.OK)
                return (cmbTip.SelectedItem?.ToString() ?? "Nakit", cmbBirim.SelectedItem?.ToString() ?? "₺");
            else
                return (null, null);
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_SiparisKapatMasaBosalt", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SiparisId", _siparisId);
                    cmd.Parameters.AddWithValue("@MasaId", _masaId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                decimal kalan = 0m;
                decimal.TryParse(txtKalan.Text, out kalan);
                if (kalan > 0)
                {
                    var odemeBilgi = ShowOdemeDialog(kalan);
                    if (odemeBilgi.odemeTipi == null) return;

                    using (var con = new MySqlConnection(_connStr))
                    using (var cmdOdeme = new MySqlCommand("sp_OdemeEkle", con))
                    {
                        cmdOdeme.CommandType = CommandType.StoredProcedure;
                        cmdOdeme.Parameters.AddWithValue("@SiparisId", _siparisId);
                        cmdOdeme.Parameters.AddWithValue("@Yontem", odemeBilgi.odemeTipi);
                        cmdOdeme.Parameters.AddWithValue("@Tutar", kalan);
                        cmdOdeme.Parameters.AddWithValue("@ParaBirimi", odemeBilgi.paraBirimi);
                        cmdOdeme.Parameters.AddWithValue("@Durum", "Kapatma");
                        cmdOdeme.Parameters.AddWithValue("@IslemRef", DBNull.Value);
                        con.Open();
                        cmdOdeme.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Hesap kapatıldı.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnAdisyonIptal_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Adisyonu iptal etmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var con = new MySqlConnection(_connStr))
                    using (var cmd = new MySqlCommand("sp_AdisyonIptal", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SiparisId", _siparisId);
                        cmd.Parameters.AddWithValue("@MasaId", _masaId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    this.Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }

                decimal kalan = 0m;
                decimal.TryParse(txtKalan.Text, out kalan);
                if (kalan > 0)
                {
                    using (var con = new MySqlConnection(_connStr))
                    using (var cmdOdeme = new MySqlCommand("sp_OdemeEkle", con))
                    {
                        cmdOdeme.CommandType = CommandType.StoredProcedure;
                        cmdOdeme.Parameters.AddWithValue("@SiparisId", _siparisId);
                        cmdOdeme.Parameters.AddWithValue("@Yontem", "Nakit");
                        cmdOdeme.Parameters.AddWithValue("@Tutar", kalan);
                        cmdOdeme.Parameters.AddWithValue("@ParaBirimi", "₺");
                        cmdOdeme.Parameters.AddWithValue("@Durum", "Kapatma");
                        cmdOdeme.Parameters.AddWithValue("@IslemRef", DBNull.Value);
                        con.Open();
                        cmdOdeme.ExecuteNonQuery();
                    }
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e) => this.Close();

        private void btnAraOdeme_Click(object sender, EventArgs e)
        {
            string input = ShowInputDialog("Ödeme Tutarını Girin:", "Ara Ödeme");
            if (decimal.TryParse(input, out decimal odeme))
            {
                var odemeBilgi = ShowOdemeDialog(odeme);
                if (odemeBilgi.odemeTipi == null) return;

                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_SiparisAraOdemeDus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SiparisId", _siparisId);
                    cmd.Parameters.AddWithValue("@Odeme", odeme);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                SiparisKalemleriniYukle();

                using (var con = new MySqlConnection(_connStr))
                using (var cmdOdeme = new MySqlCommand("sp_OdemeEkle", con))
                {
                    cmdOdeme.CommandType = CommandType.StoredProcedure;
                    cmdOdeme.Parameters.AddWithValue("@SiparisId", _siparisId);
                    cmdOdeme.Parameters.AddWithValue("@Yontem", odemeBilgi.odemeTipi);
                    cmdOdeme.Parameters.AddWithValue("@Tutar", odeme);
                    cmdOdeme.Parameters.AddWithValue("@ParaBirimi", odemeBilgi.paraBirimi);
                    cmdOdeme.Parameters.AddWithValue("@Durum", "Ara Ödeme");
                    cmdOdeme.Parameters.AddWithValue("@IslemRef", DBNull.Value);
                    con.Open();
                    cmdOdeme.ExecuteNonQuery();
                }
            }
        }

        private string ShowInputDialog(string prompt, string title)
        {
            Form promptForm = new Form()
            {
                Width = 300,
                Height = 150,
                Text = title,
                StartPosition = FormStartPosition.CenterParent
            };
            Label lbl = new Label() { Left = 20, Top = 20, Text = prompt, AutoSize = true };
            TextBox txt = new TextBox() { Left = 20, Top = 50, Width = 240 };
            Button btn = new Button() { Text = "Tamam", Left = 180, Top = 80, DialogResult = DialogResult.OK };
            promptForm.Controls.Add(lbl); promptForm.Controls.Add(txt); promptForm.Controls.Add(btn);
            return promptForm.ShowDialog() == DialogResult.OK ? txt.Text : "";
        }

        private void dgvDetay_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvDetay.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var row = dgvDetay.Rows[e.RowIndex];
                if (row.Cells["SiparisKalemId"].Value == null) return;

                Guid kalemId;
                if (!Guid.TryParse(row.Cells["SiparisKalemId"].Value.ToString(), out kalemId))
                {
                    MessageBox.Show("Kalem ID formatı geçersiz.");
                    return;
                }

                decimal tutar = 0m;
                if (row.Cells["Tutar"].Value != null)
                    tutar = Convert.ToDecimal(row.Cells["Tutar"].Value);

                try
                {
                    using (var con = new MySqlConnection(_connStr))
                    using (var cmd = new MySqlCommand("sp_SiparisKalemiSil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SiparisKalemId", kalemId.ToString());
                        cmd.Parameters.AddWithValue("@SiparisId", _siparisId);
                        cmd.Parameters.AddWithValue("@Tutar", tutar);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kalem silinirken hata oluştu: " + ex.Message);
                }

                SiparisKalemleriniYukle();
            }
        }

        private void ToplamTutariHesapla()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dgvDetay.Rows)
            {
                if (row.Cells["Tutar"].Value != null && row.Cells["Tutar"].Value != DBNull.Value)
                    toplam += Convert.ToDecimal(row.Cells["Tutar"].Value);
            }
            lblToplamTutar.Text = toplam.ToString("N2") + " TL";
            txtKalan.Text = toplam.ToString("n2");
        }

        private void TasarimNumpadOlustur()
        {
            panelNumpad.Controls.Clear();

            int btnW = 70;
            int btnH = 60;
            int margin = 4;

            string[] tlTexts = { "5 TL", "10 TL", "20 TL", "50 TL", "100 TL" };
            for (int i = 0; i < tlTexts.Length; i++)
            {
                var b = new Button
                {
                    Text = tlTexts[i],
                    Width = btnW,
                    Height = btnH,
                    Left = 5,
                    Top = 5 + i * (btnH + margin),
                    BackColor = Color.FromArgb(18, 88, 122),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += NumpadButton_Click;
                panelNumpad.Controls.Add(b);
            }

            string[] gridTexts =
            {
                "1","2","3",
                "4","5","6",
                "7","8","9",
                ",","0","<",
                "1/2","1/3","1/x"
            };

            for (int i = 0; i < gridTexts.Length; i++)
            {
                string t = gridTexts[i];
                var b = new Button
                {
                    Text = t,
                    Width = btnW,
                    Height = btnH,
                    BackColor = Color.FromArgb(23, 158, 172),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                b.FlatAppearance.BorderSize = 0;

                int col = i % 3;
                int row = i / 3;
                b.Left = 5 + (1 + col) * (btnW + margin);
                b.Top = 5 + row * (btnH + margin);

                b.Click += NumpadButton_Click;
                panelNumpad.Controls.Add(b);
            }
        }

        private void NumpadButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn)) return;
            string t = btn.Text;

            if (t == "<")
            {
                if (txtOdenen.Text.Length > 0)
                    txtOdenen.Text = txtOdenen.Text.Substring(0, txtOdenen.Text.Length - 1);
                if (string.IsNullOrWhiteSpace(txtOdenen.Text))
                    txtOdenen.Text = "0";
                return;
            }

            if (t == ",")
            {
                if (!txtOdenen.Text.Contains(","))
                    txtOdenen.Text += ",";
                return;
            }

            if (t.EndsWith("TL"))
            {
                if (decimal.TryParse(t.Replace("TL", "").Trim(), out decimal deger))
                {
                    decimal mevcut = 0m;
                    decimal.TryParse(txtOdenen.Text, out mevcut);
                    txtOdenen.Text = (mevcut + deger).ToString("n2");
                }
                return;
            }

            if (t.Contains("/"))
            {
                return;
            }

            if (char.IsDigit(t[0]))
            {
                if (txtOdenen.Text == "0" || txtOdenen.Text == "0,00")
                    txtOdenen.Text = t;
                else
                    txtOdenen.Text += t;
            }
        }

        private void txtOdenen_TextChanged(object sender, EventArgs e)
        {
            decimal toplam = 0m;
            decimal.TryParse(lblToplamTutar.Text.Replace("TL", "").Trim(), out toplam);

            decimal odenen = 0m;
            decimal.TryParse(txtOdenen.Text, out odenen);

            if (odenen <= toplam)
            {
                txtKalan.Text = (toplam - odenen).ToString("n2");
                txtParaUstu.Text = "0,00";
            }
            else
            {
                txtKalan.Text = "0,00";
                txtParaUstu.Text = (odenen - toplam).ToString("n2");
            }
        }

        private void SayiButonu_Click(object sender, EventArgs e)
        {
        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}