using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Dashboard : UserControl
    {
        private Label lblDailySales, lblProductsCount, lblCustomersCount, lblInvoicesCount;
        private Chart chartSales;
        private FlowLayoutPanel pnlStats;

        // 🎨 ألوان الواجهة الموحدة
        private readonly Color ColorText = ColorTranslator.FromHtml("#555555");
        private readonly Color ColorDivider = ColorTranslator.FromHtml("#DDDDDD");
        private readonly Color ColorAccent = ColorTranslator.FromHtml("#00A6A6");
        private readonly Color ColorCard = ColorTranslator.FromHtml("#F9F9F9");
        private readonly Color ColorBackground = Color.White;

        public UC_Dashboard()
        {
            InitializeComponent();
            SetupUI();
            this.Load += UC_Dashboard_Load;
            this.Resize += UC_Dashboard_Resize;
        }

        private void UC_Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();

            this.BeginInvoke(new Action(() =>
            {
                if (chartSales == null)
                    SetupChart();
                else
                    AdjustChartSizeSafely();
            }));
        }

        private void SetupUI()
        {
            this.BackColor = ColorBackground;
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding(20);

            // لوحة البطاقات
            pnlStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 150,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = true,
                Padding = new Padding(10),
                BackColor = ColorBackground
            };
            this.Controls.Add(pnlStats);

            // إنشاء البطاقات
            pnlStats.Controls.Add(CreateStatCard("إجمالي المبيعات (اليوم)", "0.00", ColorAccent, out lblDailySales));
            pnlStats.Controls.Add(CreateStatCard("عدد المنتجات", "0", Color.FromArgb(214, 48, 49), out lblProductsCount));
            pnlStats.Controls.Add(CreateStatCard("عدد العملاء", "0", Color.FromArgb(40, 167, 69), out lblCustomersCount));
            pnlStats.Controls.Add(CreateStatCard("فواتير اليوم", "0", Color.FromArgb(255, 193, 7), out lblInvoicesCount));
        }

        private Guna2Panel CreateStatCard(string title, string value, Color stripeColor, out Label valueLabel)
        {
            var pnl = new Guna2Panel
            {
                Size = new Size(240, 110),
                FillColor = ColorCard,
                BorderRadius = 15,
                BorderColor = ColorDivider,
                BorderThickness = 1,
                Margin = new Padding(10),
                ShadowDecoration = { Enabled = true, Shadow = new Padding(3, 3, 5, 5) },
                Cursor = Cursors.Hand
            };

            // ✅ تأثير Hover بسيط
            pnl.MouseEnter += (s, e) =>
            {
                pnl.FillColor = Color.FromArgb(245, 245, 245);
            };
            pnl.MouseLeave += (s, e) =>
            {
                pnl.FillColor = ColorCard;
            };

            // 🎨 شريط جانبي صغير ملون
            var pnlColorStripe = new Guna2Panel
            {
                FillColor = stripeColor,
                Dock = DockStyle.Right,
                Width = 8
            };

            // 🔤 عنوان البطاقة
            var lblTitle = new Label
            {
                Text = title,
                ForeColor = ColorText,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            // 🔢 القيمة
            valueLabel = new Label
            {
                Text = value,
                ForeColor = stripeColor,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                Location = new Point(15, 55),
                AutoSize = true
            };

            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(valueLabel);
            pnl.Controls.Add(pnlColorStripe);

            return pnl;
        }

        private void SetupChart()
        {
            chartSales = new Chart
            {
                BackColor = Color.Transparent,
                Location = new Point(20, pnlStats.Bottom + 20),
                Size = new Size(Math.Max(300, this.Width - 40), Math.Max(200, this.Height - pnlStats.Height - 40)),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.Add(chartSales);
            chartSales.BringToFront();

            var chartArea = new ChartArea("SalesArea")
            {
                BackColor = Color.Transparent
            };

            chartArea.AxisX.MajorGrid.LineColor = ColorDivider;
            chartArea.AxisY.MajorGrid.LineColor = ColorDivider;
            chartArea.AxisX.LabelStyle.ForeColor = ColorText;
            chartArea.AxisY.LabelStyle.ForeColor = ColorText;
            chartArea.AxisX.LineColor = ColorDivider;
            chartArea.AxisY.LineColor = ColorDivider;

            chartSales.ChartAreas.Add(chartArea);

            var seriesSales = new Series("Sales")
            {
                ChartType = SeriesChartType.Column,
                Color = ColorAccent,
                IsValueShownAsLabel = true,
                LabelForeColor = ColorText,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            chartSales.Series.Add(seriesSales);

            chartSales.Titles.Add(new Title("المبيعات خلال آخر 7 أيام", Docking.Top,
                new Font("Segoe UI", 16F, FontStyle.Bold), ColorText));

            chartSales.Legends.Add(new Legend("DefaultLegend") { Enabled = false });

            PopulateSampleDataIfEmpty();
        }

        private void UC_Dashboard_Resize(object sender, EventArgs e)
        {
            if (chartSales != null)
            {
                this.BeginInvoke(new Action(() => AdjustChartSizeSafely()));
            }
        }

        private void AdjustChartSizeSafely()
        {
            if (chartSales == null) return;

            int w = Math.Max(300, this.Width - 40);
            int h = Math.Max(200, this.Height - pnlStats.Height - 40);
            chartSales.Size = new Size(w, Math.Max(1, h));
            chartSales.Location = new Point(20, pnlStats.Bottom + 20);
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                {
                    connection.Open();
                    string queryStats = @"
                        SELECT 
                            (SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders WHERE InvoiceType = 'Sale' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS DailySales,
                            (SELECT COUNT(*) FROM Products) AS ProductsCount,
                            (SELECT COUNT(*) FROM Customers) AS CustomersCount,
                            (SELECT COUNT(*) FROM Orders WHERE InvoiceType = 'Sale' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS InvoicesCount";
                    using (var cmd = new SqlCommand(queryStats, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblDailySales.Text = Convert.ToDecimal(reader["DailySales"]).ToString("N2");
                            lblProductsCount.Text = reader["ProductsCount"].ToString();
                            lblCustomersCount.Text = reader["CustomersCount"].ToString();
                            lblInvoicesCount.Text = reader["InvoicesCount"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل بيانات لوحة المعلومات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateSampleDataIfEmpty()
        {
            if (chartSales == null) return;
            var series = chartSales.Series["Sales"];
            if (series == null) return;

            if (series.Points.Count == 0)
            {
                series.Points.Clear();
                var rnd = new Random();
                for (int i = 6; i >= 0; i--)
                {
                    string day = DateTime.Now.AddDays(-i).ToString("dd MMM");
                    int value = rnd.Next(50, 300);
                    series.Points.AddXY(day, value);
                }
            }
        }
    }
}
