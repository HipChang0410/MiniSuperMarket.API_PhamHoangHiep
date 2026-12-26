using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormQuickReport : Form
    {
        private DateTimePicker dtpReportDate = null!;
        private Label lblTotalOrders = null!;
        private Label lblTotalRevenue = null!;
        private Label lblBestSeller = null!;

        public FormQuickReport()
        {
            InitializeUI();
            RunReport();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(245, 249, 246);
            this.Padding = new Padding(20);

            var panelFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            var lblDate = new Label { Text = "Chọn ngày báo cáo:", Left = 15, Top = 18, Width = 140, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(27, 67, 50) };
            dtpReportDate = new DateTimePicker { Left = 160, Top = 15, Width = 200, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };

            var btnRunReport = new Button
            {
                Text = "Xem báo cáo",
                Left = 380,
                Top = 12,
                Width = 130,
                Height = 35,
                BackColor = Color.FromArgb(64, 145, 108),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.Click += (s, e) => RunReport();

            panelFilter.Controls.AddRange(new Control[] { lblDate, dtpReportDate, btnRunReport });

            var panelCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 180,
                Padding = new Padding(0, 20, 0, 0),
                WrapContents = true
            };

            panelCards.Controls.Add(CreateKpiCard("TỔNG SỐ ĐƠN HÀNG", "0 đơn", Color.FromArgb(27, 67, 50), out lblTotalOrders));
            panelCards.Controls.Add(CreateKpiCard("TỔNG DOANH THU CA", "0 đ", Color.FromArgb(64, 145, 108), out lblTotalRevenue));
            panelCards.Controls.Add(CreateKpiCard("MÓN BÁN CHẠY NHẤT", "—", Color.FromArgb(230, 126, 34), out lblBestSeller));

            this.Controls.Add(panelCards);
            this.Controls.Add(panelFilter);
        }

        private Panel CreateKpiCard(string title, string value, Color bgColor, out Label valueLabel)
        {
            var card = new Panel
            {
                Width = 300,
                Height = 130,
                BackColor = bgColor,
                Margin = new Padding(0, 0, 20, 20),
                Padding = new Padding(15)
            };

            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void RunReport()
        {
            // Dữ liệu mô phỏng nhanh cho Buổi 4 - Tiệm Thực phẩm Hữu cơ Pure Food (sẽ nối bảng Orders ở Buổi 5)
            lblTotalOrders.Text = "24 đơn";
            lblTotalRevenue.Text = "4,850,000 đ";
            lblBestSeller.Text = "Cải bó xôi hữu cơ";
        }
    }
}