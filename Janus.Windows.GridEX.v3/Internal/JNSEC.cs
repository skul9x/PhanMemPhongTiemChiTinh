using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000D1 RID: 209
	internal class JNSEC
	{
		// Token: 0x0600152D RID: 5421 RVA: 0x000839C4 File Offset: 0x00081BC4
		internal JNSEC(int cardColumns, int cardSpacing, Rectangle marginBounds, float scale)
		{
			this.d = (int)((float)marginBounds.Height / scale);
			this.c = marginBounds.Left;
			this.e = marginBounds.Top;
			this.f = marginBounds.Top;
			this.a = new JNSBW();
			this.b = cardColumns;
			this.a = cardSpacing;
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x00083A2C File Offset: 0x00081C2C
		internal bool a(JNSBX A_1)
		{
			if (this.f > this.e && this.f + A_1.c() > this.d)
			{
				this.g++;
				this.c += A_1.d() + this.a;
				this.f = this.e;
			}
			if (this.g >= this.b)
			{
				return false;
			}
			this.a.a(A_1);
			A_1.a = new Point(this.c, this.f);
			this.f += A_1.c() + this.a;
			return true;
		}

		// Token: 0x040007E0 RID: 2016
		private int a;

		// Token: 0x040007E1 RID: 2017
		private int b;

		// Token: 0x040007E2 RID: 2018
		private int c;

		// Token: 0x040007E3 RID: 2019
		private int d;

		// Token: 0x040007E4 RID: 2020
		private int e;

		// Token: 0x040007E5 RID: 2021
		private int f;

		// Token: 0x040007E6 RID: 2022
		private int g;

		// Token: 0x040007E7 RID: 2023
		internal JNSBW a;
	}
}
