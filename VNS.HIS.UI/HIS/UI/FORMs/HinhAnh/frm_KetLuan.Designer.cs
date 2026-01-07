namespace VNS.HIS.UI.Forms.HinhAnh
{
	// Token: 0x020000B5 RID: 181
	public partial class frm_KetLuan : global::System.Windows.Forms.Form
	{
		// Token: 0x06000EE5 RID: 3813 RVA: 0x001D1F58 File Offset: 0x001D0158
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x001D1F90 File Offset: 0x001D0190
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.HinhAnh.frm_KetLuan));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtKetLuan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdNhapKetLuan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.cmdNhapKetLuan);
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 247);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(419, 49);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Chức năng";
			this.uiGroupBox2.Controls.Add(this.txtKetLuan);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(419, 247);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "&Thông tin kết luận";
			this.txtKetLuan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txtKetLuan.Location = new global::System.Drawing.Point(3, 16);
			this.txtKetLuan.Multiline = true;
			this.txtKetLuan.Name = "txtKetLuan";
			this.txtKetLuan.Size = new global::System.Drawing.Size(413, 228);
			this.txtKetLuan.TabIndex = 1;
			this.cmdNhapKetLuan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdNhapKetLuan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKetLuan.Image");
			this.cmdNhapKetLuan.Location = new global::System.Drawing.Point(107, 16);
			this.cmdNhapKetLuan.Name = "cmdNhapKetLuan";
			this.cmdNhapKetLuan.Size = new global::System.Drawing.Size(93, 27);
			this.cmdNhapKetLuan.TabIndex = 13;
			this.cmdNhapKetLuan.Text = "&Kết luận";
			this.cmdNhapKetLuan.Click += new global::System.EventHandler(this.cmdNhapKetLuan_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(206, 16);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(89, 28);
			this.cmdExit.TabIndex = 12;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(419, 296);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_KetLuan";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin kết luận";
			base.Load += new global::System.EventHandler(this.frm_KetLuan_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400192E RID: 6446
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400192F RID: 6447
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001930 RID: 6448
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001931 RID: 6449
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKetLuan;

		// Token: 0x04001932 RID: 6450
		private global::Janus.Windows.EditControls.UIButton cmdNhapKetLuan;

		// Token: 0x04001933 RID: 6451
		private global::Janus.Windows.EditControls.UIButton cmdExit;
	}
}
