using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    public class FormPOS : Form
    {
        private TextBox txtBarcode = null!;
        private DataGridView dgvCart = null!;
        private TextBox txtCustomerPhone = null!;
        private Label lblTotalAmount = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;

        private readonly List<CartItemDto> _cart = new();

        public FormPOS()
        {
            InitializeUI();
            this.KeyPreview = true;
            this.KeyDown += FormPOS_KeyDown;
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.Padding = new Padding(15);

            var panelRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var lblPhone = new Label { Text = "SĐT Khách hàng thân thiết (F3):", Top = 20, Left = 20, Width = 300, Font = new Font("Segoe UI", 10) };
            txtCustomerPhone = new TextBox { Top = 45, Left = 20, Width = 300, Font = new Font("Segoe UI", 12) };

            var lblTotalTitle = new Label { Text = "TỔNG TIỀN THANH TOÁN:", Top = 100, Left = 20, Width = 300, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray };
            lblTotalAmount = new Label { Text = "0 đ", Top = 125, Left = 20, Width = 300, Height = 45, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.FromArgb(41, 100, 180) };

            var lblCash = new Label { Text = "Tiền khách đưa (VNĐ):", Top = 190, Left = 20, Width = 300, Font = new Font("Segoe UI", 10) };
            txtCashReceived = new TextBox { Top = 215, Left = 20, Width = 300, Font = new Font("Segoe UI", 12) };
            txtCashReceived.TextChanged += (s, e) => CalculateChange();

            var lblChangeTitle = new Label { Text = "Tiền thối lại:", Top = 265, Left = 20, Width = 300, Font = new Font("Segoe UI", 10) };
            lblChange = new Label { Text = "0 đ", Top = 290, Left = 20, Width = 300, Height = 35, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Black };

            btnCheckout = new Button
            {
                Text = "THANH TOÁN (F9)",
                Top = 360,
                Left = 20,
                Width = 300,
                Height = 50,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart = new Button
            {
                Text = "Hủy giỏ hàng (Esc)",
                Top = 420,
                Left = 20,
                Width = 300,
                Height = 40,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Click += (s, e) => ClearCart();

            panelRight.Controls.AddRange(new Control[]
            {
                lblPhone, txtCustomerPhone, lblTotalTitle, lblTotalAmount,
                lblCash, txtCashReceived, lblChangeTitle, lblChange, btnCheckout, btnClearCart
            });

            var panelLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 15, 0) };

            var panelTop = new Panel { Dock = DockStyle.Top, Height = 70 };
            var lblBarcode = new Label { Text = "Quét mã vạch Barcode rồi nhấn Enter (F2):", Dock = DockStyle.Top, Height = 25, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtBarcode = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 13) };
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            panelTop.Controls.Add(txtBarcode);
            panelTop.Controls.Add(lblBarcode);

            dgvCart = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };

            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelTop);

            this.Controls.Add(panelLeft);
            this.Controls.Add(panelRight);

            RefreshCartGrid();
        }

        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductLookupDto>>("products");
                var product = products?.FirstOrDefault(p => p.Barcode.Equals(barcode, StringComparison.OrdinalIgnoreCase));

                if (product == null)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm với mã vạch: {barcode}", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existing = _cart.FirstOrDefault(x => x.ProductId == product.ProductId);
                if (existing != null)
                {
                    if (existing.Quantity + 1 > product.StockQuantity)
                    {
                        MessageBox.Show("Số lượng trong kho không đủ để bán tiếp!", "Cảnh báo tồn kho",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existing.Quantity++;
                }
                else
                {
                    if (product.StockQuantity <= 0)
                    {
                        MessageBox.Show("Sản phẩm này đã hết hàng trong kho!", "Cảnh báo tồn kho",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        Barcode = product.Barcode,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }

                RefreshCartGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCartGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.Select(x => new
            {
                MaSP = x.ProductId,
                MaVach = x.Barcode,
                TenSanPham = x.ProductName,
                DonGia = $"{x.UnitPrice:N0} đ",
                SoLuong = x.Quantity,
                ThanhTien = $"{x.TotalPrice:N0} đ"
            }).ToList();

            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text.Trim(), out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            MessageBox.Show($"Thanh toán thành công hóa đơn {total:N0} đ!\n(Buổi 5 sẽ lưu hóa đơn vào SQL Server)",
                "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearCart(askConfirm: false);
        }

        private void ClearCart(bool askConfirm = true)
        {
            if (askConfirm && _cart.Count > 0)
            {
                var ok = MessageBox.Show("Bạn có chắc muốn xóa trắng giỏ hàng hiện tại?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ok != DialogResult.Yes) return;
            }
            _cart.Clear();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            RefreshCartGrid();
            txtBarcode.Focus();
        }

        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2) txtBarcode.Focus();
            else if (e.KeyCode == Keys.F3) txtCustomerPhone.Focus();
            else if (e.KeyCode == Keys.F9) btnCheckout.PerformClick();
            else if (e.KeyCode == Keys.Escape) ClearCart();
        }
    }
}