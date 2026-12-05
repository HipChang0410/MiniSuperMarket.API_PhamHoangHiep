namespace MiniSupermarket.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnOpenCategory = new Button();
            btnOpenCustomer = new Button();
            SuspendLayout();
            // 
            // btnOpenCategory
            // 
            btnOpenCategory.Location = new Point(148, 155);
            btnOpenCategory.Name = "btnOpenCategory";
            btnOpenCategory.Size = new Size(177, 23);
            btnOpenCategory.TabIndex = 0;
            btnOpenCategory.Text = "Quản lý nhóm hàng";
            btnOpenCategory.UseVisualStyleBackColor = true;
            btnOpenCategory.Click += btnOpenCategory_Click;
            // 
            // btnOpenCustomer
            // 
            btnOpenCustomer.Location = new Point(403, 155);
            btnOpenCustomer.Name = "btnOpenCustomer";
            btnOpenCustomer.Size = new Size(177, 23);
            btnOpenCustomer.TabIndex = 1;
            btnOpenCustomer.Text = "Quản lý khách hàng";
            btnOpenCustomer.UseVisualStyleBackColor = true;
            btnOpenCustomer.Click += btnOpenCustomer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOpenCustomer);
            Controls.Add(btnOpenCategory);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnOpenCategory;
        private Button btnOpenCustomer;
    }
}
