using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.Remoting.Contexts;

namespace EmployeeManagementSystem
{
    public partial class Form1 : Form
    {
        //DATABASE CONNECTION 

        SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-P62427O\SQLEXPRESS;Initial Catalog=employee;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }


        //EXIT BUTTON
        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void login_password_TextChanged(object sender, EventArgs e)
        {

        }

        // SHOW PASSWORD CHECKBOX
        private void login_showpass_CheckedChanged(object sender, EventArgs e)
        {
            login_password.PasswordChar = login_showpass.Checked ? '\0' : '*';
        }

        // LOGIN BUTTON
        private void login_btn_Click(object sender, EventArgs e)
        {   //IF TEXTBOX NOT FILL GET ERROE MESSAGE
            if(login_username.Text == "" ||  login_password.Text == "")
            {
                   MessageBox.Show("Plese fill all blanck fields"
                    ,"Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {  //IF TEXTBOX FILL THEN CHECK DATA
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    { 
                        connect.Open();
                        
                        string selectData = "SELECT * FROM users WHERE username = @username " +
                            "AND password = @password";

                        using(SqlCommand cmd = new SqlCommand(selectData,connect)) 
                        {
                            cmd.Parameters.AddWithValue("@username", login_username.Text.Trim());
                            cmd.Parameters.AddWithValue("@password", login_password.Text.Trim());
                            
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if(table.Rows.Count >= 1) 
                            {
                                MessageBox.Show("login successfully!"
                                       , "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                                MainForm mForm = new MainForm();
                                mForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Incorrect Username/Password"
                                       , "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex
                            , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
                
            }
            
        }

        private void login_signupBtn_Click(object sender, EventArgs e)
        {
            RegisterForm regform = new RegisterForm();
            regform.Show();
            this.Hide();
        }

        private void login_showpass_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void login_username_Click(object sender, EventArgs e)
        {

        }

        private void login_password_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
