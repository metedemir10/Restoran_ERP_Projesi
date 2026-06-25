using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class FormRezervasyon : Form
    {
        private readonly string _connStr;
        private readonly string _kullaniciAdi;

        public FormRezervasyon(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";

            this.Load += FormRezervasyon_Load;
            btnGonder.Click += BtnGonder_Click;
        }

        private void FormRezervasyon_Load(object sender, EventArgs e)
        {
            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_BosMasalariGetir", con))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    var dt = new DataTable();
                    da.Fill(dt);
                    cmbMasa.DataSource = dt;
                    cmbMasa.ValueMember = "MasalarId";
                    cmbMasa.DisplayMember = "Kod";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masa listesi yüklenirken hata: " + ex.Message);
            }

            dtpBaslangic.MinDate = DateTime.Now;
            dtpBitis.MinDate = DateTime.Now;
            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now.AddHours(2);
            nudKisi.Value = 2;
            txtTelefon.MaxLength = 11;
            txtTelefon.KeyPress += TxtTelefon_KeyPress;

            KullaniciRezervasyonlariniGetir();
        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir masa seçiniz.");
                return;
            }

            string telefon = txtTelefon.Text?.Trim();
            if (string.IsNullOrWhiteSpace(telefon) || telefon.Length < 10)
            {
                MessageBox.Show("Lütfen geçerli bir telephone numarası giriniz.");
                txtTelefon.Focus();
                return;
            }

            int masalarId = Convert.ToInt32(cmbMasa.SelectedValue);
            DateTime baslangicZamani = dtpBaslangic.Value;
            DateTime bitisZamani = dtpBitis.Value;
            int kisi = (int)nudKisi.Value;
            string not = txtNot.Text?.Trim();

            try
            {
                int kullaniciId = 0;


                using (var conId = new MySqlConnection(_connStr))
                using (var cmdId = new MySqlCommand("sp_KullaniciIdGetir", conId))
                {
                    cmdId.CommandType = CommandType.StoredProcedure;
                    cmdId.Parameters.AddWithValue("KullaniciAdi_v", _kullaniciAdi);
                    conId.Open();
                    object result = cmdId.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        kullaniciId = Convert.ToInt32(result);
                    else
                    {
                        MessageBox.Show("Oturum hatası: Kullanıcı bulunamadı.");
                        return;
                    }
                }

                
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_RezervasyonCakisiyorMu", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_MasaID", masalarId);
                    cmd.Parameters.AddWithValue("p_Baslangic", baslangicZamani);
                    cmd.Parameters.AddWithValue("p_Bitis", bitisZamani);
                    con.Open();
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Seçtiğiniz masa bu zaman aralığında zaten rezerve edilmiş.");
                        return;
                    }
                }

                
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_RezervasyonEkle", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_KullaniciID", kullaniciId);
                    cmd.Parameters.AddWithValue("p_MasaID", masalarId);
                    cmd.Parameters.AddWithValue("p_Tarih", baslangicZamani);
                    cmd.Parameters.AddWithValue("p_KisiSayisi", kisi);
                    cmd.Parameters.AddWithValue("p_Telefon", telefon);
                    cmd.Parameters.AddWithValue("p_Notlar", (object)not ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Rezervasyon isteğiniz iletildi.");
                KullaniciRezervasyonlariniGetir(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında bir hata oluştu: " + ex.Message);
            }
        }

        private void TxtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void KullaniciRezervasyonlariniGetir()
        {
            try
            {
                int kullaniciId = 0;

                using (var conId = new MySqlConnection(_connStr))
                using (var cmdId = new MySqlCommand("sp_KullaniciIdGetir", conId))
                {
                    cmdId.CommandType = CommandType.StoredProcedure;
                    cmdId.Parameters.AddWithValue("KullaniciAdi_v", _kullaniciAdi);
                    conId.Open();
                    var result = cmdId.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        kullaniciId = Convert.ToInt32(result);
                }

                if (kullaniciId == 0) return;

                dgvRezervasyonlar.AutoGenerateColumns = false;
                dgvRezervasyonlar.Columns.Clear();

                dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tarih", HeaderText = "Tarih", Width = 110 });
                dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Masa", HeaderText = "Masa", Width = 70 });
                dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Durum", HeaderText = "Durum", Width = 90 });
                dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GeriBildirim", HeaderText = "Geri Bildirim / Not", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

                using (var con = new MySqlConnection(_connStr))
                using (var da = new MySqlDataAdapter("sp_KullaniciRezervasyonlariGetir", con))
                {
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("p_KullaniciID", kullaniciId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRezervasyonlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenirken hata: " + ex.Message);
            }
        }
    }
}