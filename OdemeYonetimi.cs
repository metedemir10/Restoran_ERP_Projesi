using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace RestoranProjesi_1
{
    public partial class OdemeYonetimi : BaseChildForm
    {
        private string _connStr;

        public OdemeYonetimi()
        {
            InitializeComponent();
            _connStr = ConfigurationManager.ConnectionStrings["RestoranDB"]?.ConnectionString ?? "";


            
            this.KeyPreview = true;
            

            this.Load += OdemeYonetimi_Load;
          


            this.Load += OdemeYonetimi_Load;
            btnAra.Click += BtnAra_Click;
            btnTemizle.Click += BtnTemizle_Click;
            
        }

        private void OdemeYonetimi_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            dtBaslangic.Value = DateTime.Today.AddDays(-7);
            dtBitis.Value = DateTime.Today;
            cmbTip.Items.Clear();
            cmbTip.Items.Add("Tümü");
            cmbTip.Items.Add("Nakit");
            cmbTip.Items.Add("Kredi Kartı");
            cmbTip.Items.Add("Çek");
            cmbTip.Items.Add("Havale");
            cmbTip.SelectedIndex = 0;
            OdemeleriListele();
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            OdemeleriListele();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            dtBaslangic.Value = DateTime.Today.AddDays(-7);
            dtBitis.Value = DateTime.Today;
            cmbTip.SelectedIndex = 0;
            txtTutarMin.Text = "";
            txtTutarMax.Text = "";
            OdemeleriListele();
        }



        private void OdemeleriListele()
        {
            using (var con = new MySqlConnection(_connStr))
            using (var cmd = new MySqlCommand("sp_OdemeListele", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@t1", dtBaslangic.Value.Date);
                cmd.Parameters.AddWithValue("@t2", dtBitis.Value.Date.AddDays(1));
                cmd.Parameters.AddWithValue("@Yontem", cmbTip.SelectedIndex > 0 ? cmbTip.SelectedItem.ToString() : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TutarMin", string.IsNullOrWhiteSpace(txtTutarMin.Text) ? (object)DBNull.Value : Convert.ToDecimal(txtTutarMin.Text));
                cmd.Parameters.AddWithValue("@TutarMax", string.IsNullOrWhiteSpace(txtTutarMax.Text) ? (object)DBNull.Value : Convert.ToDecimal(txtTutarMax.Text));

                DataTable dt = new DataTable();
                using (var da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                dgvOdemeler.DataSource = dt;
            }
        }
        private void OdemeYonetimi_KeyDown(object sender, KeyEventArgs e)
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