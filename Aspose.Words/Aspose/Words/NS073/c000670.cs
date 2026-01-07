using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005F9 RID: 1529
	internal class c000670
	{
		// Token: 0x06003A9E RID: 15006 RVA: 0x00138DF8 File Offset: 0x00136FF8
		public c000670(c00066d font)
		{
			this.f001bcd = font;
			this.m001168(char.MaxValue);
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x00138E2C File Offset: 0x0013702C
		public int m001168(char p0)
		{
			object obj = this.f001cf4.get_p000013((int)p0);
			int num;
			if (obj != null)
			{
				num = (int)obj;
			}
			else
			{
				c00066f c00066f = this.f001bcd.p000530.m0011d3(p0);
				if (c00066f.p00053e == 0)
				{
					return -1;
				}
				obj = this.f001cf5.get_p000013(c00066f.p00053d);
				if (obj != null)
				{
					num = (int)obj;
					this.f001cf4.m000063((int)p0, num);
				}
				else
				{
					num = this.f001cf5.p000006;
					this.f001cf5.m000063(c00066f.p00053d, num);
					this.f001cf4.m000063((int)p0, num);
				}
			}
			return num;
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x00138ED8 File Offset: 0x001370D8
		public void m0011d4(Stream p0, bool p1)
		{
			c000671 c = new c000671();
			c.m0011d6(this.f001bcd, this.f001cf4, this.f001cf5, p0, p1);
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06003AA1 RID: 15009 RVA: 0x00138F08 File Offset: 0x00137108
		public c00002f p000540
		{
			get
			{
				return this.f001cf4;
			}
		}

		// Token: 0x04002A40 RID: 10816
		private readonly c00002f f001cf4 = new c00002f();

		// Token: 0x04002A41 RID: 10817
		private readonly c00002f f001cf5 = new c00002f();

		// Token: 0x04002A42 RID: 10818
		private readonly c00066d f001bcd;
	}
}
