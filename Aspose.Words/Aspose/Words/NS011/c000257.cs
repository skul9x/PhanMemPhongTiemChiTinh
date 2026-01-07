using System;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS011
{
	// Token: 0x02000114 RID: 276
	internal class c000257 : c000037
	{
		// Token: 0x06000B05 RID: 2821 RVA: 0x0002B160 File Offset: 0x00029360
		internal c000257() : base(enum00003a.f000065)
		{
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0002B170 File Offset: 0x00029370
		internal static c000257 m001259(enum00002b p0)
		{
			c000257 c = new c000257();
			c.p0005c7 = p0;
			c000259 c2 = new c000259();
			c.p00055e.Add(c2);
			c2.p0001b3 = (int)(p0 + 1);
			c00025a c00025a = new c00025a();
			c.p00055e.Add(c00025a);
			c000260 c3 = new c000260();
			c00025a.p00055e.Add(c3);
			c00025f value = new c00025f();
			c3.p00055e.Add(value);
			c00025b c00025b = new c00025b();
			c00025b.p0001b6 = 0;
			c00025b.p0001c3 = ShapeType.NonPrimitive;
			c00025b.p0001b7 = true;
			c00025b.p0001b9 = true;
			c3.p00055e.Add(c00025b);
			return c;
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0002B218 File Offset: 0x00029418
		internal void m0000cb()
		{
			int p0001b = 0;
			int p0001b2 = 0;
			c000257.m0012fb(this, ref p0001b, ref p0001b2);
			this.p0005c5.p0001b4 = p0001b;
			this.p0005c5.p0001b5 = p0001b2;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0002B24C File Offset: 0x0002944C
		private static void m0012fb(c000037 p0, ref int p1, ref int p2)
		{
			for (int i = 0; i < p0.p00055e.Count; i++)
			{
				c000039 c = p0.p00055e.get_p000013(i);
				if (c is c00025b)
				{
					c00025b c00025b = c as c00025b;
					if (!c00025b.p0001ba && !c00025b.p0001c0)
					{
						p1++;
					}
					if (!c00025b.p0001ba)
					{
						p2 = Math.Max(p2, c00025b.p0001b6);
					}
				}
				if (c is c000037)
				{
					c000257.m0012fb(c as c000037, ref p1, ref p2);
				}
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0002B2D0 File Offset: 0x000294D0
		internal c000259 p0005c5
		{
			get
			{
				return (c000259)base.m001258(typeof(c000259));
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x0002B2E8 File Offset: 0x000294E8
		internal c000261 p0005c6
		{
			get
			{
				return (c000261)base.m001258(typeof(c000261));
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0002B300 File Offset: 0x00029500
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x0002B308 File Offset: 0x00029508
		internal enum00002b p0005c7
		{
			get
			{
				return this.f001e80;
			}
			set
			{
				this.f001e80 = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0002B314 File Offset: 0x00029514
		internal c00025a p0005c8
		{
			get
			{
				return (c00025a)base.m001258(typeof(c00025a));
			}
		}

		// Token: 0x040008E9 RID: 2281
		private enum00002b f001e80;
	}
}
