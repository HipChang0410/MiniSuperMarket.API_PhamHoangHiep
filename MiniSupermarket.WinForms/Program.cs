using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var loginForm = new FormLogin();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(CreateMenuForm());
            }
        }

        private static Form CreateMenuForm()
        {
            var menu = new Form
            {
                Text = "MiniSupermarket - Menu chức năng",
                Size = new Size(420, 250),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblTitle = new Label
            {
                Text = $"Xin chào ({SessionManager.CurrentRole})!\nChọn chức năng bạn muốn mở:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };

            var btnCategory = new Button
            {
                Text = "Quản lý Nhóm hàng (Categories)",
                Font = new Font("Segoe UI", 10),
                Size = new Size(320, 45),
                Location = new Point(42, 85),
                Cursor = Cursors.Hand
            };
            btnCategory.Click += (s, e) =>
            {
                menu.Hide();
                using var f = new FormCategoryManagement();
                f.ShowDialog();
                menu.Show();
            };

            var btnCustomer = new Button
            {
                Text = "Quản lý Khách hàng (Customers)",
                Font = new Font("Segoe UI", 10),
                Size = new Size(320, 45),
                Location = new Point(42, 140),
                Cursor = Cursors.Hand
            };
            btnCustomer.Click += (s, e) =>
            {
                menu.Hide();
                using var f = new FormCustomerManagement();
                f.ShowDialog();
                menu.Show();
            };

            menu.Controls.Add(lblTitle);
            menu.Controls.Add(btnCategory);
            menu.Controls.Add(btnCustomer);

            return menu;
        }
    }
}