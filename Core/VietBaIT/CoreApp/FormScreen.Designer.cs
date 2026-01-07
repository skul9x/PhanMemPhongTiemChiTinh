namespace VietBaIT.CoreApp
{
	// Token: 0x02000011 RID: 17
	public partial class FormScreen : global::System.Windows.Forms.Form
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x0000A888 File Offset: 0x00008A88
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000A8C0 File Offset: 0x00008AC0
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(754, 559);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FormScreen";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "FormScreen";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.ResumeLayout(false);
		}

		// Token: 0x0400006A RID: 106
		private global::System.ComponentModel.IContainer components = null;
	}
}
