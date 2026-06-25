using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class MusteriPaneli : Form
    {
        private readonly string _kullaniciAdi;
        private readonly string _connStr;
        private bool _loaded = false;
        private bool _loadErrorShown = false;

        private readonly string _imageFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");

        private class MenuUrunBilgi
        {
            public int MenuUrunleriId { get; set; }
            public string Ad { get; set; }
            public decimal Fiyat { get; set; }
            public string ResimDosyasi { get; set; }
            public string KategoriAd { get; set; }
        }

        private class SeciliUrun
        {
            public MenuUrunBilgi Urun { get; set; }
            public int Adet { get; set; }
            public string BirimAciklama { get; set; }
            public decimal BirimCarpani { get; set; }
        }

        private readonly List<SeciliUrun> _seciliUrunler = new List<SeciliUrun>();

        public MusteriPaneli(string kullaniciAdi)
        {
            InitializeComponent();

            _kullaniciAdi = kullaniciAdi;
            var csSetting = ConfigurationManager.ConnectionStrings["RestoranDB"];
            _connStr = csSetting?.ConnectionString ?? "";

            this.Load += MusteriPaneli_Load;

            btnSiparisVer.Click += btnSiparisVer_Click;
            btnSepet.Click += btnSepet_Click;
            btnSiparisGecmisi.Click += btnSiparisGecmisi_Click;
            btnProfil.Click += btnProfil_Click;
            btnCikis.Click += btnCikis_Click;

            SetWelcomeLabel();
        }

        public MusteriPaneli()
        {
            InitializeComponent();
            var csSetting = ConfigurationManager.ConnectionStrings["RestoranDB"];
            _connStr = csSetting?.ConnectionString ?? "";

            this.Load += MusteriPaneli_Load;

            btnSiparisVer.Click += btnSiparisVer_Click;
            btnSepet.Click += btnSepet_Click;
            btnSiparisGecmisi.Click += btnSiparisGecmisi_Click;
            btnProfil.Click += btnProfil_Click;
            btnCikis.Click += btnCikis_Click;
        }

        private void SetWelcomeLabel()
        {
            try
            {
                if (!string.IsNullOrEmpty(_kullaniciAdi))
                    lblHosgeldin.Text = $"Hoşgeldiniz, {_kullaniciAdi}";
            }
            catch { }
        }

        private void MusteriPaneli_Load(object sender, EventArgs e)
        {
            if (_loaded) return;
            _loaded = true;

            try
            {
                MenuUrunleriniKategoriliYukle();
            }
            catch (Exception ex)
            {
                ShowLoadError(ex);
            }
        }

        private void MenuUrunleriniKategoriliYukle()
        {
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                ShowLoadError(new InvalidOperationException("Bağlantı dizesi bulunamadı. app.config içinde 'RestoranDB' ekleyin."));
                return;
            }

            flowUrunler.Controls.Clear();
            _seciliUrunler.Clear();

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmdKat = new MySqlCommand("sp_MenuKategorileriniGetir", conn))
                {
                    cmdKat.CommandType = System.Data.CommandType.StoredProcedure;
                    conn.Open();
                    using (var drKat = cmdKat.ExecuteReader())
                    {
                        if (!drKat.HasRows)
                        {
                            ShowStatusMessage("Kategori bulunamadı.");
                            return;
                        }

                        while (drKat.Read())
                        {
                            
                            int katId = Convert.ToInt32(drKat["MenuKategorileriId"]);
                            string katAd = drKat["Ad"].ToString();

                            var lblKategori = new Label
                            {
                                AutoSize = false,
                                Width = flowUrunler.ClientSize.Width - 40,
                                Height = 30,
                                Text = katAd,
                                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                                ForeColor = Color.FromArgb(18, 88, 122),
                                TextAlign = ContentAlignment.MiddleLeft,
                                Margin = new Padding(5, 10, 5, 0),
                                BackColor = Color.Transparent
                            };
                            flowUrunler.Controls.Add(lblKategori);

                            var panelKategori = new FlowLayoutPanel
                            {
                                AutoSize = true,
                                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                                WrapContents = true,
                                FlowDirection = FlowDirection.LeftToRight,
                                Margin = new Padding(10, 5, 10, 15),
                                BackColor = Color.Transparent
                            };
                            flowUrunler.Controls.Add(panelKategori);

                            KategoriUrunleriniDoldur_AyriBaglanti(katId, panelKategori);
                        }
                    }
                }

                if (flowUrunler.Controls.Count == 0)
                    ShowStatusMessage("Menü şu anda boş.");
                else
                    ClearStatusMessage();
            }
            catch (Exception ex)
            {
                ShowLoadError(ex);
            }
        }

      
        private void KategoriUrunleriniDoldur_AyriBaglanti(int kategoriId, FlowLayoutPanel panelKategori)
        {
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_MenuUrunleriKategoriyeGore", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KategoriId", kategoriId);
                    conn.Open();

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var info = new MenuUrunBilgi
                            {
                                
                                MenuUrunleriId = Convert.ToInt32(dr["MenuUrunleriId"]),
                                Ad = dr["Ad"].ToString(),
                                Fiyat = Convert.ToDecimal(dr["Fiyat"]),
                                ResimDosyasi = dr["ResimYolu"] as string,
                                KategoriAd = dr["KategoriAd"].ToString()
                            };

                            Debug.WriteLine($"MENÜ KARTI: {info.Ad} - Resim={info.ResimDosyasi}");

                            var kart = CreateUrunKart(info, info.ResimDosyasi);
                            panelKategori.Controls.Add(kart);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Kategori ürünleri yüklenirken hata: " + ex);
            }
        }

        private Control CreateUrunKart(MenuUrunBilgi info, string resimDosyasi)
        {
            var panel = new Panel
            {
                Width = 190,
                Height = 190,
                BackColor = Color.White,
                Margin = new Padding(8),
                Tag = info,
                BorderStyle = BorderStyle.FixedSingle
            };

            var pic = new PictureBox
            {
                Width = 150,
                Height = 95,
                Location = new Point(20, 8),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };

            if (!string.IsNullOrWhiteSpace(resimDosyasi))
            {
                string tamYol = System.IO.Path.Combine(_imageFolder, resimDosyasi);
                pic.Image = LoadImageSafe(tamYol);
            }

            var lblAd = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 34,
                Location = new Point(5, 108),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = info.Ad
            };

            var lblFiyat = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 22,
                Location = new Point(5, 145),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(18, 88, 122),
                Text = $"{info.Fiyat:n2} TL"
            };

            panel.Controls.Add(pic);
            panel.Controls.Add(lblAd);
            panel.Controls.Add(lblFiyat);

            panel.Click += UrunKart_Click;
            pic.Click += UrunKart_Click;
            lblAd.Click += UrunKart_Click;
            lblFiyat.Click += UrunKart_Click;

            return panel;
        }

        private void UrunKart_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            while (ctrl != null && !(ctrl is Panel && ctrl.Tag is MenuUrunBilgi))
                ctrl = ctrl.Parent;

            if (ctrl == null) return;

            var panel = (Panel)ctrl;
            var info = (MenuUrunBilgi)panel.Tag;

            bool baklavaMi = string.Equals(info.KategoriAd, "Baklavalar",
                                           StringComparison.OrdinalIgnoreCase);

            using (var frm = new UrunDetay(info.Ad, info.Fiyat, info.ResimDosyasi, baklavaMi))
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.Sonuc != null)
                {
                    var mevcut = _seciliUrunler.Find(x =>
                        x.Urun.MenuUrunleriId == info.MenuUrunleriId &&
                        x.BirimAciklama == frm.Sonuc.BirimAciklama);

                    if (mevcut == null)
                    {
                        _seciliUrunler.Add(new SeciliUrun
                        {
                            Urun = info,
                            Adet = frm.Sonuc.Adet,
                            BirimAciklama = frm.Sonuc.BirimAciklama,
                            BirimCarpani = frm.Sonuc.BirimCarpani
                        });
                    }
                    else
                    {
                        mevcut.Adet += frm.Sonuc.Adet;
                    }

                    panel.BackColor = Color.FromArgb(229, 243, 255);
                }
            }
        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            if (_seciliUrunler.Count == 0)
            {
                MessageBox.Show("Sepete eklemek için önce ürün seçin.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sepetUrunleri = new List<Sepet.SepetUrun>();
            foreach (var s in _seciliUrunler)
            {
                sepetUrunleri.Add(new Sepet.SepetUrun
                {
                    MenuUrunleriId = s.Urun.MenuUrunleriId,
                    Ad = s.Urun.Ad,
                    Fiyat = s.Urun.Fiyat,
                    ResimDosyasi = s.Urun.ResimDosyasi,
                    Adet = s.Adet,
                    BirimAciklama = s.BirimAciklama,
                    BirimCarpani = s.BirimCarpani
                });
            }

            using (var frm = new Sepet(sepetUrunleri, _kullaniciAdi, _connStr))
            {
                if (frm.ShowDialog(this) == DialogResult.OK || frm.DialogResult == DialogResult.Cancel)
                {
                    _seciliUrunler.Clear();
                    foreach (var u in frm.GuncelSepetUrunleri)
                    {
                        _seciliUrunler.Add(new SeciliUrun
                        {
                            Urun = new MenuUrunBilgi
                            {
                                MenuUrunleriId = u.MenuUrunleriId,
                                Ad = u.Ad,
                                Fiyat = u.Fiyat,
                                ResimDosyasi = u.ResimDosyasi,

                            },
                            Adet = u.Adet,
                            BirimAciklama = u.BirimAciklama,
                            BirimCarpani = u.BirimCarpani
                        });
                    }
                }
            }
        }

        private void btnSepet_Click(object sender, EventArgs e)
        {
            if (_seciliUrunler.Count == 0)
            {
                MessageBox.Show("Sepette ürün bulunmuyor. Önce ürün seçin.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sepetUrunleri = new List<Sepet.SepetUrun>();
            foreach (var s in _seciliUrunler)
            {
                sepetUrunleri.Add(new Sepet.SepetUrun
                {
                    MenuUrunleriId = s.Urun.MenuUrunleriId,
                    Ad = s.Urun.Ad,
                    Fiyat = s.Urun.Fiyat,
                    ResimDosyasi = s.Urun.ResimDosyasi,
                    Adet = s.Adet,
                    BirimAciklama = s.BirimAciklama,
                    BirimCarpani = s.BirimCarpani
                });
            }

            using (var frm = new Sepet(sepetUrunleri, _kullaniciAdi, _connStr))
            {
                if (frm.ShowDialog(this) == DialogResult.OK || frm.DialogResult == DialogResult.Cancel)
                {
                    _seciliUrunler.Clear();
                    foreach (var u in frm.GuncelSepetUrunleri)
                    {
                        _seciliUrunler.Add(new SeciliUrun
                        {
                            Urun = new MenuUrunBilgi
                            {
                                MenuUrunleriId = u.MenuUrunleriId,
                                Ad = u.Ad,
                                Fiyat = u.Fiyat,
                                ResimDosyasi = u.ResimDosyasi
                            },
                            Adet = u.Adet,
                            BirimAciklama = u.BirimAciklama,
                            BirimCarpani = u.BirimCarpani
                        });
                    }
                }
            }
        }

        private Image LoadImageSafe(string path)
        {
            if (!System.IO.File.Exists(path))
                return null;

            try
            {
                using (var fs = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                using (var ms = new System.IO.MemoryStream())
                {
                    fs.CopyTo(ms);
                    ms.Position = 0;
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }

        private void btnSiparisGecmisi_Click(object sender, EventArgs e)
        {
            try
            {
                var type = Type.GetType("RestoranProjesi_1.FormSiparisGecmisi");
                if (type != null)
                {
                    var frm = Activator.CreateInstance(type, _kullaniciAdi) as Form;
                    frm?.ShowDialog(this);
                }
                else
                {
                    ShowStatusMessage("Sipariş geçmişi formu bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                ShowStatusMessage($"Sipariş geçmişi açılamadı: {ex.Message}");
            }
        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            try
            {
                var type = Type.GetType("RestoranProjesi_1.FormProfil");
                if (type != null)
                {
                    var frm = Activator.CreateInstance(type, _kullaniciAdi) as Form;
                    frm?.ShowDialog(this);
                }
                else
                {
                    ShowStatusMessage("Profil formu bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                ShowStatusMessage($"Profil açılamadı: {ex.Message}");
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowLoadError(Exception ex)
        {
            Debug.WriteLine($"MusteriPaneli yükleme hatası: {ex}");
            if (!_loadErrorShown)
            {
                _loadErrorShown = true;
                ShowStatusMessage("Menü şu anda yüklenemiyor. Daha sonra tekrar deneyin.");
                MessageBox.Show("Menü yüklenirken hata oluştu:\n" + ex.Message,
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowStatusMessage(string message)
        {
            lblStatus.Text = message;
        }

        private void ClearStatusMessage()
        {
            lblStatus.Text = string.Empty;
        }

        private void btnRezervasyon_Click(object sender, EventArgs e)
        {
            var frm = new FormRezervasyon(_kullaniciAdi);
            frm.ShowDialog(this);
        }
    }
}