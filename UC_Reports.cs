using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace SalesSystemApp
{
    public partial class UC_Reports : UserControl
    {
        public UC_Reports()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding(20);

            // --- إضافة عنوان رئيسي للوحة ---
            var lblTitle = new Label
            {
                Text = "لوحة التقارير",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 80,
                Padding = new Padding(0, 10, 0, 10)
            };
            this.Controls.Add(lblTitle);

            // --- استخدام FlowLayoutPanel لترتيب الأزرار ---
            FlowLayoutPanel pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.RightToLeft, // يبدأ الترتيب من اليمين
                RightToLeft = RightToLeft.Yes,
                // لضمان توسيط الأزرار عمودياً وأفقياً
                Anchor = AnchorStyles.None,
                AutoSize = true // السماح للوحة بتحديد حجمها بناءً على المحتوى
            };

            // حاوية لتوسيط الـ FlowLayoutPanel
            var pnlCenter = new Panel
            {
                Dock = DockStyle.Fill
            };
            pnlCenter.Controls.Add(pnlButtons);
            this.Controls.Add(pnlCenter);

            // --- إضافة أزرار التقارير العصرية ---
            var btnSalesReport = CreateReportButton("تقارير المبيعات والأرباح");
            btnSalesReport.Click += (s, e) => {
                using (var reportForm = new FrmSalesReport()) { reportForm.ShowDialog(); }
            };
            pnlButtons.Controls.Add(btnSalesReport);

            var btnInventoryReport = CreateReportButton("تقارير المخزون والجرد");
            btnInventoryReport.Click += (s, e) => {
                using (var reportForm = new FrmInventoryReport()) { reportForm.ShowDialog(); }
            };
            pnlButtons.Controls.Add(btnInventoryReport);

            var btnCustomerStatement = CreateReportButton("كشف حساب عميل");
            btnCustomerStatement.Click += (s, e) => {
                using (var reportForm = new FrmCustomerStatement()) { reportForm.ShowDialog(); }
            };
            pnlButtons.Controls.Add(btnCustomerStatement);

            // يمكن إضافة المزيد من الأزرار هنا بنفس الطريقة
        }

        private Guna2TileButton CreateReportButton(string text)
        {
            var btn = new Guna2TileButton
            {
                Text = text,
                // يمكنك إضافة أيقونة هنا عن طريق إلغاء التعليق وتحديد الصورة
                // Image = Properties.Resources.your_icon,
                // ImageSize = new Size(40, 40),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Color.FromArgb(60, 65, 85),
                Size = new Size(280, 140),
                Margin = new Padding(15),
                BorderRadius = 12,
                Cursor = Cursors.Hand
            };
            // إضافة تأثير جميل عند مرور الماوس
            btn.HoverState.FillColor = Color.FromArgb(0, 126, 249);
            return btn;
        }
    }
}