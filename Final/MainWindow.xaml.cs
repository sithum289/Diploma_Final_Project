using System;
using System.Data;
using System.Windows;
using MySql.Data.MySqlClient;

namespace Final
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowOnly(AddStockBorder); // Show Add Stock by default
        }

        private void ShowOnly(UIElement element)
        {
            HomeBorder.Visibility = Visibility.Collapsed;
            AddStockBorder.Visibility = Visibility.Collapsed;
            RemoveStockBorder.Visibility = Visibility.Collapsed;
            ViewStockBorder.Visibility = Visibility.Collapsed;
            StockListBorder.Visibility = Visibility.Collapsed;

            element.Visibility = Visibility.Visible;
        }
        //Controls the top menu bar functions 
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            ShowOnly(HomeBorder);
            MenuPage menuPage = new MenuPage();
            this.Close();
            menuPage.Show();
        }

        private void AddStock_Click(object sender, RoutedEventArgs e)
        {
            ShowOnly(AddStockBorder);
           
        }

        private void RemoveStock_Click(object sender, RoutedEventArgs e)
        {
            ShowOnly(RemoveStockBorder);
        }

        private void ViewStock_Click(object sender, RoutedEventArgs e)
        {
            ShowOnly(ViewStockBorder);
        }

        private void StockList_Click(object sender, RoutedEventArgs e)
        {
            ShowOnly(StockListBorder);
        }
        //Allow the button functions
        private void accept1_Click(object sender, RoutedEventArgs e)
        {
            string id = txtid.Text;
            if (string.IsNullOrEmpty(id) ||
                string.IsNullOrEmpty(txtqua.Text))
            {
                MessageBox.Show("please fill the fields");
                return;
            }

            if (!int.TryParse(txtqua.Text, out int addquantity))
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            string connectionString = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string selectQuery = "SELECT quantity FROM stokein WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(selectQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        object result = cmd.ExecuteScalar();

                        int existingquantity = Convert.ToInt32(result);
                        int newquantity = existingquantity + addquantity;

                        string uqery = "UPDATE stokein SET quantity = @quantity WHERE id = @id";
                        using (MySqlCommand updatecmd = new MySqlCommand(uqery, con))
                        {
                            updatecmd.Parameters.AddWithValue("@quantity", newquantity);
                            updatecmd.Parameters.AddWithValue("@id", id);

                            updatecmd.ExecuteNonQuery();

                            MessageBox.Show("Quantity updated successfully.");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void accept2_Click(object sender, RoutedEventArgs e)
        {
            string id = txtid1.Text;
            if (string.IsNullOrEmpty(id) ||
                string.IsNullOrEmpty(txtqua1.Text))
            {
                MessageBox.Show("please fill the fields");
                return;
            }

            if (!int.TryParse(txtqua1.Text, out int addquantity))
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            string connectionString = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string selectQuery = "SELECT quantity FROM stokein WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(selectQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        object result = cmd.ExecuteScalar();

                        int existingquantity = Convert.ToInt32(result);
                        int newquantity = existingquantity - addquantity;

                        string uqery = "UPDATE stokein SET quantity = @quantity WHERE id = @id";
                        using (MySqlCommand updatecmd = new MySqlCommand(uqery, con))
                        {
                            updatecmd.Parameters.AddWithValue("@quantity", newquantity);
                            updatecmd.Parameters.AddWithValue("@id", id);

                            updatecmd.ExecuteNonQuery();

                            MessageBox.Show("Quantity updated successfully.");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void view_Click(object sender, RoutedEventArgs e)
        {
            string id = txtid2.Text;

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("please fill the fields");
                return;
            }

            string connectionString = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                string query = "SELECT * FROM stokein WHERE id = @id";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        con.Open();
                        MySqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lblname2.Content = reader["itemname"].ToString();
                            lblqua.Content = reader["quantity"].ToString();

                        }
                        else
                        {
                            MessageBox.Show("Item not found.");
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
        }

        private void btn_next_Click(object sender, RoutedEventArgs e)
        {
            Insertitem insertitem = new Insertitem();
            this.Close();
            insertitem.Show();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            loadData();
        }

        public void loadData()
        {

            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string query = "SELECT * FROM stokein";

                    {
                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, con);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgrid.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        private void dgrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            loadData();
        }
    }
}
