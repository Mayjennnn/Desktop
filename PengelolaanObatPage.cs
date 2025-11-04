using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace Pengelolaan_obat
{
    public partial class PengelolaanObatPage : UserControl
    {
        MySqlConnection conn;

        public PengelolaanObatPage()
        {
            InitializeComponent();

            string connStr = "server=localhost;user id=root;password=;database=puskesmas;";
            conn = new MySqlConnection(connStr);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex == 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["no_antrian"].Value.ToString();
                textBox2.Text = row.Cells["nama_pasien"].Value.ToString();
                textBox3.Text = row.Cells["diagnosa"].Value.ToString();
                textBox4.Text = row.Cells["nama_obat"].Value.ToString();
            }
        }

        private void LoadDataPelayanann()
        {
            try
            {
                string query = @"SELECT 
                                pl.id_pelayanan,
                                a.no_antrian,
                                ps.nama AS nama_pasien,
                                pl.diagnosa,
                                ao.nama_obat,
                                pl.dokter,
                                pl.created_at
                            FROM pelayanann pl
                            JOIN antriann a ON pl.id_antrian = a.id_antrian
                            JOIN pasienn ps ON a.id_pasien = ps.id_pasien
                            JOIN daftarobat ao ON pl.resep_obat = ao.id
                            ORDER BY pl.created_at DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data pelayanan: " + ex.Message);
            }


        }

        private void PengelolaanObatPage_Load(object sender, EventArgs e)
        {
            LoadDataPelayanann();
            LoadJenisObat();
            LoadNamaObat();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtScanQR.Text))
                {
                    MessageBox.Show("Silakan scan QR Code terlebih dahulu!");
                    return;
                }

                // Ambil data dari form
                MessageBox.Show("Hasil QR: " + txtScanQR.Text);
                string[] data = txtScanQR.Text.Trim().Split('|');
                if (data.Length < 1)
                {
                    MessageBox.Show("Format QR Code tidak sesuai!");
                    return;
                }

                string idPart = data[0].Replace("ID:", "");
                int idObat = int.Parse(idPart);
                int jumlahKeluar = Convert.ToInt32(numericUpDown1.Value);

                if (jumlahKeluar <= 0)
                {
                    MessageBox.Show("Jumlah pengambilan harus lebih dari 0!");
                    return;
                }

                conn.Open();

               
                string cekStok = "SELECT stok FROM daftarobat WHERE id = @id";
                MySqlCommand cmdCek = new MySqlCommand(cekStok, conn);
                cmdCek.Parameters.AddWithValue("@id", idObat);

                object result = cmdCek.ExecuteScalar();
                if (result == null)
                {
                    MessageBox.Show("Obat tidak ditemukan!");
                    conn.Close();
                    return;
                }

                int stokSekarang = Convert.ToInt32(result);

                if (stokSekarang < jumlahKeluar)
                {
                    MessageBox.Show($"Stok tidak cukup! Sisa stok hanya {stokSekarang}");
                    conn.Close();
                    return;
                }

               
                int stokBaru = stokSekarang - jumlahKeluar;
                string updateStok = "UPDATE daftarobat SET stok = @stokBaru WHERE id = @id";
                MySqlCommand cmdUpdate = new MySqlCommand(updateStok, conn);
                cmdUpdate.Parameters.AddWithValue("@stokBaru", stokBaru);
                cmdUpdate.Parameters.AddWithValue("@id", idObat);
                cmdUpdate.ExecuteNonQuery();

             
                string insert = "INSERT INTO pengambilan_obat (id_obat, jumlah, tanggal) VALUES (@id, @jumlah, NOW())";
                MySqlCommand cmdInsert = new MySqlCommand(insert, conn);
                cmdInsert.Parameters.AddWithValue("@id", idObat);
                cmdInsert.Parameters.AddWithValue("@jumlah", jumlahKeluar);
                cmdInsert.ExecuteNonQuery();

                MessageBox.Show("Data berhasil disimpan dan stok diperbarui!");

                conn.Close();

                // Reset form
                txtScanQR.Clear();
                numericUpDown1.Value = 0;
                comboBox1.Text = "";
                comboBox2.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

        }

        private void LoadJenisObat()
        {
            string query = "SELECT DISTINCT jenis_obat FROM daftarobat";
            MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "jenis_obat";
            comboBox1.ValueMember = "jenis_obat";
            comboBox1.SelectedIndex = -1;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void LoadNamaObat()
        {
            string query = "SELECT id, nama_obat FROM daftarobat ORDER BY nama_obat ASC";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "nama_obat";
                comboBox2.ValueMember = "nama_obat";
            }
        }

        private void txtScanQR_TextChanged(object sender, EventArgs e)
        {
            if (txtScanQR.Text.Length > 0)
            {
                try
                {
                    // Pisahkan hasil scan QR
                    string[] data = txtScanQR.Text.Trim().Split('|');

                    if (data.Length < 1)
                    {
                        MessageBox.Show("Format QR Code tidak sesuai.");
                        return;
                    }

                    string idObat = data[0]; // ambil ID dari QR
                    string query = "SELECT nama_obat, jenis_obat, stok, expired FROM daftarobat WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idObat);
                        conn.Open();

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Tampilkan hasil ke form
                                comboBox1.Text = dr["jenis_obat"].ToString();
                                comboBox2.Text = dr["nama_obat"].ToString();
                                numericUpDown1.Text = dr["stok"].ToString();

                                MessageBox.Show("Obat ditemukan dan ditampilkan.");
                            }
                            else
                            {
                                MessageBox.Show("QR Code tidak ditemukan dalam database!");
                            }
                        }

                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message);
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                }
            }
        }
    }    
}
