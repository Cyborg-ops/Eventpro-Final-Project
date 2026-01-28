namespace WinFormsApp1
{
    public partial class calculator_page : Form
    {
        public calculator_page()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (textBox1.Text == "0")
                textBox1.Text = btn.Text;
            else
                textBox1.Text += btn.Text;
        }
        private void Decimal_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains('.'))
                textBox1.Text += '.';
        }
        double firstNumber = 0;
        string operation = "";

        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            firstNumber = Convert.ToDouble(textBox1.Text);
            operation = btn.Text;
            textBox1.Text = "0";
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            double secondNumber = Convert.ToDouble(textBox1.Text);
            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "x": result = firstNumber * secondNumber; break;
                case "÷": result = firstNumber / secondNumber; break;
            }

            textBox1.Text = result.ToString();



        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            firstNumber = 0;
            operation = "";
        }

        private void Backspace_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 1)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
            else
            {
                textBox1.Text = "0";
            }
        }
    }
}
