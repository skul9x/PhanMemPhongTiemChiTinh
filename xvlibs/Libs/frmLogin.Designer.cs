namespace Libs
{
	// Token: 0x02000034 RID: 52
	public partial class frmLogin : global::System.Windows.Forms.Form
	{
		// Token: 0x0600011E RID: 286 RVA: 0x00008F38 File Offset: 0x00007138
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00008F70 File Offset: 0x00007170
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtUserName = new global::System.Windows.Forms.TextBox();
			this.cmdLogin = new global::System.Windows.Forms.Button();
			this.txtpwd = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.txtNumber = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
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
			this.cmdLogin.Location = new global::System.Drawing.Point(171, 163);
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
			this.label2.Location = new global::System.Drawing.Point(27, 69);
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
			this.txtNumber.Location = new global::System.Drawing.Point(90, 137);
			this.txtNumber.Name = "txtNumber";
			this.txtNumber.PasswordChar = '*';
			this.txtNumber.Size = new global::System.Drawing.Size(156, 20);
			this.txtNumber.TabIndex = 6;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 144);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(44, 13);
			this.label3.TabIndex = 7;
			this.label3.Text = "Number";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(284, 262);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.txtNumber);
			base.Controls.Add(this.cmdCancel);
			base.Controls.Add(this.txtpwd);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.cmdLogin);
			base.Controls.Add(this.txtUserName);
			base.Controls.Add(this.label1);
			base.Name = "frmLogin";
			this.Text = "Login";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000E5 RID: 229
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000E6 RID: 230
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000E7 RID: 231
		private global::System.Windows.Forms.TextBox txtUserName;

		// Token: 0x040000E8 RID: 232
		private global::System.Windows.Forms.Button cmdLogin;

		// Token: 0x040000E9 RID: 233
		private global::System.Windows.Forms.TextBox txtpwd;

		// Token: 0x040000EA RID: 234
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000EB RID: 235
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x040000EC RID: 236
		private global::System.Windows.Forms.TextBox txtNumber;

		// Token: 0x040000ED RID: 237
		private global::System.Windows.Forms.Label label3;
	}
}
