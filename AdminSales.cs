using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class AdminSales : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";
        private int currentUserID;
        private string currentFirstName;
        private string currentLastName;
        private Chart lineChart;

        public AdminSales(
    int userID,
    string firstName,
    string lastName)
        {
            InitializeComponent();

            currentUserID = userID;
            currentFirstName = firstName;
            currentLastName = lastName;

            this.Load += AdminSales_Load;
        }
        private void SetActiveButton(Button btn)
        {
            var navButtons = new[] { button4, button1, button3, button2, button7 };
            foreach (var b in navButtons)
            {
                b.BackColor = ColorTranslator.FromHtml("#1e3a5f");
                b.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            }

            btn.BackColor = ColorTranslator.FromHtml("#163050");
            btn.ForeColor = Color.White;

            var navPanel = btn.Parent;
            if (navPanel == null) return;

            // Remove old indicator
            var old = navPanel.Controls["activeIndicator"];
            if (old != null) navPanel.Controls.Remove(old);

            var indicator = new Panel
            {
                Size = new Size(5, btn.Height),
                Location = new Point(0, btn.Top),   // left edge, same Y as button
                BackColor = Color.FromArgb(74, 158, 255),
                Name = "activeIndicator"
            };

            navPanel.Controls.Add(indicator);
            navPanel.Controls.SetChildIndex(indicator, 0); // force to front
            indicator.BringToFront();
            indicator.Visible = true;
            indicator.Refresh();
        }


        private void AdminSales_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            SetupLineChart();
            LoadLineChartData();
            SetupChart2();
            LoadChart2Data();

            SetActiveButton(button2);
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }
        void SetupChart2()
        {
            try
            {
                chart2.Series.Clear();
                chart2.ChartAreas.Clear();
                chart2.Titles.Clear();
                chart2.Legends.Clear();

                var chartArea = new ChartArea("Chart2Area");

                chartArea.AxisX.Title = "Product";
                chartArea.AxisX.Interval = 1;
                chartArea.AxisX.LabelStyle.Angle = -40;
                chartArea.AxisX.LabelStyle.Font = new Font("Arial", 7f);
                chartArea.AxisX.MajorGrid.Enabled = false;

                chartArea.AxisY.Title = "Amount Sold (Quantity)";
                chartArea.AxisY.Minimum = 0;
                chartArea.AxisY.Maximum = 20;
                chartArea.AxisY.Interval = 2;
                chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
                chartArea.AxisY.LabelStyle.Font = new Font("Arial", 8f);

                chartArea.BackColor = Color.WhiteSmoke;
                chartArea.InnerPlotPosition = new ElementPosition(15, 5, 82, 70);

                chart2.ChartAreas.Add(chartArea);

                var series = new Series("Chart2Sales")
                {
                    ChartType = SeriesChartType.Column,
                    ChartArea = "Chart2Area",
                    Color = Color.SeaGreen,
                    IsValueShownAsLabel = true,
                    LabelForeColor = Color.Black,
                    Font = new Font("Arial", 8f),
                    // Do NOT set XValueType here — let it default to Auto
                };
                chart2.Series.Add(series);

                chart2.Titles.Add(new Title("Products — Amount Sold")
                {
                    Font = new Font("Arial", 12f, FontStyle.Bold),
                    ForeColor = Color.DarkSlateGray
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"SetupChart2 error: {ex.Message}", "Setup Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChart2Data()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT ProductName, SUM(Quantity) AS TotalQty
                                    FROM Products
                                    GROUP BY ProductName
                                    ORDER BY SUM(Quantity) DESC";

                        var adapter = new OleDbDataAdapter(cmd);
                        var table = new DataTable();
                        adapter.Fill(table);

                        chart2.Series["Chart2Sales"].Points.Clear();

                        int i = 0;
                        foreach (DataRow row in table.Rows)
                        {
                            if (row["ProductName"] == DBNull.Value) continue;

                            string productName = row["ProductName"].ToString().Trim();
                            int qty = Convert.ToInt32(row["TotalQty"]);

                            // Add point using integer X position (1, 2, 3...)
                            // then set the AxisLabel manually to the product name
                            chart2.Series["Chart2Sales"].Points.AddXY(i, qty);
                            chart2.Series["Chart2Sales"].Points[i].AxisLabel = productName;
                            chart2.Series["Chart2Sales"].Points[i].Label = qty.ToString();
                            i++;
                        }

                        chart2.Invalidate();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"LoadChart2Data error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Line Chart: Product Sales Over Time ──────────────────────────
        private void SetupLineChart()
        {
            lineChart = new Chart
            {
                Size = new Size(1240, 520),
                Location = new Point(10, 50)
            };

            var chartArea = new ChartArea("LineArea");

            // X-axis
            chartArea.AxisX.Title = "Date";
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.LabelStyle.Format = "MMM yyyy";
            chartArea.AxisX.LabelStyle.Font = new Font("Arial", 8f);
            chartArea.AxisX.IntervalType = DateTimeIntervalType.Months;
            chartArea.AxisX.Interval = 3;                          // show every 3 months instead of every month
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chartArea.AxisX.LineColor = Color.Gray;
            chartArea.AxisX.MajorTickMark.TickMarkStyle = TickMarkStyle.OutsideArea;

            // Y-axis
            chartArea.AxisY.Title = "Total Quantity Sold";
            chartArea.AxisY.LabelStyle.Font = new Font("Arial", 8f);
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Interval = 1;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chartArea.AxisY.LineColor = Color.Gray;

            chartArea.BackColor = Color.White;
            chartArea.BorderColor = Color.LightGray;
            chartArea.BorderDashStyle = ChartDashStyle.Solid;
            chartArea.InnerPlotPosition = new ElementPosition(8, 5, 88, 75);

            lineChart.ChartAreas.Add(chartArea);

            // Legend
            var legend = new Legend("LineLegend")
            {
                Docking = Docking.Top,
                Alignment = StringAlignment.Far,
                Font = new Font("Arial", 9f),
                BackColor = Color.Transparent,
                BorderColor = Color.Transparent
            };
            lineChart.Legends.Add(legend);

            // Series
            var series = new Series("Sales Over Time")
            {
                ChartType = SeriesChartType.Line,
                ChartArea = "LineArea",
                Legend = "LineLegend",
                Color = Color.OrangeRed,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 9,
                MarkerColor = Color.White,
                MarkerBorderColor = Color.OrangeRed,
                MarkerBorderWidth = 2,
                XValueType = ChartValueType.DateTime,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.DarkSlateGray,
                Font = new Font("Arial", 7f, FontStyle.Bold),
                LabelFormat = "",
                SmartLabelStyle = { Enabled = true, AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes }
            };
            lineChart.Series.Add(series);

            // Title
            lineChart.Titles.Add(new Title("Product Sales Over Time")
            {
                Font = new Font("Arial", 13f, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Docking = Docking.Top
            });

            lineChart.BackColor = Color.WhiteSmoke;
            lineChart.BorderlineColor = Color.LightGray;
            lineChart.BorderlineDashStyle = ChartDashStyle.Solid;

            panel3.Controls.Add(lineChart);
        }

        private void LoadLineChartData()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    // Group by year-month to avoid duplicate points on same month
                    cmd.CommandText = @"SELECT Format([Date Added], 'yyyy-mm') AS YearMonth,
                                        Min([Date Added]) AS MinDate,
                                        SUM(Quantity) AS TotalQty
                                 FROM Products
                                 WHERE [Date Added] IS NOT NULL
                                 GROUP BY Format([Date Added], 'yyyy-mm')
                                 ORDER BY Min([Date Added])";

                    var adapter = new OleDbDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);

                    lineChart.Series["Sales Over Time"].Points.Clear();

                    foreach (DataRow row in table.Rows)
                    {
                        if (row["MinDate"] == DBNull.Value) continue;
                        DateTime date = Convert.ToDateTime(row["MinDate"]);
                        int qty = Convert.ToInt32(row["TotalQty"]);
                        int idx = lineChart.Series["Sales Over Time"].Points.AddXY(date, qty);
                        // Only show label on points with qty > 1 to reduce clutter
                        if (qty <= 1)
                            lineChart.Series["Sales Over Time"].Points[idx].IsValueShownAsLabel = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load line chart data: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Navigation ───────────────────────────────────────────────────
        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new AdminPatient(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new AdminConsultation(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new AdminDashboard(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            new AdminReports(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new AdminSales(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }
        private void button10_Click(object sender, EventArgs e) { }

        private void chart2_Click(object sender, EventArgs e) { }

        private void button11_Click(object sender, EventArgs e)
        {
            new AdminInventory(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentFirstName,
                currentLastName
            );

            chat.Show();
        }
    }
}