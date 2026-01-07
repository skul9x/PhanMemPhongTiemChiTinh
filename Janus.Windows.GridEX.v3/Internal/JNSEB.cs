using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000CE RID: 206
	internal class JNSEB
	{
		// Token: 0x0600151A RID: 5402 RVA: 0x0008312C File Offset: 0x0008132C
		internal JNSEB(Rectangle marginBounds, float scale)
		{
			this.c = (int)((float)marginBounds.Height / scale);
			this.b = (int)((float)marginBounds.Left / scale);
			this.d = (int)((float)marginBounds.Top / scale);
			this.a = new JNSK();
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00083184 File Offset: 0x00081384
		public int a()
		{
			return this.e;
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0008318C File Offset: 0x0008138C
		internal bool a(JNSM A_1, bool A_2)
		{
			if (!A_2 && this.a.a() != 0 && this.a + A_1.a >= this.c)
			{
				return false;
			}
			this.a.a(A_1);
			A_1.a(new Point(this.b, this.d));
			this.d += A_1.a;
			this.a += A_1.a;
			if (A_1.Table.f() > this.e)
			{
				this.e = A_1.a.f();
			}
			return true;
		}

		// Token: 0x040007CF RID: 1999
		private int a;

		// Token: 0x040007D0 RID: 2000
		private int b;

		// Token: 0x040007D1 RID: 2001
		private int c;

		// Token: 0x040007D2 RID: 2002
		private int d;

		// Token: 0x040007D3 RID: 2003
		private int e = 1;

		// Token: 0x040007D4 RID: 2004
		internal JNSK a;
	}
}
