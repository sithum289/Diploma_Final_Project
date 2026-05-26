using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using MySql.Data.MySqlClient;

namespace Final
{
    public partial class Insertitem : Window
    {
        public Insertitem()
        {
            InitializeComponent();

           
        }
            

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Close();
            mainWindow.Show();
        }

        private void dgrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgrid.SelectedItem is Item it)
            {
                txtname.Text = it.Name;
                txtcode.Text = it.Code;
                txtcategory.Text = it.Category;
                txtqua.Text = it.Quantity.ToString();
                txtuprice.Text = it.UnitPrice.ToString();
            }
            loadData();
        }

        private void Button_Click(object sender, object e)
        {
            if (string.IsNullOrWhiteSpace(txtname.Text))
            {
                MessageBox.Show("Please enter an item name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtqua.Text, out int qty))
            {
                MessageBox.Show("Quantity must be a whole number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(txtuprice.Text, out double price))
            {
                MessageBox.Show("Unit price must be a number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newItem = new Item
            {
                Name = txtname.Text.Trim(),
                Code = txtcode.Text.Trim(),
                Category = txtcategory.Text.Trim(),
                Quantity = qty,
                UnitPrice = price
            };

            if (dgrid.ItemsSource is List<Item> list)
            {
                list.Add(newItem);
                dgrid.Items.Refresh();
            }
            else
            {
                dgrid.ItemsSource = new List<Item> { newItem };
            }


            string name = txtname.Text;
            string code = txtcode.Text;
            string qua = txtqua.Text;
            DateTime date = DateTime.Now;
            string category = txtcategory.Text;
            string uprice = txtuprice.Text;

            if (string.IsNullOrWhiteSpace(name) ||
              string.IsNullOrWhiteSpace(code) ||
              string.IsNullOrWhiteSpace(qua) ||
              string.IsNullOrWhiteSpace(uprice) ||
              string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }


            if (!int.TryParse(txtqua.Text, out int quantity) ||
               !float.TryParse(txtuprice.Text, out float Unitprice))
            {
                MessageBox.Show("please valid type");
                return;
            }


            string connectionString = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {

                    con.Open();

                    string Query = "SELECT COUNT(*) FROM items WHERE code = @code";
                    using (MySqlCommand checkCmd = new MySqlCommand(Query, con))
                    {
                        checkCmd.Parameters.AddWithValue("@code", code);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("code already exists.");
                        }
                        else
                        {
                            string query = "INSERT INTO  items (name,code,category,qua,uprice,date) VALUES (@name,@code,@category,@qua,@uprice,@date)";
                            using (MySqlCommand cmd = new MySqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@name", name);
                                cmd.Parameters.AddWithValue("@code", code);
                                cmd.Parameters.AddWithValue("@category", txtcategory.Text);
                                cmd.Parameters.AddWithValue("@qua", (qua));
                                cmd.Parameters.AddWithValue("@uprice", (uprice));
                                cmd.Parameters.AddWithValue("@date", date);
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Item register successfully");
                                loadData();
                            }

                            string squery = "INSERT INTO stokein (id,itemname,quantity) VALUES (@id,@itemname,@quantity)";
                            using (MySqlCommand scmd = new MySqlCommand(squery, con))
                            {
                                scmd.Parameters.AddWithValue("@id", code);
                                scmd.Parameters.AddWithValue("@itemname", name);
                                scmd.Parameters.AddWithValue("@quantity", qua);
                                scmd.ExecuteNonQuery();
                            }
                           

                        }

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }

            txtname.Clear();
            txtcode.Clear();
            txtcategory.Clear();
            txtqua.Clear();
            txtuprice.Clear();
        }
        

        public void loadData()
        {

            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try 
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string query = "SELECT * FROM items";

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

        private void Button_Click_2(object sender, object e)
        {

        }
    }

    public class Item
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }
}
