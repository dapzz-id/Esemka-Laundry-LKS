using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Esemka_Laundry_LKS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String etEmail = textBox1.Text;
            String etPassword = textBox2.Text;

            using (SqlConnection conn = new SqlConnection(Module.connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT password_employee FROM employee WHERE email_employee = @email", conn))
                {
                    cmd.Parameters.AddWithValue("@email", etEmail);
                    object result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        Module.login_errors(textBox2);
                        return;
                    }

                    if (!Module.verify_password(etPassword, result.ToString()))
                    {
                        Module.login_errors(textBox2);
                        return;
                    }

                    new Main_Form().Show();
                    this.Hide();
                }

                conn.Close();
            }
        }
    }
}
