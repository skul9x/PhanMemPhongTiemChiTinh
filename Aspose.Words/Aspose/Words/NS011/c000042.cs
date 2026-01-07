using System;

namespace Aspose.Words.NS011
{
	// Token: 0x02000100 RID: 256
	internal class c000042 : i000243
	{
		// Token: 0x06000A85 RID: 2693 RVA: 0x0002981C File Offset: 0x00027A1C
		internal c000042()
		{
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00029824 File Offset: 0x00027A24
		internal c000042(c000244 bse)
		{
			this.f001e14 = bse;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00029834 File Offset: 0x00027A34
		c000244 i000243.m0000c8(int p0)
		{
			return this.f001e14;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0002983C File Offset: 0x00027A3C
		int i000243.m00077a(c000244 p0)
		{
			this.f001e14 = p0;
			return 1;
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00029848 File Offset: 0x00027A48
		internal c000244 p000561
		{
			get
			{
				return this.f001e14;
			}
		}

		// Token: 0x040008AB RID: 2219
		private c000244 f001e14;
	}
}
