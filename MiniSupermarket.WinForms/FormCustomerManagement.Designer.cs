namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            lblId = new Label();
            lblName = new Label();
            lblPhone = new Label();
            lblAddress = new Label();
            lblPoints = new Label();
            lblRank = new Label();
            lblKeyword = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // 1. Mã KH
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 25);
            lblId.Name = "lblId";
            lblId.Size = new Size(56, 20);
            lblId.Text = "Mã KH:";

            txtCustomerId.Location = new Point(135, 22);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(210, 27);

            // 2. Tên khách hàng
            lblName.AutoSize = true;
            lblName.Location = new Point(25, 65);
            lblName.Name = "lblName";
            lblName.Size = new Size(105, 20);
            lblName.Text = "Tên khách hàng:";

            txtCustomerName.Location = new Point(135, 62);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(210, 27);

            // 3. Số điện thoại
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(25, 105);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(94, 20);
            lblPhone.Text = "Số điện thoại:";

            txtPhoneNumber.Location = new Point(135, 102);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(210, 27);

            // 4. Địa chỉ
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(25, 145);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(53, 20);
            lblAddress.Text = "Địa chỉ:";

            txtAddress.Location = new Point(135, 142);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(210, 27);

            // 5. Điểm tích lũy
            lblPoints.AutoSize = true;
            lblPoints.Location = new Point(25, 185);
            lblPoints.Name = "lblPoints";
            lblPoints.Size = new Size(92, 20);
            lblPoints.Text = "Điểm tích lũy:";

            txtRewardPoints.Location = new Point(135, 182);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(210, 27);
            txtRewardPoints.Text = "0";

            // 6. Hạng thành viên
            lblRank.AutoSize = true;
            lblRank.Location = new Point(25, 225);
            lblRank.Name = "lblRank";
            lblRank.Size = new Size(71, 20);
            lblRank.Text = "Hạng thẻ:";

            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(135, 222);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(210, 28);

            // 7. Thanh Tìm kiếm
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(25, 275);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(65, 20);
            lblKeyword.Text = "Tìm kiếm:";

            txtKeyword.Location = new Point(135, 272);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên hoặc SĐT...";
            txtKeyword.Size = new Size(210, 27);

            btnSearch.Location = new Point(355, 270);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(85, 30);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;

            // 8. Các nút CRUD thẳng hàng phía dưới
            btnLoad.Location = new Point(25, 325);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 34);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            btnAdd.Location = new Point(130, 325);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 34);
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(235, 325);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 34);
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(340, 325);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            // 9. Bảng dữ liệu khách hàng bên phải
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(465, 22);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(620, 337);
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            ClientSize = new Size(1110, 385);
            Controls.Add(dgvCustomers);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(cboMembershipRank);
            Controls.Add(lblRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblPoints);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPhone);
            Controls.Add(txtCustomerName);
            Controls.Add(lblName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblId);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng Thân thiết";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblId;
        private Label lblName;
        private Label lblPhone;
        private Label lblAddress;
        private Label lblPoints;
        private Label lblRank;
        private Label lblKeyword;
    }
}