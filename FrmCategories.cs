using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmCategories : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2DataGridView dgvCategories;
        private Guna2TextBox txtCategoryName;
        private Guna2Button btnSave, btnDelete;

        // متغير لتخزين ID الصنف المحدد للتعديل
        private int? selectedCategoryId = null;

        public FrmCategories()
        {
            InitializeComponent();
            SetupModernUI();
            LoadCategories();
        }

        private void SetupModernUI()
        {
            // --- إعدادات النافذة ---
            this.Text = "إدارة الأصناف";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(500, 550);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            this.Controls.Add(new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White });

            // --- الشريط العلوي (للإضافة والتعديل) ---
            var pnlTop = new Guna2Panel { Dock = DockStyle.Top, Height = 130, Padding = new Padding(20) };
            this.Controls.Add(pnlTop);

            txtCategoryName = new Guna2TextBox { PlaceholderText = "اكتب اسم الصنف هنا...", Location = new Point(20, 20), Width = 460, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White };

            btnSave = new Guna2Button { Text = "إضافة صنف جديد", Location = new Point(20, 70), Width = 225, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Guna2Button { Text = "حذف المحدد", Location = new Point(255, 70), Width = 225, Height = 40, BorderRadius = 8, FillColor = Color.FromArgb(231, 76, 60), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnDelete.Click += BtnDelete_Click;

            pnlTop.Controls.Add(txtCategoryName);
            pnlTop.Controls.Add(btnSave);
            pnlTop.Controls.Add(btnDelete);

            // --- جدول عرض البيانات ---
            dgvCategories = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ApplyGunaGridTheme(dgvCategories);
            dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
            // إضافة حدث للنقر في أي مكان لإلغاء التحديد
            dgvCategories.Click += (s, e) => ResetToAddingMode();

            this.Controls.Add(dgvCategories);
            dgvCategories.BringToFront();
        }

        private void ApplyGunaGridTheme(Guna2DataGridView dgv)
        {
            dgv.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(30, 35, 60);
            dgv.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgv.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(46, 51, 73);
            dgv.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(0, 126, 249);
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(60, 65, 85);
            dgv.BorderStyle = BorderStyle.None;
        }

        private void LoadCategories()
        {
            try
            {
                string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter(query, AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                dgvCategories.DataSource = dt;
                if (dgvCategories.Columns.Count > 0)
                {
                    dgvCategories.Columns["CategoryID"].HeaderText = "الرقم";
                    dgvCategories.Columns["CategoryName"].HeaderText = "اسم الصنف";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل الأصناف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count > 0)
            {
                var selectedRow = dgvCategories.SelectedRows[0];
                selectedCategoryId = Convert.ToInt32(selectedRow.Cells["CategoryID"].Value);
                txtCategoryName.Text = selectedRow.Cells["CategoryName"].Value.ToString();
                btnSave.Text = "حفظ التعديلات";
                btnSave.FillColor = Color.FromArgb(46, 204, 113); // Green color for edit mode
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show("الرجاء إدخال اسم الصنف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            if (selectedCategoryId.HasValue) // وضع التعديل
            {
                query = "UPDATE Categories SET CategoryName = @Name WHERE CategoryID = @ID";
            }
            else // وضع الإضافة
            {
                query = "INSERT INTO Categories (CategoryName) VALUES (@Name)";
            }

            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", categoryName);
                    if (selectedCategoryId.HasValue)
                    {
                        command.Parameters.AddWithValue("@ID", selectedCategoryId.Value);
                    }
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                ResetToAddingMode();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل حفظ الصنف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد صنف لحذفه.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show("هل أنت متأكد من حذف هذا الصنف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) return;

            try
            {
                int categoryId = Convert.ToInt32(dgvCategories.SelectedRows[0].Cells["CategoryID"].Value);
                string query = "DELETE FROM Categories WHERE CategoryID = @ID";
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", categoryId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                LoadCategories();
                ResetToAddingMode();
            }
            catch (SqlException)
            {
                MessageBox.Show("لا يمكن حذف هذا الصنف لأنه مرتبط بمنتجات موجودة بالفعل.", "عملية مرفوضة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل حذف الصنف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetToAddingMode()
        {
            selectedCategoryId = null;
            txtCategoryName.Clear();
            btnSave.Text = "إضافة صنف جديد";
            btnSave.FillColor = Color.FromArgb(0, 126, 249);
            dgvCategories.ClearSelection();
        }
    }
}