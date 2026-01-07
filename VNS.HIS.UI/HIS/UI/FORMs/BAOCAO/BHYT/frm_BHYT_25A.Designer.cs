namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003F RID: 63
	public partial class frm_BHYT_25A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x0007C750 File Offset: 0x0007A950
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0007C788 File Offset: 0x0007A988
		private void InitializeComponent()
		{
			this.bhyT_25A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_25A();
			base.SuspendLayout();
			this.bhyT_25A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_25A1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.bhyT_25A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_25A1.Name = "bhyT_25A1";
			this.bhyT_25A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_25A1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_25A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_25A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế 25A";
			base.ResumeLayout(false);
		}

		// Token: 0x040006D9 RID: 1753
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006DA RID: 1754
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_25A bhyT_25A1;
	}
}
