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
    public partial class PendaftaranPage : UserControl
    {
        public PendaftaranPage()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.PendaftaranPage_Load);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            {
                // Ambil data dari textbox
                string nama = TextBox1.Text;
                string alamat = textBox2.Text;
                string nik = textBox3.Text;
                string nohp = textBox4.Text;
                string goldarah = textBox5.Text;
                string jeniskelamin = comboBox1.Text.Trim();
                string tgllahir = dateTimePicker1.Value.ToString("yyyy-MM-dd");

                // Query insert
                string query = "INSERT INTO pasienn (nama, alamat, nik, no_hp, gol_darah, jenis_kelamin, tanggal_lahir) " +
                               "VALUES (@nama, @alamat, @nik, @nohp, @goldarah, @jeniskelamin, @tgllahir)";

                try
                {
                    using (MySqlConnection conn = new MySqlConnection("server=localhost;database=puskesmas;uid=root;pwd=;"))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@nama", nama);
                            cmd.Parameters.AddWithValue("@alamat", alamat);
                            cmd.Parameters.AddWithValue("@nik", nik);
                            cmd.Parameters.AddWithValue("@nohp", nohp);
                            cmd.Parameters.AddWithValue("@goldarah", goldarah);
                            cmd.Parameters.AddWithValue("@jeniskelamin", jeniskelamin);
                            cmd.Parameters.AddWithValue("@tgllahir", tgllahir);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Data pasien berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TextBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void PendaftaranPage_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Laki-laki");
            comboBox1.Items.Add("Perempuan");
        }
    }
}
