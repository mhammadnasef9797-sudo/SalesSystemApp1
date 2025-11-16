using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmPurchaseInvoice : Form
    {
        private Guna2ComboBox cmbSuppliers;
        private Guna2TextBox txtProductSearch;
        private ListBox lstSearchResults;
        private Guna2DataGridView dgvInvoiceItems;
        private Guna2Button btnSaveInvoice;
        private Label lblValueTotal;

        private DataTable dtProducts = new DataTable();

        public FrmPurchaseInvoice()
        {
            InitializeComponent();
            SetupModernUI();
            LoadInitialData();
        }

        private void SetupModernUI()
        {
            this.Text = "فاتورة مشتريات جديدة";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1200, 750);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(closeButton);

            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };

            var lblSupplier = new Label { Text = "المورد:", Location = new Point(1100, 30), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            cmbSuppliers = new Guna2ComboBox { Location = new Point(840, 25), Size = new Size(250, 36), BorderRadius = 8, FillColor = Color.FromArgb(60, 65, 85), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblSearch = new Label { Text = "ابحث عن منتج:", Location = new Point(710, 30), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            txtProductSearch = new Guna2TextBox { Location = new Point(400, 25), Size = new Size(300, 36), PlaceholderText = "اسم المنتج...", BorderRadius = 8, FillColor = Color.FromArgb(60, 65, 85), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White, Font = new Font("Segoe UI", 10F) };
            txtProductSearch.TextChanged += TxtProductSearch_TextChanged;
            txtProductSearch.KeyDown += TxtProductSearch_KeyDown;

            pnlTop.Controls.AddRange(new Control[] { lblSupplier, cmbSuppliers, lblSearch, txtProductSearch });
            this.Controls.Add(pnlTop);

            var pnlBottom = new Guna2Panel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(10), BackColor = Color.FromArgb(46, 51, 73) };
            btnSaveInvoice = new Guna2Button { Text = "حفظ الفاتورة", Dock = DockStyle.Right, Size = new Size(250, 60), BorderRadius = 10, Font = new Font("Segoe UI", 14F, FontStyle.Bold), FillColor = Color.FromArgb(46, 204, 113), Margin = new Padding(10, 10, 10, 10) };
            btnSaveInvoice.Click += BtnSaveInvoice_Click;

            var totalWidget = CreateTotalWidget("إجمالي الفاتورة", Color.FromArgb(0, 126, 249));
            lblValueTotal = (Label)totalWidget.Controls[1];
            totalWidget.Dock = DockStyle.Left;

            pnlBottom.Controls.AddRange(new Control[] { btnSaveInvoice, totalWidget });
            this.Controls.Add(pnlBottom);

            dgvInvoiceItems = new Guna2DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            ApplyGunaGridTheme(dgvInvoiceItems);
            dgvInvoiceItems.Columns.Add("ProductID", "الرقم");
            dgvInvoiceItems.Columns.Add("ProductName", "اسم المنتج");
            dgvInvoiceItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "الكمية" });
            dgvInvoiceItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "PurchasePrice", HeaderText = "سعر الشراء" });
            dgvInvoiceItems.Columns.Add("Total", "الإجمالي الفرعي");
            dgvInvoiceItems.Columns["ProductID"].ReadOnly = true;
            dgvInvoiceItems.Columns["ProductName"].ReadOnly = true;
            dgvInvoiceItems.Columns["Total"].ReadOnly = true;
            dgvInvoiceItems.CellValueChanged += DgvInvoiceItems_CellValueChanged;
            this.Controls.Add(dgvInvoiceItems);

            lstSearchResults = new ListBox { Visible = false, Width = 300, Height = 150, Location = new Point(400, pnlTop.Bottom), Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(60, 65, 85), ForeColor = Color.White, BorderStyle = BorderStyle.None };
            lstSearchResults.DoubleClick += LstSearchResults_DoubleClick;
            lstSearchResults.KeyDown += LstSearchResults_KeyDown;
            this.Controls.Add(lstSearchResults);

            dgvInvoiceItems.BringToFront();
            lstSearchResults.BringToFront();
        }

        // ---== التصحيح الأول هنا ==---
        private void LoadInitialData()
        {
            try
            {
                DataTable dtSuppliers = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName", AppSettings.ConnectionString)) { adapter.Fill(dtSuppliers); }

                DataRow placeholderRow = dtSuppliers.NewRow();
                placeholderRow["SupplierID"] = 0;
                placeholderRow["SupplierName"] = "اختر موردًا...";
                dtSuppliers.Rows.InsertAt(placeholderRow, 0);

                cmbSuppliers.DisplayMember = "SupplierName";
                cmbSuppliers.ValueMember = "SupplierID";
                cmbSuppliers.DataSource = dtSuppliers;
                cmbSuppliers.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل الموردين: " + ex.Message); }

            try
            {
                using (var adapter = new SqlDataAdapter("SELECT ProductID, ProductName FROM Products", AppSettings.ConnectionString)) { adapter.Fill(dtProducts); }
            }
            catch (Exception ex) { MessageBox.Show("فشل تحميل المنتجات: " + ex.Message); }
        }

        // ---== التصحيح الثاني هنا ==---
        private void TxtProductSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtProductSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText)) { lstSearchResults.Visible = false; return; }
            try
            {
                // استخدام IndexOf للبحث غير الحساس لحالة الأحرف (أكثر توافقية)
                var searchResults = dtProducts.AsEnumerable()
                    .Where(row => row.Field<string>("ProductName").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .CopyToDataTable();

                if (searchResults.Rows.Count > 0)
                {
                    lstSearchResults.DataSource = searchResults;
                    lstSearchResults.DisplayMember = "ProductName";
                    lstSearchResults.ValueMember = "ProductID";
                    lstSearchResults.Visible = true;
                }
                else { lstSearchResults.Visible = false; }
            }
            catch (InvalidOperationException) { lstSearchResults.Visible = false; }
        }

        private void TxtProductSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && lstSearchResults.Visible)
            {
                lstSearchResults.Focus();
                if (lstSearchResults.Items.Count > 0) lstSearchResults.SelectedIndex = 0;
            }
            else if (e.KeyCode == Keys.Enter && lstSearchResults.Visible && lstSearchResults.SelectedIndex != -1)
            {
                AddSelectedProductToInvoice();
                e.SuppressKeyPress = true;
            }
        }

        private void LstSearchResults_DoubleClick(object sender, EventArgs e) => AddSelectedProductToInvoice();
        private void LstSearchResults_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) AddSelectedProductToInvoice(); }

        private void AddSelectedProductToInvoice()
        {
            if (lstSearchResults.SelectedValue == null) return;
            int productId = Convert.ToInt32(lstSearchResults.SelectedValue);
            string productName = lstSearchResults.Text;
            foreach (DataGridViewRow row in dgvInvoiceItems.Rows) { if (Convert.ToInt32(row.Cells["ProductID"].Value) == productId) { MessageBox.Show("هذا المنتج مضاف بالفعل إلى الفاتورة.", "منتج مكرر"); return; } }
            dgvInvoiceItems.Rows.Add(productId, productName, 1, "0.00", "0.00");
            lstSearchResults.Visible = false;
            txtProductSearch.Clear();
            txtProductSearch.Focus();
        }

        private void DgvInvoiceItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvInvoiceItems.Columns["Quantity"].Index || e.ColumnIndex == dgvInvoiceItems.Columns["PurchasePrice"].Index)
            {
                var row = dgvInvoiceItems.Rows[e.RowIndex];
                bool isQuantityValid = int.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out int quantity);
                bool isPriceValid = decimal.TryParse(Convert.ToString(row.Cells["PurchasePrice"].Value), out decimal price);
                if (isQuantityValid && isPriceValid) { row.Cells["Total"].Value = (quantity * price).ToString("0.00"); CalculateGrandTotal(); }
            }
        }

        private void CalculateGrandTotal()
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dgvInvoiceItems.Rows) { if (row.Cells["Total"].Value != null) grandTotal += Convert.ToDecimal(row.Cells["Total"].Value); }
            lblValueTotal.Text = $"{grandTotal:N2}";
        }

        // ---== التصحيح الثالث (إضافة تحقق) هنا ==---
        private void BtnSaveInvoice_Click(object sender, EventArgs e)
        {
            if (cmbSuppliers.SelectedValue == null || Convert.ToInt32(cmbSuppliers.SelectedValue) == 0)
            {
                MessageBox.Show("الرجاء اختيار مورد لهذه الفاتورة.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (dgvInvoiceItems.Rows.Count == 0) { MessageBox.Show("لا يمكن حفظ فاتورة فارغة. الرجاء إضافة منتجات أولاً.", "فاتورة فارغة", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            using (var connection = new SqlConnection(AppSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    string queryOrder = "INSERT INTO Orders (OrderDate, TotalAmount, SupplierID, InvoiceType) OUTPUT INSERTED.OrderID VALUES (GETDATE(), @Total, @SupplierID, 'Purchase');";
                    int newOrderId;
                    using (var command = new SqlCommand(queryOrder, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Total", Convert.ToDecimal(lblValueTotal.Text));
                        command.Parameters.AddWithValue("@SupplierID", cmbSuppliers.SelectedValue);
                        newOrderId = (int)command.ExecuteScalar();
                    }

                    foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal purchasePrice = Convert.ToDecimal(row.Cells["PurchasePrice"].Value);

                        string queryDetails = "INSERT INTO Order_Details (OrderID, ProductID, Quantity, UnitPrice) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice);";
                        using (var commandDetails = new SqlCommand(queryDetails, connection, transaction)) { commandDetails.Parameters.AddWithValue("@OrderID", newOrderId); commandDetails.Parameters.AddWithValue("@ProductID", productId); commandDetails.Parameters.AddWithValue("@Quantity", quantity); commandDetails.Parameters.AddWithValue("@UnitPrice", purchasePrice); commandDetails.ExecuteNonQuery(); }

                        string queryUpdateStock = "UPDATE Products SET QuantityInStock = QuantityInStock + @Quantity, PurchasePrice = @PurchasePrice WHERE ProductID = @ProductID;";
                        using (var commandUpdate = new SqlCommand(queryUpdateStock, connection, transaction)) { commandUpdate.Parameters.AddWithValue("@Quantity", quantity); commandUpdate.Parameters.AddWithValue("@PurchasePrice", purchasePrice); commandUpdate.Parameters.AddWithValue("@ProductID", productId); commandUpdate.ExecuteNonQuery(); }
                    }

                    transaction.Commit();
                    MessageBox.Show("تم حفظ فاتورة المشتريات وتحديث المخزون بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("حدث خطأ فادح أثناء حفظ الفاتورة. لم يتم حفظ أي بيانات.\n" + ex.Message, "فشل الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
            dgv.RowTemplate.Height = 35;
        }

        private Guna2Panel CreateTotalWidget(string title, Color titleColor)
        {
            var widget = new Guna2Panel { Size = new Size(350, 80), BorderRadius = 10, FillColor = Color.FromArgb(24, 30, 54), Margin = new Padding(10) };
            var lblTitle = new Label { Text = title, Dock = DockStyle.Top, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = titleColor, Height = 35, TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(0, 5, 0, 0) };
            var lblValue = new Label { Text = "0.00", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };
            widget.Controls.AddRange(new Control[] { lblTitle, lblValue });
            return widget;
        }
    }
}