using MySql.Data.MySqlClient;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pengelolaan_obat
{
    public partial class formAdminObat : Form
    {
        MySqlConnection conn;

        public formAdminObat()
        {
            InitializeComponent();
            string connStr = "server=localhost;user id=root;password=;database=puskesmas;";
            conn = new MySqlConnection(connStr);
        }

        private void formAdminObat_Load(object sender, EventArgs e)
        {
            LoadDataAdminObat();
        }

        private void LoadDataAdminObat()
        {
            try
            {
                string query = "SELECT * FROM daftarobat";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                string query = "INSERT INTO daftarobat (id, nama_obat, jenis_obat, expired, stok) " +
                               "VALUES (@id, @nama, @jenis, @expired, @stok)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", textBox1.Text.Trim());        // ID Obat
                cmd.Parameters.AddWithValue("@nama", textBox2.Text.Trim());      // Nama Obat
                cmd.Parameters.AddWithValue("@jenis", comboBox1.Text);           // Jenis Obat
                cmd.Parameters.AddWithValue("@expired", dateTimePicker2.Value);  // Expired
                cmd.Parameters.AddWithValue("@stok", numericUpDown1.Value);      // Stok

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data obat berhasil disimpan!");

                LoadDataAdminObat(); // refresh datagridview
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker2.Value = DateTime.Today;
            numericUpDown1.Value = 0;
            textBox1.Focus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            textBox1.Text = row.Cells[0].Value?.ToString();
            textBox2.Text = row.Cells[1].Value?.ToString();
            comboBox1.Text = row.Cells[2].Value?.ToString();

            // parsing tanggal
            DateTime dt;
            if (DateTime.TryParse(row.Cells[3].Value?.ToString(), out dt))
                dateTimePicker2.Value = dt;
            else
                dateTimePicker2.Value = DateTime.Today;

            int stok;
            if (int.TryParse(row.Cells[4].Value?.ToString(), out stok))
                numericUpDown1.Value = stok;
            else
                numericUpDown1.Value = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang akan diupdate.");
                return;
            }

            var selectedRow = dataGridView1.SelectedRows[0];

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Lengkapi ID dan Nama.");
                return;
            }

            selectedRow.Cells[0].Value = textBox1.Text.Trim();
            selectedRow.Cells[1].Value = textBox2.Text.Trim();
            selectedRow.Cells[2].Value = comboBox1.Text;
            selectedRow.Cells[3].Value = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            selectedRow.Cells[4].Value = (int)numericUpDown1.Value;

            MessageBox.Show("Data berhasil diupdate.");


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang akan dihapus.");
                return;
            }

            var r = dataGridView1.SelectedRows[0];
            if (MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(r);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            loginForm login = new loginForm();
            login.Show();

            this.Close();
        }

        private void btnGenerateQR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Masukkan ID Obat terlebih dahulu.");
                return;
            }

            // Data yang ingin dimasukkan ke QR
            string dataQR = $"{textBox1.Text}|{textBox2.Text}|{dateTimePicker2.Value:yyyy-MM-dd}";

            // Buat QR
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(dataQR, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            Bitmap qrImage = qrCode.GetGraphic(20); // 20 = ukuran pixel
            picQRCode.Image = qrImage;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (picQRCode.Image == null)
                {
                    MessageBox.Show("QR Code belum digenerate! Silakan klik Generate QR Code terlebih dahulu.");
                    return;
                }

                // Tentukan lokasi penyimpanan folder (otomatis buat kalau belum ada)
                string folderPath = Path.Combine(Application.StartupPath, "QR_Obat");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Nama file berdasarkan nama obat dan ID
                string fileName = $"QR_{textBox2.Text}_{textBox1.Text}.png";
                string filePath = Path.Combine(folderPath, fileName);

                // Simpan gambar QR
                picQRCode.Image.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

                // Simpan path ke database
                using (MySqlCommand cmd = new MySqlCommand("UPDATE daftarobat SET qr_path = @path WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@path", filePath);
                    cmd.Parameters.AddWithValue("@id", textBox1.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show($"QR Code berhasil disimpan di:\n{filePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menyimpan QR Code: " + ex.Message);
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

        }
    }
}
