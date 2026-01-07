namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x02000041 RID: 65
	public partial class frm_BHYT_79A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0007CAD4 File Offset: 0x0007ACD4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0007CB0C File Offset: 0x0007AD0C
		private void InitializeComponent()
		{
			this.bhyT_79A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_79A();
			base.SuspendLayout();
			this.bhyT_79A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_79A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_79A1.Name = "bhyT_79A1";
			this.bhyT_79A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_79A1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_79A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_79A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006DD RID: 1757
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006DE RID: 1758
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_79A bhyT_79A1;
	}
}
