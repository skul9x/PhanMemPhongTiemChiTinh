namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000030 RID: 48
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class SelectUser : global::System.Windows.Forms.Form
	{
		// Token: 0x06000A76 RID: 2678 RVA: 0x00078140 File Offset: 0x00076540
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00078178 File Offset: 0x00076578
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.lstUser = new global::System.Windows.Forms.CheckedListBox();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.SuspendLayout();
			this.lstUser.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lstUser.CheckOnClick = true;
			this.lstUser.FormattingEnabled = true;
			global::System.Windows.Forms.Control lstUser = this.lstUser;
			global::System.Drawing.Point location = new global::System.Drawing.Point(2, 3);
			lstUser.Location = location;
			this.lstUser.Name = "lstUser";
			global::System.Windows.Forms.Control lstUser2 = this.lstUser;
			global::System.Drawing.Size size = new global::System.Drawing.Size(287, 304);
			lstUser2.Size = size;
			this.lstUser.Sorted = true;
			this.lstUser.TabIndex = 0;
			global::System.Windows.Forms.Control cmdOK = this.cmdOK;
			location = new global::System.Drawing.Point(64, 325);
			cmdOK.Location = location;
			this.cmdOK.Name = "cmdOK";
			global::System.Windows.Forms.Control cmdOK2 = this.cmdOK;
			size = new global::System.Drawing.Size(75, 23);
			cmdOK2.Size = size;
			this.cmdOK.TabIndex = 1;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			global::System.Windows.Forms.Control cmdCancel = this.cmdCancel;
			location = new global::System.Drawing.Point(145, 325);
			cmdCancel.Location = location;
			this.cmdCancel.Name = "cmdCancel";
			global::System.Windows.Forms.Control cmdCancel2 = this.cmdCancel;
			size = new global::System.Drawing.Size(75, 23);
			cmdCancel2.Size = size;
			this.cmdCancel.TabIndex = 2;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.AcceptButton = this.cmdOK;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			size = new global::System.Drawing.Size(292, 360);
			this.ClientSize = size;
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOK);
			this.Controls.Add(this.lstUser);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "SelectUser";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Select User";
			this.ResumeLayout(false);
		}

		// Token: 0x0400049A RID: 1178
		private global::System.ComponentModel.IContainer components;
	}
}
