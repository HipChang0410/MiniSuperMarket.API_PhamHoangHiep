using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7066/api/")
        };

        public FormLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            var payload = new
            {
                Username = txtUser.Text.Trim(),
                Password = txtPass.Text
            };

            try
            {
                var response = await _client.PostAsJsonAsync("auth/login", payload);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                    SessionManager.JwtToken = json.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = json.GetProperty("role").GetString() ?? string.Empty;

                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    var mainForm = new FormCategoryManagement();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối đến Server API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}