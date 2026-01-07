namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000025 RID: 37
	public partial class frmLogin : global::System.Windows.Forms.Form
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x000387FC File Offset: 0x00036BFC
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

		// Token: 0x060005B1 RID: 1457 RVA: 0x00038A90 File Offset: 0x00036E90
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frmLogin));
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.Label6 = new global::System.Windows.Forms.Label();
			this.cmdLogin = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtPWD = new global::System.Windows.Forms.TextBox();
			this.txtUID = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.GroupBox1.SuspendLayout();
			this.SuspendLayout();
			this.Label1.BackColor = global::System.Drawing.Color.White;
			this.Label1.ForeColor = global::System.Drawing.Color.Black;
			global::System.Windows.Forms.Control label = this.Label1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 0);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(364, 64);
			label2.Size = size;
			this.Label1.TabIndex = 7;
			this.Label5.BackColor = global::System.Drawing.Color.White;
			this.Label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label5;
			location = new global::System.Drawing.Point(12, 8);
			label3.Location = location;
			this.Label5.Name = "Label5";
			global::System.Windows.Forms.Control label4 = this.Label5;
			size = new global::System.Drawing.Size(216, 16);
			label4.Size = size;
			this.Label5.TabIndex = 8;
			this.Label5.Text = "Đăng nhập quản trị hệ thống";
			this.Label6.BackColor = global::System.Drawing.Color.White;
			this.Label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label5 = this.Label6;
			location = new global::System.Drawing.Point(16, 28);
			label5.Location = location;
			this.Label6.Name = "Label6";
			global::System.Windows.Forms.Control label6 = this.Label6;
			size = new global::System.Drawing.Size(272, 16);
			label6.Size = size;
			this.Label6.TabIndex = 9;
			this.Label6.Text = "Chứng thực quyền sử dụng của người dùng";
			this.cmdLogin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdLogin = this.cmdLogin;
			location = new global::System.Drawing.Point(76, 176);
			cmdLogin.Location = location;
			this.cmdLogin.Name = "cmdLogin";
			global::System.Windows.Forms.Control cmdLogin2 = this.cmdLogin;
			size = new global::System.Drawing.Size(92, 28);
			cmdLogin2.Size = size;
			this.cmdLogin.TabIndex = 2;
			this.cmdLogin.Text = "&Chấp nhận";
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(176, 176);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(92, 28);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 3;
			this.cmdClose.Text = "&Kết thúc";
			this.GroupBox1.Controls.Add(this.txtPWD);
			this.GroupBox1.Controls.Add(this.txtUID);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(0, 68);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(336, 96);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 0;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin đăng nhập";
			this.txtPWD.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtPWD = this.txtPWD;
			location = new global::System.Drawing.Point(120, 56);
			txtPWD.Location = location;
			this.txtPWD.MaxLength = 25;
			this.txtPWD.Name = "txtPWD";
			this.txtPWD.PasswordChar = '*';
			global::System.Windows.Forms.Control txtPWD2 = this.txtPWD;
			size = new global::System.Drawing.Size(184, 22);
			txtPWD2.Size = size;
			this.txtPWD.TabIndex = 1;
			this.txtPWD.Text = "";
			this.txtUID.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtUID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtUID = this.txtUID;
			location = new global::System.Drawing.Point(120, 24);
			txtUID.Location = location;
			this.txtUID.MaxLength = 25;
			this.txtUID.Name = "txtUID";
			global::System.Windows.Forms.Control txtUID2 = this.txtUID;
			size = new global::System.Drawing.Size(184, 22);
			txtUID2.Size = size;
			this.txtUID.TabIndex = 0;
			this.txtUID.Text = "";
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label7 = this.Label3;
			location = new global::System.Drawing.Point(8, 60);
			label7.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label8 = this.Label3;
			size = new global::System.Drawing.Size(104, 20);
			label8.Size = size;
			this.Label3.TabIndex = 8;
			this.Label3.Text = "Mật khẩu";
			this.Label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label9 = this.Label2;
			location = new global::System.Drawing.Point(8, 28);
			label9.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label10 = this.Label2;
			size = new global::System.Drawing.Size(104, 20);
			label10.Size = size;
			this.Label2.TabIndex = 6;
			this.Label2.Text = "Tên đăng nhập";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.Timer1.Enabled = true;
			this.PictureBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.PictureBox1.BackColor = global::System.Drawing.Color.AliceBlue;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(284, -4);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(48, 68);
			pictureBox2.Size = size;
			this.PictureBox1.TabIndex = 7;
			this.PictureBox1.TabStop = false;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			size = new global::System.Drawing.Size(338, 219);
			this.ClientSize = size;
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdLogin);
			this.Controls.Add(this.Label6);
			this.Controls.Add(this.Label5);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.Label1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.Name = "frmLogin";
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng nhập hệ thống";
			this.GroupBox1.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		// Token: 0x0400027E RID: 638
		private global::System.ComponentModel.IContainer components;
	}
}
