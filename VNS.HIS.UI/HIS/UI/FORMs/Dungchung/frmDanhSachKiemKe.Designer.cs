namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000070 RID: 112
	public partial class frmDanhSachKiemKe : global::System.Windows.Forms.Form
	{
		// Token: 0x060007B2 RID: 1970 RVA: 0x001078AC File Offset: 0x00105AAC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x001078E4 File Offset: 0x00105AE4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.frmDanhSachKiemKe));
			this.label21 = new global::System.Windows.Forms.Label();
			this.rtbkiemke = new global::System.Windows.Forms.RichTextBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClear = new global::Janus.Windows.EditControls.UIButton();
			this.chkPortrait = new global::Janus.Windows.EditControls.UICheckBox();
			base.SuspendLayout();
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new global::System.Drawing.Point(1, 19);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(525, 21);
			this.label21.TabIndex = 445;
			this.label21.Text = "Thành phần kiểm kê bao gồm:__________________________________";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.rtbkiemke.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.rtbkiemke.Location = new global::System.Drawing.Point(12, 47);
			this.rtbkiemke.Name = "rtbkiemke";
			this.rtbkiemke.Size = new global::System.Drawing.Size(835, 268);
			this.rtbkiemke.TabIndex = 446;
			this.rtbkiemke.Text = "";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(320, 328);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(109, 31);
			this.cmdSave.TabIndex = 447;
			this.cmdSave.Text = "Cập Nhật";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdClear.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdClear.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClear.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClear.Image");
			this.cmdClear.Location = new global::System.Drawing.Point(435, 327);
			this.cmdClear.Name = "cmdClear";
			this.cmdClear.Size = new global::System.Drawing.Size(109, 31);
			this.cmdClear.TabIndex = 448;
			this.cmdClear.TabStop = false;
			this.cmdClear.Text = "Xóa trắng";
			this.cmdClear.ToolTipText = "Nhấn vào đây để xóa phiếu khám";
			this.cmdClear.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdClear.Click += new global::System.EventHandler(this.cmdClear_Click);
			this.chkPortrait.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkPortrait.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPortrait.ForeColor = global::System.Drawing.Color.Navy;
			this.chkPortrait.Location = new global::System.Drawing.Point(750, 334);
			this.chkPortrait.Name = "chkPortrait";
			this.chkPortrait.Size = new global::System.Drawing.Size(97, 23);
			this.chkPortrait.TabIndex = 449;
			this.chkPortrait.Text = "Portrait?";
			this.chkPortrait.ToolTipText = "Thông tin sẽ được lưu lại cho báo cáo trên";
			this.chkPortrait.CheckedChanged += new global::System.EventHandler(this.chkPortrait_CheckedChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(859, 368);
			base.Controls.Add(this.chkPortrait);
			base.Controls.Add(this.cmdClear);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.rtbkiemke);
			base.Controls.Add(this.label21);
			this.Font = new global::System.Drawing.Font("Arial", 9f);
			base.Name = "frmDanhSachKiemKe";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thành phần kiểm kê kho";
			base.Load += new global::System.EventHandler(this.frmDanhSachKiemKe_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000E74 RID: 3700
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000E75 RID: 3701
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04000E76 RID: 3702
		private global::System.Windows.Forms.RichTextBox rtbkiemke;

		// Token: 0x04000E77 RID: 3703
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000E78 RID: 3704
		private global::Janus.Windows.EditControls.UIButton cmdClear;

		// Token: 0x04000E79 RID: 3705
		public global::Janus.Windows.EditControls.UICheckBox chkPortrait;
	}
}
