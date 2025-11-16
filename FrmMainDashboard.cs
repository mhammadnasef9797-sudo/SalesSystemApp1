using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace SalesSystemApp
{
    public partial class FrmMainDashboard : Form
    {
        private Guna2Panel pnlSideMenu, pnlHeader, pnlMainContent;
        private Label lblAppName, lblWelcomeUser;
        private Guna2Button btnDashboard, btnProducts, btnCategories, btnSales, btnCustomers, btnSuppliers, btnReports, btnUsers, btnBackup, btnLogout;

        private readonly int _currentUserId;
        private readonly string _currentUserFullName;
        private readonly string _currentUserRole;

        // 🎨 لوحة الألوان الموحدة (نفس شاشة تسجيل الدخول)
        private Color TextColor = ColorTranslator.FromHtml("#838383");
        private Color BorderColor = ColorTranslator.FromHtml("#DDDDDB");
        private Color ButtonColor = ColorTranslator.FromHtml("#00A6A6");
        private Color BackgroundColor = Color.White;
        private Color SideMenuColor = ColorTranslator.FromHtml("#F7F7F7");
        private Color HeaderColor = ColorTranslator.FromHtml("#00A6A6");

        public FrmMainDashboard(int userId, string fullName, string role)
        {
            InitializeComponent();
            _currentUserId = userId;
            _currentUserFullName = fullName;
            _currentUserRole = role;

            SetupModernDashboard();
            ApplyPermissions();
            this.Shown += FrmMainDashboard_Shown;
        }

        private void FrmMainDashboard_Shown(object sender, EventArgs e)
        {
            btnDashboard.PerformClick();
        }

        private void SetupModernDashboard()
        {
            // إعدادات الفورم الأساسية
            this.Text = "الشاشة الرئيسية - منظومة المبيعات";
            this.BackColor = BackgroundColor;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1280, 800);
            this.WindowState = FormWindowState.Maximized;

            // 🔹 اللوحة الرئيسية للمحتوى
            pnlMainContent = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = BackgroundColor
            };
            this.Controls.Add(pnlMainContent);

            // 🔹 الترويسة العلوية
            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                FillColor = HeaderColor,
                Height = 60
            };
            pnlHeader.ShadowDecoration.Enabled = true;
            pnlHeader.ShadowDecoration.Depth = 3;
            this.Controls.Add(pnlHeader);

            // 🔹 القائمة الجانبية
            pnlSideMenu = new Guna2Panel
            {
                Dock = DockStyle.Right,
                FillColor = SideMenuColor,
                Width = 250,
                AutoScroll = true,
                Padding = new Padding(10, 20, 10, 20)
            };
            this.Controls.Add(pnlSideMenu);

            // 🔹 نص الترحيب
            lblWelcomeUser = new Label
            {
                Text = $"مرحباً: {_currentUserFullName}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            pnlHeader.Controls.Add(lblWelcomeUser);

            // 🔹 اسم النظام
            lblAppName = new Label
            {
                Text = "نظام المبيعات",
                ForeColor = ButtonColor,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };
            pnlSideMenu.Controls.Add(lblAppName);

            // 🔹 أزرار القائمة الجانبية
            int top = 90;
            int spacing = 55;

            btnDashboard = CreateGunaNavButton("لوحة المعلومات", top, (s, e) => LoadUserControl(new UC_Dashboard())); pnlSideMenu.Controls.Add(btnDashboard); top += spacing;
            btnProducts = CreateGunaNavButton("المنتجات", top, (s, e) => LoadUserControl(new UC_Products())); pnlSideMenu.Controls.Add(btnProducts); top += spacing;
            btnCategories = CreateGunaNavButton("الأصناف", top, (s, e) => new FrmCategories().ShowDialog()); pnlSideMenu.Controls.Add(btnCategories); top += spacing;
            btnSales = CreateGunaNavButton("نقطة البيع", top, (s, e) => LoadUserControl(new UC_POS())); pnlSideMenu.Controls.Add(btnSales); top += spacing;
            btnCustomers = CreateGunaNavButton("العملاء", top, (s, e) => LoadUserControl(new UC_Customers())); pnlSideMenu.Controls.Add(btnCustomers); top += spacing;
            btnSuppliers = CreateGunaNavButton("الموردين", top, (s, e) => LoadUserControl(new UC_Suppliers())); pnlSideMenu.Controls.Add(btnSuppliers); top += spacing;
            btnReports = CreateGunaNavButton("التقارير", top, (s, e) => LoadUserControl(new UC_Reports())); pnlSideMenu.Controls.Add(btnReports); top += spacing;
            btnUsers = CreateGunaNavButton("المستخدمين", top, (s, e) => LoadUserControl(new UC_Users())); pnlSideMenu.Controls.Add(btnUsers); top += spacing;
            btnBackup = CreateGunaNavButton("النسخ الاحتياطي", top, (s, e) => new FrmBackupRestore().ShowDialog()); pnlSideMenu.Controls.Add(btnBackup);
            top += spacing + 10;

            // 🔹 زر تسجيل الخروج
            btnLogout = new Guna2Button
            {
                Text = "تسجيل الخروج",
                Size = new Size(200, 45),
                Location = new Point(25, top + 20),
                FillColor = Color.White,
                ForeColor = ButtonColor,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BorderColor = ButtonColor,
                BorderThickness = 1,
                BorderRadius = 10,
                HoverState = { FillColor = ButtonColor, ForeColor = Color.White }
            };
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("هل أنت متأكد من تسجيل الخروج؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Application.Restart();
            };
            pnlSideMenu.Controls.Add(btnLogout);
        }

        private void ApplyPermissions()
        {
            if (_currentUserRole != "Admin")
            {
                btnSuppliers.Visible = false;
                btnReports.Visible = false;
                btnUsers.Visible = false;
                btnBackup.Visible = false;
            }
        }

        private Guna2Button CreateGunaNavButton(string text, int top, EventHandler clickEvent)
        {
            var btn = new Guna2Button
            {
                Text = text,
                Top = top,
                Left = 15,
                Width = 210,
                Height = 45,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                TextAlign = HorizontalAlignment.Right,
                BorderRadius = 8,
                Padding = new Padding(0, 0, 20, 0),
                FillColor = Color.Transparent,
                ForeColor = TextColor,
                BorderColor = BorderColor,
                BorderThickness = 1,
                HoverState = { FillColor = ButtonColor, ForeColor = Color.White }
            };
            btn.Click += clickEvent;
            return btn;
        }

        private void LoadUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Clear();
            pnlMainContent.Controls.Add(uc);
        }
    }
}
