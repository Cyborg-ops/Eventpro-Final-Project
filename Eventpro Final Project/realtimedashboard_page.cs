using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Eventpro_Final_Project
{
    public partial class real_time_dashboard : Form
    {
        private int counter = 0;
        private Random rnd = new Random();

        public real_time_dashboard()
        {
            InitializeComponent();
        }

        private void real_time_dashboard_Load(object sender, EventArgs e)
        {
            // Ensure chart control exists and is fully initialized before starting the timer.
            // Create chart control (was missing in InitializeComponent)
            chart1 = new Chart
            {
                Name = "chart1",
                Location = new Point(30, 150),
                Size = new Size(640, 300),
                TabIndex = 3,
                Text = "Live Chart"
            };

            // Create and add a ChartArea
            var chartArea = new ChartArea("DefaultArea");
            chart1.ChartAreas.Add(chartArea);

            // Create and add the series
            var series = new Series("Live Data")
            {
                ChartType = SeriesChartType.Line,
                ChartArea = "DefaultArea"
            };
            chart1.Series.Add(series);

            // Add the chart to the form's controls
            Controls.Add(chart1);

            // Start timer after UI is ready
            timer1.Interval = 1000; // 1 second
            timer1.Tick += Timer1_Tick;
            timer1.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            // Update counter
            counter++;
            lblCounter.Text = $"Elapsed Time: {counter} seconds";

            // Generate random sensor value
            int value = rnd.Next(0, 101);
            lblValue.Text = $"Sensor Value: {value}";

            // Update progress bar (ensure value is within range)
            if (value < progressBar1.Minimum) value = progressBar1.Minimum;
            if (value > progressBar1.Maximum) value = progressBar1.Maximum;
            progressBar1.Value = value;

            // Safely add to chart (defensive checks)
            if (chart1 != null && chart1.Series.IndexOf("Live Data") >= 0)
            {
                var s = chart1.Series["Live Data"];
                s.Points.AddY(value);

                // Keep last 20 points
                if (s.Points.Count > 20)
                {
                    s.Points.RemoveAt(0);
                }
            }
        }
    }
}