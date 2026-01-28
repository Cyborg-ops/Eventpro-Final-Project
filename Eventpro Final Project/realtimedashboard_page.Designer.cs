namespace Eventpro_Final_Project
{
    partial class real_time_dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(real_time_dashboard));
            timer1 = new System.Windows.Forms.Timer(components);
            lblCounter = new Label();
            lblValue = new Label();
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // lblCounter
            // 
            lblCounter.AutoSize = true;
            lblCounter.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCounter.Location = new Point(30, 20);
            lblCounter.Name = "lblCounter";
            lblCounter.Size = new Size(241, 28);
            lblCounter.TabIndex = 0;
            lblCounter.Text = "Elapsed Time: 0 seconds";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblValue.Location = new Point(30, 60);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(155, 28);
            lblValue.TabIndex = 1;
            lblValue.Text = "Sensor Value: 0";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(30, 100);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(350, 30);
            progressBar1.TabIndex = 2;
            // 
            // real_time_dashboard
            // 
            BackgroundImage = Properties.Resources.Screenshot_2025_11_15_092437;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(664, 734);
            Controls.Add(lblCounter);
            Controls.Add(lblValue);
            Controls.Add(progressBar1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "real_time_dashboard";
            Text = "Real-Time Dashboard";
            Load += real_time_dashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblCounter;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}
