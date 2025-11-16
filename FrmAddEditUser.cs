using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAddEditUser : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2TextBox txtFullName, txtUsername, txtPassword, txtConfirmPassword;
        private Guna2ComboBox cmbRole;
        private Guna2Button btnSave, btnCancel;

        // متغيرات الحالة
        private bool isEditMode = false;
        private int userToEditId = 0;

        // المُنشئ الأول: لوضع الإضافة
        public FrmAddEditUser()
        {
            InitializeComponent();
            SetupModernUI("إضافة مستخدم جديد");
        }

        // المُنشئ الثاني: لوضع التعديل
        public FrmAddEditUser(int userId, string username, string fullName, string role)
        {
            InitializeComponent();
            isEditMode = true;
            userToEditId = userId;

            SetupModernUI("تعديل بيانات المستخدم");

            // ملء الحقول بالبيانات القديمة
            txtFullName.Text = fullName;
            txtUsername.Text = username;
            cmbRole.SelectedItem = role;

            // لا يمكن تعديل اسم المستخدم للمدير العام
            if (userId == 1)
            {
                txtUsername.ReadOnly = true;
                txtUsername.FillColor = Color.FromArgb(60, 65, 85); // لون مختلف للإشارة إلى أنه غير قابل للتعديل
            }

            // في وضع التعديل، كلمة المرور اختيارية
            txtPassword.PlaceholderText = "اتركه فارغاً لعدم التغيير";
            btnSave.Text = "حفظ التعديلات";
        }

        private void SetupModernUI(string title)
        {
            this.Text = title;
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 640);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };

            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 80, Padding = new Padding(0, 20, 0, 0) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(lblTitle);
            this.Controls.Add(closeButton);

            // --- إنشاء الحقول الديناميكية ---
            int startY = 100;
            this.Controls.Add(CreateLabel("الاسم الكامل (*):", startY - 25));
            txtFullName = CreateTextBox(startY); this.Controls.Add(txtFullName); startY += 75;

            this.Controls.Add(CreateLabel("اسم المستخدم (*):", startY - 25));
            txtUsername = CreateTextBox(startY); this.Controls.Add(txtUsername); startY += 75;

            this.Controls.Add(CreateLabel("كلمة المرور (*):", startY - 25));
            txtPassword = CreateTextBox(startY); txtPassword.PasswordChar = '●'; this.Controls.Add(txtPassword); startY += 75;

            this.Controls.Add(CreateLabel("تأكيد كلمة المرور (*):", startY - 25));
            txtConfirmPassword = CreateTextBox(startY); txtConfirmPassword.PasswordChar = '●'; this.Controls.Add(txtConfirmPassword); startY += 75;

            this.Controls.Add(CreateLabel("الصلاحية (*):", startY - 25));
            cmbRole = new Guna2ComboBox { Location = new Point(50, startY), Width = 350, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Admin", "Cashier" }); // تحديد الصلاحيات المتاحة
            this.Controls.Add(cmbRole);

            // --- أزرار الحفظ والإلغاء ---
            btnSave = new Guna2Button { Text = "حفظ", Location = new Point(180, 570), Size = new Size(220, 45), BorderRadius = 10, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Guna2Button { Text = "إلغاء", Location = new Point(50, 570), Size = new Size(120, 45), BorderRadius = 10, FillColor = Color.FromArgb(70, 75, 95), Font = new Font("Segoe UI", 11F) };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private Label CreateLabel(string text, int y) => new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.Gainsboro, Location = new Point(0, y), Width = 450, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 50, 0) };
        private Guna2TextBox CreateTextBox(int y) => new Guna2TextBox { Location = new Point(50, y), Width = 350, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White };

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // --- التحقق من المدخلات ---
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("الرجاء ملء جميع الحقول المطلوبة (*).", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isEditMode && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("كلمة المرور مطلوبة عند إضافة مستخدم جديد.", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("كلمتا المرور غير متطابقتين.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- التحقق من عدم تكرار اسم المستخدم ---
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                {
                    string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND UserID != @UserID";
                    using (var command = new SqlCommand(checkUserQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Username", txtUsername.Text);
                        command.Parameters.AddWithValue("@UserID", isEditMode ? userToEditId : -1); // في الإضافة، تجاهل الشرط
                        connection.Open();
                        int userCount = (int)command.ExecuteScalar();
                        if (userCount > 0)
                        {
                            MessageBox.Show("اسم المستخدم هذا موجود بالفعل. الرجاء اختيار اسم آخر.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحقق من اسم المستخدم: " + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- بناء استعلام الحفظ ---
            string query;
            bool updatePassword = !string.IsNullOrEmpty(txtPassword.Text);

            if (isEditMode)
            {
                if (updatePassword)
                    query = "UPDATE Users SET Username = @Username, FullName = @FullName, PasswordHash = @PasswordHash, Role = @Role WHERE UserID = @ID";
                else
                    query = "UPDATE Users SET Username = @Username, FullName = @FullName, Role = @Role WHERE UserID = @ID";
            }
            else
            {
                query = "INSERT INTO Users (Username, FullName, PasswordHash, Role) VALUES (@Username, @FullName, @PasswordHash, @Role)";
            }

            // --- تنفيذ الاستعلام ---
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", txtUsername.Text);
                    command.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    command.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());

                    if (updatePassword)
                    {
                        command.Parameters.AddWithValue("@PasswordHash", ComputeSha256Hash(txtPassword.Text));
                    }
                    if (isEditMode)
                    {
                        command.Parameters.AddWithValue("@ID", this.userToEditId);
                    }

                    connection.Open();
                    command.ExecuteNonQuery();

                    string message = isEditMode ? "تم تحديث بيانات المستخدم بنجاح!" : "تمت إضافة المستخدم بنجاح!";
                    MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات المستخدم. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- دالة تشفير كلمة المرور (Hashing) ---
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}