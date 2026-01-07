namespace UpdateVersion
{
	// Token: 0x02000003 RID: 3
	public partial class UpdateVersion : global::System.Windows.Forms.Form
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00003010 File Offset: 0x00001210
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003048 File Offset: 0x00001248
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::UpdateVersion.UpdateVersion));
			this.Tientrinh = new global::System.Windows.Forms.ProgressBar();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.lblProgress = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::System.Windows.Forms.Button();
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.Tientrinh.Location = new global::System.Drawing.Point(12, 66);
			this.Tientrinh.MarqueeAnimationSpeed = 2000;
			this.Tientrinh.Maximum = 100000000;
			this.Tientrinh.Name = "Tientrinh";
			this.Tientrinh.Size = new global::System.Drawing.Size(535, 22);
			this.Tientrinh.TabIndex = 1;
			this.lblStatus.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblStatus.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStatus.ForeColor = global::System.Drawing.Color.Blue;
			this.lblStatus.Location = new global::System.Drawing.Point(12, 106);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new global::System.Drawing.Size(535, 44);
			this.lblStatus.TabIndex = 5;
			this.lblStatus.Text = "Đang kiểm tra phiên bản...";
			this.lblStatus.Visible = false;
			this.lblProgress.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblProgress.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.lblProgress.Image = (global::System.Drawing.Image)resources.GetObject("lblProgress.Image");
			this.lblProgress.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblProgress.Location = new global::System.Drawing.Point(12, 19);
			this.lblProgress.Name = "lblProgress";
			this.lblProgress.Size = new global::System.Drawing.Size(535, 32);
			this.lblProgress.TabIndex = 10;
			this.lblProgress.Text = "         Hệ thống đang tiến hành kiểm tra phiên bản phần mềm....";
			this.lblProgress.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)resources.GetObject("cmdExit.Image");
			this.cmdExit.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdExit.Location = new global::System.Drawing.Point(278, 165);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(124, 0);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "Kết thúc";
			this.cmdExit.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdExit.UseVisualStyleBackColor = false;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdUpdate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdate.Image = (global::System.Drawing.Image)resources.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdUpdate.Location = new global::System.Drawing.Point(148, 165);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(124, 0);
			this.cmdUpdate.TabIndex = 12;
			this.cmdUpdate.Text = "Quét lại";
			this.cmdUpdate.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdUpdate.UseVisualStyleBackColor = false;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click_1);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(559, 172);
			base.Controls.Add(this.cmdUpdate);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.lblProgress);
			base.Controls.Add(this.lblStatus);
			base.Controls.Add(this.Tientrinh);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "UpdateVersion";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cập nhật phiên bản";
			base.Load += new global::System.EventHandler(this.UpdateVersion_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000004 RID: 4
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000005 RID: 5
		internal global::System.Windows.Forms.ProgressBar Tientrinh;

		// Token: 0x04000006 RID: 6
		internal global::System.Windows.Forms.Label lblStatus;

		// Token: 0x04000007 RID: 7
		internal global::System.Windows.Forms.Label lblProgress;

		// Token: 0x04000008 RID: 8
		internal global::System.Windows.Forms.Button cmdExit;

		// Token: 0x04000009 RID: 9
		internal global::System.Windows.Forms.Button cmdUpdate;
	}
}
