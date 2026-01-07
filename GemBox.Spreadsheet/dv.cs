using System;
using System.Collections;
using System.IO;

// Token: 0x02000057 RID: 87
internal class dv
{
	// Token: 0x06000377 RID: 887 RVA: 0x00020B9C File Offset: 0x0001FB9C
	public static int b(int A_0, int A_1)
	{
		return (A_0 + A_1 - 1) / A_1;
	}

	// Token: 0x06000378 RID: 888 RVA: 0x00020BA5 File Offset: 0x0001FBA5
	public static int a(int A_0, int A_1)
	{
		return dv.b(A_0, A_1) * A_1 - A_0;
	}

	// Token: 0x04000282 RID: 642
	protected static readonly byte[] a = new byte[]
	{
		208,
		207,
		17,
		224,
		161,
		177,
		26,
		225
	};

	// Token: 0x04000283 RID: 643
	protected int b;

	// Token: 0x04000284 RID: 644
	protected int c;

	// Token: 0x04000285 RID: 645
	protected int d;

	// Token: 0x04000286 RID: 646
	protected ArrayList e;

	// Token: 0x04000287 RID: 647
	protected int f;

	// Token: 0x04000288 RID: 648
	protected int g;

	// Token: 0x04000289 RID: 649
	protected ArrayList h;

	// Token: 0x0400028A RID: 650
	protected MemoryStream i;

	// Token: 0x0400028B RID: 651
	protected int j;

	// Token: 0x0400028C RID: 652
	protected int k;

	// Token: 0x0400028D RID: 653
	protected int l;

	// Token: 0x0400028E RID: 654
	protected int m;

	// Token: 0x0400028F RID: 655
	protected int n;

	// Token: 0x04000290 RID: 656
	protected int o;

	// Token: 0x04000291 RID: 657
	protected int p;

	// Token: 0x02000058 RID: 88
	protected enum a
	{
		// Token: 0x04000293 RID: 659
		a = -1,
		// Token: 0x04000294 RID: 660
		b = -2,
		// Token: 0x04000295 RID: 661
		c = -3,
		// Token: 0x04000296 RID: 662
		d = -4
	}

	// Token: 0x02000059 RID: 89
	protected enum c : byte
	{
		// Token: 0x04000298 RID: 664
		a,
		// Token: 0x04000299 RID: 665
		b,
		// Token: 0x0400029A RID: 666
		c,
		// Token: 0x0400029B RID: 667
		d,
		// Token: 0x0400029C RID: 668
		e,
		// Token: 0x0400029D RID: 669
		f
	}

	// Token: 0x0200005A RID: 90
	protected enum d : byte
	{
		// Token: 0x0400029F RID: 671
		a,
		// Token: 0x040002A0 RID: 672
		b
	}

	// Token: 0x0200005B RID: 91
	protected class b
	{
		// Token: 0x040002A1 RID: 673
		public ct a;

		// Token: 0x040002A2 RID: 674
		public int b;

		// Token: 0x040002A3 RID: 675
		public int c;

		// Token: 0x040002A4 RID: 676
		public int d;
	}
}
