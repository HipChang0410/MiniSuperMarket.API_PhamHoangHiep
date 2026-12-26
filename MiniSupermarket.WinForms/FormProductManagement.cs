using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class ProductVm
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }

    public class CategoryVm
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class FormProductManagement : Form
    {
        private TextBox txtId = null!;
        private TextBox txtBarcode = null!;
        private TextBox txtProductName = null!;
        private NumericUpDown nudPrice = null!;
        private NumericUpDown nudStock = null!;
        private ComboBox cboCategory = null!;
        private DataGridView dgvProducts = null!;

        public FormProductManagement()
        {
            InitializeUI();
            this.Load += async (s, e) =>
            {
                await LoadCategoriesToComboAsync();
                await LoadProductsAsync();
            };
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.Padding = new Padding(15);

            var panelForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 165,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            txtId = new TextBox { Left = 100, Top = 15, Width = 80, ReadOnly = true };
            txtBarcode = new TextBox { Left = 290, Top = 15, Width = 180 };
            txtProductName = new TextBox { Left = 590, Top = 15, Width = 280 };

            nudPrice = new NumericUpDown { Left = 100, Top = 55, Width = 150, Maximum = 100000000, DecimalPlaces = 0, ThousandsSeparator = true };
            nudStock = new NumericUpDown { Left = 350, Top = 55, Width = 120, Maximum = 1000000 };
            cboCategory = new ComboBox { Left = 590, Top = 55, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };

            var btnAdd = CreateActionButton("Thêm mới", 100, 105, Color.FromArgb(40, 167, 69));
            btnAdd.Click += btnAdd_Click;

            var btnUpdate = CreateActionButton("Cập nhật", 220, 105, Color.FromArgb(41, 100, 180));
            btnUpdate.Click += btnUpdate_Click;

            var btnDelete = CreateActionButton("Xóa", 340, 105, Color.FromArgb(220, 53, 69));
            btnDelete.Click += btnDelete_Click;

            var btnRefresh = CreateActionButton("Làm mới", 460, 105, Color.Gray);
            btnRefresh.Click += async (s, e) => await LoadProductsAsync();

            panelForm.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã SP:", Left = 20, Top = 18, Width = 70 }, txtId,
                new Label { Text = "Mã vạch:", Left = 210, Top = 18, Width = 70 }, txtBarcode,
                new Label { Text = "Tên SP:", Left = 500, Top = 18, Width = 80 }, txtProductName,
                new Label { Text = "Giá bán:", Left = 20, Top = 58, Width = 70 }, nudPrice,
                new Label { Text = "Tồn kho:", Left = 270, Top = 58, Width = 70 }, nudStock,
                new Label { Text = "Nhóm hàng:", Left = 500, Top = 58, Width = 85 }, cboCategory,
                btnAdd, btnUpdate, btnDelete, btnRefresh
            });

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            dgvProducts.CellClick += dgvProducts_CellClick;

            this.Controls.Add(dgvProducts);
            this.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            this.Controls.Add(panelForm);
        }

        private Button CreateActionButton(string text, int left, int top, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 105,
                Height = 36,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryVm>>("categories");
                cboCategory.DataSource = categories;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductVm>>("products");
                dgvProducts.DataSource = products;
            }
            catch
            {
                // API products chưa có thì để trống bảng, không làm sập Form
                dgvProducts.DataSource = new List<ProductVm>();
            }
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? "";
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            if (decimal.TryParse(row.Cells["Price"].Value?.ToString(), out decimal price)) nudPrice.Value = price;
            if (decimal.TryParse(row.Cells["StockQuantity"].Value?.ToString(), out decimal stock)) nudStock.Value = stock;
            if (int.TryParse(row.Cells["CategoryId"].Value?.ToString(), out int catId)) cboCategory.SelectedValue = catId;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            var prod = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = cboCategory.SelectedValue is int cid ? cid : 1
            };

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("products", prod);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show($"Không thể thêm sản phẩm (HTTP {(int)res.StatusCode}).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);

            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = cboCategory.SelectedValue is int cid ? cid : 1
            };

            try
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show($"Cập nhật thất bại (HTTP {(int)res.StatusCode}).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show($"Xóa thất bại (HTTP {(int)res.StatusCode}).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}