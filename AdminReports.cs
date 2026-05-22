using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class AdminReports : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";
        private int currentUserID;
        private string currentFirstName;
        private string currentLastName;
        public AdminReports(
    int userID,
    string firstName,
    string lastName)
        {
            InitializeComponent();

            currentUserID = userID;
            currentFirstName = firstName;
            currentLastName = lastName;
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

        private void AdminReports_Load(object sender, EventArgs e)
        {

            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            panel3.AutoScroll = true;
            SetupChart1();
            LoadChart1Data();
            SetupChart2();
            LoadChart2Data();
            SetupChart3();
            LoadChart3Data();

            SetActiveButton(button7);


        }

        // ── Pie Chart (chart3): Gender Distribution of Patients ────────────
        private void SetupChart3()
        {
            try
            {
                chart3.Series.Clear();
                chart3.ChartAreas.Clear();
                chart3.Titles.Clear();
                chart3.Legends.Clear();

                var chartArea = new ChartArea("Chart3Area");
                chartArea.BackColor = Color.WhiteSmoke;
                chart3.ChartAreas.Add(chartArea);

                var series = new Series("GenderDist")
                {
                    ChartType = SeriesChartType.Pie,
                    ChartArea = "Chart3Area",
                    IsValueShownAsLabel = true,
                    LabelForeColor = Color.Black,
                    Font = new Font("Arial", 8f, FontStyle.Bold),
                };

                series["PieLabelStyle"] = "Outside";
                series.Label = "#VALX\n#PERCENT{P0}";

                chart3.Series.Add(series);

                chart3.Titles.Add(new Title("Patient Gender Distribution")
                {
                    Font = new Font("Arial", 12f, FontStyle.Bold),
                    ForeColor = Color.DarkSlateGray
                });

                var legend = new Legend("GenderLegend")
                {
                    Docking = Docking.Bottom,
                    Font = new Font("Arial", 8f),
                    IsTextAutoFit = true
                };
                chart3.Legends.Add(legend);
                series.Legend = "GenderLegend";
                series.IsVisibleInLegend = true;

                chart3.BackColor = Color.WhiteSmoke;
                chart3.BorderlineColor = Color.LightGray;
                chart3.BorderlineDashStyle = ChartDashStyle.Solid;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"SetupChart3 error: {ex.Message}", "Setup Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChart3Data()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT Gender FROM Patients WHERE Gender IS NOT NULL";

                        var adapter = new OleDbDataAdapter(cmd);
                        var table = new DataTable();
                        adapter.Fill(table);

                        // Define all gender buckets in order
                        var genders = new System.Collections.Generic.Dictionary<string, int>
                {
                    { "Male",                0 },
                    { "Female",              0 },
                    { "Non-binary",          0 },
                    { "Transgender Male",    0 },
                    { "Transgender Female",  0 },
                    { "Genderfluid",         0 },
                    { "Agender",             0 },
                    { "Prefer not to say",   0 }
                };

                        foreach (DataRow row in table.Rows)
                        {
                            if (row["Gender"] == DBNull.Value) continue;
                            string gender = row["Gender"].ToString().Trim();

                            if (genders.ContainsKey(gender))
                                genders[gender]++;
                            else
                                // Catch any unexpected values and bucket them
                                genders["Prefer not to say"]++;
                        }

                        chart3.Series["GenderDist"].Points.Clear();

                        // Color palette — one per gender bucket
                        Color[] sliceColors = new Color[]
                        {
                    Color.FromArgb(70,  130, 180),  // Male          — SteelBlue
                    Color.FromArgb(220,  90, 140),  // Female        — Rose
                    Color.FromArgb(130,  80, 200),  // Non-binary    — Purple
                    Color.FromArgb(60,  160, 220),  // Trans Male    — LightBlue
                    Color.FromArgb(255, 140,  80),  // Trans Female  — Peach
                    Color.FromArgb(80,  200, 160),  // Genderfluid   — Teal
                    Color.FromArgb(180, 180,  60),  // Agender       — Olive
                    Color.FromArgb(160, 160, 160),  // Prefer not    — Gray
                        };

                        int colorIdx = 0;
                        foreach (var kvp in genders)
                        {
                            if (kvp.Value == 0) { colorIdx++; continue; } // skip empty, preserve color order

                            int pointIdx = chart3.Series["GenderDist"].Points.AddXY(kvp.Key, kvp.Value);
                            chart3.Series["GenderDist"].Points[pointIdx].Color = sliceColors[colorIdx % sliceColors.Length];
                            chart3.Series["GenderDist"].Points[pointIdx].LegendText = $"{kvp.Key} ({kvp.Value})";
                            colorIdx++;
                        }

                        chart3.Invalidate();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"LoadChart3Data error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Pie Chart (chart2): Age Range Distribution of Patients ────────────
        private void SetupChart2()
        {
            try
            {
                chart2.Series.Clear();
                chart2.ChartAreas.Clear();
                chart2.Titles.Clear();
                chart2.Legends.Clear();

                var chartArea = new ChartArea("Chart2Area");
                chartArea.BackColor = Color.WhiteSmoke;
                chart2.ChartAreas.Add(chartArea);

                var series = new Series("AgeRange")
                {
                    ChartType = SeriesChartType.Pie,
                    ChartArea = "Chart2Area",
                    IsValueShownAsLabel = true,
                    LabelForeColor = Color.Black,
                    Font = new Font("Arial", 8f, FontStyle.Bold),
                };

                // Show both percentage and label
                series["PieLabelStyle"] = "Outside";
                series.Label = "#VALX\n#PERCENT{P0}";

                chart2.Series.Add(series);

                chart2.Titles.Add(new Title("Patient Age Range Distribution")
                {
                    Font = new Font("Arial", 12f, FontStyle.Bold),
                    ForeColor = Color.DarkSlateGray
                });

                // Add a legend
                var legend = new Legend("AgeRangeLegend")
                {
                    Docking = Docking.Bottom,
                    Font = new Font("Arial", 8f),
                    IsTextAutoFit = true
                };
                chart2.Legends.Add(legend);
                series.Legend = "AgeRangeLegend";
                series.IsVisibleInLegend = true;

                chart2.BackColor = Color.WhiteSmoke;
                chart2.BorderlineColor = Color.LightGray;
                chart2.BorderlineDashStyle = ChartDashStyle.Solid;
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
                        cmd.CommandText = @"SELECT Age FROM Patients WHERE Age IS NOT NULL";

                        var adapter = new OleDbDataAdapter(cmd);
                        var table = new DataTable();
                        adapter.Fill(table);

                        // Define age range buckets
                        var ranges = new System.Collections.Generic.Dictionary<string, int>
                {
                    { "0-10",   0 },
                    { "11-20",  0 },
                    { "21-30",  0 },
                    { "31-40",  0 },
                    { "41-50",  0 },
                    { "51-60",  0 },
                    { "61-70",  0 },
                    { "71-80",  0 },
                    { "81+",    0 }
                };

                        foreach (DataRow row in table.Rows)
                        {
                            if (row["Age"] == DBNull.Value) continue;
                            int age = Convert.ToInt32(row["Age"]);

                            if (age <= 10) ranges["0-10"]++;
                            else if (age <= 20) ranges["11-20"]++;
                            else if (age <= 30) ranges["21-30"]++;
                            else if (age <= 40) ranges["31-40"]++;
                            else if (age <= 50) ranges["41-50"]++;
                            else if (age <= 60) ranges["51-60"]++;
                            else if (age <= 70) ranges["61-70"]++;
                            else if (age <= 80) ranges["71-80"]++;
                            else ranges["81+"]++;
                        }

                        chart2.Series["AgeRange"].Points.Clear();

                        // Nice color palette for the slices
                        Color[] sliceColors = new Color[]
                        {
                    Color.FromArgb(70,  130, 180),  // SteelBlue
                    Color.FromArgb(255, 160,  50),  // Orange
                    Color.FromArgb(80,  180, 120),  // Green
                    Color.FromArgb(220,  80,  80),  // Red
                    Color.FromArgb(150, 100, 200),  // Purple
                    Color.FromArgb(255, 210,  60),  // Yellow
                    Color.FromArgb(60,  180, 200),  // Teal
                    Color.FromArgb(240, 130, 170),  // Pink
                    Color.FromArgb(160, 120,  80),  // Brown
                        };

                        int colorIdx = 0;
                        foreach (var kvp in ranges)
                        {
                            if (kvp.Value == 0) continue; // skip empty ranges

                            int pointIdx = chart2.Series["AgeRange"].Points.AddXY(kvp.Key, kvp.Value);
                            chart2.Series["AgeRange"].Points[pointIdx].Color = sliceColors[colorIdx % sliceColors.Length];
                            chart2.Series["AgeRange"].Points[pointIdx].LegendText = $"{kvp.Key} yrs";
                            colorIdx++;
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

        // ── Bar Chart (chart1): Products Purchased per Patient ────────────
        private void SetupChart1()
        {
            try
            {
                chart1.Series.Clear();
                chart1.ChartAreas.Clear();
                chart1.Titles.Clear();
                chart1.Legends.Clear();

                var chartArea = new ChartArea("Chart1Area");

                // X-axis = Patient names
                chartArea.AxisX.Title = "Patient";
                chartArea.AxisX.Interval = 1;
                chartArea.AxisX.LabelStyle.Angle = -45;
                chartArea.AxisX.LabelStyle.Font = new Font("Arial", 7f);
                chartArea.AxisX.LabelStyle.IsEndLabelVisible = true;
                chartArea.AxisX.IsLabelAutoFit = false;
                chartArea.AxisX.MajorGrid.Enabled = false;

                chartArea.AxisY.Title = "Products Purchased";
                chartArea.AxisY.Minimum = 0;
                chartArea.AxisY.Interval = 2;  // every 2 units: 0, 2, 4, 6, 8, 10, 12, 14
                chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
                chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                chartArea.AxisY.LabelStyle.Font = new Font("Arial", 8f);
                chartArea.AxisY.LabelStyle.Format = "0";  // no decimals

                chartArea.BackColor = Color.WhiteSmoke;
                chartArea.BorderColor = Color.LightGray;
                chartArea.BorderDashStyle = ChartDashStyle.Solid;

                // More bottom space (third number = width, fourth = height of plot area)
                // Top=5, Left=12, Width=83, Height=58 — leaves ~37% of chart height for labels
                chartArea.InnerPlotPosition = new ElementPosition(12, 5, 83, 58);

                chart1.ChartAreas.Add(chartArea);

                var series = new Series("PatientProducts")
                {
                    ChartType = SeriesChartType.Column,
                    ChartArea = "Chart1Area",
                    Color = Color.SteelBlue,
                    IsValueShownAsLabel = true,
                    LabelForeColor = Color.DarkSlateGray,
                    Font = new Font("Arial", 8f, FontStyle.Bold),
                };
                chart1.Series.Add(series);

                chart1.Titles.Add(new Title("Products Purchased per Patient")
                {
                    Font = new Font("Arial", 12f, FontStyle.Bold),
                    ForeColor = Color.DarkSlateGray
                });

                chart1.BackColor = Color.WhiteSmoke;
                chart1.BorderlineColor = Color.LightGray;
                chart1.BorderlineDashStyle = ChartDashStyle.Solid;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"SetupChart1 error: {ex.Message}", "Setup Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChart1Data()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        // Group by Patient, sum quantity purchased per patient
                        cmd.CommandText = @"SELECT Patient, SUM(Quantity) AS TotalPurchased
                                            FROM Products
                                            WHERE Patient IS NOT NULL
                                            GROUP BY Patient
                                            ORDER BY SUM(Quantity) DESC";

                        var adapter = new OleDbDataAdapter(cmd);
                        var table = new DataTable();
                        adapter.Fill(table);

                        chart1.Series["PatientProducts"].Points.Clear();

                        // Dynamically set Y-axis max based on data
                        int maxQty = 0;
                        foreach (DataRow r in table.Rows)
                        {
                            int q = Convert.ToInt32(r["TotalPurchased"]);
                            if (q > maxQty) maxQty = q;
                        }
                        chart1.ChartAreas["Chart1Area"].AxisY.Maximum =
                            maxQty + 2; // add padding above tallest bar

                        int i = 0;
                        foreach (DataRow row in table.Rows)
                        {
                            if (row["Patient"] == DBNull.Value) continue;

                            string patient = row["Patient"].ToString().Trim();
                            int qty = Convert.ToInt32(row["TotalPurchased"]);

                            chart1.Series["PatientProducts"].Points.AddXY(i, qty);
                            chart1.Series["PatientProducts"].Points[i].AxisLabel = patient;
                            chart1.Series["PatientProducts"].Points[i].Label = qty.ToString();
                            i++;
                        }

                        chart1.Invalidate();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"LoadChart1Data error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Added to satisfy designer event hookup (no-op)
        private void chart1_Click(object sender, EventArgs e) { }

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

        private void button2_Click(object sender, EventArgs e)
        {
            new AdminSales(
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
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void richTextBox2_TextChanged(object sender, EventArgs e) { }
        private void richTextBox5_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void button11_Click(object sender, EventArgs e)
        {
            new AdminInventory(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chart3_Click(object sender, EventArgs e)
        {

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