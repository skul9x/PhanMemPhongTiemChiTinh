namespace Janus.Windows.Common.Design
{
	// Token: 0x0200001F RID: 31
	internal partial class JNSD : global::System.Windows.Forms.Form
	{
		// Token: 0x06000217 RID: 535 RVA: 0x000191D1 File Offset: 0x000181D1
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400021D RID: 541
		private global::System.ComponentModel.IContainer a;
	}
}
