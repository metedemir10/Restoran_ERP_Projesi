using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class Sepet : Form
    {
        public class SepetUrun
        {
           
            public int MenuUrunleriId { get; set; }
            public string Ad { get; set; }
            public decimal Fiyat { get; set; }
            public string ResimDosyasi { get; set; }

            public int Adet { get; set; } = 1;
            public string BirimAciklama { get; set; }
            public decimal BirimCarpani { get; set; } = 1m;
        }

        private readonly string _kullaniciAdi;
        private readonly string _connStr;
        private readonly List<SepetUrun> _urunler;
        private readonly string _imageFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
        public IReadOnlyList<SepetUrun> GuncelSepetUrunleri => _urunler.AsReadOnly();
        public string SiparisNotu => txtNot.Text;

        public Sepet(List<SepetUrun> urunler, string kullaniciAdi, string connStr)
        {
            InitializeComponent();

            _urunler = urunler ?? new List<SepetUrun>();
            _kullaniciAdi = kullaniciAdi;
            _connStr = connStr;

            Debug.WriteLine("Sepet formu açıldı. ImageFolder=" + _imageFolder);
            YukleKartlar();
        }

        private void YukleKartlar()
        {
            flowSepet.SuspendLayout();
            flowSepet.Controls.Clear();

            decimal araToplam = 0m;

            foreach (var u in _urunler)
            {
                decimal birimFiyat = u.Fiyat * (u.BirimCarpani == 0 ? 1 : u.BirimCarpani);
                int adet = u.Adet <= 0 ? 1 : u.Adet;

                araToplam += birimFiyat * adet;
                flowSepet.Controls.Add(CreateSepetKart(u));
            }

            decimal kdv = araToplam * 0.10m;
            decimal genelToplam = araToplam + kdv;

            lblAraToplam.Text = $"Ara Toplam: {araToplam:n2} TL";
            lblKdv.Text = $"KDV (%10): {kdv:n2} TL";
            lblToplam.Text = $"Genel Toplam: {genelToplam:n2} TL";

            flowSepet.ResumeLayout();
        }

        private Control CreateSepetKart(SepetUrun info)
        {
            var panel = new Panel
            {
                Width = 260,
                Height = 250,
                BackColor = Color.White,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
                Tag = info
            };

            var pic = new PictureBox
            {
                Width = 180,
                Height = 110,
                Location = new Point(40, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke,
                Cursor = Cursors.Hand,
                Tag = info
            };

            if (!string.IsNullOrWhiteSpace(info.ResimDosyasi))
            {
                string tamYol = System.IO.Path.Combine(_imageFolder, info.ResimDosyasi);
                pic.Image = LoadImageSafe(tamYol);
            }

            var lblAd = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 30,
                Location = new Point(5, 125),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = info.Ad,
                Cursor = Cursors.Hand,
                Tag = info
            };

            string birimText = string.IsNullOrWhiteSpace(info.BirimAciklama)
                ? "adet"
                : info.BirimAciklama;

            var lblAdet = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 20,
                Location = new Point(5, 155),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Text = $"{info.Adet} x {birimText}"
            };

            decimal birimFiyat = info.Fiyat * (info.BirimCarpani == 0 ? 1 : info.BirimCarpani);
            int adet = info.Adet <= 0 ? 1 : info.Adet;
            decimal satirToplam = birimFiyat * adet;

            var lblFiyat = new Label
            {
                AutoSize = false,
                Width = panel.Width - 10,
                Height = 24,
                Location = new Point(5, 180),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(18, 88, 122),
                Text = $"{satirToplam:n2} TL"
            };

            var btnEksi = new Button
            {
                Text = "−",
                Width = 30,
                Height = 30,
                Location = new Point(55, 210),
                Tag = info,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnEksi.FlatAppearance.BorderSize = 1;
            btnEksi.Click += BtnEksi_Click;

            var btnArti = new Button
            {
                Text = "+",
                Width = 30,
                Height = 30,
                Location = new Point(170, 210),
                Tag = info,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnArti.FlatAppearance.BorderSize = 1;
            btnArti.Click += BtnArti_Click;

            var lblAdetOrta = new Label
            {
                AutoSize = false,
                Width = 50,
                Height = 30,
                Location = new Point(110, 210),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Text = info.Adet.ToString()
            };

            var btnSil = new Button
            {
                Text = "✕",
                Width = 26,
                Height = 26,
                Location = new Point(panel.Width - 30, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(200, 0, 0),
                Tag = info
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            panel.Click += Kart_Detay_Click;
            pic.Click += Kart_Detay_Click;
            lblAd.Click += Kart_Detay_Click;

            panel.Controls.Add(pic);
            panel.Controls.Add(lblAd);
            panel.Controls.Add(lblAdet);
            panel.Controls.Add(lblFiyat);
            panel.Controls.Add(btnEksi);
            panel.Controls.Add(btnArti);
            panel.Controls.Add(lblAdetOrta);
            panel.Controls.Add(btnSil);

            return panel;
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is SepetUrun u)
            {
                _urunler.Remove(u);
                YukleKartlar();
            }
        }

        private void BtnEksi_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is SepetUrun u)
            {
                if (u.Adet > 1)
                {
                    u.Adet--;
                }
                else
                {
                    _urunler.Remove(u);
                }
                YukleKartlar();
            }
        }

        private void BtnArti_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is SepetUrun u)
            {
                u.Adet++;
                YukleKartlar();
            }
        }

        private void Kart_Detay_Click(object sender, EventArgs e)
        {
            SepetUrun u = null;

            if (sender is Control c && c.Tag is SepetUrun su)
                u = su;
            else if (sender is Control c2 && c2.Parent?.Tag is SepetUrun su2)
                u = su2;

            if (u == null) return;

            bool baklavaMi = u.BirimAciklama != null &&
                             (u.BirimAciklama.Contains("gr") || u.BirimAciklama.Contains("kg"));

            using (var frm = new UrunDetay(u.Ad, u.Fiyat, u.ResimDosyasi, baklavaMi))
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.Sonuc != null)
                {
                    u.Adet = frm.Sonuc.Adet;
                    u.BirimAciklama = frm.Sonuc.BirimAciklama;
                    u.BirimCarpani = frm.Sonuc.BirimCarpani;
                    YukleKartlar();
                }
            }
        }

        private Guid KaydetSiparis(decimal genelToplam)
        {
            if (string.IsNullOrWhiteSpace(_connStr))
                throw new InvalidOperationException("Bağlantı dizesi yok.");

            if (_urunler == null || _urunler.Count == 0)
                throw new InvalidOperationException("Sipariş kaydetmek için sepet boş olamaz.");

            Guid siparisId;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new MySqlCommand("sp_SiparisEkleVeIdGetir", conn, tran))
                        {
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@KullaniciAdi", (object)_kullaniciAdi ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Durum", "Hazırlanıyor");
                            cmd.Parameters.AddWithValue("@Toplam", genelToplam);

                            object result = cmd.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                                throw new Exception("SiparisId alınamadı.");

                            siparisId = (Guid)result;
                        }

                        foreach (var u in _urunler)
                        {
                            using (var cmdKalem = new MySqlCommand("sp_SiparisKalemEkle", conn, tran))
                            {
                                cmdKalem.CommandType = System.Data.CommandType.StoredProcedure;
                                cmdKalem.Parameters.AddWithValue("@SiparisId", siparisId);
                                cmdKalem.Parameters.AddWithValue("@MenuUrunleriId", u.MenuUrunleriId);
                                cmdKalem.Parameters.AddWithValue("@UrunAdi", u.Ad ?? (object)DBNull.Value);
                                cmdKalem.Parameters.AddWithValue("@Fiyat", u.Fiyat);
                                cmdKalem.Parameters.AddWithValue("@Miktar", u.Adet <= 0 ? 1 : u.Adet);
                                cmdKalem.ExecuteNonQuery();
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

        private Image LoadImageSafe(string path)
        {
            if (!System.IO.File.Exists(path))
            {
                Debug.WriteLine("DOSYA YOK: " + path);
                return null;
            }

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
            catch (Exception ex)
            {
                Debug.WriteLine("LoadImageSafe HATA: " + ex.Message);
                return null;
            }
        }

        private void btnSepetiTemizle_Click(object sender, EventArgs e)
        {
            if (_urunler.Count == 0) return;

            var onay = MessageBox.Show("Sepeti tamamen temizlemek istiyor musunuz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            _urunler.Clear();
            YukleKartlar();
        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            if (_urunler == null || _urunler.Count == 0)
            {
                MessageBox.Show("Sepette ürün yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal genelToplam;
            try
            {
                var parts = lblToplam.Text.Split(':');
                var sayiKismi = parts[1].Replace("TL", "").Trim();
                genelToplam = decimal.Parse(sayiKismi);
            }
            catch
            {
                decimal araToplam = 0m;
                foreach (var u in _urunler)
                {
                    decimal birimFiyat = u.Fiyat * (u.BirimCarpani == 0 ? 1 : u.BirimCarpani);
                    int adet = u.Adet <= 0 ? 1 : u.Adet;
                    araToplam += birimFiyat * adet;
                }
                decimal kdv = araToplam * 0.10m;
                genelToplam = araToplam + kdv;
            }

            var onay = MessageBox.Show(
                $"Genel Toplam: {genelToplam:n2} TL\n\nSiparişi onaylıyor musunuz?",
                "Sipariş Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                Guid siparisId = KaydetSiparis(genelToplam);
                OdemeKaydet(siparisId, genelToplam);

                MessageBox.Show("Siparişiniz ve ödemeniz alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OdemeKaydet(Guid siparisId, decimal tutar)
        {
            using (var conn = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_OdemeEkle", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SiparisId", siparisId);
                cmd.Parameters.AddWithValue("@Yontem", "Nakit");
                cmd.Parameters.AddWithValue("@Tutar", tutar);
                cmd.Parameters.AddWithValue("@ParaBirimi", "₺");
                cmd.Parameters.AddWithValue("@IslemRef", DBNull.Value);
                cmd.Parameters.AddWithValue("@Durum", "Alındı");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}