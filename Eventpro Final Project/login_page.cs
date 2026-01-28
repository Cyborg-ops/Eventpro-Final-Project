using Eventpro_Final_Project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject_Ver._1._02
{
    public partial class Login_page : Form
    {
        public Login_page()
        {
            InitializeComponent();
        }

        private void Login_btn_Click(object sender, EventArgs e)
        {
            string user = textBox_user.Text;
            string pass = textBox_password.Text;

            //default

            if (user == "Admin" && pass == "pass1234")
            {
                menu_page menu = new menu_page();
                menu.StartPosition = FormStartPosition.Manual;
                menu.Location = this.Location;
                menu.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Password or Username is incorrect...");
            }
        }

        private void username_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login_page login = new Login_page();
            login.StartPosition = FormStartPosition.Manual;
            login.Location = this.Location;   // keep window in same place
            login.Show();

            userregistration_page user = new userregistration_page();
            user.StartPosition = FormStartPosition.Manual;
            user.Location = this.Location;
            user.Show();
            this.Hide();
        }
    }
}
