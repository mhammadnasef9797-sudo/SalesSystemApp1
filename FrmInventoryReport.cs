using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmInventoryReport : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2DataGridView dgvInventory;
        private Label lblValuePurchase, lblValueSale;

        public FrmInventoryReport()
        {
            InitializeComponent();
            SetupModernUI();
            LoadInventoryData();
        }

        private void SetupModernUI()
        {
            this.Text = "تقرير المخزون وقيمته";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1000, 700);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(closeButton);

            // --- إضافة عنوان رئيسي للتقرير ---
            var lblTitle = new Label { Text = "تقرير المخزون وقيمته الإجمالية", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 70, Padding = new Padding(0, 15, 0, 0) };
            this.Controls.Add(lblTitle);

            // --- لوحة الإجماليات السفلية (بتصميم Widgets) ---
            var pnlBottom = new Guna2Panel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };
            var pnlTotalsContainer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 5, 0, 0) };
            pnlBottom.Controls.Add(pnlTotalsContainer);

            var purchaseWidget = CreateTotalWidget("قيمة المخزون (بسعر الشراء)", Color.FromArgb(255, 193, 7));
            lblValuePurchase = (Label)purchaseWidget.Controls[1];

            var saleWidget = CreateTotalWidget("قيمة المخزون (بسعر البيع)", Color.FromArgb(46, 204, 113));
            lblValueSale = (Label)saleWidget.Controls[1];

            pnlTotalsContainer.Controls.AddRange(new Control[] { saleWidget, purchaseWidget });
            this.Controls.Add(pnlBottom);

            // --- جدول عرض البيانات ---
            dgvInventory = new Guna2DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            ApplyGunaGridTheme(dgvInventory);
            this.Controls.Add(dgvInventory);
            dgvInventory.BringToFront();
        }

        private Guna2Panel CreateTotalWidget(string title, Color titleColor)
        {
            var widget = new Guna2Panel { Size = new Size(400, 80), BorderRadius = 10, FillColor = Color.FromArgb(24, 30, 54), Margin = new Padding(20, 0, 20, 0) };
            var lblTitle = new Label { Text = title, Dock = DockStyle.Top, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = titleColor, Height = 35, TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(0, 5, 0, 0) };
            var lblValue = new Label { Text = "0.00", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };
            widget.Controls.AddRange(new Control[] { lblTitle, lblValue });
            return widget;
        }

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

        private void LoadInventoryData()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.ProductID, p.ProductName, c.CategoryName,
                        p.QuantityInStock, p.PurchasePrice, p.SalePrice,
                        (p.QuantityInStock * ISNULL(p.PurchasePrice, 0)) AS TotalPurchaseValue,
                        (p.QuantityInStock * p.SalePrice) AS TotalSaleValue
                    FROM Products p
                    LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                    ORDER BY p.ProductName";

                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                dgvInventory.DataSource = dt;

                if (dgvInventory.Columns.Count > 0)
                {
                    dgvInventory.Columns["ProductID"].HeaderText = "الرقم";
                    dgvInventory.Columns["ProductName"].HeaderText = "اسم المنتج";
                    dgvInventory.Columns["CategoryName"].HeaderText = "الصنف";
                    dgvInventory.Columns["QuantityInStock"].HeaderText = "الكمية الحالية";
                    dgvInventory.Columns["PurchasePrice"].HeaderText = "سعر الشراء";
                    dgvInventory.Columns["SalePrice"].HeaderText = "سعر البيع";
                    dgvInventory.Columns["TotalPurchaseValue"].HeaderText = "القيمة (شراء)";
                    dgvInventory.Columns["TotalSaleValue"].HeaderText = "القيمة (بيع)";
                }

                // حساب الإجماليات النهائية (نفس المنطق القوي السابق)
                decimal totalPurchase = dt.AsEnumerable().Sum(row => row.Field<decimal?>("TotalPurchaseValue") ?? 0);
                decimal totalSale = dt.AsEnumerable().Sum(row => row.Field<decimal?>("TotalSaleValue") ?? 0);

                lblValuePurchase.Text = $"{totalPurchase:N2}";
                lblValueSale.Text = $"{totalSale:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل تقرير المخزون: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}