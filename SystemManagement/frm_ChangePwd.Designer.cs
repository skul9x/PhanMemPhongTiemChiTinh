namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000018 RID: 24
	public partial class frm_ChangePwd : global::System.Windows.Forms.Form
	{
		// Token: 0x06000191 RID: 401 RVA: 0x000112F0 File Offset: 0x0000F6F0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				bool flag = this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00011578 File Offset: 0x0000F978
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_ChangePwd));
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtOldPwd = new global::System.Windows.Forms.TextBox();
			this.txtConfirm = new global::System.Windows.Forms.TextBox();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.txtNewPwd = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label6 = new global::System.Windows.Forms.Label();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdLogin = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.GroupBox1.SuspendLayout();
			this.SuspendLayout();
			this.GroupBox1.Controls.Add(this.txtOldPwd);
			this.GroupBox1.Controls.Add(this.txtConfirm);
			this.GroupBox1.Controls.Add(this.Label4);
			this.GroupBox1.Controls.Add(this.txtNewPwd);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.Label2);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(3, 57);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(339, 114);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 0;
			this.GroupBox1.TabStop = false;
			this.txtOldPwd.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtOldPwd = this.txtOldPwd;
			location = new global::System.Drawing.Point(120, 28);
			txtOldPwd.Location = location;
			this.txtOldPwd.MaxLength = 25;
			this.txtOldPwd.Name = "txtOldPwd";
			this.txtOldPwd.PasswordChar = '*';
			global::System.Windows.Forms.Control txtOldPwd2 = this.txtOldPwd;
			size = new global::System.Drawing.Size(204, 22);
			txtOldPwd2.Size = size;
			this.txtOldPwd.TabIndex = 0;
			this.txtOldPwd.Text = "";
			this.txtConfirm.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtConfirm = this.txtConfirm;
			location = new global::System.Drawing.Point(120, 81);
			txtConfirm.Location = location;
			this.txtConfirm.MaxLength = 25;
			this.txtConfirm.Name = "txtConfirm";
			this.txtConfirm.PasswordChar = '*';
			global::System.Windows.Forms.Control txtConfirm2 = this.txtConfirm;
			size = new global::System.Drawing.Size(204, 22);
			txtConfirm2.Size = size;
			this.txtConfirm.TabIndex = 2;
			this.txtConfirm.Text = "";
			this.Label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label4;
			location = new global::System.Drawing.Point(9, 78);
			label.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label2 = this.Label4;
			size = new global::System.Drawing.Size(104, 20);
			label2.Size = size;
			this.Label4.TabIndex = 10;
			this.Label4.Text = "Xác nhận lại";
			this.Label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNewPwd.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtNewPwd = this.txtNewPwd;
			location = new global::System.Drawing.Point(120, 54);
			txtNewPwd.Location = location;
			this.txtNewPwd.MaxLength = 25;
			this.txtNewPwd.Name = "txtNewPwd";
			this.txtNewPwd.PasswordChar = '*';
			global::System.Windows.Forms.Control txtNewPwd2 = this.txtNewPwd;
			size = new global::System.Drawing.Size(204, 22);
			txtNewPwd2.Size = size;
			this.txtNewPwd.TabIndex = 1;
			this.txtNewPwd.Text = "";
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label3;
			location = new global::System.Drawing.Point(8, 54);
			label3.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label4 = this.Label3;
			size = new global::System.Drawing.Size(104, 20);
			label4.Size = size;
			this.Label3.TabIndex = 8;
			this.Label3.Text = "Mật khẩu mới";
			this.Label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label5 = this.Label2;
			location = new global::System.Drawing.Point(8, 32);
			label5.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label6 = this.Label2;
			size = new global::System.Drawing.Size(104, 20);
			label6.Size = size;
			this.Label2.TabIndex = 6;
			this.Label2.Text = "Mật khẩu cũ";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.Label6.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
			this.Label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label6.ForeColor = global::System.Drawing.Color.Navy;
			global::System.Windows.Forms.Control label7 = this.Label6;
			location = new global::System.Drawing.Point(39, 30);
			label7.Location = location;
			this.Label6.Name = "Label6";
			global::System.Windows.Forms.Control label8 = this.Label6;
			size = new global::System.Drawing.Size(243, 16);
			label8.Size = size;
			this.Label6.TabIndex = 16;
			this.Label6.Text = "Thay đổi mật khẩu quản trị";
			this.Label5.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
			this.Label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label5.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control label9 = this.Label5;
			location = new global::System.Drawing.Point(18, 9);
			label9.Location = location;
			this.Label5.Name = "Label5";
			global::System.Windows.Forms.Control label10 = this.Label5;
			size = new global::System.Drawing.Size(184, 16);
			label10.Size = size;
			this.Label5.TabIndex = 15;
			this.Label5.Text = "Thay đổi mật khẩu";
			this.PictureBox1.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.PictureBox1.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(291, -9);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(48, 66);
			pictureBox2.Size = size;
			this.PictureBox1.TabIndex = 13;
			this.PictureBox1.TabStop = false;
			this.Timer1.Enabled = true;
			this.Label1.BackColor = global::System.Drawing.SystemColors.Window;
			this.Label1.ForeColor = global::System.Drawing.Color.Black;
			global::System.Windows.Forms.Control label11 = this.Label1;
			location = new global::System.Drawing.Point(3, 0);
			label11.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label12 = this.Label1;
			size = new global::System.Drawing.Size(342, 57);
			label12.Size = size;
			this.Label1.TabIndex = 14;
			this.cmdLogin.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdLogin.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLogin.Image = (global::System.Drawing.Image)resources.GetObject("cmdLogin.Image");
			this.cmdLogin.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdLogin = this.cmdLogin;
			location = new global::System.Drawing.Point(78, 186);
			cmdLogin.Location = location;
			this.cmdLogin.Name = "cmdLogin";
			global::System.Windows.Forms.Control cmdLogin2 = this.cmdLogin;
			size = new global::System.Drawing.Size(92, 25);
			cmdLogin2.Size = size;
			this.cmdLogin.TabIndex = 4;
			this.cmdLogin.Text = "&Thay đổi";
			this.cmdLogin.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdClose.Image = (global::System.Drawing.Image)resources.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(186, 186);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(87, 25);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 17;
			this.cmdClose.Text = "Th&oát";
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(343, 221);
			this.ClientSize = size;
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.cmdLogin);
			this.Controls.Add(this.Label6);
			this.Controls.Add(this.Label5);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.Label1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frm_ChangePwd";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thay đổi mật khẩu Quản trị";
			this.GroupBox1.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		// Token: 0x040000A3 RID: 163
		private global::System.ComponentModel.IContainer components;
	}
}
