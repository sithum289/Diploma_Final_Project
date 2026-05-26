using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;

namespace Final
{
    public partial class Billing : Window
    {
        public Billing()
        {
            InitializeComponent();
        }

        private void btn_add_Click(object sender, RoutedEventArgs e)
        {
           string name = lbliname.Content.ToString();
            string qua = txtqua.Text;
            string id = txtid.Text;
            string price = txtprice.Text;
            double prices = double.Parse(txtprice.Text);
            int quantity = int.Parse(txtqua.Text);

            double total = prices * quantity;

            lbltot.Content = total.ToString();


            if (!int.TryParse(txtqua.Text, out int quas) ||
             !float.TryParse(txtprice.Text, out float unitprice) ||
            !int.TryParse(txtpaid.Text, out int amount))
            {
                MessageBox.Show("please valid type");
                return;
            }


            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(id) ||
                string.IsNullOrEmpty(qua) ||
                string.IsNullOrEmpty(price))
            {
                MessageBox.Show("please fill all fields");
                return;
            }
            else
            {

                string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
                try
                {
                    using (MySqlConnection con = new MySqlConnection(connectionstring))
                    {
                        con.Open();
                        string query = "INSERT INTO  bill (id,name,quantity,price,total) VALUES (@id,@name,@quantity,@price,@total)";
                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@quantity", qua);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.ExecuteNonQuery();
                            loadData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex);
                }
            }
        }
            public void loadData()
        {
            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string query = "SELECT * FROM bill";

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

        private void btn_done_Click(object sender, RoutedEventArgs e)
        {
            string paids = txtpaid.Text;
            DateTime date = DateTime.Now;
            double paid = double.Parse(txtpaid.Text);
            string name = lbliname.Content.ToString();
            string qua = txtqua.Text;
            string id = txtid.Text;
            string price = txtprice.Text;
            double prices = double.Parse(txtprice.Text);
            int quantity = int.Parse(txtqua.Text);

            double total = prices * quantity;
            double balance = paid - total;
            lblbalance.Content = balance.ToString();

            lbltot.Content = total.ToString();


            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(id) ||
                string.IsNullOrEmpty(qua) ||
                string.IsNullOrEmpty(price) ||
                string.IsNullOrEmpty(paids))
            {
                MessageBox.Show("please fill all fields");
                return;
            }

            if (!int.TryParse(txtqua.Text, out int quas) ||
               !float.TryParse(txtprice.Text, out float unitprice) ||
              !float.TryParse(txtpaid.Text, out float amount))
            {
                MessageBox.Show("please valid type");
                return;
            }

            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string query = "INSERT INTO  bill (id,name,quantity,price,total,paid,balance) VALUES (@id,@name,@quantity,@price,@total,@paid,@balance)";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@quantity", qua);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@paid", paid);
                        cmd.Parameters.AddWithValue("@balance", balance);
                        cmd.ExecuteNonQuery();
                        loadData();
                    }
                    string selectQuery = "SELECT quantity FROM stokein WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(selectQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        object result = cmd.ExecuteScalar();

                        int existingquantity = Convert.ToInt32(result);
                        int newquantity = existingquantity - quas;

                        string uqery = "UPDATE stokein SET quantity = @quantity WHERE id = @id";
                        using (MySqlCommand updatecmd = new MySqlCommand(uqery, con))
                        {
                            updatecmd.Parameters.AddWithValue("@quantity", newquantity);
                            updatecmd.Parameters.AddWithValue("@id", id);

                            updatecmd.ExecuteNonQuery();

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);

            }
        }

        private void btn_back_Click(object sender, RoutedEventArgs e)
        {
            MenuPage menuPage   = new MenuPage();
            this.Close();
            menuPage.Show();
        }

        private void txtid_TextChanged(object sender, TextChangedEventArgs e)
        {
            string connectionString = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT name FROM items WHERE code = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", txtid.Text.Trim());
                        using (MySqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                lbliname.Content = rd["name"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Item not found");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void txtid_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            string connectionString = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT name FROM items WHERE code = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", txtid.Text.Trim());
                        using (MySqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                lbliname.Content = rd["name"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Item not found");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
    }


