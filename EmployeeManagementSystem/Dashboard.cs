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

namespace EmployeeManagementSystem
{
    public partial class Dashboard : UserControl
    {
        SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-P62427O\SQLEXPRESS;Initial Catalog=employee;Integrated Security=True");

        public Dashboard()
        {
            InitializeComponent();

            displayTE();
            displayAE();
            displayIE();

        }
         public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
                
            }
            displayTE();
            displayAE();
            displayIE();
        }
        public void displayTE()
        {
            try
            {
                connect.Open();

                string selectData = "SELECT COUNT(id) FROM employees WHERE delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int count = Convert.ToInt32(reader[0]);
                        dashboard_TE.Text = count.ToString(); 
                    }
                    reader.Close();
                }

            }catch(Exception ex)
            {
                MessageBox.Show("Error: "+ ex, "Error Message" 
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }


        public void displayAE()
        {
            try
            {
                connect.Open();

                string selectData = "SELECT COUNT(id) FROM employees WHERE status = @status"+
                    " AND delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    cmd.Parameters.AddWithValue("@status", "Active");
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int count = Convert.ToInt32(reader[0]);
                        dashboard_AE.Text = count.ToString();
                    }
                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }


        public void displayIE()
        {
            try
            {
                connect.Open();

                string selectData = "SELECT COUNT(id) FROM employees WHERE status = @status" +
                    " AND delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    cmd.Parameters.AddWithValue("@status", "Inactive");
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int count = Convert.ToInt32(reader[0]);
                        dashboard_IE.Text = count.ToString();
                    }
                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dashboard_TE_Click(object sender, EventArgs e)
        {

        }

        private void dashboard_AE_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
