using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace SalesSystemApp
{
    public partial class FrmAddEditProduct : Form
    {
        // --- تعريف أدوات Guna العصرية ---
        private Guna2TextBox txtName;
        private Guna2NumericUpDown numSalePrice, numPurchasePrice, numQuantity;
        private Guna2ComboBox cmbCategory;
        private Guna2Button btnSave, btnCancel;

        // متغيرات الحالة
        private bool isEditMode = false;
        private int productToEditId = 0;

        // المُنشئ الأول: لوضع الإضافة
        public FrmAddEditProduct()
        {
            InitializeComponent();
            SetupModernUI("إضافة منتج جديد");
            LoadCategories();
        }

        // المُنشئ الثاني: لوضع التعديل
        public FrmAddEditProduct(int productId, string name, decimal price, decimal? purchasePrice, int quantity, object categoryId)
        {
            InitializeComponent();
            isEditMode = true;
            productToEditId = productId;

            SetupModernUI("تعديل بيانات المنتج");
            LoadCategories();

            // ملء الحقول بالبيانات القديمة
            txtName.Text = name;
            numSalePrice.Value = price;
            numPurchasePrice.Value = purchasePrice ?? 0;
            numQuantity.Value = quantity;
            if (categoryId != DBNull.Value && categoryId != null) cmbCategory.SelectedValue = categoryId;

            btnSave.Text = "حفظ التعديلات";
        }

        private void SetupModernUI(string title)
        {
            this.Text = title;
            this.BackColor = Color.FromArgb(24, 30, 54);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 600);

            var borderless = new Guna2BorderlessForm { ContainerControl = this, BorderRadius = 20, ShadowColor = Color.FromArgb(0, 126, 249) };

            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 80, Padding = new Padding(0, 20, 0, 0) };
            var closeButton = new Guna2ControlBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, FillColor = Color.Transparent, IconColor = Color.White };
            this.Controls.Add(lblTitle);
            this.Controls.Add(closeButton);

            int startY = 100;
            this.Controls.Add(CreateLabel("اسم المنتج:", startY - 25));
            txtName = CreateTextBox(startY); this.Controls.Add(txtName); startY += 75;

            this.Controls.Add(CreateLabel("سعر البيع:", startY - 25));
            numSalePrice = CreateNumericUpDown(startY); this.Controls.Add(numSalePrice); startY += 75;

            this.Controls.Add(CreateLabel("سعر الشراء (اختياري):", startY - 25));
            numPurchasePrice = CreateNumericUpDown(startY); this.Controls.Add(numPurchasePrice); startY += 75;

            this.Controls.Add(CreateLabel("الكمية في المخزون:", startY - 25));
            numQuantity = CreateNumericUpDown(startY, 0, 100000, 0); this.Controls.Add(numQuantity); startY += 75;

            this.Controls.Add(CreateLabel("الصنف:", startY - 25));
            cmbCategory = new Guna2ComboBox { Location = new Point(50, startY), Width = 350, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList, FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White };
            this.Controls.Add(cmbCategory);

            btnSave = new Guna2Button { Text = "حفظ", Location = new Point(180, 530), Size = new Size(220, 45), BorderRadius = 10, FillColor = Color.FromArgb(0, 126, 249), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Guna2Button { Text = "إلغاء", Location = new Point(50, 530), Size = new Size(120, 45), BorderRadius = 10, FillColor = Color.FromArgb(70, 75, 95), Font = new Font("Segoe UI", 11F) };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private Label CreateLabel(string text, int y) => new Label { Text = text, Font = new Font("Segoe UI", 10F), ForeColor = Color.Gainsboro, Location = new Point(0, y), Width = 450, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 50, 0) };
        private Guna2TextBox CreateTextBox(int y) => new Guna2TextBox { Location = new Point(50, y), Width = 350, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White };
        private Guna2NumericUpDown CreateNumericUpDown(int y, decimal min = 0, decimal max = 1000000, int decimalPlaces = 2) => new Guna2NumericUpDown { Location = new Point(50, y), Width = 350, Height = 40, BorderRadius = 8, Font = new Font("Segoe UI", 10F), Minimum = min, Maximum = max, DecimalPlaces = decimalPlaces, FillColor = Color.FromArgb(45, 51, 73), BorderColor = Color.FromArgb(70, 75, 95), ForeColor = Color.White, UpDownButtonFillColor = Color.FromArgb(0, 126, 249) };

        // ====> كود المنطق الكامل من مشروعك القديم <====
        private void LoadCategories()
        {
            try
            {
                DataTable dt = new DataTable();
                using (var adapter = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM Categories", AppSettings.ConnectionString))
                {
                    adapter.Fill(dt);
                }
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.DataSource = dt;

                if (!isEditMode && cmbCategory.Items.Count > 0)
                {
                    cmbCategory.SelectedIndex = -1; // لإظهار Placeholder Text
                    cmbCategory.Text = "اختر صنفاً...";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل قائمة الأصناف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || numSalePrice.Value <= 0 || cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("الرجاء إدخال اسم المنتج وسعر بيع صحيح واختيار صنف.", "بيانات غير مكتملة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            if (isEditMode)
            {
                query = "UPDATE Products SET ProductName = @Name, SalePrice = @Price, PurchasePrice = @PurchasePrice, QuantityInStock = @Quantity, CategoryID = @CatID WHERE ProductID = @ProductID";
            }
            else
            {
                query = "INSERT INTO Products (ProductName, SalePrice, PurchasePrice, QuantityInStock, CategoryID) VALUES (@Name, @Price, @PurchasePrice, @Quantity, @CatID)";
            }

            try
            {
                using (var connection = new SqlConnection(AppSettings.ConnectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Price", numSalePrice.Value);
                    command.Parameters.AddWithValue("@PurchasePrice", numPurchasePrice.Value > 0 ? numPurchasePrice.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Quantity", numQuantity.Value);
                    command.Parameters.AddWithValue("@CatID", cmbCategory.SelectedValue);

                    if (isEditMode)
                    {
                        command.Parameters.AddWithValue("@ProductID", this.productToEditId);
                    }

                    connection.Open();
                    command.ExecuteNonQuery();

                    string message = isEditMode ? "تم تحديث المنتج بنجاح!" : "تمت إضافة المنتج بنجاح!";
                    MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات المنتج. \n" + ex.Message, "خطأ فادح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}