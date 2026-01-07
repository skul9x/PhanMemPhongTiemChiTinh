namespace Libs
{
	// Token: 0x02000035 RID: 53
	public partial class frmLogin_1 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00009580 File Offset: 0x00007780
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000095B8 File Offset: 0x000077B8
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtUserName = new global::System.Windows.Forms.TextBox();
			this.cmdLogin = new global::System.Windows.Forms.Button();
			this.txtpwd = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(27, 40);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(57, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "UserName";
			this.txtUserName.Location = new global::System.Drawing.Point(101, 40);
			this.txtUserName.Name = "txtUserName";
			this.txtUserName.Size = new global::System.Drawing.Size(156, 20);
			this.txtUserName.TabIndex = 1;
			this.cmdLogin.Location = new global::System.Drawing.Point(101, 108);
			this.cmdLogin.Name = "cmdLogin";
			this.cmdLogin.Size = new global::System.Drawing.Size(75, 23);
			this.cmdLogin.TabIndex = 2;
			this.cmdLogin.Text = "login";
			this.cmdLogin.UseVisualStyleBackColor = true;
			this.cmdLogin.Click += new global::System.EventHandler(this.cmdLogin_Click);
			this.txtpwd.Location = new global::System.Drawing.Point(101, 66);
			this.txtpwd.Name = "txtpwd";
			this.txtpwd.PasswordChar = '*';
			this.txtpwd.Size = new global::System.Drawing.Size(156, 20);
			this.txtpwd.TabIndex = 4;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(27, 66);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(52, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "password";
			this.cmdCancel.Location = new global::System.Drawing.Point(182, 108);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(75, 23);
			this.cmdCancel.TabIndex = 5;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(275, 157);
			base.Controls.Add(this.cmdCancel);
			base.Controls.Add(this.txtpwd);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.cmdLogin);
			base.Controls.Add(this.txtUserName);
			base.Controls.Add(this.label1);
			base.Name = "frmLogin_1";
			this.Text = "Login";
			base.Load += new global::System.EventHandler(this.frmLogin_1_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000F1 RID: 241
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000F2 RID: 242
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000F3 RID: 243
		private global::System.Windows.Forms.TextBox txtUserName;

		// Token: 0x040000F4 RID: 244
		private global::System.Windows.Forms.Button cmdLogin;

		// Token: 0x040000F5 RID: 245
		private global::System.Windows.Forms.TextBox txtpwd;

		// Token: 0x040000F6 RID: 246
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000F7 RID: 247
		private global::System.Windows.Forms.Button cmdCancel;
	}
}
