using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;

namespace SalesSystemApp
{
    public partial class FrmBackupRestore : Form
    {
        private Guna2Button btnBackup, btnRestore;

        public FrmBackupRestore()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.Text = "النسخ الاحتياطي والاستعادة";
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(600, 350);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(closeButton);

            // ===================================================================================
            // ==== التصحيح النهائي: استخدام HTML للمحاذاة وهو الأسلوب الصحيح ====
            // ===================================================================================
            var lblTitle = new Guna2HtmlLabel
            {
                Text = "<div style='text-align: center;'>إدارة النسخ الاحتياطية</div>",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Padding = new Padding(0, 20, 0, 0),
                Height = 70,
                BackColor = Color.Transparent // لضمان عدم وجود خلفية
            };
            this.Controls.Add(lblTitle);

            var lblInfo = new Label
            {
                Text = "قم بإنشاء نسخة احتياطية لحماية بياناتك، أو قم باستعادة آخر نسخة محفوظة في حالة حدوث مشاكل.",
                Dock = DockStyle.Top,
                Height = 60,
                ForeColor = Color.Gainsboro,
                Font = new Font("Segoe UI", 10F),
                Padding = new Padding(30, 0, 30, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblInfo);

            // --- تصميم الأزرار ---
            btnBackup = new Guna2Button
            {
                Text = "إنشاء نسخة احتياطية الآن",
                Size = new Size(250, 100),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BorderRadius = 10,
                Location = new Point(310, 180)
            };
            btnBackup.Click += BtnBackup_Click;
            this.Controls.Add(btnBackup);

            btnRestore = new Guna2Button
            {
                Text = "استعادة نسخة احتياطية",
                Size = new Size(250, 100),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FillColor = Color.FromArgb(231, 76, 60),
                HoverState = { FillColor = Color.FromArgb(192, 57, 43) },
                BorderRadius = 10,
                Location = new Point(40, 180)
            };
            btnRestore.Click += BtnRestore_Click;
            this.Controls.Add(btnRestore);
        }

        // --- المنطق البرمجي (منقول كما هو) ---
        private void BtnBackup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Backup File|*.bak";
                sfd.FileName = $"SalesSystemDB_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                sfd.Title = "اختر مكان حفظ النسخة الاحتياطية";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(AppSettings.ConnectionString);
                        Server srv = new Server(new ServerConnection(builder.DataSource));
                        Backup bkp = new Backup() { Action = BackupActionType.Database, Database = builder.InitialCatalog, BackupSetName = "Full Backup", Initialize = true };
                        bkp.Devices.AddDevice(sfd.FileName, DeviceType.File);
                        bkp.SqlBackup(srv);

                        this.Cursor = Cursors.Default;
                        MessageBox.Show("تم إنشاء النسخة الاحتياطية بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("فشل إنشاء النسخة الاحتياطية:\n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("تحذير خطير!\n\nسيتم حذف جميع البيانات الحالية واستبدالها بالبيانات الموجودة في النسخة الاحتياطية.\n\nهل أنت متأكد أنك تريد المتابعة؟", "تأكيد عملية الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.No) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Backup File|*.bak";
                ofd.Title = "اختر ملف النسخة الاحتياطية للاستعادة";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(AppSettings.ConnectionString);
                        Server srv = new Server(new ServerConnection(builder.DataSource));
                        Restore res = new Restore() { Database = builder.InitialCatalog, Action = RestoreActionType.Database, ReplaceDatabase = true };
                        res.Devices.AddDevice(ofd.FileName, DeviceType.File);

                        srv.KillAllProcesses(builder.InitialCatalog);
                        res.SqlRestore(srv);

                        this.Cursor = Cursors.Default;
                        MessageBox.Show("تم استعادة قاعدة البيانات بنجاح!\nسيتم إعادة تشغيل البرنامج الآن لتطبيق التغييرات.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Application.Restart();
                    }
                    catch (Exception ex)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("فشل استعادة قاعدة البيانات:\n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}