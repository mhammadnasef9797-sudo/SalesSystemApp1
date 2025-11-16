using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAuth : Form
    {
        private Guna2TextBox txtUsername;
        private Guna2TextBox txtPassword;
        private Guna2Button btnLogin;

        // 🎨 لوحة الألوان الجديدة
        private Color TextColor = ColorTranslator.FromHtml("#838383");          // لون الخط
        private Color BorderColor = ColorTranslator.FromHtml("#DDDDDB");         // لون الفواصل أو الإطار
        private Color ButtonColor = ColorTranslator.FromHtml("#00A6A6");         // خلفية الأزرار
        private Color BackgroundColor = Color.White;                             // خلفية النموذج
        private Color InputBackgroundColor = Color.FromArgb(250, 250, 250);      // خلفية مربعات النص
        private Color PlaceholderColor = ColorTranslator.FromHtml("#BBBBBB");    // نص رمادي فاتح

        public FrmAuth()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            // إعدادات الفورم الأساسية
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = BackgroundColor;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(380, 550);

            var borderlessManager = new Guna2BorderlessForm
            {
                ContainerControl = this,
                BorderRadius = 20,
                ShadowColor = ButtonColor
            };

            var closeButton = new Guna2ControlBox
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FillColor = Color.Transparent,
                IconColor = TextColor,
                Location = new Point(this.Width - 40, 10)
            };
            this.Controls.Add(closeButton);

            var lblTitle = new Label
            {
                Text = "تسجيل الدخول",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = ButtonColor,
                Location = new Point(0, 80),
                Size = new Size(this.Width, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            txtUsername = new Guna2TextBox
            {
                PlaceholderText = "اسم المستخدم",
                Font = new Font("Segoe UI", 12F),
                BorderRadius = 15,
                FillColor = InputBackgroundColor,
                BorderColor = BorderColor,
                ForeColor = TextColor,
                PlaceholderForeColor = PlaceholderColor,
                BorderThickness = 1,
                Size = new Size(300, 50),
                Location = new Point((this.Width - 300) / 2, 200)
            };
            this.Controls.Add(txtUsername);

            txtPassword = new Guna2TextBox
            {
                PlaceholderText = "كلمة المرور",
                Font = new Font("Segoe UI", 12F),
                BorderRadius = 15,
                FillColor = InputBackgroundColor,
                BorderColor = BorderColor,
                ForeColor = TextColor,
                PlaceholderForeColor = PlaceholderColor,
                BorderThickness = 1,
                PasswordChar = '●',
                Size = new Size(300, 50),
                Location = new Point((this.Width - 300) / 2, 270)
            };
            this.Controls.Add(txtPassword);

            btnLogin = new Guna2Button
            {
                Name = "btnLogin",
                Text = "دخـــول",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BorderRadius = 15,
                FillColor = ButtonColor,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Size = new Size(300, 50),
                Location = new Point((this.Width - 300) / 2, 370)
            };

            // تأثير عند المرور على الزر
            btnLogin.HoverState.FillColor = ColorTranslator.FromHtml("#00C0C0");
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
        }

        // ====================================================================
        // ====> منطق تسجيل الدخول <====
        // ====================================================================
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT UserID, FullName, Role FROM Users WHERE Username=@username AND PasswordHash=@password";
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    command.Parameters.AddWithValue("@password", txtPassword.Text);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = Convert.ToInt32(reader["UserID"]);
                            string fullName = reader["FullName"]?.ToString() ?? "مستخدم";
                            string role = reader["Role"]?.ToString() ?? "User";

                            FrmMainDashboard dashboard = new FrmMainDashboard(userId, fullName, role);
                            dashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيح.", "فشل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تفاصيل الخطأ الكاملة: \n\n" + ex.ToString());
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                {
                    connection.Open();
                    MessageBox.Show("نجح الاتصال بقاعدة البيانات!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل الاتصال. \n\nالخطأ: \n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
