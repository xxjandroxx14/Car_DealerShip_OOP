using MySql.Data.MySqlClient; // Required at the top of the file
using System.Windows.Forms;  // For MessageBox

namespace Car_DealerShip_OOP
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }



        private void btnSignUp_Click(object sender, EventArgs e)
        {
            // 1. Define the connection string
            string connectionString = "server=localhost; userid=root; password=root; database=crud_demo_db;";


            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    conn.Open();

                    // Show success message
                    MessageBox.Show("Connected successfully!");


                }
                catch (MySqlException ex)
                {

                    MessageBox.Show("Database connection error: " + ex.Message);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("An unexpected error occurred: " + ex.Message);
                }


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO `crud_demo_db`.`students_tbl` (`name`, `age`, `email`) VALUES (@name, @age, @email);";

            // 2. Use 'using' statements for guaranteed disposal of connection and command
            try
            {
                // Connection string defined directly within the MySqlConnection object
                using (MySqlConnection conn = new MySqlConnection("server=localhost; userid=root; password=root; database=crud_demo_db;"))
                {
                    conn.Open();

                    // Create and execute the command
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // 3. Add parameters to prevent SQL injection (Best Practice!)
                        cmd.Parameters.AddWithValue("@pasword", TextPassword.Text);


                        cmd.Parameters.AddWithValue("@email", TextBoxEmail.Text);

                        // ExecuteNonQuery returns the number of rows affected
                        cmd.ExecuteNonQuery();

                        // 4. Success handling and clearing UI
                        MessageBox.Show("Record Inserted Successfully");

                       
                        TextBoxEmail.Clear();
                        TextBoxPassword.Clear();
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Handle database-specific errors (e.g., duplicate entry, wrong data type)
                MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Handle general errors (e.g., trying to parse non-numeric text in TextBoxAge)
                MessageBox.Show("An application error occurred: " + ex.Message);
            }
        }


    }
    }
}