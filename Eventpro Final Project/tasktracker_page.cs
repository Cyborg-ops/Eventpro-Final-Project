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
    public partial class TaskTracker : Form
    {
        public TaskTracker()
        {
            InitializeComponent();
        }

        private void pagename_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ADDING ITEMS TO LIST BOX
            var name = textBox_01.Text;
            listBox1.Items.Add(name);
            textBox_01.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //REMOVING ITEMS TO LIST BOX
            var index = listBox1.SelectedIndex;
            listBox1.Items.RemoveAt(index);
        }
    }
}
