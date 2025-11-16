using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class UC_Users : UserControl
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2DataGridView dgvUsers;
        private Guna2TextBox txtSearch;
        private Guna2Button btnAdd, btnEdit, btnDelete;

        public UC_Users()
        {
            InitializeComponent();
            SetupModernUI();
            LoadUsers();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.Padding = new Padding(20);

            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            this.Controls.Add(pnlTop);

            // --- أزرار الإجراءات ---
            btnAdd = new Guna2Button { Text = "إضافة مستخدم", Dock = DockStyle.Right, Width = 150, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Guna2Button { Text = "تعديل", Dock = DockStyle.Right, Width = 120, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(255, 193, 7), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Guna2Button { Text = "حذف", Dock = DockStyle.Right, Width = 120, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(231, 76, 60), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(5) };
            btnDelete.Click += BtnDelete_Click;

            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);

            // --- مربع البحث ---
            txtSearch = new Guna2TextBox { PlaceholderText = "ابحث باسم المستخدم أو الاسم الكامل...", Dock = DockStyle.Left, Width = 300, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F) };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            pnlTop.Controls.Add(txtSearch);

            // --- جدول عرض البيانات ---
            dgvUsers = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ApplyGunaGridTheme(dgvUsers);
            dgvUsers.SelectionChanged += (s, e) => UpdateActionButtonsState();

            this.Controls.Add(dgvUsers);
            dgvUsers.BringToFront();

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
            bool isRowSelected = dgvUsers.SelectedRows.Count > 0;
            btnEdit.Enabled = isRowSelected;
            btnDelete.Enabled = isRowSelected;
        }

        private void LoadUsers()
        {
            try
            {
                // لا نختار كلمة المرور، لا يجب عرضها أبداً
                string query = "SELECT UserID, Username, FullName, Role FROM Users";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                dgvUsers.DataSource = dt;

                // إعادة تسمية الأعمدة
                if (dgvUsers.Columns["UserID"] != null) dgvUsers.Columns["UserID"].HeaderText = "الرقم";
                if (dgvUsers.Columns["Username"] != null) dgvUsers.Columns["Username"].HeaderText = "اسم المستخدم";
                if (dgvUsers.Columns["FullName"] != null) dgvUsers.Columns["FullName"].HeaderText = "الاسم الكامل";
                if (dgvUsers.Columns["Role"] != null) dgvUsers.Columns["Role"].HeaderText = "الصلاحية";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ تحميل بيانات المستخدمين: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                (dgvUsers.DataSource as DataTable).DefaultView.RowFilter =
                    $"Username LIKE '%{txtSearch.Text}%' OR FullName LIKE '%{txtSearch.Text}%'";
            }
            catch { /* تجاهل */ }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // نستخدم المُنشئ الخاص بالإضافة
            using (var addForm = new FrmAddEditUser())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            var row = dgvUsers.SelectedRows[0];
            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string username = row.Cells["Username"].Value.ToString();
            string fullName = row.Cells["FullName"].Value.ToString();
            string role = row.Cells["Role"].Value.ToString();

            // نستخدم المُنشئ الخاص بالتعديل ونمرر له البيانات
            using (var editForm = new FrmAddEditUser(userId, username, fullName, role))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
            string username = dgvUsers.SelectedRows[0].Cells["Username"].Value.ToString();

            // ====> الحفاظ على منطق الحماية الأساسي <====
            if (userId == 1)
            {
                MessageBox.Show("لا يمكن حذف حساب المدير العام (Admin).", "عملية غير مسموحة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"هل أنت متأكد من حذف المستخدم '{username}'؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Users WHERE UserID = @ID";
                    using (var connection = new SqlConnection(AppSettings.ConnectionString))
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", userId);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ حذف المستخدم: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}