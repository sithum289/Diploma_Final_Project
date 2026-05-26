using System;
using System.Windows;
using MySql.Data.MySqlClient;

namespace Final
{
    public partial class Login : Window
    {
        string connectionString = "server=localhost;user id=root;password=;database=ajithstores";

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(username) 
                || string.IsNullOrEmpty(password))
            {
                lblStatus.Content = "Please enter username and password.";
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM employees WHERE username=@username AND password=@password";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login successful! Welcome " + username);
                        MenuPage menupage = new MenuPage();
                        this.Close();
                        menupage.Show();
                    }
                    else
                    {
                        lblStatus.Content = "Invalid username or password.";
                    }

                }
            }
            catch (Exception ex)
            {
                lblStatus.Content = "Error: " + ex.Message;

            }
        }

        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            txtPasswordVisible.Text = txtPassword.Password;
            txtPassword.Visibility = Visibility.Collapsed;
            txtPasswordVisible.Visibility = Visibility.Visible;
        }

        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            txtPassword.Password = txtPasswordVisible.Text;
            txtPasswordVisible.Visibility = Visibility.Collapsed;
            txtPassword.Visibility = Visibility.Visible;
        }

    }
}
