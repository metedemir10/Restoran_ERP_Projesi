using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class UrunDetay : Form
    {
        public class SecimSonucu
        {
            public int Adet { get; set; }
            public string BirimAciklama { get; set; } 
            public decimal BirimCarpani { get; set; } 
        }

        private readonly string _urunAdi;
        private readonly decimal _fiyat;        
        private readonly string _resimDosyasi;
        private readonly bool _baklavaMi;       

        private readonly string _imageFolder =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UrunResimleri");

        private int _adet = 1;
        private string _seciliBirimAciklama = "Porsiyon";
        private decimal _birimCarpani = 1m;

        public SecimSonucu Sonuc { get; private set; }

        public UrunDetay(string urunAdi, decimal fiyat, string resimDosyasi, bool baklavaMi)
        {
            InitializeComponent();

            _urunAdi = urunAdi;
            _fiyat = fiyat;
            _resimDosyasi = resimDosyasi;
            _baklavaMi = baklavaMi;

            lblAd.Text = urunAdi;

            if (!string.IsNullOrWhiteSpace(resimDosyasi))
            {
                string tamYol = System.IO.Path.Combine(_imageFolder, resimDosyasi);
                if (System.IO.File.Exists(tamYol))
                {
                    try { picUrun.Image = Image.FromFile(tamYol); }
                    catch { }
                }
            }

            txtAdet.Text = _adet.ToString();

            if (_baklavaMi)
            {
                grpGramaj.Visible = true;
                
                
                SeciliGramajButonu(btnPorsiyon, "1 porsiyon", 0.15m);
            }
            else
            {
                grpGramaj.Visible = false;
                
                _seciliBirimAciklama = "Porsiyon";
                _birimCarpani = 1m;
            }

            GuncelFiyatYansit();
        }

        private void btnEksi_Click(object sender, EventArgs e)
        {
            if (_adet > 1)
            {
                _adet--;
                txtAdet.Text = _adet.ToString();
            }
        }

        private void btnArtı_Click(object sender, EventArgs e)
        {
            _adet++;
            txtAdet.Text = _adet.ToString();
        }

        private void SeciliGramajButonu(Button btn, string aciklama, decimal carpani)
        {
          
            foreach (Control c in grpGramaj.Controls)
            {
                if (c is Button b)
                {
                    b.BackColor = Color.White;
                    b.ForeColor = Color.Black;
                }
            }

           
            btn.BackColor = Color.FromArgb(23, 158, 172);
            btn.ForeColor = Color.White;

            _seciliBirimAciklama = aciklama;
            _birimCarpani = carpani;

            GuncelFiyatYansit();
        }

        private void GuncelFiyatYansit()
        {
            
            decimal gosterilecekFiyat = _fiyat * _birimCarpani;
            lblFiyat.Text = $"{gosterilecekFiyat:n2} TL";
        }

        private void btn500gr_Click(object sender, EventArgs e)
        {
            SeciliGramajButonu(btn500gr, "500 gr", 0.5m);
        }

        private void btn750gr_Click(object sender, EventArgs e)
        {
            SeciliGramajButonu(btn750gr, "750 gr", 0.75m);
        }

        private void btn1kg_Click(object sender, EventArgs e)
        {
            SeciliGramajButonu(btn1kg, "1 kg", 1.0m);
        }

        private void btn15kg_Click(object sender, EventArgs e)
        {
            SeciliGramajButonu(btn15kg, "1.5 kg", 1.5m);
        }
        private void btnPorsiyon_Click(object sender, EventArgs e)
        {
            
            SeciliGramajButonu(btnPorsiyon, "1 porsiyon", 0.15m);
        }
        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            Sonuc = new SecimSonucu
            {
                Adet = _adet,
                BirimAciklama = _seciliBirimAciklama,
                BirimCarpani = _birimCarpani
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}