using System;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000227 RID: 551
	internal class c00013d
	{
		// Token: 0x060012F8 RID: 4856 RVA: 0x0004D4D0 File Offset: 0x0004B6D0
		private c00013d()
		{
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0004D4D8 File Offset: 0x0004B6D8
		internal static void m00001a(c0000d6 p0, string p1, CompositeNode p2)
		{
			c00013d.m00001a(p0, p1, p2, null);
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0004D4E4 File Offset: 0x0004B6E4
		internal static void m00001a(c0000d6 p0, string p1, CompositeNode p2, c000160 p3)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238(p1))
			{
				p0.p00008f = p00008b.m00087e("style-name", "Standard");
				c00016e c00016e = c00013d.m0003c8(p0);
				p2 = c00013d.m0003c4(p0, c00016e, p2);
				if (!c00013d.m000238(p0, p2, p3, c00016e))
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0004D53C File Offset: 0x0004B73C
		internal static bool m000238(c0000d6 p0, CompositeNode p1, c00016e p2)
		{
			return c00013d.m000238(p0, p1, null, p2);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0004D548 File Offset: 0x0004B748
		internal static bool m000238(c0000d6 p0, CompositeNode p1, c000160 p2, c00016e p3)
		{
			c0000dc p00008b = p0.p00008b;
			if (c0000d6.m00025c(p0, p1))
			{
				return true;
			}
			string p0001e;
			switch (p0001e = p00008b.p0001e3)
			{
			case "p":
			case "h":
				c000140.m00001a(p0, p00008b.p0001e3, p1);
				return true;
			case "list":
				c00013e.m00001a(p0, p1, null);
				return true;
			case "table":
				c000142.m00001a(p0, p1, p2);
				return true;
			case "table-of-content":
				c000133.m00001a(p0, p1, p3);
				return true;
			case "section":
				c000131.m00001a(p0, p3);
				return true;
			case "control":
				c000132.m00001a(p0, p1);
				return true;
			}
			return false;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0004D654 File Offset: 0x0004B854
		internal static CompositeNode m0003c4(c0000d6 p0, c00016e p1, CompositeNode p2)
		{
			if (!c00013d.m0003c6(p0) || (p2 != null && !(p2 is Body)))
			{
				return p2;
			}
			Section section = p0.p00001f.LastSection;
			bool flag = c00013d.m0003c5(p0, p1);
			bool flag2 = p0.p000099 || p0.p000098 || flag || p0.p00001f.Sections.Count == 0;
			if (flag2 || (p2 == null && p0.p000097.Count == 0))
			{
				if (p0.p000097.Count == 0)
				{
					if (flag2)
					{
						section = p1.p0000e5.Clone();
						section.AppendChild(new Body(p0.p00001f));
					}
				}
				else
				{
					section = ((Section)p0.p000097.Peek()).Clone();
					p1.p0000e5.p0000ae.m0006ef(section.p0000ae);
				}
				p0.p00001f.Sections.Add(section);
				if (flag)
				{
					section.p0000ae.p000443 = SectionStart.NewPage;
				}
				c00013d.m0003c7(p0, p1, section);
				p0.p000095 = p1.p0000e4;
				c00015a c00015a = (c00015a)p0.p00008c.get_p000013(p0.p00008f, null, p0.p000091, true);
				p0.p000094 = ((c00015a != null) ? c00015a.p0000d5 : "Standard");
				p0.p00009a = (p0.p00008f != "Standard" && c00015a != null && c00015a is c00015e && (c00015a as c00015e).p0000d5 != null);
			}
			p0.p000099 = false;
			p0.p000098 = false;
			return section.Body;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0004D7E0 File Offset: 0x0004B9E0
		private static bool m0003c5(c0000d6 p0, c00016e p1)
		{
			c00015a c00015a = (c00015a)p0.p00008c.get_p000013(p0.p00008f, null, p0.p000091, true);
			c00016e c00016e = c00013d.m0003c8(p0.p00008d, p0.p000094);
			bool flag = c00015a != null && c00015a.p0000d5 != null;
			bool flag2 = false;
			if (!flag && c00016e.p0000e4 != null)
			{
				c00016e c00016e2 = p0.p00008d.get_p000013(c00016e.p0000e4);
				if (c00016e2 != null)
				{
					p1 = c00016e2;
					flag2 = true;
				}
			}
			bool flag3 = p1.p0000a1 != p0.p000094 && p0.p000094 != null;
			return (flag || flag2) && ((!flag2 && (flag3 || p0.p00009a || !p1.p0000e5.p0000ae.Equals(c00016e.p0000e5.p0000ae))) || (c00015a is c00015e && ((c00015e)c00015a).p00057d));
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0004D8CC File Offset: 0x0004BACC
		private static bool m0003c6(c0000d6 p0)
		{
			string p0001e = p0.p00008b.p0001e3;
			return p0001e == "p" || p0001e == "h" || p0001e == "table" || p0001e == "list" || p0001e == "line";
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0004D928 File Offset: 0x0004BB28
		internal static void m0003c7(c0000d6 p0, c00016e p1, Section p2)
		{
			c000127 c = p0.p00008c.get_p000013(p1.p0000e3, null, p0.p000091, true) as c000127;
			p2.PageSetup.HeaderDistance = p2.PageSetup.TopMargin;
			p2.PageSetup.FooterDistance = p2.PageSetup.BottomMargin;
			if (c == null)
			{
				return;
			}
			if (c.p0000b0 != null)
			{
				p2.PageSetup.TopMargin = p2.PageSetup.TopMargin + c00026e.m000806(c.p0000b0.p0000b2);
			}
			if (c.p0000b1 != null)
			{
				p2.PageSetup.BottomMargin = p2.PageSetup.BottomMargin + c00026e.m000806(c.p0000b1.p0000b2);
			}
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0004D9E4 File Offset: 0x0004BBE4
		internal static c00016e m0003c8(c0000d6 p0)
		{
			c00015a c00015a = (c00015a)p0.p00008c.get_p000013(p0.p00008f, null, p0.p000091, true);
			string p = (c00015a != null) ? c00015a.p0000d5 : p0.p000094;
			return c00013d.m0003c8(p0.p00008d, p);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x0004DA30 File Offset: 0x0004BC30
		internal static c00016e m0003c8(c000170 p0, string p1)
		{
			c00016e c00016e = p0.get_p000013(p1);
			if (c00016e != null)
			{
				return c00016e;
			}
			return p0.get_p000013("Standard");
		}
	}
}
