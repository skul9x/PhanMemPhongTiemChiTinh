namespace Janus.Windows.Common.Design
{
	// Token: 0x02000011 RID: 17
	internal partial class JNSC : global::System.Windows.Forms.Form
	{
		// Token: 0x060000EB RID: 235 RVA: 0x0000608C File Offset: 0x0000508C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000062 RID: 98
		private global::System.ComponentModel.IContainer a;
	}
}
