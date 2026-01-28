using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Eventpro_Final_Project
{
    public partial class userregistration_page : Form
    {
        public userregistration_page()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPass.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string gender = cmbGender.Text;
            int age = (int)nmrAge.Value;

            if (name == null || name == "")
            {
                MessageBox.Show("Name Field is required");
            }

            if (email == null || email == "")
            {
                MessageBox.Show("Email Field is required");
            }

            if (password == null || password == "")
            {
                MessageBox.Show("Password Field is required");
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least with 6 symbols");
            }

            if (confirmPassword == null || confirmPassword == "")
            {
                MessageBox.Show("confirmPassword Field is required");
            }

            if (confirmPassword != password)
            {
                MessageBox.Show("Password does not match");
            }

            if (gender == null || gender == "")
            {
                MessageBox.Show("Gender Field is required");
            }

            MessageBox.Show("User Has been registered successfully");
        }
    }
}
