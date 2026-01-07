using System;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS044
{
	// Token: 0x020003BF RID: 959
	internal class c000366
	{
		// Token: 0x06002217 RID: 8727 RVA: 0x000B506C File Offset: 0x000B326C
		private c000366(bool isPad, c000068 cellPr)
		{
			this.f00138d = isPad;
			this.f000add = cellPr;
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x000B5090 File Offset: 0x000B3290
		internal static c000366 m000a30(c000068 p0)
		{
			return new c000366(false, (c000068)p0.Clone());
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x000B50A4 File Offset: 0x000B32A4
		internal static c000366 m000a31(c000068 p0)
		{
			c000366 c = c000366.m000a30(p0);
			c000068 c2 = c.f000add;
			c2.p0000b7 = CellMerge.Previous;
			c2.p0000c4 = p0.p0000c4;
			c2.p0000c6 = p0.p0000c6;
			c2.p0000c5 = p0.p0000c5;
			c2.p0000c7 = p0.p0000c7;
			c2.p0006b5 = p0.p0006b5;
			c2.p0006b6 = p0.p0006b6;
			return c;
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x000B5110 File Offset: 0x000B3310
		internal static c000366 m000a32()
		{
			return new c000366(true, new c000068());
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000B5120 File Offset: 0x000B3320
		internal c000068 p000180
		{
			get
			{
				return this.f000add;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x000B5128 File Offset: 0x000B3328
		internal bool p000274
		{
			get
			{
				return this.f00138d;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x000B5130 File Offset: 0x000B3330
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x000B5138 File Offset: 0x000B3338
		internal int p0000b5
		{
			get
			{
				return this.f0006bd;
			}
			set
			{
				this.f0006bd = value;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x000B5144 File Offset: 0x000B3344
		// (set) Token: 0x06002220 RID: 8736 RVA: 0x000B514C File Offset: 0x000B334C
		internal int p0000b6
		{
			get
			{
				return this.f0006be;
			}
			set
			{
				this.f0006be = value;
			}
		}

		// Token: 0x04001D70 RID: 7536
		private readonly c000068 f000add;

		// Token: 0x04001D71 RID: 7537
		private readonly bool f00138d;

		// Token: 0x04001D72 RID: 7538
		private int f0006bd = 1;

		// Token: 0x04001D73 RID: 7539
		private int f0006be = 1;
	}
}
