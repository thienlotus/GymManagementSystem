using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class frmRegister : Form
    {
        // Controls are declared in the Designer partial class (InitializeComponent)
        private int cornerRadius = 18;

        public frmRegister()
        {
            InitializeComponent();

            // base form settings
            this.DoubleBuffered = true;

            // Designer creates controls; perform runtime-only initialization here
            this.Load += FrmRegister_Load;
            this.Resize += FrmRegister_Resize;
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

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // Remove placeholder text before validation
            if (username == "Username") username = "";
            if (password == "Password") password = "";
            if (confirmPassword == "Confirm Password") confirmPassword = "";

            // Validation
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username không được bỏ trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (username.Length < 4)
            {
                MessageBox.Show("Username phải có ít nhất 4 ký tự!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu không khớp!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                // Kiểm tra username đã tồn tại chưa
                string checkQuery = $"SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = '{username}'";
                DataTable checkResult = Core.DatabaseHelper.GetData(checkQuery);

                if (checkResult != null && checkResult.Rows.Count > 0)
                {
                    int count = Convert.ToInt32(checkResult.Rows[0][0]);
                    if (count > 0)
                    {
                        MessageBox.Show("Username đã tồn tại! Vui lòng chọn username khác.", "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtUsername.Focus();
                        return;
                    }
                }

                // Thêm tài khoản mới vào Database
                string insertQuery = $"INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro) VALUES ('{username}', '{password}', 'Member')";

                if (Core.DatabaseHelper.ExecuteNonQuery(insertQuery))
                {
                    MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đăng ký thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmRegister_Load(object sender, EventArgs e)
        {
            // Load background image
            try
            {
                if (pnlImage.BackgroundImage == null)
                {
                    string startPath = System.Windows.Forms.Application.StartupPath;
                    string fileName = "background.jpg";

                    string[] possiblePaths = {
                        System.IO.Path.Combine(startPath, fileName),
                        System.IO.Path.Combine(startPath, @"..\..\..\Resources", fileName),
                        System.IO.Path.Combine(startPath, @"..\..\Resources", fileName)
                    };

                    foreach (string path in possiblePaths)
                    {
                        if (System.IO.File.Exists(path))
                        {
                            pnlImage.BackgroundImage = Image.FromFile(path);
                            pnlImage.BackgroundImageLayout = ImageLayout.Stretch;
                            break;
                        }
                    }
                }
            }
            catch
            {
                pnlImage.BackColor = Color.FromArgb(40, 40, 40);
            }

            // Create white text logo at runtime
            if (pbLogo != null && pbLogo.Image == null)
            {
                pbLogo.Image = CreateTextLogoImage("WORKFLOW", pbLogo.Width, pbLogo.Height, new Font("Segoe UI", 28F, FontStyle.Bold), Color.White);
            }

            // Position btnClose dynamically
            if (btnClose != null)
                btnClose.Location = new Point(this.ClientSize.Width - btnClose.Width - 12, 8);

            // Setup textboxes with placeholders
            SetupTextBoxes();

            // Position logo
            CenterLogo();

            ApplyRoundedCorners();
        }

        private void SetupTextBoxes()
        {
            // Username
            if (txtUsername != null)
            {
                txtUsername.Text = "Username";
                txtUsername.ForeColor = Color.LightGray;
                txtUsername.GotFocus += TxtUsername_GotFocus;
                txtUsername.LostFocus += TxtUsername_LostFocus;
                txtUsername.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Return)
                    {
                        e.SuppressKeyPress = true;
                        txtPassword.Focus();
                    }
                };
            }

            // Password
            if (txtPassword != null)
            {
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.LightGray;
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.GotFocus += TxtPassword_GotFocus;
                txtPassword.LostFocus += TxtPassword_LostFocus;
                txtPassword.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Return)
                    {
                        e.SuppressKeyPress = true;
                        txtConfirmPassword.Focus();
                    }
                };
            }

            // Confirm Password
            if (txtConfirmPassword != null)
            {
                txtConfirmPassword.Text = "Confirm Password";
                txtConfirmPassword.ForeColor = Color.LightGray;
                txtConfirmPassword.UseSystemPasswordChar = false;
                txtConfirmPassword.GotFocus += TxtConfirmPassword_GotFocus;
                txtConfirmPassword.LostFocus += TxtConfirmPassword_LostFocus;
                txtConfirmPassword.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Return)
                    {
                        e.SuppressKeyPress = true;
                        BtnRegister_Click(btnRegister, EventArgs.Empty);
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

        private void TxtPassword_GotFocus(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password" && txtPassword.ForeColor == Color.LightGray)
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void TxtPassword_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.LightGray;
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        private void TxtConfirmPassword_GotFocus(object sender, EventArgs e)
        {
            if (txtConfirmPassword.Text == "Confirm Password" && txtConfirmPassword.ForeColor == Color.LightGray)
            {
                txtConfirmPassword.Text = "";
                txtConfirmPassword.ForeColor = Color.Black;
                txtConfirmPassword.UseSystemPasswordChar = true;
            }
        }

        private void TxtConfirmPassword_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                txtConfirmPassword.Text = "Confirm Password";
                txtConfirmPassword.ForeColor = Color.LightGray;
                txtConfirmPassword.UseSystemPasswordChar = false;
            }
        }

        private void FrmRegister_Resize(object sender, EventArgs e)
        {
            if (pnlInfo != null) pnlInfo.Width = this.ClientSize.Width / 2;
            if (btnClose != null) btnClose.Location = new Point(this.ClientSize.Width - btnClose.Width - 12, 8);
            CenterLogo();
            ApplyRoundedCorners();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnRegister_MouseEnter(object sender, EventArgs e)
        {
            btnRegister.BackColor = Color.FromArgb(50, 50, 50);
        }

        private void BtnRegister_MouseLeave(object sender, EventArgs e)
        {
            btnRegister.BackColor = Color.FromArgb(74, 74, 74);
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

        private void PnlConfirmPassBox_MouseEnter(object sender, EventArgs e)
        {
            if (confirmPassBottomBorder != null) confirmPassBottomBorder.BackColor = Color.FromArgb(74, 74, 74);
        }

        private void PnlConfirmPassBox_MouseLeave(object sender, EventArgs e)
        {
            if (confirmPassBottomBorder != null) confirmPassBottomBorder.BackColor = Color.LightGray;
        }

        private void LnkLoginHere_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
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
    }
}
