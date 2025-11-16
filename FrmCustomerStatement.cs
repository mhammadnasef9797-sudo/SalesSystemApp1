using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmCustomerStatement : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2ComboBox cmbCustomers;
        private Guna2Button btnSearch;
        private Guna2DataGridView dgvInvoices;
        private Label lblValueDue;

        public FrmCustomerStatement()
        {
            InitializeComponent();
            SetupModernUI();
            LoadCustomers();
        }

        private void SetupModernUI()
        {
            this.Text = "كشف حساب عميل";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(900, 600);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(closeButton);

            // --- لوحة الفلاتر العلوية ---
            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };

            var lblCustomer = new Label { Text = "اختر العميل:", Location = new Point(780, 30), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            cmbCustomers = new Guna2ComboBox { Location = new Point(470, 25), Size = new Size(300, 36), BorderRadius = 8, FillColor = Color.FromArgb(60, 65, 85), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
            btnSearch = new Guna2Button { Text = "عرض الكشف", Location = new Point(310, 25), Size = new Size(140, 36), BorderRadius = 8, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSearch.Click += BtnSearch_Click;

            pnlTop.Controls.AddRange(new Control[] { lblCustomer, cmbCustomers, btnSearch });
            this.Controls.Add(pnlTop);

            // --- لوحة الإجمالي السفلي (بتصميم Widget) ---
            var pnlBottom = new Guna2Panel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };
            var dueWidget = CreateTotalWidget("إجمالي المبلغ المستحق", Color.FromArgb(231, 76, 60));
            lblValueDue = (Label)dueWidget.Controls[1];

            var pnlCenter = new Panel { Dock = DockStyle.Fill };
            dueWidget.Location = new Point((pnlCenter.Width - dueWidget.Width) / 2, (pnlCenter.Height - dueWidget.Height) / 2);
            dueWidget.Anchor = AnchorStyles.None;
            pnlCenter.Controls.Add(dueWidget);
            pnlBottom.Controls.Add(pnlCenter);

            this.Controls.Add(pnlBottom);

            // --- جدول عرض البيانات ---
            dgvInvoices = new Guna2DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            ApplyGunaGridTheme(dgvInvoices);
            this.Controls.Add(dgvInvoices);
            dgvInvoices.BringToFront();
        }

        private Guna2Panel CreateTotalWidget(string title, Color titleColor)
        {
            var widget = new Guna2Panel { Size = new Size(350, 80), BorderRadius = 10, FillColor = Color.FromArgb(24, 30, 54) };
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

        // ===================================================================================
        // ==== التعديل هنا: إضافة عنصر إرشادي في بداية القائمة ====
        // ===================================================================================
        private void LoadCustomers()
        {
            try
            {
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName", AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }

                // إنشاء صف جديد ليكون العنصر الإرشادي
                DataRow placeholderRow = dt.NewRow();
                placeholderRow["CustomerID"] = 0; // استخدام 0 كقيمة مميزة
                placeholderRow["CustomerName"] = "اختر عميلاً من القائمة...";
                dt.Rows.InsertAt(placeholderRow, 0); // إضافته في بداية الجدول

                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerID";
                cmbCustomers.DataSource = dt;

                // اختيار العنصر الإرشادي بشكل افتراضي
                cmbCustomers.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل قائمة العملاء: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================================================================================
        // ==== التعديل هنا: التحقق من أن القيمة المختارة ليست هي القيمة الإرشادية ====
        // ===================================================================================
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // التحقق من أن المستخدم اختار عميلاً حقيقياً (وليس العنصر الإرشادي)
            if (cmbCustomers.SelectedValue == null || Convert.ToInt32(cmbCustomers.SelectedValue) == 0)
            {
                MessageBox.Show("الرجاء اختيار عميل أولاً لعرض كشف الحساب.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int customerId = Convert.ToInt32(cmbCustomers.SelectedValue);

                string query = @"
                    SELECT OrderID, OrderDate, TotalAmount
                    FROM Orders
                    WHERE InvoiceType = 'Sale' AND CustomerID = @CustomerID
                    ORDER BY OrderDate DESC";

                DataTable dt = new DataTable();
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", customerId);
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvInvoices.DataSource = dt;

                if (dgvInvoices.Columns.Count > 0)
                {
                    dgvInvoices.Columns["OrderID"].HeaderText = "رقم الفاتورة";
                    dgvInvoices.Columns["OrderDate"].HeaderText = "تاريخ الفاتورة";
                    dgvInvoices.Columns["TotalAmount"].HeaderText = "قيمة الفاتورة";
                }

                decimal totalDue = dt.AsEnumerable().Sum(row => row.Field<decimal?>("TotalAmount") ?? 0);
                lblValueDue.Text = $"{totalDue:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل كشف الحساب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}