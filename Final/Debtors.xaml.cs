using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using MySql.Data.MySqlClient;

namespace Final
{
    public partial class Debtors : Window
    {
        public Debtors()
        {
            InitializeComponent();
        }

        // Insert button
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string name = txtname.Text;
            string dcode = txtdcode.Text;
            string icode = txticode.Text;
            double price = double.Parse(txtprice.Text);
            int quantity = int.Parse(txtqua.Text);
            DateTime date = DateTime.Now;

            double total = price * quantity;
            double payment = total + total;

            lbltot.Content = total.ToString();

            txtname.Text = "";
            txtdcode.Text = "";
            txticode.Text = "";
            txtprice.Text = null;
            txtqua.Text = null;

            string connectionString = "server=127.0.0.1;port =3306;uid= root;database=stoke;pwd =;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string chquery = "SELECT quantity FROM stokein WHERE id=@id";
                    using (MySqlCommand chcmd = new MySqlCommand(chquery, con))
                    {
                        chcmd.Parameters.AddWithValue("@id", icode);
                        object result = chcmd.ExecuteScalar();
                        int qua = Convert.ToInt32(result);
                        if (qua > 0)
                        {
                            if (qua < quantity)
                            {
                                MessageBox.Show("stock is enough!");
                            }
                            else
                            {
                                int newqua = qua - quantity;
                                string upquery = "UPDATE stokein SET quantity = @quantity WHERE id= @id";
                                using (MySqlCommand upcmd = new MySqlCommand(upquery, con))
                                {
                                    upcmd.Parameters.AddWithValue("@quantity", newqua);
                                    upcmd.Parameters.AddWithValue("@id", icode);
                                    upcmd.ExecuteNonQuery();
                                }

                                string query = "INSERT INTO debtors (name,dcode,icode,price,quantity,total,date) VALUES (@name,@dcode,@icode,@price,@quantity,@total,@date)";
                                using (MySqlCommand cmd = new MySqlCommand(query, con))
                                {
                                    cmd.Parameters.AddWithValue("@name", name);
                                    cmd.Parameters.AddWithValue("@dcode", dcode);
                                    cmd.Parameters.AddWithValue("@icode", icode);
                                    cmd.Parameters.AddWithValue("@price", price);
                                    cmd.Parameters.AddWithValue("@quantity", quantity);
                                    cmd.Parameters.AddWithValue("@total", total);
                                    cmd.Parameters.AddWithValue("@date", date);
                                    cmd.ExecuteNonQuery();
                                    loadData();

                                }


                                string cquery = "SELECT COUNT(*) FROM debt_price WHERE dcode = @dcode";
                                using (MySqlCommand dcmd = new MySqlCommand(cquery, con))
                                {
                                    dcmd.Parameters.AddWithValue("@dcode", dcode);
                                    int count = Convert.ToInt32(dcmd.ExecuteScalar());

                                    if (count > 0)
                                    {
                                        string updateQuery = "UPDATE debt_price SET payment = payment + @payment WHERE dcode = @dcode";
                                        using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, con))
                                        {
                                            updateCmd.Parameters.AddWithValue("@payment", total);
                                            updateCmd.Parameters.AddWithValue("@dcode", dcode);
                                            updateCmd.ExecuteNonQuery();
                                            loadData1();
                                        }

                                    }
                                    else
                                    {
                                        string iquery = "INSERT INTO debt_price(name , dcode , payment) VALUES (@name , @dcode , @payment)";
                                        using (MySqlCommand icmd = new MySqlCommand(iquery, con))
                                        {
                                            icmd.Parameters.AddWithValue("@name", name);
                                            icmd.Parameters.AddWithValue("@payment", total);
                                            icmd.Parameters.AddWithValue("@dcode", dcode);
                                            icmd.ExecuteNonQuery();
                                            loadData1();
                                        }
                                    }
                                }




                                MessageBox.Show("debtor input successfull");

                            }


                        }
                        else
                        {
                            MessageBox.Show("please enter valid item code");
                        }



                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.Message);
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
                    string query = "SELECT * FROM debtors";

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

        public void loadData1()
        {

            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string query = "SELECT * FROM debt_price";

                    {
                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, con);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgrid1.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        // Back button
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
           MenuPage menuPage = new MenuPage();
            this.Hide();
            menuPage.Show();
        }

        // Delete button
        private void btn_debt_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtdebt.Text, out int debt))
            {
                MessageBox.Show("please enter valide input type");
                return;
            }

            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string dquery = "DELETE FROM debt_price WHERE dcode = @dcode";
                    using (MySqlCommand dcmd = new MySqlCommand(dquery, con))
                    {
                        dcmd.Parameters.AddWithValue("@dcode", debt);
                        dcmd.ExecuteNonQuery();
                        loadData1();
                        MessageBox.Show("Debtor delete successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

        // Refresh button
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            loadData();
            loadData1();
        }

        // Example DataGrid event

    
        private void dgrid_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            loadData();
        }

        private void dgrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            loadData1();
        }
        private void btnDone_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtpcode.Text, out int dcode) ||
                !float.TryParse(txtreceive.Text, out float pay))
            {
                MessageBox.Show("please enter valide input type");
                return;
            }


            string connectionstring = "server=127.0.0.1;port=3306;uid=root;database=stoke;pwd=;";
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionstring))
                {
                    con.Open();
                    string updateQuery = "UPDATE debt_price SET payment = payment - @payment WHERE dcode = @dcode";
                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, con))
                    {
                        updateCmd.Parameters.AddWithValue("@payment", pay);
                        updateCmd.Parameters.AddWithValue("@dcode", dcode);
                        updateCmd.ExecuteNonQuery();
                        loadData1();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

    }
}
