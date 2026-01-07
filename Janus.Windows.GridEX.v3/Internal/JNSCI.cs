using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000F4 RID: 244
	internal class JNSCI
	{
		// Token: 0x0600172D RID: 5933 RVA: 0x0008D27F File Offset: 0x0008B47F
		internal Image a()
		{
			return this.a;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x0008D287 File Offset: 0x0008B487
		internal void a(Image A_1)
		{
			this.a = A_1;
			this.b = true;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x0008D297 File Offset: 0x0008B497
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x040008B9 RID: 2233
		internal bool a = true;

		// Token: 0x040008BA RID: 2234
		internal GridEXFormatStyle a;

		// Token: 0x040008BB RID: 2235
		internal string a;

		// Token: 0x040008BC RID: 2236
		internal string b;

		// Token: 0x040008BD RID: 2237
		private Image a;

		// Token: 0x040008BE RID: 2238
		private bool b;

		// Token: 0x040008BF RID: 2239
		internal int? a;

		// Token: 0x040008C0 RID: 2240
		internal string c;
	}
}
