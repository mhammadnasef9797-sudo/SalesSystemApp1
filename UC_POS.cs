using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_POS : UserControl
    {
        private Guna2DataGridView dgvInvoiceItems;
        private Guna2TextBox txtProductSearch;
        private Guna2ComboBox cmbCustomers;
        private Guna2Button btnPay;
        private Label lblValueTotal, lblValueItemsCount;

        private DataTable dtProducts = new DataTable();

        public UC_POS()
        {
            InitializeComponent();
            SetupModernUI();
            LoadInitialData();
        }

        // ===============================================================
        // ========== 🎨 1) تنسيق الواجهة SetupModernUI =================
        // ===============================================================
        private void SetupModernUI()
        {
            Color ColorDark = ColorTranslator.FromHtml("#2D3436");
            Color ColorGreen = ColorTranslator.FromHtml("#00B894");
            Color ColorWhite = ColorTranslator.FromHtml("#FFFFFF");

            this.BackColor = ColorDark;
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding(10);

            var pnlLeft = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.Transparent
            };

            var pnlRight = new Guna2Panel
            {
                Dock = DockStyle.Right,
                Width = 380,
                Padding = new Padding(10),
                FillColor = Color.FromArgb(45, 52, 54),
                BorderRadius = 12
            };

            this.Controls.Add(pnlLeft);
            this.Controls.Add(pnlRight);

            // العنوان + ComboBox العملاء
            var lblCustomer = new Guna2HtmlLabel
            {
                Text = "العميل",
                Dock = DockStyle.Top,
                Font = new Font("Almarai", 12, FontStyle.Bold),
                ForeColor = ColorWhite,
                Margin = new Padding(0, 5, 0, 5)
            };

            cmbCustomers = new Guna2ComboBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Almarai", 12),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 0, 20),
                BorderRadius = 10,
                FillColor = ColorDark,
                BorderColor = ColorGreen,
                ForeColor = ColorWhite
            };

            // البحث
            var lblSearch = new Guna2HtmlLabel
            {
                Text = "ابحث بالباركود أو اسم المنتج (Enter)",
                Dock = DockStyle.Top,
                Font = new Font("Almarai", 12, FontStyle.Bold),
                ForeColor = ColorWhite,
                Margin = new Padding(0, 5, 0, 5)
            };

            txtProductSearch = new Guna2TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Almarai", 14),
                PlaceholderText = "اكتب هنا...",
                BorderRadius = 10,
                FillColor = ColorDark,
                BorderColor = ColorGreen,
                ForeColor = ColorWhite
            };
            txtProductSearch.KeyDown += TxtProductSearch_KeyDown;

            // زر الدفع
            btnPay = new Guna2Button
            {
                Text = "دفـــع (F5)",
                Dock = DockStyle.Bottom,
                Height = 60,
                Font = new Font("Almarai", 16, FontStyle.Bold),
                FillColor = ColorGreen,
                BorderColor = ColorGreen,
                BorderRadius = 10,
                ForeColor = ColorWhite
            };
            btnPay.Click += BtnPay_Click;

            // Widgets (الإجمالي + عدد الأصناف)
            var totalWidget = CreateTotalWidget("الإجمالي النهائي", ColorGreen);
            lblValueTotal = (Label)totalWidget.Controls[1];
            totalWidget.Dock = DockStyle.Bottom;

            var itemsCountWidget = CreateTotalWidget("عدد الأصناف", ColorWhite);
            lblValueItemsCount = (Label)itemsCountWidget.Controls[1];
            itemsCountWidget.Dock = DockStyle.Bottom;

            pnlRight.Controls.Add(lblSearch);
            pnlRight.Controls.Add(txtProductSearch);
            pnlRight.Controls.Add(lblCustomer);
            pnlRight.Controls.Add(cmbCustomers);

            pnlRight.Controls.Add(btnPay);
            pnlRight.Controls.Add(totalWidget);
            pnlRight.Controls.Add(itemsCountWidget);

            // جدول الفاتورة
            dgvInvoiceItems = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            ApplyGunaGridTheme(dgvInvoiceItems);
            pnlLeft.Controls.Add(dgvInvoiceItems);

            dgvInvoiceItems.Columns.Add("ProductID", "ID");
            dgvInvoiceItems.Columns["ProductID"].Visible = false;
            dgvInvoiceItems.Columns.Add("ProductName", "اسم المنتج");
            dgvInvoiceItems.Columns.Add("Quantity", "الكمية");
            dgvInvoiceItems.Columns.Add("SalePrice", "السعر");
            dgvInvoiceItems.Columns.Add("Total", "الإجمالي");
        }

        // ===============================================================
        // ========== 🎨 2) تنسيق grid ApplyGunaGridTheme ================
        // ===============================================================
        private void ApplyGunaGridTheme(Guna2DataGridView dgv)
        {
            Color ColorDark = ColorTranslator.FromHtml("#2D3436");
            Color ColorGreen = ColorTranslator.FromHtml("#00B894");
            Color ColorWhite = ColorTranslator.FromHtml("#FFFFFF");

            dgv.BackgroundColor = ColorDark;
            dgv.GridColor = ColorGreen;
            dgv.BorderStyle = BorderStyle.None;

            dgv.ThemeStyle.HeaderStyle.BackColor = ColorGreen;
            dgv.ThemeStyle.HeaderStyle.ForeColor = ColorDark;
            dgv.ThemeStyle.HeaderStyle.Font = new Font("Almarai", 13, FontStyle.Bold);

            dgv.ThemeStyle.RowsStyle.BackColor = ColorDark;
            dgv.ThemeStyle.RowsStyle.ForeColor = ColorWhite;
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = ColorGreen;
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = ColorDark;
            dgv.ThemeStyle.RowsStyle.Font = new Font("Almarai", 14);

            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // ===============================================================
        // ========== 🎨 3) Widget تنسيق CreateTotalWidget ================
        // ===============================================================
        private Guna2Panel CreateTotalWidget(string title, Color titleColor)
        {
            Color ColorDark = ColorTranslator.FromHtml("#2D3436");
            Color ColorWhite = ColorTranslator.FromHtml("#FFFFFF");

            var widget = new Guna2Panel
            {
                Height = 85,
                BorderRadius = 12,
                FillColor = ColorDark,
                Padding = new Padding(5),
                Margin = new Padding(0, 10, 0, 10)
            };

            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Almarai", 12, FontStyle.Bold),
                ForeColor = titleColor,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblValue = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Almarai", 22, FontStyle.Bold),
                ForeColor = ColorWhite,
                TextAlign = ContentAlignment.MiddleCenter
            };

            widget.Controls.Add(lblValue);
            widget.Controls.Add(lblTitle);

            return widget;
        }


        // ===============================================================
        // ========= باقي الكود كما هو (بدون تعديل) ======================
        // ===============================================================

        private void LoadInitialData()
        {
            try
            {
                DataTable dtCustomers = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName", AppSettings.ConnectionString))
                {
                    adapter.Fill(dtCustomers);
                }

                DataRow cashCustomerRow = dtCustomers.NewRow();
                cashCustomerRow["CustomerID"] = 0;
                cashCustomerRow["CustomerName"] = "عميل نقدي";
                dtCustomers.Rows.InsertAt(cashCustomerRow, 0);

                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerID";
                cmbCustomers.DataSource = dtCustomers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل العملاء: " + ex.Message);
            }

            UpdateProductsCache();
        }

        private void UpdateProductsCache()
        {
            dtProducts.Clear();
            try
            {
                using (var adapter = new SqlDataAdapter("SELECT ProductID, ProductName, SalePrice, QuantityInStock FROM Products", AppSettings.ConnectionString))
                {
                    adapter.Fill(dtProducts);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحديث قائمة المنتجات: " + ex.Message);
            }
        }

        private void TxtProductSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            string searchText = txtProductSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText)) return;

            try
            {
                var productRow = dtProducts.AsEnumerable()
                    .FirstOrDefault(row =>
                        row.Field<string>("ProductName").Equals(searchText, StringComparison.OrdinalIgnoreCase) ||
                        row.Field<int>("ProductID").ToString() == searchText
                    );

                if (productRow != null)
                {
                    AddProductToInvoice(productRow);
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على المنتج.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message);
            }
            finally
            {
                txtProductSearch.Clear();
                txtProductSearch.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void AddProductToInvoice(DataRow productRow)
        {
            int productId = productRow.Field<int>("ProductID");
            string productName = productRow.Field<string>("ProductName");
            decimal salePrice = productRow.Field<decimal>("SalePrice");
            int stockQuantity = productRow.Field<int>("QuantityInStock");

            if (stockQuantity <= 0)
            {
                MessageBox.Show("كمية هذا المنتج في المخزن هي صفر.", "نفاد الكمية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
            {
                if (Convert.ToInt32(row.Cells["ProductID"].Value) == productId)
                {
                    int currentQuantity = Convert.ToInt32(row.Cells["Quantity"].Value);

                    if (currentQuantity + 1 > stockQuantity)
                    {
                        MessageBox.Show($"الكمية المطلوبة ({currentQuantity + 1}) أكبر من المتاحة ({stockQuantity}).", "كمية غير كافية");
                        return;
                    }

                    row.Cells["Quantity"].Value = currentQuantity + 1;
                    return;
                }
            }

            dgvInvoiceItems.Rows.Add(productId, productName, 1, salePrice.ToString("0.00"), salePrice.ToString("0.00"));
            CalculateTotals();
        }

        private void DgvInvoiceItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == dgvInvoiceItems.Columns["Quantity"].Index ||
                e.ColumnIndex == dgvInvoiceItems.Columns["SalePrice"].Index)
            {
                var row = dgvInvoiceItems.Rows[e.RowIndex];

                bool isQuantityValid = int.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out int quantity) && quantity > 0;
                bool isPriceValid = decimal.TryParse(Convert.ToString(row.Cells["SalePrice"].Value), out decimal price);

                if (isQuantityValid)
                {
                    int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                    var productRow = dtProducts.AsEnumerable().First(r => r.Field<int>("ProductID") == productId);
                    int stockQuantity = productRow.Field<int>("QuantityInStock");

                    if (quantity > stockQuantity)
                    {
                        MessageBox.Show($"الكمية المطلوبة ({quantity}) أكبر من المتاحة ({stockQuantity}).", "كمية غير كافية");
                        row.Cells["Quantity"].Value = stockQuantity;
                        quantity = stockQuantity;
                    }
                }
                else
                {
                    row.Cells["Quantity"].Value = 1;
                    quantity = 1;
                }

                if (isPriceValid)
                {
                    row.Cells["Total"].Value = (quantity * price).ToString("0.00");
                    CalculateTotals();
                }
            }
        }

        private void CalculateTotals()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
            {
                if (row.Cells["Total"].Value != null)
                    grandTotal += Convert.ToDecimal(row.Cells["Total"].Value);
            }

            lblValueTotal.Text = grandTotal.ToString("N2");
            lblValueItemsCount.Text = dgvInvoiceItems.Rows.Count.ToString();
        }

        private void DgvInvoiceItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvInvoiceItems.SelectedRows.Count > 0)
            {
                dgvInvoiceItems.Rows.Remove(dgvInvoiceItems.SelectedRows[0]);
            }
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceItems.Rows.Count == 0)
            {
                MessageBox.Show("لا يمكن حفظ فاتورة فارغة.", "فاتورة فارغة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCustomers.SelectedValue == null)
            {
                MessageBox.Show("الرجاء تحديد العميل.", "بيانات ناقصة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                $"الإجمالي المطلوب: {lblValueTotal.Text}\nهل تريد إتمام عملية البيع؟",
                "تأكيد الدفع",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.No) return;

            using (var connection = new SqlConnection(AppSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string queryOrder = "INSERT INTO Orders (OrderDate, TotalAmount, CustomerID, InvoiceType) " +
                                        "OUTPUT INSERTED.OrderID VALUES (GETDATE(), @Total, @CustomerID, 'Sale');";

                    int newOrderId;

                    using (var command = new SqlCommand(queryOrder, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Total", Convert.ToDecimal(lblValueTotal.Text));

                        int customerId = Convert.ToInt32(cmbCustomers.SelectedValue);
                        if (customerId == 0)
                            command.Parameters.AddWithValue("@CustomerID", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@CustomerID", customerId);

                        newOrderId = (int)command.ExecuteScalar();
                    }

                    foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal salePrice = Convert.ToDecimal(row.Cells["SalePrice"].Value);

                        string queryDetails =
                            "INSERT INTO Order_Details (OrderID, ProductID, Quantity, UnitPrice) VALUES " +
                            "(@OrderID, @ProductID, @Quantity, @UnitPrice);";

                        using (var commandDetails = new SqlCommand(queryDetails, connection, transaction))
                        {
                            commandDetails.Parameters.AddWithValue("@OrderID", newOrderId);
                            commandDetails.Parameters.AddWithValue("@ProductID", productId);
                            commandDetails.Parameters.AddWithValue("@Quantity", quantity);
                            commandDetails.Parameters.AddWithValue("@UnitPrice", salePrice);
                            commandDetails.ExecuteNonQuery();
                        }

                        string queryUpdateStock =
                            "UPDATE Products SET QuantityInStock = QuantityInStock - @Quantity WHERE ProductID = @ProductID;";

                        using (var commandUpdate = new SqlCommand(queryUpdateStock, connection, transaction))
                        {
                            commandUpdate.Parameters.AddWithValue("@Quantity", quantity);
                            commandUpdate.Parameters.AddWithValue("@ProductID", productId);
                            commandUpdate.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show($"تم حفظ الفاتورة بنجاح!\nرقم الفاتورة: {newOrderId}",
                        "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetPOS();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("حدث خطأ أثناء حفظ الفاتورة.\n" + ex.Message,
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ResetPOS()
        {
            dgvInvoiceItems.Rows.Clear();
            cmbCustomers.SelectedValue = 0;
            UpdateProductsCache();
            txtProductSearch.Focus();
        }
    }
}
