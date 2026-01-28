namespace WinFormsApp1
{
    partial class calculator_page
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(calculator_page));
            textBox1 = new TextBox();
            btn0 = new Button();
            btn_decimal = new Button();
            btn_equal = new Button();
            btn_add = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn_sub = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn_multi = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn_quo = new Button();
            btn_clear = new Button();
            btn_back = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI Symbol", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(137, 141);
            textBox1.Margin = new Padding(4);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(361, 79);
            textBox1.TabIndex = 0;
            textBox1.Text = "0";
            // 
            // btn0
            // 
            btn0.FlatAppearance.BorderColor = Color.White;
            btn0.FlatAppearance.BorderSize = 5;
            btn0.FlatStyle = FlatStyle.Flat;
            btn0.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn0.ForeColor = SystemColors.ButtonFace;
            btn0.Location = new Point(133, 518);
            btn0.Margin = new Padding(4);
            btn0.Name = "btn0";
            btn0.Size = new Size(85, 80);
            btn0.TabIndex = 1;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Number_Click;
            // 
            // btn_decimal
            // 
            btn_decimal.FlatAppearance.BorderColor = Color.White;
            btn_decimal.FlatAppearance.BorderSize = 5;
            btn_decimal.FlatStyle = FlatStyle.Flat;
            btn_decimal.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_decimal.ForeColor = SystemColors.ButtonFace;
            btn_decimal.Location = new Point(224, 518);
            btn_decimal.Margin = new Padding(4);
            btn_decimal.Name = "btn_decimal";
            btn_decimal.Size = new Size(85, 80);
            btn_decimal.TabIndex = 2;
            btn_decimal.Text = ".";
            btn_decimal.UseVisualStyleBackColor = true;
            btn_decimal.Click += Decimal_Click;
            // 
            // btn_equal
            // 
            btn_equal.FlatAppearance.BorderColor = Color.White;
            btn_equal.FlatAppearance.BorderSize = 5;
            btn_equal.FlatStyle = FlatStyle.Flat;
            btn_equal.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_equal.ForeColor = SystemColors.ButtonFace;
            btn_equal.Location = new Point(317, 518);
            btn_equal.Margin = new Padding(4);
            btn_equal.Name = "btn_equal";
            btn_equal.Size = new Size(85, 80);
            btn_equal.TabIndex = 3;
            btn_equal.Text = "=";
            btn_equal.UseVisualStyleBackColor = true;
            btn_equal.Click += Equal_Click;
            // 
            // btn_add
            // 
            btn_add.FlatAppearance.BorderColor = Color.White;
            btn_add.FlatAppearance.BorderSize = 5;
            btn_add.FlatStyle = FlatStyle.Flat;
            btn_add.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_add.ForeColor = SystemColors.ButtonFace;
            btn_add.Location = new Point(413, 518);
            btn_add.Margin = new Padding(4);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(85, 80);
            btn_add.TabIndex = 4;
            btn_add.Text = "+";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += Operator_Click;
            // 
            // btn1
            // 
            btn1.FlatAppearance.BorderColor = Color.White;
            btn1.FlatAppearance.BorderSize = 5;
            btn1.FlatStyle = FlatStyle.Flat;
            btn1.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn1.ForeColor = SystemColors.ButtonFace;
            btn1.Location = new Point(136, 430);
            btn1.Margin = new Padding(4);
            btn1.Name = "btn1";
            btn1.Size = new Size(85, 80);
            btn1.TabIndex = 5;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Number_Click;
            // 
            // btn2
            // 
            btn2.FlatAppearance.BorderColor = Color.White;
            btn2.FlatAppearance.BorderSize = 5;
            btn2.FlatStyle = FlatStyle.Flat;
            btn2.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn2.ForeColor = SystemColors.ButtonFace;
            btn2.Location = new Point(227, 430);
            btn2.Margin = new Padding(4);
            btn2.Name = "btn2";
            btn2.Size = new Size(85, 80);
            btn2.TabIndex = 6;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Number_Click;
            // 
            // btn3
            // 
            btn3.FlatAppearance.BorderColor = Color.White;
            btn3.FlatAppearance.BorderSize = 5;
            btn3.FlatStyle = FlatStyle.Flat;
            btn3.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn3.ForeColor = SystemColors.ButtonFace;
            btn3.Location = new Point(320, 430);
            btn3.Margin = new Padding(4);
            btn3.Name = "btn3";
            btn3.Size = new Size(85, 80);
            btn3.TabIndex = 7;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Number_Click;
            // 
            // btn_sub
            // 
            btn_sub.FlatAppearance.BorderColor = Color.White;
            btn_sub.FlatAppearance.BorderSize = 5;
            btn_sub.FlatStyle = FlatStyle.Flat;
            btn_sub.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_sub.ForeColor = SystemColors.ButtonFace;
            btn_sub.Location = new Point(413, 430);
            btn_sub.Margin = new Padding(4);
            btn_sub.Name = "btn_sub";
            btn_sub.Size = new Size(85, 80);
            btn_sub.TabIndex = 8;
            btn_sub.Text = "-";
            btn_sub.UseVisualStyleBackColor = true;
            btn_sub.Click += Operator_Click;
            // 
            // btn4
            // 
            btn4.FlatAppearance.BorderColor = Color.White;
            btn4.FlatAppearance.BorderSize = 5;
            btn4.FlatStyle = FlatStyle.Flat;
            btn4.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn4.ForeColor = SystemColors.ButtonFace;
            btn4.Location = new Point(136, 342);
            btn4.Margin = new Padding(4);
            btn4.Name = "btn4";
            btn4.Size = new Size(85, 80);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Number_Click;
            // 
            // btn5
            // 
            btn5.FlatAppearance.BorderColor = Color.White;
            btn5.FlatAppearance.BorderSize = 5;
            btn5.FlatStyle = FlatStyle.Flat;
            btn5.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn5.ForeColor = SystemColors.ButtonFace;
            btn5.Location = new Point(227, 342);
            btn5.Margin = new Padding(4);
            btn5.Name = "btn5";
            btn5.Size = new Size(85, 80);
            btn5.TabIndex = 10;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Number_Click;
            // 
            // btn6
            // 
            btn6.FlatAppearance.BorderColor = Color.White;
            btn6.FlatAppearance.BorderSize = 5;
            btn6.FlatStyle = FlatStyle.Flat;
            btn6.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn6.ForeColor = SystemColors.ButtonFace;
            btn6.Location = new Point(320, 342);
            btn6.Margin = new Padding(4);
            btn6.Name = "btn6";
            btn6.Size = new Size(85, 80);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Number_Click;
            // 
            // btn_multi
            // 
            btn_multi.FlatAppearance.BorderColor = Color.White;
            btn_multi.FlatAppearance.BorderSize = 5;
            btn_multi.FlatStyle = FlatStyle.Flat;
            btn_multi.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_multi.ForeColor = SystemColors.ButtonFace;
            btn_multi.Location = new Point(413, 342);
            btn_multi.Margin = new Padding(4);
            btn_multi.Name = "btn_multi";
            btn_multi.Size = new Size(85, 80);
            btn_multi.TabIndex = 12;
            btn_multi.Text = "x";
            btn_multi.UseVisualStyleBackColor = true;
            btn_multi.Click += Operator_Click;
            // 
            // btn7
            // 
            btn7.FlatAppearance.BorderColor = Color.White;
            btn7.FlatAppearance.BorderSize = 5;
            btn7.FlatStyle = FlatStyle.Flat;
            btn7.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn7.ForeColor = SystemColors.ButtonFace;
            btn7.Location = new Point(136, 254);
            btn7.Margin = new Padding(4);
            btn7.Name = "btn7";
            btn7.Size = new Size(85, 80);
            btn7.TabIndex = 13;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Number_Click;
            // 
            // btn8
            // 
            btn8.FlatAppearance.BorderColor = Color.White;
            btn8.FlatAppearance.BorderSize = 5;
            btn8.FlatStyle = FlatStyle.Flat;
            btn8.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn8.ForeColor = SystemColors.ButtonFace;
            btn8.Location = new Point(227, 254);
            btn8.Margin = new Padding(4);
            btn8.Name = "btn8";
            btn8.Size = new Size(85, 80);
            btn8.TabIndex = 14;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Number_Click;
            // 
            // btn9
            // 
            btn9.FlatAppearance.BorderColor = Color.White;
            btn9.FlatAppearance.BorderSize = 5;
            btn9.FlatStyle = FlatStyle.Flat;
            btn9.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn9.ForeColor = SystemColors.ButtonFace;
            btn9.Location = new Point(320, 254);
            btn9.Margin = new Padding(4);
            btn9.Name = "btn9";
            btn9.Size = new Size(85, 80);
            btn9.TabIndex = 15;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Number_Click;
            // 
            // btn_quo
            // 
            btn_quo.FlatAppearance.BorderColor = Color.White;
            btn_quo.FlatAppearance.BorderSize = 5;
            btn_quo.FlatStyle = FlatStyle.Flat;
            btn_quo.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_quo.ForeColor = SystemColors.ButtonFace;
            btn_quo.Location = new Point(413, 254);
            btn_quo.Margin = new Padding(4);
            btn_quo.Name = "btn_quo";
            btn_quo.Size = new Size(85, 80);
            btn_quo.TabIndex = 16;
            btn_quo.Text = "÷";
            btn_quo.UseVisualStyleBackColor = true;
            btn_quo.Click += Operator_Click;
            // 
            // btn_clear
            // 
            btn_clear.FlatAppearance.BorderColor = Color.White;
            btn_clear.FlatAppearance.BorderSize = 5;
            btn_clear.FlatStyle = FlatStyle.Flat;
            btn_clear.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_clear.ForeColor = SystemColors.ButtonFace;
            btn_clear.Location = new Point(133, 606);
            btn_clear.Margin = new Padding(4);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(85, 80);
            btn_clear.TabIndex = 18;
            btn_clear.Text = "C";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += Clear_Click;
            // 
            // btn_back
            // 
            btn_back.FlatAppearance.BorderColor = Color.White;
            btn_back.FlatAppearance.BorderSize = 5;
            btn_back.FlatStyle = FlatStyle.Flat;
            btn_back.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold);
            btn_back.ForeColor = SystemColors.ButtonFace;
            btn_back.Location = new Point(227, 606);
            btn_back.Margin = new Padding(4);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(85, 80);
            btn_back.TabIndex = 19;
            btn_back.Text = "<";
            btn_back.UseVisualStyleBackColor = true;
            btn_back.Click += Backspace_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(235, 614);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 20;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(107, 20);
            label2.Name = "label2";
            label2.Size = new Size(418, 52);
            label2.TabIndex = 21;
            label2.Text = "CALCULATOR";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // calculator_page
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = Eventpro_Final_Project.Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(615, 734);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_back);
            Controls.Add(btn_clear);
            Controls.Add(btn_quo);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btn_multi);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn_sub);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn_add);
            Controls.Add(btn_equal);
            Controls.Add(btn_decimal);
            Controls.Add(btn0);
            Controls.Add(textBox1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "calculator_page";
            Text = "Calculator";
            Load += Form1_Load;
            Click += Equal_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btn0;
        private Button btn_decimal;
        private Button btn_equal;
        private Button btn_add;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn_sub;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn_multi;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn_quo;
        private Button btn_clear;
        private Button btn_back;
        private Label label1;
        private Label label2;
    }
}
