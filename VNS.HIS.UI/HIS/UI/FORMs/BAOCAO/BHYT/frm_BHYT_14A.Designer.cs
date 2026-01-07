namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003C RID: 60
	public partial class frm_BHYT_14A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x0007C218 File Offset: 0x0007A418
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0007C250 File Offset: 0x0007A450
		private void InitializeComponent()
		{
			this.bhyT_14A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_14A();
			base.SuspendLayout();
			this.bhyT_14A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_14A1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.bhyT_14A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_14A1.Name = "bhyT_14A1";
			this.bhyT_14A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_14A1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_14A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_14A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006D3 RID: 1747
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006D4 RID: 1748
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_14A bhyT_14A1;
	}
}
