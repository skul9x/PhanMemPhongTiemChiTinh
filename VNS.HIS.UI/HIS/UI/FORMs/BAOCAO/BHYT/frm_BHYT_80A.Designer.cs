namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x02000040 RID: 64
	public partial class frm_BHYT_80A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x0007C920 File Offset: 0x0007AB20
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0007C958 File Offset: 0x0007AB58
		private void InitializeComponent()
		{
			this.bhyT_80A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_80A();
			base.SuspendLayout();
			this.bhyT_80A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_80A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_80A1.Name = "bhyT_80A1";
			this.bhyT_80A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_80A1.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_80A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_80A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006DB RID: 1755
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006DC RID: 1756
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_80A bhyT_80A1;
	}
}
