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


namespace EmployeeManagementSystem
{
    public partial class RegisterForm : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-P62427O\SQLEXPRESS;Initial Catalog=employee;Integrated Security=True");
        public RegisterForm()
        {
            InitializeComponent();
        }
        //username textbox
        private void signup_username_TextChanged(object sender, EventArgs e)
        {

        }
        //password textbox
        private void signup_password_TextChanged(object sender, EventArgs e)
        {

        }
        //password show checkbox in register
        private void signup_showpass_CheckedChanged(object sender, EventArgs e)
        {
            signup_password.PasswordChar = signup_showpass.Checked ? '\0' : '*';
        }

        private void signup_showpass_Click(object sender, EventArgs e)
        {

        }
        //signup button in register
        private void signup_btn_Click(object sender, EventArgs e)
        {
            //IF TEXTBOXS NOT FILL
            if(signup_username.Text == "" || signup_password.Text == "")
            {
                MessageBox.Show("Plese fill all blanck fields"
                    ,"Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State != ConnectionState.Open)
                    try
                    {
                        connect.Open();
                        // TO CHECK IF THE USER IS EXISTING ALREADY

                        string selectUsername = "SELECT COUNT(id)FROM users WHERE username = @user";

                        using (SqlCommand checkUser = new SqlCommand(selectUsername, connect))
                        {
                            checkUser.Parameters.AddWithValue("@user", signup_username.Text.Trim());
                            int count = (int)checkUser.ExecuteScalar();

                            if (count >= 1)
                            {
                                   MessageBox.Show(signup_username.Text.Trim() + " is already taken"
                                   , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                            else
                            // ENTER DATA TO EMPLOYEE SERVER
                            {

                                DateTime today = DateTime.Today;

                                string insertdata = "INSERT INTO users" +
                                    "(username,password,date_register)" +
                                    "VALUES(@username,@password,@dateReg)";

                                using (SqlCommand cmd = new SqlCommand(insertdata, connect))
                                {
                                    cmd.Parameters.AddWithValue("@username", signup_username.Text.Trim());
                                    cmd.Parameters.AddWithValue("@password", signup_password.Text.Trim());
                                    cmd.Parameters.AddWithValue("@dateReg", today);

                                    cmd.ExecuteNonQuery();

                                    MessageBox.Show("Registered successfully!"
                                        , "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    Form1 loginform = new Form1();
                                    loginform.Show();
                                    this.Hide();

                                }
                            }
                        }


                    }catch(Exception ex)
                    {
                         MessageBox.Show("Error: " + ex
                             ,"Error Message",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
            }
        }
        //sign in butten in register
        private void signup_loginBtn_Click(object sender, EventArgs e)
        {
            Form1 loginform = new Form1();
            loginform.Show();
            this.Hide();
        }

        private void signup_username_Click(object sender, EventArgs e)
        {

        }

        private void signup_password_Click(object sender, EventArgs e)
        {

        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
