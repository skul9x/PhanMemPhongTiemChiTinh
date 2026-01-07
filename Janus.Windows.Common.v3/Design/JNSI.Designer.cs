namespace Janus.Windows.Common.Design
{
	// Token: 0x02000006 RID: 6
	internal partial class JNSI : global::System.Windows.Forms.Form
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000390B File Offset: 0x0000290B
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400002C RID: 44
		private global::System.ComponentModel.IContainer a;
	}
}
