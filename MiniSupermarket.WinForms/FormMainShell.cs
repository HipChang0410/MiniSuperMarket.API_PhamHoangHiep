using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormMainShell : Form
    {
        private Panel panelSidebar = null!;
        private Panel panelTopHeader = null!;
        private Panel panelMainContent = null!;
        private Panel panelLogout = null!;

        private Label lblLogo = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;

        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Button btnLogout = null!;

        private Form? _activeForm;

        // Bảng màu Tiệm Thực phẩm Hữu cơ Pure Food
        private readonly Color _sidebarColor = Color.FromArgb(27, 67, 50);     // Xanh rừng đậm
        private readonly Color _activeBtnColor = Color.FromArgb(64, 145, 108); // Xanh lá tươi
        private readonly Color _contentBgColor = Color.FromArgb(245, 249, 246);// Trắng xanh dịu

        public FormMainShell()
        {
            InitializeShellUI();
            ApplyRolePermissions(SessionManager.CurrentRole);
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        private void InitializeShellUI()
        {
            this.ClientSize = new Size(1280, 720);
            this.MinimumSize = new Size(1024, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "PURE FOOD - Tiệm Thực phẩm Hữu cơ";

            // 1. panelSidebar (Dock = Left)
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = _sidebarColor
            };

            lblLogo = new Label
            {
                Text = "PURE FOOD\nOrganic Store",
                Dock = DockStyle.Top,
                Height = 95,
                ForeColor = Color.FromArgb(216, 243, 220),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnPOS = CreateMenuButton("🛒  Bán hàng POS");
            btnPOS.Click += (s, e) => OpenChildForm(new FormPOS(), "BÁN HÀNG TẠI QUẦY (POS) - PURE FOOD", btnPOS);

            btnCategory = CreateMenuButton("🌿  Danh mục Hữu cơ");
            btnCategory.Click += (s, e) => OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC THỰC PHẨM HỮU CƠ", btnCategory);

            btnProduct = CreateMenuButton("📦  Sản phẩm & Kho");
            btnProduct.Click += (s, e) => OpenChildForm(new FormProductManagement(), "QUẢN LÝ SẢN PHẨM & TỒN KHO", btnProduct);

            btnCustomer = CreateMenuButton("👥  Khách hàng");
            btnCustomer.Click += (s, e) => OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT", btnCustomer);

            btnReports = CreateMenuButton("📊  Báo cáo Doanh thu");
            btnReports.Click += btnReports_Click;

            btnUserManage = CreateMenuButton("🛡  Quản trị Người dùng");
            btnUserManage.Click += (s, e) => OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN & PHÂN QUYỀN", btnUserManage);

            // Panel đáy chứa nút Đăng xuất
            panelLogout = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(18, 46, 34)
            };

            btnLogout = new Button
            {
                Text = "🚪  Đăng xuất",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(255, 173, 173),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += btnLogout_Click;
            panelLogout.Controls.Add(btnLogout);

            // Thêm control vào Sidebar theo thứ tự Dock.Top ngược từ dưới lên
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelLogout);

            // 2. panelTopHeader (Dock = Top)
            panelTopHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };

            lblTitle = new Label
            {
                Text = "BÀN LÀM VIỆC - PURE FOOD",
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 600,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = _sidebarColor,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            string displayName = string.IsNullOrEmpty(SessionManager.CurrentFullName)
                ? SessionManager.CurrentUsername
                : SessionManager.CurrentFullName;

            lblUserInfo = new Label
            {
                Text = $"Nhân viên: {displayName}  |  Vai trò: {SessionManager.CurrentRole}",
                Dock = DockStyle.Right,
                AutoSize = false,
                Width = 420,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0)
            };

            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);

            // 3. panelMainContent (Dock = Fill)
            panelMainContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _contentBgColor
            };

            // QUY TẮC Z-ORDER BẮT BUỘC: Fill -> Top -> Left
            this.Controls.Add(panelMainContent);
            this.Controls.Add(panelTopHeader);
            this.Controls.Add(panelSidebar);
        }

        private Button CreateMenuButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = _sidebarColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = _sidebarColor;
                }
            }
            activeButton.BackColor = _activeBtnColor;
        }

        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
            }

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            lblTitle.Text = screenTitle.ToUpper();
            childForm.BringToFront();
            childForm.Show();
        }

        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                default:
                    btnPOS.Visible = false;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    MessageBox.Show("Vai trò không hợp lệ!", "Từ chối truy cập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                case "WAREHOUSE":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC THỰC PHẨM HỮU CƠ", btnCategory);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
                    break;
            }
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            // Bảo vệ phân quyền 2 lớp ở cấp Action
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của Pure Food!",
                    "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU PURE FOOD", btnReports);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Xác nhận đăng xuất khỏi hệ thống Pure Food?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.Hide();
                using var loginForm = new FormLogin();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    var newShell = new FormMainShell();
                    newShell.FormClosed += (s, args) => this.Close();
                    newShell.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}