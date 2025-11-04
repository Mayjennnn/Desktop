using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pengelolaan_obat
{
    public partial class DaftarPasienPage : UserControl
    {
        // sesuaikan kalau password MySQL kamu berbeda
        private readonly string _cs = "server=localhost;database=puskesmas;uid=root;pwd=;";

        private MySqlConnection conn;

        public DaftarPasienPage()
        {
            InitializeComponent();
            // event awal saat kontrol muncul
            this.Load += DaftarPasienPage_Load;
            conn = new MySqlConnection("server=localhost;database=puskesmas;uid=root;pwd=;");


            btnCari.Click += (s, e) => LoadDataPasien(txtCari.Text.Trim());
            btnRefresh.Click += (s, e) => { txtCari.Clear(); LoadDataPasien(); };
        }

        private void TambahAntrian(int idPasien)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");

            string query = "SELECT IFNULL(MAX(no_antrian), 0) FROM antriann WHERE tanggal = @tanggal";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@tanggal", today);

            conn.Open();
            int lastNo = Convert.ToInt32(cmd.ExecuteScalar());
            int nextNo = lastNo + 1;

            string insert = "INSERT INTO antriann (id_pasien, no_antrian, tanggal) VALUES (@id_pasien, @no, @tanggal)";
            MySqlCommand insertCmd = new MySqlCommand(insert, conn);
            insertCmd.Parameters.AddWithValue("@id_pasien", idPasien);
            insertCmd.Parameters.AddWithValue("@no", nextNo);
            insertCmd.Parameters.AddWithValue("@tanggal", today);
            insertCmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Pasien berhasil ditambahkan ke antrian dengan nomor: " + nextNo.ToString("D3"));
        }

        private void DaftarPasienPage_Load(object sender, EventArgs e)
        {
            LoadDataPasien();
        }

        private void LoadDataPasien(string filter = "")
        {
            using (MySqlConnection conn = new MySqlConnection("server=localhost;database=puskesmas;uid=root;pwd=;"))
            {
                conn.Open();

                string query = "SELECT id_pasien, nama, alamat, nik, no_hp, gol_darah, jenis_kelamin, tanggal_lahir FROM pasienn";

                // Kalau ada filter pencarian
                if (!string.IsNullOrEmpty(filter))
                {
                    query += " WHERE nama LIKE @filter OR nik LIKE @filter";
                }

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(filter))
                        cmd.Parameters.AddWithValue("@filter", "%" + filter + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DaftarPasien.AutoGenerateColumns = true;
                    DaftarPasien.DataSource = dt;
                }
            }
        }

        private void DaftarPasien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DaftarPasien.CurrentRow != null)
            {
                int idPasien = Convert.ToInt32(DaftarPasien.CurrentRow.Cells["id_pasien"].Value);
                TambahAntrian(idPasien);
            }

        }
    }

}
