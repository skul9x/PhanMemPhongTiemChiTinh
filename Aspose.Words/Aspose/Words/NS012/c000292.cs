using System;
using Aspose.Words.NS013;
using Aspose.Words.NS033;

namespace Aspose.Words.NS012
{
	// Token: 0x0200016D RID: 365
	internal class c000292
	{
		// Token: 0x06000EAE RID: 3758 RVA: 0x00039F54 File Offset: 0x00038154
		private c000292()
		{
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00039F5C File Offset: 0x0003815C
		internal static Style m000874(i000289 p0)
		{
			DocumentBase documentBase = p0.m000873();
			c0001fe c0001fe = p0.m000871();
			return documentBase.Styles.m000c6f(c0001fe.p0002ee, 10);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00039F8C File Offset: 0x0003818C
		internal static c0001fe m000875(i000289 p0, bool p1)
		{
			c0001fe c0001fe = new c0001fe();
			c000292.m000876(p0, c0001fe, p1);
			return c0001fe;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00039FA8 File Offset: 0x000381A8
		internal static void m000876(i000289 p0, c0001fe p1, bool p2)
		{
			Paragraph paragraph = p0.m000872();
			Style p3 = (paragraph != null) ? paragraph.p000640 : null;
			Style p4 = c000292.m000874(p0);
			c0001fe p5 = p0.m000871();
			c000292.m000876(p0.m000873(), p3, p4, p5, p1, p2);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00039FE8 File Offset: 0x000381E8
		internal static void m000876(DocumentBase p0, Style p1, Style p2, c0001fe p3, c0001fe p4, bool p5)
		{
			if (p5)
			{
				p0.Styles.p000348.m0006ef(p4);
			}
			if (p1 != null)
			{
				p1.m000876(p4);
			}
			if (p2 != null)
			{
				p2.m000876(p4);
			}
			p3.m0006ef(p4);
			c000292.m000877(p0 as Document, p4);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0003A038 File Offset: 0x00038238
		private static void m000877(Document p0, c0001fe p1)
		{
			if (p0 == null)
			{
				return;
			}
			c0001f3 p0006be = p0.p0006be;
			if (p0006be == null)
			{
				return;
			}
			c000292.m000878(p0006be, p1, 530, 230);
			c000292.m000878(p0006be, p1, 560, 270);
			c000292.m000878(p0006be, p1, 550, 235);
			c000292.m000878(p0006be, p1, 540, 240);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0003A098 File Offset: 0x00038298
		private static void m000878(c0001f3 p0, c0001fe p1, int p2, int p3)
		{
			object obj = p1.m0006ed(p2);
			if (obj == null)
			{
				return;
			}
			string text = p0.m0006bc((enum0001b2)obj);
			if (c0001c3.m00064e(text))
			{
				p1.SetAttr(p3, text);
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0003A0D0 File Offset: 0x000382D0
		internal static object m0006ee(i000289 p0, int p1)
		{
			Style style = c000292.m000874(p0);
			object obj = style.m000c63(p1, false);
			if (obj != null)
			{
				return obj;
			}
			Paragraph paragraph = p0.m000872();
			if (paragraph != null)
			{
				return paragraph.p000640.m000c63(p1, true);
			}
			return c0001fe.m0012dd(p1);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0003A110 File Offset: 0x00038310
		internal static bool m000879(i000289 p0)
		{
			return p0.m000871().p000596;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0003A120 File Offset: 0x00038320
		internal static bool m00087a(i000289 p0)
		{
			return p0.m000871().p000595;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0003A130 File Offset: 0x00038330
		internal static bool m00087b(NodeType p0)
		{
			switch (p0)
			{
			case NodeType.BookmarkStart:
			case NodeType.BookmarkEnd:
			case NodeType.GroupShape:
			case NodeType.Shape:
			case NodeType.Comment:
			case NodeType.Footnote:
			case NodeType.Run:
			case NodeType.FieldStart:
			case NodeType.FieldSeparator:
			case NodeType.FieldEnd:
			case NodeType.FormField:
			case NodeType.SpecialChar:
			case NodeType.SmartTag:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0003A184 File Offset: 0x00038384
		internal static object m0006a1(i0001ff p0, int p1)
		{
			if (p0 == null)
			{
				return null;
			}
			object obj = p0.m0006cd(p1);
			if (obj == null)
			{
				return p0.m0006cf(p1);
			}
			if (!(obj is enum000165))
			{
				return obj;
			}
			enum000165 @enum = (enum000165)obj;
			switch (@enum)
			{
			case enum000165.f000723:
			case enum000165.f000724:
				return obj;
			default:
				switch (@enum)
				{
				case enum000165.f000725:
					return p0.m0006cf(p1);
				case enum000165.f000726:
					return c000272.m000815((enum000165)p0.m0006cf(p1));
				default:
					throw new InvalidOperationException(string.Intern("Unknown BoolEx value."));
				}
				break;
			}
		}
	}
}
