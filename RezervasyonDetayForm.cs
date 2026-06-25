using System;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class RezervasyonDetayForm : Form
    {
        private readonly string _connStr;
        private readonly string _duzenlenecekId;

        public RezervasyonDetayForm(string rezervasyonlarId)
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";
            _duzenlenecekId = rezervasyonlarId;

            this.Load += RezervasyonDetayForm_Load;
            btnVazgec.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            btnKaydet.Click += BtnKaydet_Click;
        }

        private void RezervasyonDetayForm_Load(object sender, EventArgs e)
        {
            
            this.Text = _duzenlenecekId == null ? "Yeni Rezervasyon Ekle" : "Rezervasyon Güncelle";

          
            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_MasalarListele", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        cmbMasa.Items.Add(new ComboboxItem(dr["Kod"].ToString(), dr["MasalarId"].ToString()));
                }
            }

            
            cmbKullanici.Items.Clear();
            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_KullaniciPersonelListele", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read())
                        cmbKullanici.Items.Add(new ComboboxItem(dr["AdSoyad"].ToString(), dr["KullanicilarId"].ToString()));
            }

            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new[] { "Bekliyor", "Onaylandı", "İptal" });
            cmbDurum.SelectedIndex = 0;

            dtBaslangic.Format = DateTimePickerFormat.Custom;
            dtBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            dtBitis.Format = DateTimePickerFormat.Custom;
            dtBitis.CustomFormat = "dd.MM.yyyy HH:mm";

            if (_duzenlenecekId != null)
                KaydiYukle();
        }

        private void KaydiYukle()
        {
            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_RezervasyonGetir", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RezervasyonlarId", new Guid(_duzenlenecekId));
                    con.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            for (int i = 0; i < cmbMasa.Items.Count; i++)
                                if (((ComboboxItem)cmbMasa.Items[i]).Value == dr["MasalarId"].ToString()) cmbMasa.SelectedIndex = i;

                            for (int i = 0; i < cmbKullanici.Items.Count; i++)
                                if (((ComboboxItem)cmbKullanici.Items[i]).Value == dr["KullanicilarId"].ToString()) cmbKullanici.SelectedIndex = i;

                            dtBaslangic.Value = Convert.ToDateTime(dr["BaslangicZamani"]);
                            dtBitis.Value = Convert.ToDateTime(dr["BitisZamani"]);
                            cmbDurum.SelectedItem = dr["Durum"].ToString();
                            txtNotlar.Text = dr["Notlar"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Kayıt yüklenirken hata: " + ex.Message); }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedItem == null || cmbKullanici.SelectedItem == null)
            {
                MessageBox.Show("Lütfen masa ve personel seçimini tamamlayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var masaId = ((ComboboxItem)cmbMasa.SelectedItem).Value;
            var kullaniciId = ((ComboboxItem)cmbKullanici.SelectedItem).Value;

            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand(_duzenlenecekId == null ? "sp_RezervasyonEkle" : "sp_RezervasyonGuncelle", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                if (_duzenlenecekId != null)
                    cmd.Parameters.AddWithValue("@RezervasyonlarId", new Guid(_duzenlenecekId));
                cmd.Parameters.AddWithValue("@KullanicilarId", new Guid(kullaniciId));
                cmd.Parameters.AddWithValue("@MasalarId", new Guid(masaId));
                cmd.Parameters.AddWithValue("@BaslangicZamani", dtBaslangic.Value);
                cmd.Parameters.AddWithValue("@BitisZamani", dtBitis.Value);
                cmd.Parameters.AddWithValue("@Durum", cmbDurum.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Notlar", txtNotlar.Text.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
            this.DialogResult = DialogResult.OK;
        }

        private class ComboboxItem
        {
            public string Text { get; }
            public string Value { get; }
            public ComboboxItem(string text, string value) { Text = text; Value = value; }
            public override string ToString() => Text;
        }
    }
}