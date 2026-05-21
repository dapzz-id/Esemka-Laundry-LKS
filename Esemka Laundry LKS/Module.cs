using System;
using BCrypt.Net;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Esemka_Laundry_LKS
{
    public static class Module
    {
        public static string connectionString = @"Data Source=Dapzzz\SQLEXPRESS;Initial Catalog=esemka_laundry;Integrated Security=True;Encrypt=False;Integrated Security=True";

        public static void login_errors(System.Windows.Forms.TextBox textBox)
        {
            MessageBox.Show("Email atau password salah");
            textBox.ResetText();
        }

        public static bool verify_password(String password, String hash_password)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash_password);
        }
    }
}
