namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // label1 - ID
            label1.AutoSize = true;
            label1.Location = new Point(25, 25);
            label1.Name = "label1";
            label1.Size = new Size(25, 20);
            label1.Text = "ID:";

            txtId.Location = new Point(130, 22);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(180, 27);

            // label2 - Tên nhóm hàng
            label2.AutoSize = true;
            label2.Location = new Point(25, 65);
            label2.Name = "label2";
            label2.Size = new Size(98, 20);
            label2.Text = "Tên nhóm hàng:";

            txtCategoryName.Location = new Point(130, 62);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(180, 27);

            // label3 - Mô tả
            label3.AutoSize = true;
            label3.Location = new Point(25, 105);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.Text = "Mô tả:";

            txtDescription.Location = new Point(130, 102);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(180, 27);

            // label4 - Tìm kiếm
            label4.AutoSize = true;
            label4.Location = new Point(25, 155);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.Text = "Từ khóa:";

            txtKeyword.Location = new Point(130, 152);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(180, 27);

            btnSearch.Location = new Point(325, 150);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;

            // Các nút CRUD
            btnLoad.Location = new Point(25, 200);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(85, 32);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            btnAdd.Location = new Point(120, 200);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 32);
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(215, 200);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 32);
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(310, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 32);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            // dgvCategories
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(435, 22);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(430, 250);
            dgvCategories.CellClick += dgvCategories_CellClick;

            // FormCategoryManagement
            ClientSize = new Size(890, 300);
            Controls.Add(dgvCategories);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private DataGridView dgvCategories;
    }
}