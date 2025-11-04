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
    public partial class LaporanPage : UserControl
    {
        MySqlConnection conn;

        public LaporanPage()
        {
            InitializeComponent();
            string connStr = "server=localhost;user id=root;password=;database=puskesmas;";
            conn = new MySqlConnection(connStr);
        }

        private void LaporanPage_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add(" Stok Obat");
            comboBox1.Items.Add(" Pengambilan Obat");
            comboBox1.Items.Add(" Obat Hampir Habis ");
            comboBox1.Items.Add(" Obat Hampir Kedaluwarsa");
            comboBox1.SelectedIndex = 0;

            CekObatHampirKedaluwarsa();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string jenisLaporan = comboBox1.Text;
            if (string.IsNullOrWhiteSpace(jenisLaporan))
            {
                MessageBox.Show("Silakan pilih jenis laporan terlebih dahulu!");
                return;
            }

            try
            {
                conn.Open();
                MessageBox.Show("Koneksi berhasil dibuka!");

                jenisLaporan = jenisLaporan.Trim().ToLower();
                string query = "";

                if (jenisLaporan == "stok obat")
                {
                    query = "SELECT id, nama_obat, jenis_obat, stok, expired FROM daftarobat";
                }
                else if (jenisLaporan == "pengambilan obat")
                {
                    query = @"SELECT p.id_pengambilan, d.nama_obat, p.jumlah, p.tanggal 
                    FROM pengambilan_obat p
                    JOIN daftarobat d ON p.id_obat = d.id
                    ORDER BY p.tanggal DESC";
                }
                else if (jenisLaporan == "obat hampir habis")
                {
                    query = "SELECT id, nama_obat, jenis_obat, stok FROM daftarobat WHERE stok <= 10";
                }
                else if (jenisLaporan == "obat hampir kedaluwarsa")
                {
                    query = "SELECT id, nama_obat, jenis_obat, expired FROM daftarobat WHERE expired >= CURDATE() AND expired <=  DATE_ADD(CURDATE(), INTERVAL 30 DAY) ORDER BY expired ASC";
                }
                else
                {
                    MessageBox.Show("Jenis laporan tidak dikenali: " + comboBox1.Text);
                    return;
                }

                
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                // Panggil fungsi total
                HitungTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void HitungTotal()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string queryTotalMasuk = "SELECT SUM(jumlah) FROM obat_masuk";
                string queryTotalKeluar = "SELECT SUM(jumlah) FROM pengambilan_obat";
                string querySisaStok = "SELECT SUM(stok) FROM daftarobat";
                string queryHampirKadaluwarsa = "SELECT COUNT(*) FROM daftarobat WHERE expired <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)";

                MySqlCommand cmdMasuk = new MySqlCommand(queryTotalMasuk, conn);
                MySqlCommand cmdKeluar = new MySqlCommand(queryTotalKeluar, conn);
                MySqlCommand cmdStok = new MySqlCommand(querySisaStok, conn);
                MySqlCommand cmdKedaluwarsa = new MySqlCommand(queryHampirKadaluwarsa, conn);

                object totalMasuk = cmdMasuk.ExecuteScalar();
                object totalKeluar = cmdKeluar.ExecuteScalar();
                object sisaStok = cmdStok.ExecuteScalar();
                object hampirKadaluwarsa = cmdKedaluwarsa.ExecuteScalar();

                labelTotalMasuk.Text = "Total Masuk : " + (totalMasuk != DBNull.Value ? totalMasuk.ToString() : "0");
                labelTotalKeluar.Text = "Total Keluar : " + (totalKeluar != DBNull.Value ? totalKeluar.ToString() : "0");
                labelSisaStok.Text = "Sisa Stok : " + (sisaStok != DBNull.Value ? sisaStok.ToString() : "0");
                labelHampirKedaluwarsa.Text = "Hampir Kedaluwarsa : " + (hampirKadaluwarsa != DBNull.Value ? hampirKadaluwarsa.ToString() : "0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghitung total: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void CekObatHampirKedaluwarsa()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string query = @"SELECT nama_obat, expired 
                         FROM daftarobat 
                         WHERE expired <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)
                         ORDER BY expired ASC";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                List<string> daftarPeringatan = new List<string>();

                while (reader.Read())
                {
                    string namaObat = reader["nama_obat"].ToString();
                    DateTime expDate = Convert.ToDateTime(reader["expired"]);
                    int sisaHari = (expDate - DateTime.Now).Days;

                    daftarPeringatan.Add($"{namaObat} (kedaluwarsa dalam {sisaHari} hari)");
                }

                reader.Close();

                if (daftarPeringatan.Count > 0)
                {
                    string pesan = "⚠ Obat yang hampir kedaluwarsa:\n\n" + string.Join("\n", daftarPeringatan);
                    MessageBox.Show(pesan, "Peringatan Obat Hampir Kedaluwarsa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memeriksa obat hampir kedaluwarsa: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

    }
}
