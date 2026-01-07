namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A3 RID: 163
	internal partial class JNSAN : global::Janus.Windows.Ribbon.JNSAM
	{
		// Token: 0x06000DC7 RID: 3527 RVA: 0x0005B5B4 File Offset: 0x000597B4
		protected override void Dispose(bool disposing)
		{
			this.a = null;
			if (this.a != null)
			{
				this.a.a();
			}
			if (this.b != null)
			{
				this.b.a();
			}
			if (this.c != null)
			{
				this.c.a();
			}
			this.a = null;
			this.b = null;
			this.c = null;
			this.a = null;
			this.a = null;
			base.Dispose(disposing);
		}

		// Token: 0x040006FD RID: 1789
		private new global::Janus.Windows.Ribbon.ControlBoxMenu a;

		// Token: 0x040006FE RID: 1790
		private new global::Janus.Windows.Ribbon.JNSU a;

		// Token: 0x040006FF RID: 1791
		private new global::Janus.Windows.Ribbon.JNSU b;

		// Token: 0x04000700 RID: 1792
		private new global::Janus.Windows.Ribbon.JNSU c;

		// Token: 0x04000702 RID: 1794
		private new global::System.Collections.Generic.IList<global::Janus.Windows.Ribbon.JNSD> a;
	}
}
