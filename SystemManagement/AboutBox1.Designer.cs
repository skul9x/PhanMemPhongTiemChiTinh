namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000013 RID: 19
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public sealed partial class AboutBox1 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00074C88 File Offset: 0x00073088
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

		// Token: 0x0600009A RID: 154 RVA: 0x00074CC0 File Offset: 0x000730C0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.AboutBox1));
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.labelCopyright = new global::System.Windows.Forms.Label();
			this.Button2 = new global::System.Windows.Forms.Button();
			this.labelCompanyName = new global::System.Windows.Forms.Label();
			this.labelVersion = new global::System.Windows.Forms.Label();
			this.labelProductName = new global::System.Windows.Forms.Label();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::System.Windows.Forms.Button();
			this.LogoPictureBox = new global::System.Windows.Forms.PictureBox();
			this.textBoxDescription = new global::System.Windows.Forms.TextBox();
			((global::System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
			this.SuspendLayout();
			this.GroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(-7, 349);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(674, 2);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 30;
			this.GroupBox1.TabStop = false;
			this.labelCopyright.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control labelCopyright = this.labelCopyright;
			location = new global::System.Drawing.Point(185, 274);
			labelCopyright.Location = location;
			this.labelCopyright.Name = "labelCopyright";
			global::System.Windows.Forms.Control labelCopyright2 = this.labelCopyright;
			size = new global::System.Drawing.Size(386, 70);
			labelCopyright2.Size = size;
			this.labelCopyright.TabIndex = 29;
			this.labelCopyright.Text = resources.GetString("labelCopyright.Text");
			global::System.Windows.Forms.Control button = this.Button2;
			location = new global::System.Drawing.Point(391, 365);
			button.Location = location;
			this.Button2.Name = "Button2";
			global::System.Windows.Forms.Control button2 = this.Button2;
			size = new global::System.Drawing.Size(86, 23);
			button2.Size = size;
			this.Button2.TabIndex = 28;
			this.Button2.Text = "System info";
			this.Button2.UseVisualStyleBackColor = true;
			this.labelCompanyName.AutoSize = true;
			this.labelCompanyName.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.labelCompanyName.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control labelCompanyName = this.labelCompanyName;
			location = new global::System.Drawing.Point(185, 94);
			labelCompanyName.Location = location;
			this.labelCompanyName.Name = "labelCompanyName";
			global::System.Windows.Forms.Control labelCompanyName2 = this.labelCompanyName;
			size = new global::System.Drawing.Size(110, 14);
			labelCompanyName2.Size = size;
			this.labelCompanyName.TabIndex = 27;
			this.labelCompanyName.Text = "Tên viết tắt: DVC Cop";
			this.labelVersion.AutoSize = true;
			this.labelVersion.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control labelVersion = this.labelVersion;
			location = new global::System.Drawing.Point(185, 68);
			labelVersion.Location = location;
			this.labelVersion.Name = "labelVersion";
			global::System.Windows.Forms.Control labelVersion2 = this.labelVersion;
			size = new global::System.Drawing.Size(140, 14);
			labelVersion2.Size = size;
			this.labelVersion.TabIndex = 26;
			this.labelVersion.Text = "Chủ sở hữu: Tập đoàn DVC";
			this.labelProductName.AutoSize = true;
			this.labelProductName.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control labelProductName = this.labelProductName;
			location = new global::System.Drawing.Point(185, 44);
			labelProductName.Location = location;
			this.labelProductName.Name = "labelProductName";
			global::System.Windows.Forms.Control labelProductName2 = this.labelProductName;
			size = new global::System.Drawing.Size(93, 14);
			labelProductName2.Size = size;
			this.labelProductName.TabIndex = 25;
			this.labelProductName.Text = "Phiên bản: 1.0.1.5";
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.Maroon;
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(185, 11);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(223, 16);
			label2.Size = size;
			this.Label1.TabIndex = 24;
			this.Label1.Text = "Tên phần mềm: Quản trị hệ thống";
			this.cmdPrint.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			global::System.Windows.Forms.Control cmdPrint = this.cmdPrint;
			location = new global::System.Drawing.Point(496, 365);
			cmdPrint.Location = location;
			this.cmdPrint.Name = "cmdPrint";
			global::System.Windows.Forms.Control cmdPrint2 = this.cmdPrint;
			size = new global::System.Drawing.Size(75, 23);
			cmdPrint2.Size = size;
			this.cmdPrint.TabIndex = 23;
			this.cmdPrint.Text = "OK";
			this.cmdPrint.UseVisualStyleBackColor = true;
			this.LogoPictureBox.Image = (global::System.Drawing.Image)resources.GetObject("LogoPictureBox.Image");
			global::System.Windows.Forms.Control logoPictureBox = this.LogoPictureBox;
			location = new global::System.Drawing.Point(0, 11);
			logoPictureBox.Location = location;
			this.LogoPictureBox.Name = "LogoPictureBox";
			global::System.Windows.Forms.Control logoPictureBox2 = this.LogoPictureBox;
			size = new global::System.Drawing.Size(168, 166);
			logoPictureBox2.Size = size;
			this.LogoPictureBox.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.LogoPictureBox.TabIndex = 22;
			this.LogoPictureBox.TabStop = false;
			this.textBoxDescription.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control textBoxDescription = this.textBoxDescription;
			location = new global::System.Drawing.Point(188, 111);
			textBoxDescription.Location = location;
			global::System.Windows.Forms.Control textBoxDescription2 = this.textBoxDescription;
			global::System.Windows.Forms.Padding padding = new global::System.Windows.Forms.Padding(6, 3, 3, 3);
			textBoxDescription2.Margin = padding;
			this.textBoxDescription.Multiline = true;
			this.textBoxDescription.Name = "textBoxDescription";
			this.textBoxDescription.ReadOnly = true;
			this.textBoxDescription.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			global::System.Windows.Forms.Control textBoxDescription3 = this.textBoxDescription;
			size = new global::System.Drawing.Size(383, 151);
			textBoxDescription3.Size = size;
			this.textBoxDescription.TabIndex = 21;
			this.textBoxDescription.TabStop = false;
			this.textBoxDescription.Text = resources.GetString("textBoxDescription.Text");
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			size = new global::System.Drawing.Size(581, 404);
			this.ClientSize = size;
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.labelCopyright);
			this.Controls.Add(this.Button2);
			this.Controls.Add(this.labelCompanyName);
			this.Controls.Add(this.labelVersion);
			this.Controls.Add(this.labelProductName);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.cmdPrint);
			this.Controls.Add(this.textBoxDescription);
			this.Controls.Add(this.LogoPictureBox);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "AboutBox1";
			padding = new global::System.Windows.Forms.Padding(9);
			this.Padding = padding;
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin về phần mềm";
			((global::System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x04000034 RID: 52
		private global::System.ComponentModel.IContainer components;
	}
}
