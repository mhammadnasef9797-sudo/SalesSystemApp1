using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmSalesReport : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2DateTimePicker dtpFrom, dtpTo;
        private Guna2Button btnSearch;
        private Guna2DataGridView dgvSales;
        private Label lblValueSales, lblValueCost, lblValueProfit;

        public FrmSalesReport()
        {
            InitializeComponent();
            SetupModernUI();
            // تحميل التقرير بالقيم الافتراضية عند فتح النافذة
            BtnSearch_Click(null, null);
        }

        private void SetupModernUI()
        {
            this.Text = "تقرير المبيعات والأرباح";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1000, 700);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(closeButton);

            // --- لوحة الفلاتر العلوية ---
            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };

            var lblFrom = new Label { Text = "من تاريخ:", Location = new Point(900, 30), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            dtpFrom = new Guna2DateTimePicker { Checked = true, Format = DateTimePickerFormat.Short, Value = DateTime.Now.Date.AddDays(-7), Location = new Point(720, 25), Size = new Size(170, 36), BorderRadius = 8, FillColor = Color.FromArgb(60, 65, 85), ForeColor = Color.White };

            var lblTo = new Label { Text = "إلى تاريخ:", Location = new Point(640, 30), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            dtpTo = new Guna2DateTimePicker { Checked = true, Format = DateTimePickerFormat.Short, Value = DateTime.Now.Date, Location = new Point(460, 25), Size = new Size(170, 36), BorderRadius = 8, FillColor = Color.FromArgb(60, 65, 85), ForeColor = Color.White };

            btnSearch = new Guna2Button { Text = "عرض التقرير", Location = new Point(300, 25), Size = new Size(140, 36), BorderRadius = 8, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSearch.Click += BtnSearch_Click;

            pnlTop.Controls.AddRange(new Control[] { lblFrom, dtpFrom, lblTo, dtpTo, btnSearch });
            this.Controls.Add(pnlTop);

            // --- لوحة الإجماليات السفلية (بتصميم Widgets) ---
            var pnlBottom = new Guna2Panel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };
            var pnlTotalsContainer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            pnlBottom.Controls.Add(pnlTotalsContainer);

            var salesWidget = CreateTotalWidget("إجمالي المبيعات", Color.FromArgb(0, 126, 249));
            lblValueSales = (Label)salesWidget.Controls[1];

            var costWidget = CreateTotalWidget("إجمالي التكلفة", Color.FromArgb(255, 193, 7));
            lblValueCost = (Label)costWidget.Controls[1];

            var profitWidget = CreateTotalWidget("صافي الربح", Color.FromArgb(46, 204, 113));
            lblValueProfit = (Label)profitWidget.Controls[1];

            pnlTotalsContainer.Controls.AddRange(new Control[] { profitWidget, costWidget, salesWidget });
            this.Controls.Add(pnlBottom);

            // --- جدول عرض البيانات ---
            dgvSales = new Guna2DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            ApplyGunaGridTheme(dgvSales);
            this.Controls.Add(dgvSales);
            dgvSales.BringToFront();
        }

        // دالة مساعدة لإنشاء Widgets الإجماليات
        private Guna2Panel CreateTotalWidget(string title, Color titleColor)
        {
            var widget = new Guna2Panel { Size = new Size(300, 80), BorderRadius = 10, FillColor = Color.FromArgb(24, 30, 54), Margin = new Padding(10, 0, 10, 0) };
            var lblTitle = new Label { Text = title, Dock = DockStyle.Top, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = titleColor, Height = 35, TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(0, 5, 0, 0) };
            var lblValue = new Label { Text = "0.00", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };
            widget.Controls.AddRange(new Control[] { lblTitle, lblValue });
            return widget;
        }

        // دالة موحدة لتطبيق تصميم Guna على الجداول
        private void ApplyGunaGridTheme(Guna2DataGridView dgv)
        {
            dgv.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(24, 30, 54);
            dgv.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgv.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(46, 51, 73);
            dgv.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(0, 126, 249);
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(60, 65, 85);
            dgv.BorderStyle = BorderStyle.None;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT 
                        o.OrderID, o.OrderDate, ISNULL(c.CustomerName, 'عميل نقدي') AS CustomerName,
                        p.ProductName, od.Quantity, od.UnitPrice, 
                        (od.Quantity * od.UnitPrice) AS SaleTotal,
                        (od.Quantity * ISNULL(p.PurchasePrice, 0)) AS CostTotal
                    FROM Orders o
                    JOIN Order_Details od ON o.OrderID = od.OrderID
                    JOIN Products p ON od.ProductID = p.ProductID
                    LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                    WHERE o.InvoiceType = 'Sale' AND o.OrderDate BETWEEN @FromDate AND @ToDate
                    ORDER BY o.OrderDate DESC";

                DataTable dt = new DataTable();
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                    command.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date.AddDays(1));

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvSales.DataSource = dt;

                if (dgvSales.Columns.Count > 0)
                {
                    dgvSales.Columns["OrderID"].HeaderText = "رقم الفاتورة";
                    dgvSales.Columns["OrderDate"].HeaderText = "تاريخ الفاتورة";
                    dgvSales.Columns["CustomerName"].HeaderText = "اسم العميل";
                    dgvSales.Columns["ProductName"].HeaderText = "المنتج";
                    dgvSales.Columns["Quantity"].HeaderText = "الكمية";
                    dgvSales.Columns["UnitPrice"].HeaderText = "سعر البيع";
                    dgvSales.Columns["SaleTotal"].HeaderText = "إجمالي البيع";
                    dgvSales.Columns["CostTotal"].HeaderText = "إجمالي التكلفة";
                }

                // حساب الإجماليات (نفس المنطق القوي السابق)
                decimal totalSales = dt.AsEnumerable().Sum(row => row.Field<decimal?>("SaleTotal") ?? 0);
                decimal totalCost = dt.AsEnumerable().Sum(row => row.Field<decimal?>("CostTotal") ?? 0);
                decimal totalProfit = totalSales - totalCost;

                lblValueSales.Text = $"{totalSales:N2}";
                lblValueCost.Text = $"{totalCost:N2}";
                lblValueProfit.Text = $"{totalProfit:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}