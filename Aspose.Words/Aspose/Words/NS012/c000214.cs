using System;
using System.Collections;
using Aspose.Words.NS019;

namespace Aspose.Words.NS012
{
	// Token: 0x0200015D RID: 349
	internal class c000214 : Style
	{
		// Token: 0x06000D7A RID: 3450 RVA: 0x00036628 File Offset: 0x00034828
		internal c000214() : base(StyleType.Table)
		{
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00036660 File Offset: 0x00034860
		internal override Style m0000f3()
		{
			c000214 c = (c000214)base.m0000f3();
			if (this.f0006c2 != null)
			{
				c.f0006c2 = (c000066)this.f0006c2.Clone();
			}
			if (this.f000adc != null)
			{
				c.f000adc = (c000066)this.f000adc.Clone();
			}
			if (this.f000add != null)
			{
				c.f000add = (c000068)this.f000add.Clone();
			}
			if (this.f001e6f != null)
			{
				c.f001e6f = new ArrayList();
				foreach (object obj in this.f001e6f)
				{
					c000215 c2 = (c000215)obj;
					c.f001e6f.Add(c2.m0000f3());
				}
			}
			return c;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00036740 File Offset: 0x00034940
		internal c000066 m0012e2()
		{
			c000066 c = new c000066();
			this.m0012e3(c);
			return c;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0003675C File Offset: 0x0003495C
		private void m0012e3(c000066 p0)
		{
			c000214 c = (c000214)base.m000c5c();
			if (c != null)
			{
				c.m0012e3(p0);
			}
			if (this.f0006c2 != null)
			{
				this.f0006c2.m0006ef(p0);
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00036794 File Offset: 0x00034994
		internal c000066 m0012e4()
		{
			c000066 c = new c000066();
			this.m0012e5(c);
			return c;
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x000367B0 File Offset: 0x000349B0
		private void m0012e5(c000066 p0)
		{
			c000214 c = (c000214)base.m000c5c();
			if (c != null)
			{
				c.m0012e5(p0);
			}
			if (this.f000adc != null)
			{
				this.f000adc.m0006ef(p0);
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x000367E8 File Offset: 0x000349E8
		internal c000068 m0012e6()
		{
			c000068 c = new c000068();
			this.m0012e7(c);
			return c;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00036804 File Offset: 0x00034A04
		private void m0012e7(c000068 p0)
		{
			c000214 c = (c000214)base.m000c5c();
			if (c != null)
			{
				c.m0012e7(p0);
			}
			if (this.f000add != null)
			{
				this.f000add.m0006ef(p0);
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0003683C File Offset: 0x00034A3C
		internal c000066 p0000ba
		{
			get
			{
				return this.f0006c2;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00036844 File Offset: 0x00034A44
		internal c000066 p00017f
		{
			get
			{
				return this.f000adc;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0003684C File Offset: 0x00034A4C
		internal c000068 p000180
		{
			get
			{
				return this.f000add;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00036854 File Offset: 0x00034A54
		internal ArrayList p0005ba
		{
			get
			{
				return this.f001e6f;
			}
		}

		// Token: 0x04000AFB RID: 2811
		private c000066 f0006c2 = new c000066();

		// Token: 0x04000AFC RID: 2812
		private c000066 f000adc = new c000066();

		// Token: 0x04000AFD RID: 2813
		private c000068 f000add = new c000068();

		// Token: 0x04000AFE RID: 2814
		private ArrayList f001e6f = new ArrayList();
	}
}
