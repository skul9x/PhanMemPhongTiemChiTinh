namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x02000039 RID: 57
	public partial class frm_BHYT_19A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003CB RID: 971 RVA: 0x0007B588 File Offset: 0x00079788
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0007B5C0 File Offset: 0x000797C0
		private void InitializeComponent()
		{
			this.bhyT_19A = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_19A();
			base.SuspendLayout();
			this.bhyT_19A.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_19A.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_19A.Name = "bhyT_19A";
			this.bhyT_19A.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_19A.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_19A);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_19A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006C1 RID: 1729
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006C2 RID: 1730
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_19A bhyT_19A;
	}
}
