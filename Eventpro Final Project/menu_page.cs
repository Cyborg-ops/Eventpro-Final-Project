using Eventpro_Final_Project;
using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1;

namespace FinalProject_Ver._1._02
{
    public partial class menu_page : Form
    {
        public menu_page()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
        }

        private void ABOUTBTN_Click(object sender, EventArgs e)
        {
            menu_page menu = new menu_page();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;   // keep window in same place
            menu.Show();

            About_page about = new About_page();
            about.StartPosition = FormStartPosition.Manual;
            about.Location = this.Location;  // keep same window position
            about.Show();
            this.Hide();
        }

        private void TASKTRACKERBTN_Click(object sender, EventArgs e)
        {
            menu_page menu = new menu_page();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;   // keep window in same place
            menu.Show();

            TaskTracker task = new TaskTracker();
            task.StartPosition = FormStartPosition.Manual;
            task.Location = this.Location;
            task.Show();
            this.Hide();
        }

        private void CALCULATORBTN_Click(object sender, EventArgs e)
        {
            menu_page menu = new menu_page();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;   // keep window in same place
            menu.Show();

            calculator_page counter = new calculator_page();
            counter.StartPosition = FormStartPosition.Manual;
            counter.Location = this.Location;
            counter.Show();
            this.Hide();
        }

        private void COUNTERBTN_Click(object sender, EventArgs e)
        {
            menu_page menu = new menu_page();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;   // keep window in same place
            menu.Show();

            counter_page counter = new counter_page();
            counter.StartPosition = FormStartPosition.Manual;
            counter.Location = this.Location;
            counter.Show();
            this.Hide();
        }

        private void REALTIMEDASHBOARDBTN_Click(object sender, EventArgs e)
        {
            menu_page menu = new menu_page();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;   // keep window in same place
            menu.Show();

            real_time_dashboard dash = new real_time_dashboard();
            dash.StartPosition = FormStartPosition.Manual;
            dash.Location = this.Location;
            dash.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
