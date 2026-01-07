using System;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS067
{
	// Token: 0x02000501 RID: 1281
	internal class c000578 : c000592
	{
		// Token: 0x06002ED6 RID: 11990 RVA: 0x0010F204 File Offset: 0x0010D404
		internal c000578(c000589 context) : base(context)
		{
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x0010F210 File Offset: 0x0010D410
		// (set) Token: 0x06002ED8 RID: 11992 RVA: 0x0010F218 File Offset: 0x0010D418
		internal byte[] p00003d
		{
			get
			{
				return this.f000174;
			}
			set
			{
				base.m000f60();
				this.f000174 = value;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x0010F228 File Offset: 0x0010D428
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x0010F230 File Offset: 0x0010D430
		internal int p000659
		{
			get
			{
				return this.f001f2f;
			}
			set
			{
				base.m000f60();
				this.f001f2f = value;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x0010F240 File Offset: 0x0010D440
		// (set) Token: 0x06002EDC RID: 11996 RVA: 0x0010F248 File Offset: 0x0010D448
		internal WrapType p000326
		{
			get
			{
				return this.f001f30;
			}
			set
			{
				base.m000f60();
				this.f001f30 = value;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x0010F258 File Offset: 0x0010D458
		// (set) Token: 0x06002EDE RID: 11998 RVA: 0x0010F260 File Offset: 0x0010D460
		internal RelativeHorizontalPosition p000324
		{
			get
			{
				return this.f001f31;
			}
			set
			{
				base.m000f60();
				this.f001f31 = value;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002EDF RID: 11999 RVA: 0x0010F270 File Offset: 0x0010D470
		// (set) Token: 0x06002EE0 RID: 12000 RVA: 0x0010F278 File Offset: 0x0010D478
		internal RelativeVerticalPosition p000325
		{
			get
			{
				return this.f001f32;
			}
			set
			{
				base.m000f60();
				this.f001f32 = value;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x0010F288 File Offset: 0x0010D488
		// (set) Token: 0x06002EE2 RID: 12002 RVA: 0x0010F290 File Offset: 0x0010D490
		internal VerticalAlignment p0002ef
		{
			get
			{
				return this.f001f33;
			}
			set
			{
				base.m000f60();
				this.f001f33 = value;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002EE3 RID: 12003 RVA: 0x0010F2A0 File Offset: 0x0010D4A0
		// (set) Token: 0x06002EE4 RID: 12004 RVA: 0x0010F2A8 File Offset: 0x0010D4A8
		internal HorizontalAlignment p000322
		{
			get
			{
				return this.f001f34;
			}
			set
			{
				base.m000f60();
				this.f001f34 = value;
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x0010F2B8 File Offset: 0x0010D4B8
		// (set) Token: 0x06002EE6 RID: 12006 RVA: 0x0010F2C0 File Offset: 0x0010D4C0
		internal float p000171
		{
			get
			{
				return this.f000926;
			}
			set
			{
				base.m000f60();
				this.f000926 = value;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x0010F2D0 File Offset: 0x0010D4D0
		// (set) Token: 0x06002EE8 RID: 12008 RVA: 0x0010F2D8 File Offset: 0x0010D4D8
		internal float p000172
		{
			get
			{
				return this.f000927;
			}
			set
			{
				base.m000f60();
				this.f000927 = value;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x0010F2E8 File Offset: 0x0010D4E8
		internal override bool p000412
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x0010F2EC File Offset: 0x0010D4EC
		internal static c000578 m000f62(c000578 p0)
		{
			if (p0 == null)
			{
				p0 = new c000578(null);
			}
			if (p0.p000412)
			{
				p0.Key = new c000593(new object[0]);
			}
			return p0;
		}

		// Token: 0x04002548 RID: 9544
		private byte[] f000174;

		// Token: 0x04002549 RID: 9545
		private int f001f2f;

		// Token: 0x0400254A RID: 9546
		private WrapType f001f30;

		// Token: 0x0400254B RID: 9547
		private RelativeHorizontalPosition f001f31;

		// Token: 0x0400254C RID: 9548
		private RelativeVerticalPosition f001f32;

		// Token: 0x0400254D RID: 9549
		private VerticalAlignment f001f33;

		// Token: 0x0400254E RID: 9550
		private HorizontalAlignment f001f34;

		// Token: 0x0400254F RID: 9551
		private float f000926;

		// Token: 0x04002550 RID: 9552
		private float f000927;
	}
}
