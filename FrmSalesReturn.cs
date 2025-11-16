using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmSalesReturn : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2TextBox txtInvoiceId;
        private Guna2Button btnFindInvoice;
        private Guna2DataGridView dgvInvoiceItems;
        private Guna2Button btnReturnSelected;

        public FrmSalesReturn()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.Text = "إرجاع فاتورة مبيعات";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(850, 550);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(closeButton);

            // --- لوحة الفلاتر العلوية ---
            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };

            var lblInvoiceId = new Label { Text = "أدخل رقم فاتورة المبيعات:", Location = new Point(650, 30), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            txtInvoiceId = new Guna2TextBox { Location = new Point(410, 25), Size = new Size(230, 36), PlaceholderText = "رقم الفاتورة...", BorderRadius = 8, FillColor = Color.FromArgb(60, 65, 85), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            btnFindInvoice = new Guna2Button { Text = "بحث", Location = new Point(290, 25), Size = new Size(100, 36), BorderRadius = 8, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnFindInvoice.Click += BtnFindInvoice_Click;

            pnlTop.Controls.AddRange(new Control[] { lblInvoiceId, txtInvoiceId, btnFindInvoice });
            this.Controls.Add(pnlTop);

            // --- زر تنفيذ الإرجاع ---
            btnReturnSelected = new Guna2Button { Dock = DockStyle.Bottom, Text = "تنفيذ إرجاع الأصناف المحددة", Height = 50, FillColor = Color.FromArgb(231, 76, 60), Font = new Font("Segoe UI", 12F, FontStyle.Bold), Enabled = false };
            btnReturnSelected.Click += BtnReturnSelected_Click;
            this.Controls.Add(btnReturnSelected);

            // --- جدول عرض أصناف الفاتورة ---
            dgvInvoiceItems = new Guna2DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            ApplyGunaGridTheme(dgvInvoiceItems);
            this.Controls.Add(dgvInvoiceItems);
            dgvInvoiceItems.BringToFront();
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
        // ==== تم نقل المنطق البرمجي الآمن والاحترافي كما هو بالكامل ====
        // ===================================================================================

        private void BtnFindInvoice_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInvoiceId.Text, out int orderId))
            {
                MessageBox.Show("الرجاء إدخال رقم فاتورة صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"
                    SELECT od.ProductID, p.ProductName, od.Quantity, od.UnitPrice
                    FROM Order_Details od
                    JOIN Products p ON od.ProductID = p.ProductID
                    JOIN Orders o ON od.OrderID = o.OrderID
                    WHERE od.OrderID = @OrderID AND o.InvoiceType = 'Sale'";

                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@OrderID", orderId);
                    adapter.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("لم يتم العثور على فاتورة مبيعات بهذا الرقم.", "غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnReturnSelected.Enabled = false;
                    dgvInvoiceItems.DataSource = null;
                }
                else
                {
                    dgvInvoiceItems.DataSource = dt;
                    dgvInvoiceItems.Columns["ProductID"].HeaderText = "رقم المنتج";
                    dgvInvoiceItems.Columns["ProductName"].HeaderText = "اسم المنتج";
                    dgvInvoiceItems.Columns["Quantity"].HeaderText = "الكمية المباعة";
                    dgvInvoiceItems.Columns["UnitPrice"].HeaderText = "سعر البيع";
                    btnReturnSelected.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل البحث عن الفاتورة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReturnSelected_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد منتج واحد على الأقل لإرجاعه.", "لم يتم التحديد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("هل أنت متأكد من إرجاع المنتجات المحددة إلى المخزون؟", "تأكيد الإرجاع", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.No) return;

            int orderId = int.Parse(txtInvoiceId.Text);

            using (var connection = new SqlConnection(AppSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    foreach (DataGridViewRow row in dgvInvoiceItems.SelectedRows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantityToReturn = Convert.ToInt32(row.Cells["Quantity"].Value);

                        // 1. إضافة سجل في جدول المرتجعات (إذا كان موجوداً)
                        // string queryReturn = "INSERT INTO Returns (OriginalOrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity)";
                        // using (var cmdReturn = new SqlCommand(queryReturn, connection, transaction)) { ... }

                        // 2. تحديث المخزون (إعادة الكمية)
                        string queryStock = "UPDATE Products SET QuantityInStock = QuantityInStock + @Quantity WHERE ProductID = @ProductID";
                        using (var cmdStock = new SqlCommand(queryStock, connection, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@Quantity", quantityToReturn);
                            cmdStock.Parameters.AddWithValue("@ProductID", productId);
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("تمت عملية الإرجاع وتحديث المخزون بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("فشل تنفيذ عملية الإرجاع: " + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}