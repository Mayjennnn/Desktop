using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Pengelolaan_obat
{
    public partial class DashboardForm : Form
    {
        private readonly string CurrentUser;
        private readonly string CurrentRole;
        MySqlConnection conn = new MySqlConnection("server=localhost;uid=root;pwd=;database=puskesmas;");

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            CurrentUser = username;
            CurrentRole = role;
            this.FormBorderStyle = FormBorderStyle.None;   
            this.WindowState = FormWindowState.Maximized;  
        }
       

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            {
                this.Text = "Dashboard - Puskesmas";
                MessageBox.Show($"Selamat datang, Petugas ");
            }
            {
                LoadGrafikStokObat();
            }

            
        }

        private void LoadGrafikStokObat()
        {
            try
            {
                conn.Open();

                string query = @"SELECT nama_obat, stok FROM daftarobat ORDER BY stok DESC LIMIT 10";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                
                chartStatistik.Series.Clear();

                Series series = new Series("Stok Obat");
                series.ChartType = SeriesChartType.Column; 
                series.Color = System.Drawing.Color.MediumSeaGreen;

                while (dr.Read())
                {
                    series.Points.AddXY(dr["nama_obat"].ToString(), Convert.ToInt32(dr["stok"]));
                }

                chartStatistik.Series.Add(series);
                chartStatistik.ChartAreas[0].AxisX.Title = "Nama Obat";
                chartStatistik.ChartAreas[0].AxisY.Title = "Jumlah Stok";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat grafik: " + ex.Message);
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

        }


        private void LoadForm(Form form)
        {
            PanelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            PanelContent.Controls.Add(form);
            form.Show();
        }

        private void LoadForm(UserControl page)
        {
            PanelContent.Controls.Clear();
            page.Dock = DockStyle.None;
            PanelContent.Controls.Add(page);
        }

        private void lAPORANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadForm(new LaporanPage());
        }

        private void menuPendafpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadForm(new PendaftaranPage());

        }

        private void pELAYANANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadForm(new PelayananPage());
        }

        private void pENGELOLAANOBATToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadForm(new PengelolaanObatPage());
        }

        private void lOGOUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Apakah Anda Yakin ingin logout?",
               "Konfirmasi logout",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                loginForm login = new loginForm();
                login.Show();

                this.Hide();
            }

        }

        private void PKM_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void daftarPasienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadForm(new DaftarPasienPage());
        }

        private void aKUNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadForm(new DashboardPage()); 
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblJam.Text = DateTime.Now.ToString("HH:mm:ss");

            lblTanggal.Text = DateTime.Now.ToString("dddd, dd MMM yyyy");
        }
    } 
}
