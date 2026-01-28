namespace Eventpro_Final_Project
{
    partial class userregistration_page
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(userregistration_page));
            label1 = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            label2 = new Label();
            txtPass = new TextBox();
            label3 = new Label();
            txtConfirmPassword = new TextBox();
            label4 = new Label();
            cmbGender = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            nmrAge = new NumericUpDown();
            button1 = new Button();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)nmrAge).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Underline);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(191, 136);
            label1.Name = "label1";
            label1.Size = new Size(112, 38);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(304, 138);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(255, 36);
            txtName.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(304, 205);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(255, 36);
            txtEmail.TabIndex = 3;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Underline);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(191, 203);
            label2.Name = "label2";
            label2.Size = new Size(130, 38);
            label2.TabIndex = 2;
            label2.Text = "Email:";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(304, 278);
            txtPass.Multiline = true;
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(255, 36);
            txtPass.TabIndex = 5;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Underline);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(129, 276);
            label3.Name = "label3";
            label3.Size = new Size(174, 38);
            label3.TabIndex = 4;
            label3.Text = "Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(304, 355);
            txtConfirmPassword.Multiline = true;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(255, 36);
            txtConfirmPassword.TabIndex = 7;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Underline);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(11, 353);
            label4.Name = "label4";
            label4.Size = new Size(292, 38);
            label4.TabIndex = 6;
            label4.Text = "Confirm Password:";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(304, 454);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(133, 29);
            cmbGender.TabIndex = 8;
            // 
            // label5
            // 
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Underline);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(159, 441);
            label5.Name = "label5";
            label5.Size = new Size(130, 38);
            label5.TabIndex = 9;
            label5.Text = "Gender:";
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Underline);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(209, 522);
            label6.Name = "label6";
            label6.Size = new Size(112, 38);
            label6.TabIndex = 10;
            label6.Text = "Age:";
            // 
            // nmrAge
            // 
            nmrAge.Location = new Point(304, 536);
            nmrAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nmrAge.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmrAge.Name = "nmrAge";
            nmrAge.Size = new Size(133, 29);
            nmrAge.TabIndex = 11;
            nmrAge.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.Font = new Font("Segoe UI Symbol", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(196, 640);
            button1.Name = "button1";
            button1.Size = new Size(201, 55);
            button1.TabIndex = 12;
            button1.Text = "REGISTER";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(82, 24);
            label7.Name = "label7";
            label7.Size = new Size(477, 67);
            label7.TabIndex = 13;
            label7.Text = "Registration Form";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // userregistration_page
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(615, 734);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(nmrAge);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cmbGender);
            Controls.Add(txtConfirmPassword);
            Controls.Add(label4);
            Controls.Add(txtPass);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "userregistration_page";
            Text = "userregistration_page";
            ((System.ComponentModel.ISupportInitialize)nmrAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private TextBox txtEmail;
        private Label label2;
        private TextBox txtPass;
        private Label label3;
        private TextBox txtConfirmPassword;
        private Label label4;
        private ComboBox cmbGender;
        private Label label5;
        private Label label6;
        private NumericUpDown nmrAge;
        private Button button1;
        private Label label7;
    }
}