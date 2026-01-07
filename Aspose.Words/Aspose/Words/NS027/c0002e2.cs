using System;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E2 RID: 738
	internal class c0002e2 : c0002c7
	{
		// Token: 0x060019EA RID: 6634 RVA: 0x00077A58 File Offset: 0x00075C58
		internal c0002e2(c00057e part) : base(part)
		{
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x00077A6C File Offset: 0x00075C6C
		internal override void m0005dd(c0002d0 p0)
		{
			c0005d4 c0005d = (c0005d4)this.f000f20;
			p0.m000919(this);
			c0005d4[] array = c0005d.m001023();
			foreach (c0005d4 part in array)
			{
				new c0002e3(part, this.f000f20.p0003f1, this.p00024b).m0005dd(p0);
			}
			p0.m00091a(this);
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x00077AD0 File Offset: 0x00075CD0
		internal float p00024b
		{
			get
			{
				if (0f > this.f000f85)
				{
					this.f000f85 = c000603.m00109b(c0005d4.m00102b((c0005d4)this.f000f20));
				}
				return this.f000f85;
			}
		}

		// Token: 0x040017D7 RID: 6103
		private float f000f85 = float.MinValue;
	}
}
