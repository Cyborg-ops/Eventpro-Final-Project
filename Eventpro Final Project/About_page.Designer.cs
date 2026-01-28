namespace FinalProject_Ver._1._02
{
    partial class About_page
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(About_page));
            pagename = new Label();
            WaterMark = new Label();
            label1 = new Label();
            TASKTRACKERBTN = new Button();
            COUNTERBTN = new Button();
            CALCULATORBTN = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // pagename
            // 
            pagename.AutoSize = true;
            pagename.BackColor = Color.Transparent;
            pagename.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            pagename.ForeColor = Color.AliceBlue;
            pagename.Location = new Point(93, 105);
            pagename.Name = "pagename";
            pagename.Size = new Size(459, 53);
            pagename.TabIndex = 1;
            pagename.Text = "DASHWORKS LITE";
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
            WaterMark.TabIndex = 7;
            WaterMark.Text = "DashWorks Lite";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(122, 212);
            label1.Name = "label1";
            label1.Size = new Size(388, 22);
            label1.TabIndex = 8;
            label1.Text = "FINAL PROJECT : EVENTPRO LEC / LAB";
            // 
            // TASKTRACKERBTN
            // 
            TASKTRACKERBTN.BackColor = Color.LightSlateGray;
            TASKTRACKERBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TASKTRACKERBTN.ForeColor = SystemColors.ButtonHighlight;
            TASKTRACKERBTN.Location = new Point(112, 323);
            TASKTRACKERBTN.Margin = new Padding(3, 4, 3, 4);
            TASKTRACKERBTN.Name = "TASKTRACKERBTN";
            TASKTRACKERBTN.Size = new Size(398, 59);
            TASKTRACKERBTN.TabIndex = 14;
            TASKTRACKERBTN.Text = "JOHN USON";
            TASKTRACKERBTN.UseVisualStyleBackColor = false;
            // 
            // COUNTERBTN
            // 
            COUNTERBTN.BackColor = Color.LightSteelBlue;
            COUNTERBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            COUNTERBTN.ForeColor = SystemColors.ButtonHighlight;
            COUNTERBTN.Location = new Point(112, 412);
            COUNTERBTN.Margin = new Padding(3, 4, 3, 4);
            COUNTERBTN.Name = "COUNTERBTN";
            COUNTERBTN.Size = new Size(398, 59);
            COUNTERBTN.TabIndex = 13;
            COUNTERBTN.Text = "MARK CYRUSS SANCHEZ";
            COUNTERBTN.UseVisualStyleBackColor = false;
            // 
            // CALCULATORBTN
            // 
            CALCULATORBTN.BackColor = Color.LightBlue;
            CALCULATORBTN.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CALCULATORBTN.ForeColor = SystemColors.ControlDarkDark;
            CALCULATORBTN.Location = new Point(112, 491);
            CALCULATORBTN.Margin = new Padding(3, 4, 3, 4);
            CALCULATORBTN.Name = "CALCULATORBTN";
            CALCULATORBTN.Size = new Size(398, 59);
            CALCULATORBTN.TabIndex = 12;
            CALCULATORBTN.Text = "JOHN MARK SAUSE";
            CALCULATORBTN.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(250, 274);
            label2.Name = "label2";
            label2.Size = new Size(148, 22);
            label2.TabIndex = 15;
            label2.Text = "CREATED BY :";
            // 
            // About_page
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Eventpro_Final_Project.Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(615, 734);
            Controls.Add(label2);
            Controls.Add(TASKTRACKERBTN);
            Controls.Add(COUNTERBTN);
            Controls.Add(CALCULATORBTN);
            Controls.Add(label1);
            Controls.Add(WaterMark);
            Controls.Add(pagename);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "About_page";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ABOUT";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label pagename;
        private System.Windows.Forms.Label WaterMark;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button TASKTRACKERBTN;
        private System.Windows.Forms.Button COUNTERBTN;
        private System.Windows.Forms.Button CALCULATORBTN;
        private System.Windows.Forms.Label label2;
    }
}