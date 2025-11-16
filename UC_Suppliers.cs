using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Suppliers : UserControl
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2DataGridView dgvSuppliers;
        private Guna2TextBox txtSearch;
        private Guna2Button btnAdd, btnEdit, btnDelete;

        public UC_Suppliers()
        {
            InitializeComponent();
            SetupModernUI();
            LoadSuppliers();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.Padding = new Padding(20);

            // --- الشريط العلوي (للأزرار والبحث) ---
            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            this.Controls.Add(pnlTop);

            // --- أزرار الإجراءات ---
            btnAdd = new Guna2Button { Text = "إضافة مورد", Dock = DockStyle.Right, Width = 150, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Guna2Button { Text = "تعديل", Dock = DockStyle.Right, Width = 120, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(255, 193, 7), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Guna2Button { Text = "حذف", Dock = DockStyle.Right, Width = 120, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(231, 76, 60), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnDelete.Click += BtnDelete_Click;

            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);

            // --- مربع البحث ---
            txtSearch = new Guna2TextBox { PlaceholderText = "ابحث بالاسم أو الهاتف...", Dock = DockStyle.Left, Width = 300, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F) };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            pnlTop.Controls.Add(txtSearch);

            // --- جدول عرض البيانات ---
            dgvSuppliers = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ApplyGunaGridTheme(dgvSuppliers);
            dgvSuppliers.SelectionChanged += (s, e) => UpdateActionButtonsState();

            this.Controls.Add(dgvSuppliers);
            dgvSuppliers.BringToFront(); // للتأكد من أن الجدول فوق الشريط العلوي

            UpdateActionButtonsState();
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

        private void UpdateActionButtonsState()
        {
            bool isRowSelected = dgvSuppliers.SelectedRows.Count > 0;
            btnEdit.Enabled = isRowSelected;
            btnDelete.Enabled = isRowSelected;
        }

        private void LoadSuppliers()
        {
            try
            {
                string query = "SELECT SupplierID, SupplierName, Phone, Email, Address FROM Suppliers";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                dgvSuppliers.DataSource = dt;

                // إعادة تسمية الأعمدة
                if (dgvSuppliers.Columns["SupplierID"] != null) dgvSuppliers.Columns["SupplierID"].HeaderText = "الرقم";
                if (dgvSuppliers.Columns["SupplierName"] != null) dgvSuppliers.Columns["SupplierName"].HeaderText = "اسم المورد";
                if (dgvSuppliers.Columns["Phone"] != null) dgvSuppliers.Columns["Phone"].HeaderText = "الهاتف";
                if (dgvSuppliers.Columns["Email"] != null) dgvSuppliers.Columns["Email"].HeaderText = "البريد الإلكتروني";
                if (dgvSuppliers.Columns["Address"] != null) dgvSuppliers.Columns["Address"].HeaderText = "العنوان";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ تحميل بيانات الموردين: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                (dgvSuppliers.DataSource as DataTable).DefaultView.RowFilter =
                    $"SupplierName LIKE '%{txtSearch.Text}%' OR Phone LIKE '%{txtSearch.Text}%'";
            }
            catch { /* تجاهل الأخطاء البسيطة أثناء الكتابة السريعة */ }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new FrmAddEditSupplier())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadSuppliers();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;

            var row = dgvSuppliers.SelectedRows[0];
            int supplierId = Convert.ToInt32(row.Cells["SupplierID"].Value);
            string name = row.Cells["SupplierName"].Value?.ToString() ?? "";
            string phone = row.Cells["Phone"].Value?.ToString() ?? "";
            string email = row.Cells["Email"].Value?.ToString() ?? "";
            string address = row.Cells["Address"].Value?.ToString() ?? "";

            using (var editForm = new FrmAddEditSupplier(supplierId, name, phone, email, address))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadSuppliers();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;

            string supplierName = dgvSuppliers.SelectedRows[0].Cells["SupplierName"].Value.ToString();
            var result = MessageBox.Show($"هل أنت متأكد من حذف المورد '{supplierName}'؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int supplierId = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["SupplierID"].Value);
                    string query = "DELETE FROM Suppliers WHERE SupplierID = @ID";
                    using (var connection = new SqlConnection(AppSettings.ConnectionString))
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", supplierId);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                    LoadSuppliers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ حذف المورد: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}