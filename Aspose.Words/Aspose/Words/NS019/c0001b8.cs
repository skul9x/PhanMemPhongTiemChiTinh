using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS019
{
	// Token: 0x0200027E RID: 638
	internal class c0001b8 : i00026f
	{
		// Token: 0x060015CF RID: 5583 RVA: 0x0005EB2C File Offset: 0x0005CD2C
		internal c0001b8()
		{
			this.f000041 = enum0001bb.f0000e3;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x0005EB3C File Offset: 0x0005CD3C
		internal static c0001b8 m001084(double p0)
		{
			return c0001b8.m001087((int)(p0 * 50.0), enum0001bb.f000922);
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0005EB50 File Offset: 0x0005CD50
		internal static c0001b8 m001085(double p0)
		{
			return c0001b8.m001087(c00026e.m00040b(p0), enum0001bb.f000923);
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x0005EB60 File Offset: 0x0005CD60
		internal static c0001b8 m001086(int p0)
		{
			return c0001b8.m001087(p0, enum0001bb.f000923);
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x0005EB6C File Offset: 0x0005CD6C
		internal static c0001b8 m0012dc()
		{
			return new c0001b8();
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x0005EB74 File Offset: 0x0005CD74
		internal static c0001b8 m001087(int p0, enum0001bb p1)
		{
			if (p1 == (enum0001bb)0)
			{
				p1 = enum0001bb.f0000e3;
			}
			return new c0001b8
			{
				f000a82 = p0,
				f000041 = p1
			};
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x0005EB9C File Offset: 0x0005CD9C
		internal c0001b8 m0000f3()
		{
			return (c0001b8)base.MemberwiseClone();
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x0005EBAC File Offset: 0x0005CDAC
		internal bool Equals(c0001b8 rhs)
		{
			return this.f000041 == rhs.f000041 && this.f000a82 == rhs.f000a82;
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x0005EBCC File Offset: 0x0005CDCC
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x0005EBD0 File Offset: 0x0005CDD0
		i00026f i00026f.m0000f3()
		{
			return this.m0000f3();
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x0005EBD8 File Offset: 0x0005CDD8
		internal bool p000442
		{
			get
			{
				return this.f000041 == enum0001bb.f0000e3;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x0005EBE4 File Offset: 0x0005CDE4
		internal bool p000105
		{
			get
			{
				return this.f000041 == enum0001bb.f000923;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x0005EBF0 File Offset: 0x0005CDF0
		internal bool p000106
		{
			get
			{
				return this.f000041 == enum0001bb.f000922;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x0005EBFC File Offset: 0x0005CDFC
		internal bool p0004a1
		{
			get
			{
				return this.f000a82 > 0;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x0005EC08 File Offset: 0x0005CE08
		internal double p0004a2
		{
			get
			{
				return c00026e.m000806(this.f000a82);
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x0005EC18 File Offset: 0x0005CE18
		internal int p0004a3
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x0005EC20 File Offset: 0x0005CE20
		internal double p0004a4
		{
			get
			{
				return (double)this.f000a82 / 50.0;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x0005EC34 File Offset: 0x0005CE34
		internal int p0004a5
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0005EC3C File Offset: 0x0005CE3C
		internal enum0001bb p00000a
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x04001582 RID: 5506
		private const double f001b0f = 50.0;

		// Token: 0x04001583 RID: 5507
		private enum0001bb f000041;

		// Token: 0x04001584 RID: 5508
		private int f000a82;
	}
}
