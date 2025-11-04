using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Pengelolaan_obat
{
    public partial class DashboardPage : UserControl
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;uid=root;pwd=;database=puskesmas;");

        public DashboardPage()
        {
            InitializeComponent();
           

        }

        private void DashboardPage_Load(object sender, EventArgs e)
        {
            LoadGrafikStokObat();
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
    }
}
