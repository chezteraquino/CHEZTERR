using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace stud_login_system_management
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });
            // Optional: no selection by default
            cmbCourse.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;

        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstname.Text.Trim();
            string lastName = txtLastname.Text.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int age;
            // Validate inputs
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty
            (lastName) ||
            string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            // Validate inputs age
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {

            
MessageBox.Show("Please enter a valid age.");
                return;
            }
            //Call connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO students (firstname, lastname, course, section, age) " +
            "VALUES (@firstname, @lastname, @course, @section, @age)";
            // Create the command
MySql.Data.MySqlClient.MySqlCommand cmd =
new MySql.Data.MySqlClient.MySqlCommand(query,
db.Connection);
                // Add parameters
                cmd.Parameters.AddWithValue("@firstname", firstName);
                cmd.Parameters.AddWithValue("@lastname", lastName);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                // Execute the command
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student added successfully!");
                // Clear fields after save
                txtFirstname.Clear();
                txtLastname.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();

                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                // Hide current Login form
                this.Hide();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}

