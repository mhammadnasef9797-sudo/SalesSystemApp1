using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms; // <--- مهم
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Products : UserControl
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2DataGridView dgvProducts;
        private Guna2TextBox txtSearch;
        private Guna2Button btnAdd, btnEdit, btnDelete;

        public UC_Products()
        {
            InitializeComponent();
            SetupModernUI();
            LoadProducts();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.Padding = new Padding(20);

            // --- الشريط العلوي (للأزرار والبحث) ---
            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            this.Controls.Add(pnlTop);

            // --- أزرار الإجراءات ---
            btnAdd = new Guna2Button { Text = "إضافة منتج", Dock = DockStyle.Right, Width = 150, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Guna2Button { Text = "تعديل", Dock = DockStyle.Right, Width = 120, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(255, 193, 7), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Guna2Button { Text = "حذف", Dock = DockStyle.Right, Width = 120, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(231, 76, 60), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnDelete.Click += BtnDelete_Click;

            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);

            // --- مربع البحث ---
            txtSearch = new Guna2TextBox { PlaceholderText = "ابحث هنا...", Dock = DockStyle.Left, Width = 300, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F) };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            pnlTop.Controls.Add(txtSearch);

            // --- جدول عرض البيانات ---
            dgvProducts = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            // تطبيق المظهر العصري للجدول
            ApplyGunaGridTheme(dgvProducts);
            dgvProducts.SelectionChanged += (s, e) => UpdateActionButtonsState();

            this.Controls.Add(dgvProducts);
            dgvProducts.BringToFront(); // للتأكد من أنه تحت الشريط العلوي

            UpdateActionButtonsState(); // التحديث الأولي لحالة الأزرار
        }

        // دالة لتطبيق مظهر موحد على جداول Guna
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

        private void UpdateActionButtonsState()
        {
            bool isRowSelected = dgvProducts.SelectedRows.Count > 0;
            btnEdit.Enabled = isRowSelected;
            btnDelete.Enabled = isRowSelected;
        }

        private void LoadProducts()
        {
            // نفس الكود القديم لأنه ممتاز
            string query = "SELECT p.ProductID, p.ProductName, c.CategoryName, p.PurchasePrice, p.SalePrice, p.QuantityInStock, p.CategoryID FROM Products p LEFT JOIN Categories c ON p.CategoryID = c.CategoryID";
            try
            {
                DataTable dataTable = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString)) { adapter.Fill(dataTable); }
                dgvProducts.DataSource = dataTable;

                // إعادة تسمية الأعمدة (إذا كانت موجودة)
                if (dgvProducts.Columns["ProductID"] != null) dgvProducts.Columns["ProductID"].HeaderText = "الرقم";
                if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"].HeaderText = "اسم المنتج";
                // ... أكمل لبقية الأعمدة
            }
            catch (Exception ex) { MessageBox.Show("خطأ تحميل البيانات: " + ex.Message); }
        }

        // --- دوال الأحداث (تبقى كما هي في المنطق) ---
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // سنقوم بإنشاء FrmAddEditProduct لاحقاً
            using (var addForm = new FrmAddEditProduct())
            {
                if (addForm.ShowDialog() == DialogResult.OK) { LoadProducts(); }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            // نفس الكود القديم
            if (dgvProducts.SelectedRows.Count == 0) return;
            var row = dgvProducts.SelectedRows[0];
            int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
            // ... أكمل بقية الكود لاستخراج البيانات من الصف المحدد

            // using (var editForm = new FrmAddEditProduct(productId, ...))
            // {
            //     if (editForm.ShowDialog() == DialogResult.OK) { LoadProducts(); }
            // }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            // نفس الكود القديم
            if (dgvProducts.SelectedRows.Count == 0) return;
            // ... أكمل بقية كود الحذف والتأكيد
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                (dgvProducts.DataSource as DataTable).DefaultView.RowFilter =
                    $"ProductName LIKE '%{txtSearch.Text}%' OR CategoryName LIKE '%{txtSearch.Text}%'";
            }
            catch (Exception) { /* تجاهل الأخطاء أثناء الكتابة السريعة */ }
        }
    }
}