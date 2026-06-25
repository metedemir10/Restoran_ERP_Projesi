using System;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_giriş_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string connStr = ConfigurationManager.ConnectionStrings["RestoranDB"].ConnectionString;
            string kullaniciRol = "";

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("sp_KullaniciGiris", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    
                    cmd.Parameters.AddWithValue("p_kullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("p_sifre", sifre);

                    object rolObj = cmd.ExecuteScalar();
                    if (rolObj != null)
                    {
                        kullaniciRol = rolObj.ToString();

                        this.Hide();
                        if (kullaniciRol == "musteri")
                        {
                            MusteriPaneli musteriPanel = new MusteriPaneli(kullaniciAdi);
                            musteriPanel.ShowDialog();
                        }
                        else
                        {
                            AnaForm anaForm = new AnaForm(kullaniciAdi, kullaniciRol);
                            anaForm.ShowDialog();
                        }
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            pnlRegister.Visible = true;
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            pnlRegister.Visible = false;
            panel1.Visible = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
           
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string adSoyad = txtRegAdSoyad.Text.Trim();
            string sifre = txtRegSifre.Text;
            string sifreTekrar = txtRegSifreTekrar.Text;
            string eposta = txtRegEposta.Text.Trim();

           
            if (string.IsNullOrEmpty(kullaniciAdi) ||
                string.IsNullOrEmpty(adSoyad) ||
                string.IsNullOrEmpty(sifre) ||
                string.IsNullOrEmpty(sifreTekrar) ||
                string.IsNullOrEmpty(eposta))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler aynı değil.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["RestoranDB"].ConnectionString;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    
                    string checkQuery = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kadi";
                    using (MySqlCommand cmdCheck = new MySqlCommand(checkQuery, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor. Lütfen başka bir tane seçin.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                   
                    string insertQuery = @"INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, Eposta, AdSoyad)
                                           VALUES (@kadi, @sifre, @rol, @eposta, @adsoyad)";

                    using (MySqlCommand cmdInsert = new MySqlCommand(insertQuery, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        cmdInsert.Parameters.AddWithValue("@sifre", sifre);
                        cmdInsert.Parameters.AddWithValue("@rol", "musteri");
                        cmdInsert.Parameters.AddWithValue("@eposta", eposta);
                        cmdInsert.Parameters.AddWithValue("@adsoyad", adSoyad);

                        int result = cmdInsert.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Kayıt başarıyla yapıldı!\nArtık giriş yapabilirsiniz.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            
                            txtKullaniciAdi.Clear();
                            txtRegAdSoyad.Clear();
                            txtRegSifre.Clear();
                            txtRegSifreTekrar.Clear();
                            txtRegEposta.Clear();

                            pnlRegister.Visible = false;
                            panel1.Visible = true;
                        }
                        else
                        {
                            MessageBox.Show("Kayıt sırasında bir hata oluştu.", "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}