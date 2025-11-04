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
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void loginForm_Load(object sender, EventArgs e)
        {

        }

        private void Username_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username dan Password harus diisi.");
                return;
            }

            string connStr = "server=localhost;user=root;password=;database=puskesmas;Port=3306;";
            using (var conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT username, role FROM userss WHERE username=@u AND password=@p LIMIT 1";
                   
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text); // (nanti bisa kita ganti hash)

                        using (var rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                string uname = rd.GetString("username");
                                string role = rd.GetString("role");

                                if (role == "admin")
                                {
                                    formAdminObat fAdmin = new formAdminObat();
                                    fAdmin.Show();
                                    this.Hide();
                                }

                                else if (role == "petugas")
                                {
                                    DashboardForm dash = new DashboardForm(role, uname);
                                    dash.FormBorderStyle = FormBorderStyle.None;
                                    dash.WindowState = FormWindowState.Maximized;
                                    dash.ShowDialog();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Username atau password salah.");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Koneksi gagal: " + ex.Message);
                }
            }
        }
    }
}

    



