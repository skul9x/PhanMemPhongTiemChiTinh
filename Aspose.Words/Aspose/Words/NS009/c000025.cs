using System;
using Aspose.Words.NS003;
using Aspose.Words.NS007;
using Aspose.Words.NS013;

namespace Aspose.Words.NS009
{
	// Token: 0x020000EF RID: 239
	internal class c000025 : i0001b1
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0002760C File Offset: 0x0002580C
		internal c000025(string name, short endIdx, ushort flags)
		{
			c0001c3.m000650(name, "name");
			this.f00055e = name;
			this.f001e0b = endIdx;
			this.f0007d1 = flags;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00027634 File Offset: 0x00025834
		void i0001b1.m0005dd(c0000b6 p0, int p1)
		{
			if (this.f00055e != null)
			{
				p0.p000076.m0005ce(this.f00055e, (int)this.f0007d1);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00027658 File Offset: 0x00025858
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00027660 File Offset: 0x00025860
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x00027668 File Offset: 0x00025868
		internal short p00055a
		{
			get
			{
				return this.f001e0b;
			}
			set
			{
				this.f001e0b = value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x00027674 File Offset: 0x00025874
		internal ushort p00010c
		{
			get
			{
				return this.f0007d1;
			}
		}

		// Token: 0x04000889 RID: 2185
		private readonly string f00055e;

		// Token: 0x0400088A RID: 2186
		private short f001e0b;

		// Token: 0x0400088B RID: 2187
		private readonly ushort f0007d1;
	}
}
