namespace Janus.Windows.UI.Design
{
	// Token: 0x020000C5 RID: 197
	[global::System.ComponentModel.ToolboxItem(false)]
	internal partial class JNSCS : global::System.Windows.Forms.Form
	{
		// Token: 0x06001729 RID: 5929 RVA: 0x0009563F File Offset: 0x0009383F
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000904 RID: 2308
		private global::System.ComponentModel.IContainer a;
	}
}
