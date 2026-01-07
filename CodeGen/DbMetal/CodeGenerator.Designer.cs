namespace DbMetal
{
	// Token: 0x02000009 RID: 9
	public partial class CodeGenerator : global::System.Windows.Forms.Form
	{
		// Token: 0x06000067 RID: 103 RVA: 0x0000776C File Offset: 0x0000596C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000077A4 File Offset: 0x000059A4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::DbMetal.CodeGenerator));
			this.cmdStart = new global::System.Windows.Forms.Button();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.cmdDir = new global::System.Windows.Forms.Button();
			this.txtDir = new global::System.Windows.Forms.TextBox();
			this.lblDir = new global::System.Windows.Forms.Label();
			this.lnkAbout = new global::System.Windows.Forms.LinkLabel();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.lblCopyright = new global::System.Windows.Forms.Label();
			this.lblTitle = new global::System.Windows.Forms.Label();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.cmdStart.Location = new global::System.Drawing.Point(135, 171);
			this.cmdStart.Name = "cmdStart";
			this.cmdStart.Size = new global::System.Drawing.Size(86, 28);
			this.cmdStart.TabIndex = 7;
			this.cmdStart.Text = "Start";
			this.cmdStart.UseVisualStyleBackColor = true;
			this.cmdStart.Click += new global::System.EventHandler(this.cmdStart_Click);
			this.cmdCancel.Cursor = global::System.Windows.Forms.Cursors.Default;
			this.cmdCancel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCancel.Image");
			this.cmdCancel.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdCancel.Location = new global::System.Drawing.Point(226, 171);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(86, 28);
			this.cmdCancel.TabIndex = 8;
			this.cmdCancel.Text = "Close";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			this.groupBox2.BackColor = global::System.Drawing.Color.Azure;
			this.groupBox2.Controls.Add(this.cmdDir);
			this.groupBox2.Controls.Add(this.txtDir);
			this.groupBox2.Controls.Add(this.lblDir);
			this.groupBox2.Controls.Add(this.lnkAbout);
			this.groupBox2.Controls.Add(this.pictureBox1);
			this.groupBox2.Controls.Add(this.lblCopyright);
			this.groupBox2.Controls.Add(this.lblTitle);
			this.groupBox2.Controls.Add(this.lblStatus);
			this.groupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(463, 155);
			this.groupBox2.TabIndex = 9;
			this.groupBox2.TabStop = false;
			this.cmdDir.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDir.Image");
			this.cmdDir.Location = new global::System.Drawing.Point(421, 100);
			this.cmdDir.Name = "cmdDir";
			this.cmdDir.Size = new global::System.Drawing.Size(30, 23);
			this.cmdDir.TabIndex = 13;
			this.cmdDir.UseVisualStyleBackColor = true;
			this.cmdDir.Click += new global::System.EventHandler(this.cmdDir_Click);
			this.txtDir.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDir.Enabled = false;
			this.txtDir.Location = new global::System.Drawing.Point(87, 101);
			this.txtDir.Name = "txtDir";
			this.txtDir.Size = new global::System.Drawing.Size(328, 21);
			this.txtDir.TabIndex = 12;
			this.lblDir.AutoSize = true;
			this.lblDir.Location = new global::System.Drawing.Point(12, 104);
			this.lblDir.Name = "lblDir";
			this.lblDir.Size = new global::System.Drawing.Size(69, 15);
			this.lblDir.TabIndex = 11;
			this.lblDir.Text = "Save to Dir:";
			this.lnkAbout.AutoSize = true;
			this.lnkAbout.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkAbout.Location = new global::System.Drawing.Point(123, 35);
			this.lnkAbout.Name = "lnkAbout";
			this.lnkAbout.Size = new global::System.Drawing.Size(36, 14);
			this.lnkAbout.TabIndex = 10;
			this.lnkAbout.TabStop = true;
			this.lnkAbout.Text = "About";
			this.lnkAbout.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkAbout_LinkClicked_1);
			this.pictureBox1.BackColor = global::System.Drawing.Color.Azure;
			this.pictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox1.Image");
			this.pictureBox1.Location = new global::System.Drawing.Point(198, 97);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(32, 32);
			this.pictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.pictureBox1.TabIndex = 3;
			this.pictureBox1.TabStop = false;
			this.lblCopyright.AutoSize = true;
			this.lblCopyright.BackColor = global::System.Drawing.Color.Azure;
			this.lblCopyright.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblCopyright.Location = new global::System.Drawing.Point(10, 35);
			this.lblCopyright.Name = "lblCopyright";
			this.lblCopyright.Size = new global::System.Drawing.Size(114, 14);
			this.lblCopyright.TabIndex = 1;
			this.lblCopyright.Text = "Copyright © CQM.Com";
			this.lblTitle.AutoSize = true;
			this.lblTitle.BackColor = global::System.Drawing.Color.Azure;
			this.lblTitle.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTitle.ForeColor = global::System.Drawing.Color.FromArgb(0, 64, 0);
			this.lblTitle.Location = new global::System.Drawing.Point(6, 8);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new global::System.Drawing.Size(172, 22);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "CSharp.CodeGen";
			this.lblStatus.BackColor = global::System.Drawing.Color.Azure;
			this.lblStatus.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lblStatus.Location = new global::System.Drawing.Point(3, 17);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new global::System.Drawing.Size(457, 107);
			this.lblStatus.TabIndex = 2;
			this.lblStatus.Text = "Please wait for a few seconds...";
			this.lblStatus.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.White;
			base.ClientSize = new global::System.Drawing.Size(463, 218);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.cmdCancel);
			base.Controls.Add(this.cmdStart);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "CodeGenerator";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Auto CodeGenerator Ver 1.0-SQLServer 2000";
			base.Load += new global::System.EventHandler(this.frmCreateVirtualDatabase_Load);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400000C RID: 12
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.Button cmdStart;

		// Token: 0x0400000E RID: 14
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x0400000F RID: 15
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000010 RID: 16
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x04000011 RID: 17
		private global::System.Windows.Forms.Label lblCopyright;

		// Token: 0x04000012 RID: 18
		private global::System.Windows.Forms.Label lblTitle;

		// Token: 0x04000013 RID: 19
		private global::System.Windows.Forms.Label lblStatus;

		// Token: 0x04000014 RID: 20
		private global::System.Windows.Forms.LinkLabel lnkAbout;

		// Token: 0x04000015 RID: 21
		private global::System.Windows.Forms.Button cmdDir;

		// Token: 0x04000016 RID: 22
		private global::System.Windows.Forms.TextBox txtDir;

		// Token: 0x04000017 RID: 23
		private global::System.Windows.Forms.Label lblDir;
	}
}
