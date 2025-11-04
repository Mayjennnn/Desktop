 using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pengelolaan_obat
{
    public partial class PelayananPage : UserControl
    {

        private MySqlConnection conn;

        public PelayananPage()
        {
            InitializeComponent();
            conn = new MySqlConnection("server=localhost;database=puskesmas;uid=root;pwd=;");
            LoadAntrian();
        }

        private void LoadAntrian()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string query = @"SELECT a.id_antrian, a.no_antrian, p.nama, a.tanggal
                     FROM antriann a
                     JOIN pasienn p ON a.id_pasien = p.id_pasien
                     WHERE a.tanggal = @tanggal
                     ORDER BY a.id_antrian ASC";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@tanggal", DateTime.Now.Date);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView2.DataSource = dt;
            }

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadAntrian();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadJenisObat()
        {
            try
            {
                string query = "SELECT DISTINCT jenis_obat FROM daftarobat";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox3.DataSource = dt;
                comboBox3.DisplayMember = "jenis_obat";
                comboBox3.ValueMember = "jenis_obat";
                comboBox3.SelectedIndex = -1; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat jenis obat: " + ex.Message);
            }
        }
        

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex != -1)
            {
                string jenisDipilih = comboBox3.SelectedValue.ToString();
                LoadNamaObat(jenisDipilih);
            }
        }

        private void LoadNamaObat(string jenis)
        {
            try
            {
                string query = "SELECT id, nama_obat FROM daftarobat WHERE jenis_obat = @jenis";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@jenis", jenis);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox4.DataSource = dt;
                comboBox4.DisplayMember = "nama_obat";
                comboBox4.ValueMember = "id"; 
                comboBox4.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat nama obat: " + ex.Message);
            }
        }



        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
         
            if (comboBox4.SelectedValue != null)
            {
                string obatId = comboBox4.SelectedValue.ToString();
                string obatNama = comboBox4.Text;

                MessageBox.Show("Obat dipilih: " + obatNama + " (ID: " + obatId + ")");
            }
        }

        private void PelayananPage_Load(object sender, EventArgs e)
        {
            LoadJenisObat();
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            try
            {
                var id_antrian = dataGridView2.CurrentRow.Cells["id_antrian"].Value.ToString();

                using (MySqlConnection conn = new MySqlConnection("server=localhost;database=puskesmas;uid=root;pwd=;"))
                {
                    conn.Open();

                    string query = @"INSERT INTO pelayanann (id_antrian, diagnosa, tindakan, dokter, resep_obat, created_at)
                             VALUES (@id_antrian, @diagnosa, @tindakan, @dokter, @resep_obat, NOW())";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_antrian", id_antrian);
                        cmd.Parameters.AddWithValue("@diagnosa", textBox2.Text);
                        cmd.Parameters.AddWithValue("@tindakan", textBox3.Text);
                        cmd.Parameters.AddWithValue("@dokter", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@resep_obat", comboBox4.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data pelayanan pasien berhasil disimpan!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }   
    
}
