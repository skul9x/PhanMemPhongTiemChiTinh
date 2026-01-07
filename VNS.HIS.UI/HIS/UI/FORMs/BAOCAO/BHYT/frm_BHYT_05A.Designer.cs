namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003B RID: 59
	public partial class frm_BHYT_05A : global::System.Windows.Forms.Form
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x0007C048 File Offset: 0x0007A248
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0007C080 File Offset: 0x0007A280
		private void InitializeComponent()
		{
			this.bhyT_05A1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_05A();
			base.SuspendLayout();
			this.bhyT_05A1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.bhyT_05A1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.bhyT_05A1.Location = new global::System.Drawing.Point(0, 0);
			this.bhyT_05A1.Name = "bhyT_05A1";
			this.bhyT_05A1.Size = new global::System.Drawing.Size(1008, 730);
			this.bhyT_05A1.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.bhyT_05A1);
			base.KeyPreview = true;
			base.Name = "frm_BHYT_05A";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo Bảo hiểm y tế";
			base.ResumeLayout(false);
		}

		// Token: 0x040006D1 RID: 1745
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006D2 RID: 1746
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BHYT_05A bhyT_05A1;
	}
}
