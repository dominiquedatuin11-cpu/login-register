using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp32
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            //Get username and password from the textboxes, remove extra space
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //Check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please Enter username and Password");
                return;//Stop the login process / program
            }
            //Create datebase connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();//Open Database connection
                //SQL query to count matching username and password
                 string query = "SELECT COUNT(*) FROM user WHERE" + 
                    " username=@username  AND password=@password";

                //Create MYSQL command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("Password", password); 

                //Excute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                
                //Release command resources
                cmd.Dispose();

                if (count == 1)
                {
                    //if 1 record found, login successful
                    MessageBox.Show("Login Successful!");

                    //open Dashboard
                    Dashboard Dashboard = new Dashboard();
                    Dashboard.Show();
                    this.Hide();
                }
                else
                {
                    // No Match Found
                    MessageBox.Show("Invalid Username or Password");
                }

            }
            catch (Exception ex) 
            {
                //showing the error
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();//Close Database Connection
            }
        }
    }
}
