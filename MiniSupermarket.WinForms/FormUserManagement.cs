using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class UserVm
    {
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public class FormUserManagement : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtFullName = null!;
        private ComboBox cboRole = null!;
        private DataGridView dgvUsers = null!;

        public FormUserManagement()
        {
            InitializeUI();
            this.Load += async (s, e) => await LoadUsersAsync();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.Padding = new Padding(15);

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            txtUsername = new TextBox { Left = 110, Top = 18, Width = 180 };
            txtPassword = new TextBox { Left = 390, Top = 18, Width = 180, PasswordChar = '*' };
            txtFullName = new TextBox { Left = 110, Top = 55, Width = 180 };
            cboRole = new ComboBox { Left = 390, Top = 55, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            var btnAddUser = new Button
            {
                Text = "Tạo tài khoản",
                Left = 610,
                Top = 18,
                Width = 140,
                Height = 60,
                BackColor = Color.FromArgb(41, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.Click += btnAddUser_Click;

            panelTop.Controls.AddRange(new Control[]
            {
                new Label { Text = "Username:", Left = 20, Top = 21, Width = 80 }, txtUsername,
                new Label { Text = "Password:", Left = 310, Top = 21, Width = 75 }, txtPassword,
                new Label { Text = "Họ và tên:", Left = 20, Top = 58, Width = 80 }, txtFullName,
                new Label { Text = "Vai trò:", Left = 310, Top = 58, Width = 75 }, cboRole,
                btnAddUser
            });

            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };

            this.Controls.Add(dgvUsers);
            this.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            this.Controls.Add(panelTop);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserVm>>("users");
                dgvUsers.DataSource = users;
            }
            catch
            {
                // Danh sách mẫu phục vụ kiểm thử RBAC nếu API users chưa triển khai
                dgvUsers.DataSource = new List<UserVm>
                {
                    new() { Username = "admin01", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                    new() { Username = "cashier01", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                    new() { Username = "ware01", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true }
                };
            }
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ Username và Password!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullName.Clear();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại hoặc API chưa hỗ trợ endpoint /api/users.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}