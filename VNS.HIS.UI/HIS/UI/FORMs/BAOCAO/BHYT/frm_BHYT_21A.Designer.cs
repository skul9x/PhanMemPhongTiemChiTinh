namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003E RID: 62
	public partial class frm_BHYT_21A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003E0 RID: 992 RVA: 0x0007C59C File Offset: 0x0007A79C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0007C5D4 File Offset: 0x0007A7D4
		private void InitializeComponent()
		{
			this.bhyT_21A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_21A();
			base.SuspendLayout();
			this.bhyT_21A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_21A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_21A1.Name = "bhyT_21A1";
			this.bhyT_21A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_21A1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_21A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_21A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006D7 RID: 1751
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006D8 RID: 1752
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_21A bhyT_21A1;
	}
}
