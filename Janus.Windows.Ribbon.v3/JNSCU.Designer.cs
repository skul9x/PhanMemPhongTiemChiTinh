namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A0 RID: 160
	internal partial class JNSCU : global::Janus.Windows.Ribbon.JNSAM
	{
		// Token: 0x06000DB0 RID: 3504 RVA: 0x0005A9EE File Offset: 0x00058BEE
		protected override void Dispose(bool disposing)
		{
			if (this.a is global::Janus.Windows.Ribbon.JNSCE)
			{
				((global::Janus.Windows.Ribbon.JNSCE)this.a).b(false);
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x040006F9 RID: 1785
		private new global::System.ComponentModel.IContainer a;
	}
}
