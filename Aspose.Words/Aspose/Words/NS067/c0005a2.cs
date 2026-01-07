using System;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS067
{
	// Token: 0x02000522 RID: 1314
	internal class c0005a2
	{
		// Token: 0x060031E4 RID: 12772 RVA: 0x00117464 File Offset: 0x00115664
		internal static void m000f94(c0005a0 p0)
		{
			ParagraphAlignment p0005cb = p0.p000212.p00022b.p0005cb;
			c0005a2.m000f98(p0);
			switch (p0005cb)
			{
			case ParagraphAlignment.Left:
				break;
			case ParagraphAlignment.Center:
				c0005a2.m000f95(p0, (p0.p0000e9 - c0005a2.m000f96(p0)) / 2);
				return;
			case ParagraphAlignment.Right:
				c0005a2.m000f95(p0, p0.p0000e9 - c0005a2.m000f96(p0));
				return;
			case ParagraphAlignment.Justify:
				c0005a2.m000f99(p0);
				return;
			case ParagraphAlignment.Distributed:
				c0005a2.m000f9a(p0);
				break;
			default:
				return;
			}
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x001174DC File Offset: 0x001156DC
		private static void m000f95(c0005a0 p0, int p1)
		{
			for (c00057a c00057a = p0.p0003fb; c00057a != null; c00057a = c00057a.p000660)
			{
				c00057a.p0003ed += p1;
			}
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x0011750C File Offset: 0x0011570C
		internal static int m000f96(c0005a0 p0)
		{
			int result = 0;
			for (c00057a c00057a = p0.p0003fb; c00057a != null; c00057a = c00057a.p000660)
			{
				if (10754 != c00057a.p000238 && !c00057a.p000238.p0001f0)
				{
					result = c00057a.p000173;
				}
			}
			return result;
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x00117560 File Offset: 0x00115760
		internal static void m000f97(c0005a0 p0, out c00057a p1, out int p2)
		{
			p2 = 0;
			p1 = null;
			int num = 0;
			bool flag = false;
			for (c00057a c00057a = p0.p0003fb; c00057a != null; c00057a = c00057a.p000660)
			{
				if (12803 == c00057a.p000238)
				{
					p2 = 0;
					num = 0;
					p1 = null;
					flag = false;
				}
				else if (10754 == c00057a.p000238)
				{
					if (flag)
					{
						if (p1 == null)
						{
							p1 = c00057a;
						}
						p2 += c00057a.p00001b;
					}
				}
				else if (9217 == c00057a.p000238)
				{
					flag = true;
					num = p2;
				}
			}
			p2 = num;
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x00117600 File Offset: 0x00115800
		private static void m000f98(c0005a0 p0)
		{
			c00057a c00057a = p0.p0003fb;
			int p0003ed = c00057a.p0003e9 ? 0 : c00057a.p00020b.p000173;
			while (c00057a != null)
			{
				if (c00057a.p000238 != 25604 || c00057a.p00027b.p000326 == WrapType.Inline)
				{
					c00057a.p0003ed = p0003ed;
					if (10754 == c00057a.p000238)
					{
						c00057a.m0013c2(0);
					}
					p0003ed = c00057a.p000173;
				}
				c00057a = c00057a.p000660;
			}
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x00117688 File Offset: 0x00115888
		private static void m000f99(c0005a0 p0)
		{
			if (!c0005a2.m000f9b(p0))
			{
				return;
			}
			c00057a c00057a;
			int num;
			c0005a2.m000f97(p0, out c00057a, out num);
			if (0 >= num)
			{
				return;
			}
			c00057a c00057a2 = c00057a;
			int p0003ed = c00057a2.p0003ed;
			int p = (p0.p0000e9 - c0005a2.m000f96(p0)) / num;
			while (c00057a2 != null)
			{
				c00057a2.p0003ed = p0003ed;
				if (10754 == c00057a2.p000238 && 0 < num)
				{
					((c0005a3)c00057a2).m0013c2(p);
					num -= c00057a2.p00001b;
				}
				p0003ed = c00057a2.p000173;
				c00057a2 = c00057a2.p000660;
			}
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x00117714 File Offset: 0x00115914
		private static void m000f9a(c0005a0 p0)
		{
			c0005a2.m000f99(p0);
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x0011771C File Offset: 0x0011591C
		private static bool m000f9b(c0005a0 p0)
		{
			return !p0.p0003fc.p000238.p0001f4 && !(21537 == p0.p0003fc.p000238) && !(21639 == p0.p0003fc.p000238);
		}
	}
}
