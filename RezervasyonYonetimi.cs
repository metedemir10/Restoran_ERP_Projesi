using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Configuration;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    public partial class RezervasyonYonetimi : BaseChildForm
    {
        private string _connStr;

        public RezervasyonYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";

            
            this.KeyPreview = true;
            this.KeyDown += RezervasyonYonetimi_KeyDown;
            

            this.Load += (s, e) => {
                ComboDoldur();
                RezervasyonlariYukle();
            };


            
            this.Load += (s, e) => {
                ComboDoldur();
                RezervasyonlariYukle();
            };
            btnAra.Click += (s, e) => RezervasyonlariYukle();
            btnSil.Click += BtnSil_Click;
            btnOnayla.Click += btnOnayla_Click;
            btnReddet.Click += btnReddet_Click;
        }

        private void ComboDoldur()
        {
            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new[] { "Tümü", "Bekliyor", "Onaylandı", "Reddedildi" });
            cmbDurum.SelectedIndex = 0;

            dtBaslangic.Value = DateTime.Today;
            dtBitis.Value = DateTime.Today.AddDays(7);
        }

        private void RezervasyonlariYukle()
        {
            dgvRezervasyonlar.Columns.Clear();
            dgvRezervasyonlar.AutoGenerateColumns = false;

            dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RezervasyonlarId", Name = "RezervasyonlarId", Visible = false });
            dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BaslangicZamani", HeaderText = "Tarih", Width = 130 });
            dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MasaAdi", HeaderText = "Masa", Width = 90 });
            dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KullaniciAdi", HeaderText = "Müşteri", Width = 130 });
            dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Durum", HeaderText = "Durum", Width = 100 });
            dgvRezervasyonlar.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Notlar", HeaderText = "Notlar/Geri Bildirim", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_RezervasyonFiltreliListele", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@t1", dtBaslangic.Value.Date);
                cmd.Parameters.AddWithValue("@t2", dtBitis.Value.Date.AddDays(1));
                cmd.Parameters.AddWithValue("@Durum", cmbDurum.SelectedIndex > 0 ? cmbDurum.SelectedItem.ToString() : (object)DBNull.Value);

                DataTable dt = new DataTable();
                using (var da = new MySqlDataAdapter(cmd))
                    da.Fill(dt);
                dgvRezervasyonlar.DataSource = dt;
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen onaylamak için bir rezervasyon seçin.");
                return;
            }
            var cellValue = dgvRezervasyonlar.CurrentRow.Cells["RezervasyonlarId"].Value;
            if (cellValue == null) return;
            Guid rezervasyonId = (Guid)cellValue;

            try
            {
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_RezervasyonOnayla", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RezervasyonlarId", rezervasyonId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Rezervasyon onaylandı ve masaya işlendi!");
                RezervasyonlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.CurrentRow == null) return;
            string id = dgvRezervasyonlar.CurrentRow.Cells["RezervasyonlarId"].Value.ToString();
            string geriBildirim = ShowInputDialog("Reddetme sebebi giriniz:", "Geri Bildirim");
            if (string.IsNullOrWhiteSpace(geriBildirim)) return;

            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_RezervasyonReddet", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RezervasyonlarId", new Guid(id));
                cmd.Parameters.AddWithValue("@Notlar", geriBildirim);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Rezervasyon reddedildi.");
            RezervasyonlariYukle();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.CurrentRow == null) return;
            var sonuc = MessageBox.Show("Seçili kayıt kalıcı olarak silinecek. Onaylıyor musunuz?", "Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (sonuc == DialogResult.Yes)
            {
                string id = dgvRezervasyonlar.CurrentRow.Cells["RezervasyonlarId"].Value.ToString();
                using (var con = new MySqlConnection(_connStr))
                using (var cmd = new MySqlCommand("sp_RezervasyonSil", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RezervasyonlarId", new Guid(id));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    RezervasyonlariYukle();
                }
            }
        }

        private string ShowInputDialog(string text, string caption)
        {
            Form prompt = new Form() { Width = 400, Height = 180, FormBorderStyle = FormBorderStyle.FixedDialog, Text = caption, StartPosition = FormStartPosition.CenterScreen };
            Label lbl = new Label() { Left = 20, Top = 18, Text = text, Width = 340 };
            TextBox txt = new TextBox() { Left = 20, Top = 48, Width = 340 };
            Button btnOk = new Button() { Text = "Tamam", Left = 180, Width = 80, Top = 90, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(23, 158, 172), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            prompt.Controls.Add(lbl); prompt.Controls.Add(txt); prompt.Controls.Add(btnOk);
            prompt.AcceptButton = btnOk;
            return prompt.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }
        private void RezervasyonYonetimi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close(); 
            }
            else if (e.KeyCode >= Keys.F1 && e.KeyCode <= Keys.F12)
            {
                
                if (this.Owner is AnaForm anaForm)
                {
                    anaForm.HandleFunctionKey(e.KeyCode);
                }
            }
        }
    }
}