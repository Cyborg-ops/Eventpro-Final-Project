using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eventpro_Final_Project
{
    public partial class counter_page : Form
    {
        // 1. Private variable to store the counter value (STATE)
        // This is where the application remembers how many times the button was clicked.
        private int clickCount = 0;

        public counter_page()
        {
            InitializeComponent();

            // Set the initial display value to 0 when the form starts.
            // FIX: 'lblCounterDisplay' was replaced with 'label1' to match the control name 
            // most commonly used by the Visual Studio designer for the counter label.
            if (textBox1 != null)
            {
                textBox1.Text = clickCount.ToString();
            }
        }

        // 2. Event handler method for the "Click Me!" button
        private void button1_Click(object sender, EventArgs e)
        {
            // a. Increment the counter value by one
            clickCount++;

            // b. Update the display label with the new, current value
            // FIX: 'lblCounterDisplay' was replaced with 'label1'.
            if (textBox1 != null)
            {
                textBox1.Text = clickCount.ToString();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}