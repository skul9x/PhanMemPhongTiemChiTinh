using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200002A RID: 42
	internal class JNSEH
	{
		// Token: 0x0600094F RID: 2383 RVA: 0x0004D0B2 File Offset: 0x0004B2B2
		internal JNSEH()
		{
			this.a = global::a.a("");
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0004D0CA File Offset: 0x0004B2CA
		internal int a()
		{
			if (this.a.Length > 0 && this.a != null)
			{
				return this.a.Images.IndexOfKey(this.a);
			}
			return this.a;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0004D0FF File Offset: 0x0004B2FF
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0004D108 File Offset: 0x0004B308
		internal string a()
		{
			return this.a;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0004D110 File Offset: 0x0004B310
		internal void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x04000364 RID: 868
		internal ImageList a;

		// Token: 0x04000365 RID: 869
		private int a;

		// Token: 0x04000366 RID: 870
		private string a;

		// Token: 0x04000367 RID: 871
		internal Image a;
	}
}
