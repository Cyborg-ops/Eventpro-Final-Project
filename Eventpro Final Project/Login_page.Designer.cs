namespace FinalProject_Ver._1._02
{
    partial class Login_page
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login_page));
            pagename = new Label();
            username = new Label();
            password = new Label();
            textBox_user = new TextBox();
            textBox_password = new TextBox();
            Login_btn = new Button();
            WaterMark = new Label();
            bindingSource1 = new BindingSource(components);
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // pagename
            // 
            pagename.AutoSize = true;
            pagename.BackColor = Color.Transparent;
            pagename.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            pagename.ForeColor = Color.AliceBlue;
            pagename.Location = new Point(74, 70);
            pagename.Name = "pagename";
            pagename.Size = new Size(459, 53);
            pagename.TabIndex = 0;
            pagename.Text = "DASHWORKS LITE";
            // 
            // username
            // 
            username.AutoSize = true;
            username.BackColor = Color.Transparent;
            username.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            username.ForeColor = SystemColors.ButtonFace;
            username.Location = new Point(56, 255);
            username.Name = "username";
            username.Size = new Size(130, 25);
            username.TabIndex = 1;
            username.Text = "USERNAME:";
            username.Click += username_Click;
            // 
            // password
            // 
            password.AutoSize = true;
            password.BackColor = Color.Transparent;
            password.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            password.ForeColor = SystemColors.ButtonFace;
            password.Location = new Point(56, 348);
            password.Name = "password";
            password.Size = new Size(136, 25);
            password.TabIndex = 2;
            password.Text = "PASSWORD:";
            // 
            // textBox_user
            // 
            textBox_user.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_user.Location = new Point(224, 246);
            textBox_user.Margin = new Padding(3, 4, 3, 4);
            textBox_user.Name = "textBox_user";
            textBox_user.Size = new Size(309, 38);
            textBox_user.TabIndex = 3;
            // 
            // textBox_password
            // 
            textBox_password.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_password.Location = new Point(224, 348);
            textBox_password.Margin = new Padding(3, 4, 3, 4);
            textBox_password.Name = "textBox_password";
            textBox_password.PasswordChar = '*';
            textBox_password.Size = new Size(309, 38);
            textBox_password.TabIndex = 4;
            // 
            // Login_btn
            // 
            Login_btn.BackColor = Color.Teal;
            Login_btn.Font = new Font("Segoe UI Symbol", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Login_btn.ForeColor = SystemColors.ControlLightLight;
            Login_btn.Location = new Point(397, 469);
            Login_btn.Margin = new Padding(3, 4, 3, 4);
            Login_btn.Name = "Login_btn";
            Login_btn.Size = new Size(136, 52);
            Login_btn.TabIndex = 5;
            Login_btn.Text = "LOG IN";
            Login_btn.UseVisualStyleBackColor = false;
            Login_btn.Click += Login_btn_Click;
            // 
            // WaterMark
            // 
            WaterMark.AutoSize = true;
            WaterMark.BackColor = Color.Transparent;
            WaterMark.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            WaterMark.ForeColor = SystemColors.ButtonFace;
            WaterMark.Location = new Point(14, 697);
            WaterMark.Name = "WaterMark";
            WaterMark.Size = new Size(115, 18);
            WaterMark.TabIndex = 6;
            WaterMark.Text = "DashWorks Lite";
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.Font = new Font("Segoe UI Symbol", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(39, 469);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(312, 52);
            button1.TabIndex = 7;
            button1.Text = "CREATE ACCOUNT";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Login_page
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Eventpro_Final_Project.Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(615, 734);
            Controls.Add(button1);
            Controls.Add(WaterMark);
            Controls.Add(Login_btn);
            Controls.Add(textBox_password);
            Controls.Add(textBox_user);
            Controls.Add(password);
            Controls.Add(username);
            Controls.Add(pagename);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Login_page";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DashWorks Lite";
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label pagename;
        private System.Windows.Forms.Label username;
        private System.Windows.Forms.Label password;
        private System.Windows.Forms.TextBox textBox_user;
        private System.Windows.Forms.TextBox textBox_password;
        private System.Windows.Forms.Button Login_btn;
        private System.Windows.Forms.Label WaterMark;
        private System.Windows.Forms.BindingSource bindingSource1;
        private Button button1;
    }
}

