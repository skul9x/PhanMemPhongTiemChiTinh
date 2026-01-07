namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AE RID: 174
	[global::System.Security.SuppressUnmanagedCodeSecurity]
	public partial class CustomizeForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06001379 RID: 4985 RVA: 0x00078180 File Offset: 0x00076380
		protected override void Dispose(bool disposing)
		{
			this.a = true;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000782 RID: 1922
		private global::System.ComponentModel.Container a;

		// Token: 0x04000791 RID: 1937
		private bool a;
	}
}
