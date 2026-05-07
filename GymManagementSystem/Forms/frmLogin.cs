using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class frmLogin : Form
    {
        // Controls are declared in the Designer partial class (InitializeComponent)
        private int cornerRadius = 18;

        public frmLogin()
        {
            InitializeComponent();

            // base form settings
            this.DoubleBuffered = true;

            // Designer creates controls; perform runtime-only initialization here
            this.Load += FrmLogin_Load;
            this.Resize += FrmLogin_Resize;
        }

        // Add drop shadow where supported
        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x00020000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Remove placeholder text before validation
            if (username == "Username") username = "";
            if (password == "Password") password = "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Truy vấn kiểm tra tài khoản trong Database SQL Server
                string query = $"SELECT * FROM TaiKhoan WHERE TenDangNhap = '{username}' AND MatKhau = '{password}'";

                // Gọi class DatabaseHelper bạn đã tạo trong thư mục Core
                DataTable dt = Core.DatabaseHelper.GetData(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Lấy vai trò (Admin hoặc Staff) từ Database để chào
                    string vaiTro = dt.Rows[0]["VaiTro"].ToString();
                    MessageBox.Show($"Đăng nhập thành công! Chào mừng {vaiTro} {username}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Chuyển trang
                    this.Hide();
                    frmMain mainForm = new frmMain();
                    mainForm.ShowDialog();
                    this.Close(); // Đóng hẳn ứng dụng sau khi tắt trang chủ
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LnkRegisterHere_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form đăng ký
            frmRegister registerForm = new frmRegister();
            registerForm.ShowDialog();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // NÂNG CẤP: Tìm và load ảnh nền thông minh
            try
            {
                if (pnlImage.BackgroundImage == null)
                {
                    string startPath = Application.StartupPath;
                    string fileName = "background.jpg";

                    // Quét các đường dẫn có thể chứa ảnh (Thư mục chạy hoặc thư mục gốc source code)
                    string[] possiblePaths = {
                        Path.Combine(startPath, fileName),
                        Path.Combine(startPath, @"..\..\..\Resources", fileName), // .NET Core / .NET 5+
                        Path.Combine(startPath, @"..\..\Resources", fileName)     // .NET Framework
                    };

                    foreach (string path in possiblePaths)
                    {
                        if (File.Exists(path))
                        {
                            pnlImage.BackgroundImage = Image.FromFile(path);
                            pnlImage.BackgroundImageLayout = ImageLayout.Stretch; // Ép ảnh phủ kín vùng Panel
                            break;
                        }
                    }
                }
            }
            catch
            {
                // Fallback: use solid dark background if resource not found
                pnlImage.BackColor = Color.FromArgb(40, 40, 40);
            }

            // Create white text logo at runtime
            if (pbLogo != null && pbLogo.Image == null)
            {
                pbLogo.Image = CreateTextLogoImage("WORKFLOW", pbLogo.Width, pbLogo.Height, new Font("Segoe UI", 28F, FontStyle.Bold), Color.White);
            }

            // Position btnClose dynamically based on form size
            if (btnClose != null)
                btnClose.Location = new Point(this.ClientSize.Width - btnClose.Width - 12, 8);

            // Add placeholder text styling and keyboard handlers
            SetupTextBoxes();

            // Position logo
            CenterLogo();

            ApplyRoundedCorners();
        }

        private void SetupTextBoxes()
        {
            // Add placeholder text via TextChanged events or show hint text
            if (txtUsername != null)
            {
                txtUsername.Text = "Username";
                txtUsername.ForeColor = Color.LightGray;
                txtUsername.GotFocus += TxtUsername_GotFocus;
                txtUsername.LostFocus += TxtUsername_LostFocus;
                txtUsername.KeyDown += TxtUsername_KeyDown;
            }

            if (txtPassword != null)
            {
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.LightGray;
                txtPassword.GotFocus += TxtPassword_GotFocus;
                txtPassword.LostFocus += TxtPassword_LostFocus;
                txtPassword.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Return)
                    {
                        e.SuppressKeyPress = true;
                        BtnLogin_Click(btnLogin, EventArgs.Empty);
                    }
                    else if (e.KeyCode == Keys.Escape)
                    {
                        Application.Exit();
                    }
                };
            }
        }

        private void TxtUsername_GotFocus(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Username" && txtUsername.ForeColor == Color.LightGray)
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Black;
            }
        }

        private void TxtUsername_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Username";
                txtUsername.ForeColor = Color.LightGray;
            }
        }

        private void TxtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.SuppressKeyPress = true;
                txtPassword.Focus();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void TxtPassword_GotFocus(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password" && txtPassword.ForeColor == Color.LightGray)
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
            }
        }

        private void TxtPassword_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.LightGray;
            }
        }

        private void FrmLogin_Resize(object sender, EventArgs e)
        {
            // Maintain left panel as half width
            if (pnlInfo != null) pnlInfo.Width = this.ClientSize.Width / 2;
            if (btnClose != null) btnClose.Location = new Point(this.ClientSize.Width - btnClose.Width - 12, 8);
            CenterLogo();
            ApplyRoundedCorners();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(50, 50, 50);
        }

        private void BtnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(74, 74, 74);
        }

        private void PnlUserBox_MouseEnter(object sender, EventArgs e)
        {
            if (userBottomBorder != null) userBottomBorder.BackColor = Color.FromArgb(74, 74, 74);
        }

        private void PnlUserBox_MouseLeave(object sender, EventArgs e)
        {
            if (userBottomBorder != null) userBottomBorder.BackColor = Color.LightGray;
        }

        private void PnlPassBox_MouseEnter(object sender, EventArgs e)
        {
            if (passBottomBorder != null) passBottomBorder.BackColor = Color.FromArgb(74, 74, 74);
        }

        private void PnlPassBox_MouseLeave(object sender, EventArgs e)
        {
            if (passBottomBorder != null) passBottomBorder.BackColor = Color.LightGray;
        }

        private void CenterLogo()
        {
            if (pbLogo == null || pnlImage == null) return;
            pbLogo.Location = new Point((pnlImage.ClientSize.Width - pbLogo.Width) / 2, (pnlImage.ClientSize.Height - pbLogo.Height) / 2);
        }

        private Image CreateTextLogoImage(string text, int width, int height, Font font, Color foreColor)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                SizeF textSize = g.MeasureString(text, font);
                using (Brush b = new SolidBrush(foreColor))
                {
                    g.DrawString(text, font, b, (width - textSize.Width) / 2f, (height - textSize.Height) / 2f);
                }
            }
            return bmp;
        }

        #region Rounded corners interop
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        private void ApplyRoundedCorners()
        {
            try
            {
                IntPtr hrgn = CreateRoundRectRgn(0, 0, this.Width + 1, this.Height + 1, cornerRadius, cornerRadius);
                this.Region = Region.FromHrgn(hrgn);
                DeleteObject(hrgn);
            }
            catch { }
        }
        #endregion

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}