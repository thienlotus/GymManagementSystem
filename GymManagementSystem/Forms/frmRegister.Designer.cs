using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    partial class frmRegister
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Designer fields for controls
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlUserBox;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Panel userBottomBorder;
        private System.Windows.Forms.Panel pnlPassBox;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel passBottomBorder;
        private System.Windows.Forms.Panel pnlConfirmPassBox;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Panel confirmPassBottomBorder;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.LinkLabel lnkLoginHere;
        private System.Windows.Forms.Panel pnlImage;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Button btnClose;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Name = "frmRegister";
            this.Text = "frmRegister";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // instantiate controls
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlUserBox = new System.Windows.Forms.Panel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.userBottomBorder = new System.Windows.Forms.Panel();
            this.pnlPassBox = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.passBottomBorder = new System.Windows.Forms.Panel();
            this.pnlConfirmPassBox = new System.Windows.Forms.Panel();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.confirmPassBottomBorder = new System.Windows.Forms.Panel();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lnkLoginHere = new System.Windows.Forms.LinkLabel();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // pnlInfo
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlInfo.Width = 400;
            this.pnlInfo.BackColor = System.Drawing.Color.White;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Register";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(50, 30);

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Text = "Create your account";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(50, 66);

            // pnlUserBox
            this.pnlUserBox.Location = new System.Drawing.Point(50, 96);
            this.pnlUserBox.Size = new System.Drawing.Size(300, 38);
            this.pnlUserBox.BackColor = System.Drawing.Color.White;
            this.pnlUserBox.MouseEnter += new System.EventHandler(this.PnlUserBox_MouseEnter);
            this.pnlUserBox.MouseLeave += new System.EventHandler(this.PnlUserBox_MouseLeave);

            // txtUsername
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtUsername.ForeColor = System.Drawing.Color.Black;
            this.txtUsername.Location = new System.Drawing.Point(0, 8);
            this.txtUsername.Width = 300;

            // userBottomBorder
            this.userBottomBorder.Height = 1;
            this.userBottomBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.userBottomBorder.BackColor = System.Drawing.Color.LightGray;

            // pnlPassBox
            this.pnlPassBox.Location = new System.Drawing.Point(50, 154);
            this.pnlPassBox.Size = new System.Drawing.Size(300, 38);
            this.pnlPassBox.BackColor = System.Drawing.Color.White;
            this.pnlPassBox.MouseEnter += new System.EventHandler(this.PnlPassBox_MouseEnter);
            this.pnlPassBox.MouseLeave += new System.EventHandler(this.PnlPassBox_MouseLeave);

            // txtPassword
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(0, 8);
            this.txtPassword.Width = 300;

            // passBottomBorder
            this.passBottomBorder.Height = 1;
            this.passBottomBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.passBottomBorder.BackColor = System.Drawing.Color.LightGray;

            // pnlConfirmPassBox
            this.pnlConfirmPassBox.Location = new System.Drawing.Point(50, 212);
            this.pnlConfirmPassBox.Size = new System.Drawing.Size(300, 38);
            this.pnlConfirmPassBox.BackColor = System.Drawing.Color.White;
            this.pnlConfirmPassBox.MouseEnter += new System.EventHandler(this.PnlConfirmPassBox_MouseEnter);
            this.pnlConfirmPassBox.MouseLeave += new System.EventHandler(this.PnlConfirmPassBox_MouseLeave);

            // txtConfirmPassword
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.Black;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Location = new System.Drawing.Point(0, 8);
            this.txtConfirmPassword.Width = 300;

            // confirmPassBottomBorder
            this.confirmPassBottomBorder.Height = 1;
            this.confirmPassBottomBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.confirmPassBottomBorder.BackColor = System.Drawing.Color.LightGray;

            // btnRegister
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Text = "Register";
            this.btnRegister.Size = new System.Drawing.Size(300, 40);
            this.btnRegister.Location = new System.Drawing.Point(50, 270);
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(74, 74, 74);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.MouseEnter += new System.EventHandler(this.BtnRegister_MouseEnter);
            this.btnRegister.MouseLeave += new System.EventHandler(this.BtnRegister_MouseLeave);

            // lnkLoginHere
            this.lnkLoginHere.AutoSize = true;
            this.lnkLoginHere.Text = "Already have an account? Login here";
            this.lnkLoginHere.Location = new System.Drawing.Point(50, 320);
            this.lnkLoginHere.LinkColor = System.Drawing.Color.FromArgb(74, 74, 74);
            this.lnkLoginHere.Font = new System.Drawing.Font("Segoe UI", 9F);

            // pnlImage
            this.pnlImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlImage.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.pnlImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;

            // pbLogo
            this.pbLogo.Size = new System.Drawing.Size(260, 90);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;

            // btnClose
            this.btnClose.Text = "?";
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Size = new System.Drawing.Size(30, 28);
            this.btnClose.Location = new System.Drawing.Point(758, 8);
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            // assemble hierarchy
            this.pnlUserBox.Controls.Add(this.txtUsername);
            this.pnlUserBox.Controls.Add(this.userBottomBorder);
            this.pnlPassBox.Controls.Add(this.txtPassword);
            this.pnlPassBox.Controls.Add(this.passBottomBorder);
            this.pnlConfirmPassBox.Controls.Add(this.txtConfirmPassword);
            this.pnlConfirmPassBox.Controls.Add(this.confirmPassBottomBorder);

            this.pnlInfo.Controls.Add(this.lnkLoginHere);
            this.pnlInfo.Controls.Add(this.btnRegister);
            this.pnlInfo.Controls.Add(this.pnlConfirmPassBox);
            this.pnlInfo.Controls.Add(this.pnlPassBox);
            this.pnlInfo.Controls.Add(this.pnlUserBox);
            this.pnlInfo.Controls.Add(this.lblSubtitle);
            this.pnlInfo.Controls.Add(this.lblTitle);

            this.pnlImage.Controls.Add(this.pbLogo);

            this.Controls.Add(this.pnlImage);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.btnClose);

            // wire event handlers to methods implemented in code-behind
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            this.lnkLoginHere.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkLoginHere_LinkClicked);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
