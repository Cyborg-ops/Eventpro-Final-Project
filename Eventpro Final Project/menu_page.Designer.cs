namespace FinalProject_Ver._1._02
{
    partial class menu_page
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(menu_page));
            WaterMark = new Label();
            CALCULATORBTN = new Button();
            COUNTERBTN = new Button();
            TASKTRACKERBTN = new Button();
            REALTIMEDASHBOARDBTN = new Button();
            ABOUTBTN = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // WaterMark
            // 
            WaterMark.AutoSize = true;
            WaterMark.BackColor = Color.Transparent;
            WaterMark.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            WaterMark.ForeColor = SystemColors.ButtonFace;
            WaterMark.Location = new Point(14, 698);
            WaterMark.Name = "WaterMark";
            WaterMark.Size = new Size(115, 18);
            WaterMark.TabIndex = 8;
            WaterMark.Text = "DashWorks Lite";
            // 
            // CALCULATORBTN
            // 
            CALCULATORBTN.BackColor = Color.LightBlue;
            CALCULATORBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CALCULATORBTN.Location = new Point(94, 213);
            CALCULATORBTN.Margin = new Padding(3, 4, 3, 4);
            CALCULATORBTN.Name = "CALCULATORBTN";
            CALCULATORBTN.Size = new Size(398, 59);
            CALCULATORBTN.TabIndex = 9;
            CALCULATORBTN.Text = "CALCULATOR";
            CALCULATORBTN.UseVisualStyleBackColor = false;
            CALCULATORBTN.Click += CALCULATORBTN_Click;
            // 
            // COUNTERBTN
            // 
            COUNTERBTN.BackColor = Color.LightSteelBlue;
            COUNTERBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            COUNTERBTN.Location = new Point(94, 290);
            COUNTERBTN.Margin = new Padding(3, 4, 3, 4);
            COUNTERBTN.Name = "COUNTERBTN";
            COUNTERBTN.Size = new Size(398, 59);
            COUNTERBTN.TabIndex = 10;
            COUNTERBTN.Text = "COUNTER";
            COUNTERBTN.UseVisualStyleBackColor = false;
            COUNTERBTN.Click += COUNTERBTN_Click;
            // 
            // TASKTRACKERBTN
            // 
            TASKTRACKERBTN.BackColor = Color.LightSlateGray;
            TASKTRACKERBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TASKTRACKERBTN.Location = new Point(94, 366);
            TASKTRACKERBTN.Margin = new Padding(3, 4, 3, 4);
            TASKTRACKERBTN.Name = "TASKTRACKERBTN";
            TASKTRACKERBTN.Size = new Size(398, 59);
            TASKTRACKERBTN.TabIndex = 11;
            TASKTRACKERBTN.Text = "TASK TRACKER";
            TASKTRACKERBTN.UseVisualStyleBackColor = false;
            TASKTRACKERBTN.Click += TASKTRACKERBTN_Click;
            // 
            // REALTIMEDASHBOARDBTN
            // 
            REALTIMEDASHBOARDBTN.BackColor = Color.Gray;
            REALTIMEDASHBOARDBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            REALTIMEDASHBOARDBTN.Location = new Point(94, 442);
            REALTIMEDASHBOARDBTN.Margin = new Padding(3, 4, 3, 4);
            REALTIMEDASHBOARDBTN.Name = "REALTIMEDASHBOARDBTN";
            REALTIMEDASHBOARDBTN.Size = new Size(398, 59);
            REALTIMEDASHBOARDBTN.TabIndex = 12;
            REALTIMEDASHBOARDBTN.Text = "REALTIME DASHBOARD";
            REALTIMEDASHBOARDBTN.UseVisualStyleBackColor = false;
            REALTIMEDASHBOARDBTN.Click += REALTIMEDASHBOARDBTN_Click;
            // 
            // ABOUTBTN
            // 
            ABOUTBTN.BackColor = Color.Black;
            ABOUTBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ABOUTBTN.Location = new Point(94, 525);
            ABOUTBTN.Margin = new Padding(3, 4, 3, 4);
            ABOUTBTN.Name = "ABOUTBTN";
            ABOUTBTN.Size = new Size(398, 59);
            ABOUTBTN.TabIndex = 13;
            ABOUTBTN.Text = "ABOUT";
            ABOUTBTN.UseVisualStyleBackColor = false;
            ABOUTBTN.Click += ABOUTBTN_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 48F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(56, 36);
            label1.Name = "label1";
            label1.Size = new Size(491, 122);
            label1.TabIndex = 14;
            label1.Text = "WELCOME";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // menu_page
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Eventpro_Final_Project.Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(615, 734);
            Controls.Add(label1);
            Controls.Add(ABOUTBTN);
            Controls.Add(REALTIMEDASHBOARDBTN);
            Controls.Add(TASKTRACKERBTN);
            Controls.Add(COUNTERBTN);
            Controls.Add(CALCULATORBTN);
            Controls.Add(WaterMark);
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            ForeColor = SystemColors.Control;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "menu_page";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MENU";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label WaterMark;
        private System.Windows.Forms.Button CALCULATORBTN;
        private System.Windows.Forms.Button COUNTERBTN;
        private System.Windows.Forms.Button TASKTRACKERBTN;
        private System.Windows.Forms.Button REALTIMEDASHBOARDBTN;
        private System.Windows.Forms.Button ABOUTBTN;
        private Label label1;
    }
}