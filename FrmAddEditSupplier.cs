using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAddEditSupplier : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2TextBox txtName, txtPhone, txtEmail, txtAddress;
        private Guna2Button btnSave, btnCancel;

        // متغيرات الحالة لتحديد وضع الفورم (إضافة أو تعديل)
        private bool isEditMode = false;
        private int supplierToEditId = 0;

        // المُنشئ الأول: يُستخدم في حالة "الإضافة"
        public FrmAddEditSupplier()
        {
            InitializeComponent();
            SetupModernUI("إضافة مورد جديد");
        }

        // المُنشئ الثاني: يُستخدم في حالة "التعديل"
        public FrmAddEditSupplier(int supplierId, string name, string phone, string email, string address)
        {
            InitializeComponent();
            isEditMode = true;
            supplierToEditId = supplierId;

            SetupModernUI("تعديل بيانات المورد");

            // ملء الحقول بالبيانات الحالية للمورد
            txtName.Text = name;
            txtPhone.Text = phone;
            txtEmail.Text = email;
            txtAddress.Text = address;

            btnSave.Text = "حفظ التعديلات"; // تغيير نص زر الحفظ
        }

        private void SetupModernUI(string title)
        {
            this.Text = title;
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 550);

            // لجعل الفورم بدون حواف وقابل للسحب
            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };

            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 80, Padding = new Padding(0, 20, 0, 0) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(lblTitle);
            this.Controls.Add(closeButton);

            // --- إنشاء الحقول الديناميكية ---
            int startY = 100;
            this.Controls.Add(CreateLabel("اسم المورد (*):", startY - 25));
            txtName = CreateTextBox(startY); this.Controls.Add(txtName); startY += 75;

            this.Controls.Add(CreateLabel("رقم الهاتف:", startY - 25));
            txtPhone = CreateTextBox(startY); this.Controls.Add(txtPhone); startY += 75;

            this.Controls.Add(CreateLabel("البريد الإلكتروني:", startY - 25));
            txtEmail = CreateTextBox(startY); this.Controls.Add(txtEmail); startY += 75;

            this.Controls.Add(CreateLabel("العنوان:", startY - 25));
            txtAddress = CreateTextBox(startY); this.Controls.Add(txtAddress);

            // --- أزرار الحفظ والإلغاء ---
            btnSave = new Guna2Button { Text = "حفظ", Location = new Point(180, 480), Size = new Size(220, 45), BorderRadius = 10, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Guna2Button { Text = "إلغاء", Location = new Point(50, 480), Size = new Size(120, 45), BorderRadius = 10, FillColor = Color.FromArgb(70, 75, 95), Font = new Font("Segoe UI", 11F) };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        // --- دوال مساعدة لإنشاء عناصر الواجهة لتقليل التكرار ---
        private Label CreateLabel(string text, int y) => new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.Gainsboro, Location = new Point(0, y), Width = 450, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 50, 0) };
        private Guna2TextBox CreateTextBox(int y) => new Guna2TextBox { Location = new Point(50, y), Width = 350, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White };

        // --- دالة الحفظ (الآن تدعم الإضافة والتعديل معًا) ---
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // التحقق من أن الحقل الإجباري ليس فارغًا
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المورد.", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            if (isEditMode)
            {
                // استعلام التحديث
                query = "UPDATE Suppliers SET SupplierName = @Name, Phone = @Phone, Email = @Email, Address = @Address WHERE SupplierID = @ID";
            }
            else
            {
                // استعلام الإضافة
                query = "INSERT INTO Suppliers (SupplierName, Phone, Email, Address) VALUES (@Name, @Phone, @Email, @Address)";
            }

            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text);
                    command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text);
                    command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text);

                    // إضافة بارامتر الرقم التعريفي فقط في حالة التعديل
                    if (isEditMode)
                    {
                        command.Parameters.AddWithValue("@ID", this.supplierToEditId);
                    }

                    connection.Open();
                    command.ExecuteNonQuery();

                    string message = isEditMode ? "تم تحديث بيانات المورد بنجاح!" : "تمت إضافة المورد بنجاح!";
                    MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK; // لإعلام الواجهة الرئيسية بالنجاح
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات المورد. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}