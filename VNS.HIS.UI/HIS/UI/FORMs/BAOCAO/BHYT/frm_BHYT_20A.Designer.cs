namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003D RID: 61
	public partial class frm_BHYT_20A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003DC RID: 988 RVA: 0x0007C3E8 File Offset: 0x0007A5E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0007C420 File Offset: 0x0007A620
		private void InitializeComponent()
		{
			this.bhyT_20A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_20A();
			base.SuspendLayout();
			this.bhyT_20A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_20A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_20A1.Name = "bhyT_20A1";
			this.bhyT_20A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_20A1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_20A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_20A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006D5 RID: 1749
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006D6 RID: 1750
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_20A bhyT_20A1;
	}
}
