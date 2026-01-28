namespace FinalProject_Ver._1._02
{
    partial class TaskTracker
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TaskTracker));
            pagename = new Label();
            WaterMark = new Label();
            textBox_01 = new TextBox();
            listBox1 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // pagename
            // 
            pagename.BackColor = Color.Transparent;
            pagename.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            pagename.ForeColor = Color.AliceBlue;
            pagename.Location = new Point(100, 35);
            pagename.Name = "pagename";
            pagename.Size = new Size(390, 89);
            pagename.TabIndex = 8;
            pagename.Text = "TASK TRACKER";
            pagename.TextAlign = ContentAlignment.TopCenter;
            pagename.Click += pagename_Click;
            // 
            // WaterMark
            // 
            WaterMark.AutoSize = true;
            WaterMark.BackColor = Color.Transparent;
            WaterMark.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            WaterMark.ForeColor = SystemColors.ButtonFace;
            WaterMark.Location = new Point(14, 696);
            WaterMark.Name = "WaterMark";
            WaterMark.Size = new Size(115, 18);
            WaterMark.TabIndex = 9;
            WaterMark.Text = "DashWorks Lite";
            // 
            // textBox_01
            // 
            textBox_01.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox_01.Location = new Point(37, 142);
            textBox_01.Margin = new Padding(3, 4, 3, 4);
            textBox_01.Multiline = true;
            textBox_01.Name = "textBox_01";
            textBox_01.Size = new Size(292, 53);
            textBox_01.TabIndex = 10;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Impact", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 34;
            listBox1.Location = new Point(37, 230);
            listBox1.Margin = new Padding(3, 4, 3, 4);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(548, 378);
            listBox1.TabIndex = 11;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkRed;
            button1.FlatAppearance.BorderSize = 5;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(335, 142);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(99, 53);
            button1.TabIndex = 12;
            button1.Text = "ADD";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSlateGray;
            button2.FlatAppearance.BorderSize = 5;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(440, 143);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(145, 52);
            button2.TabIndex = 13;
            button2.Text = "REMOVE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // TaskTracker
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Eventpro_Final_Project.Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(616, 731);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Controls.Add(textBox_01);
            Controls.Add(WaterMark);
            Controls.Add(pagename);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "TaskTracker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TaskTracker";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label pagename;
        private System.Windows.Forms.Label WaterMark;
        private System.Windows.Forms.TextBox textBox_01;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}