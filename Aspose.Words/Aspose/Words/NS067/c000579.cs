using System;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000502 RID: 1282
	internal class c000579 : c000592
	{
		// Token: 0x06002EEB RID: 12011 RVA: 0x0010F314 File Offset: 0x0010D514
		internal c000579(c000589 context) : base(context)
		{
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002EEC RID: 12012 RVA: 0x0010F320 File Offset: 0x0010D520
		internal int p00034e
		{
			get
			{
				if (this.p00044f != null)
				{
					return this.p00044f.Length;
				}
				return 0;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002EED RID: 12013 RVA: 0x0010F334 File Offset: 0x0010D534
		// (set) Token: 0x06002EEE RID: 12014 RVA: 0x0010F33C File Offset: 0x0010D53C
		internal int[] p00044f
		{
			get
			{
				return this.f001ab0;
			}
			set
			{
				this.f001ab0 = value;
			}
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x0010F348 File Offset: 0x0010D548
		internal static c000579 m000f62(c000579 p0)
		{
			if (p0 == null)
			{
				p0 = new c000579(null);
			}
			if (p0.p000412)
			{
				p0.Key = new c000593(new object[0]);
			}
			return p0;
		}

		// Token: 0x04002551 RID: 9553
		internal int f0010da;

		// Token: 0x04002552 RID: 9554
		private int[] f001ab0;

		// Token: 0x04002553 RID: 9555
		internal bool f001f35;

		// Token: 0x04002554 RID: 9556
		internal c000602 f001ad2;
	}
}
