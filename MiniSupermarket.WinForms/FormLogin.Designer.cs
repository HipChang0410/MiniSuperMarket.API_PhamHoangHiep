namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(85, 25);
            this.lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";

            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(45, 85);
            this.lblUser.Text = "Tài khoản:";

            this.txtUser.Location = new System.Drawing.Point(125, 82);
            this.txtUser.Size = new System.Drawing.Size(220, 27);

            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(45, 128);
            this.lblPass.Text = "Mật khẩu:";

            this.txtPass.Location = new System.Drawing.Point(125, 125);
            this.txtPass.Size = new System.Drawing.Size(220, 27);
            this.txtPass.UseSystemPasswordChar = true;

            this.btnLogin.Location = new System.Drawing.Point(125, 175);
            this.btnLogin.Size = new System.Drawing.Size(120, 35);
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.AcceptButton = this.btnLogin;
            this.ClientSize = new System.Drawing.Size(400, 240);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.btnLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - MiniSupermarket";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}