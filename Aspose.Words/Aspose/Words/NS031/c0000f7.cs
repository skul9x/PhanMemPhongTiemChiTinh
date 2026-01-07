using System;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS030;
using Aspose.Words.NS036;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000324 RID: 804
	internal class c0000f7
	{
		// Token: 0x06001C42 RID: 7234 RVA: 0x000914EC File Offset: 0x0008F6EC
		private c0000f7()
		{
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x000914F4 File Offset: 0x0008F6F4
		internal static void m00001a(c0004c1 p0)
		{
			c0001fe c0001fe = new c0001fe();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && !(p0001e == "rsidDel"))
				{
					if (!(p0001e == "rsidR"))
					{
						if (p0001e == "rsidRPr")
						{
							c0001fe.SetAttr(30, c0001b6.m0005f6(p0000a.p000158));
						}
					}
					else
					{
						int num = c0001b6.m0005f6(p0000a.p000158);
						if (num != p0000a.p000357)
						{
							c0001fe.SetAttr(40, num);
						}
					}
				}
			}
			while (p0000a.m000238("r"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "rPr":
					c000111.m00001a(p0, c0001fe);
					continue;
				case "t":
				case "instrText":
				case "delText":
				case "delInstrText":
				{
					string text = p0000a.m000545();
					if (text.Length == 1 && text[0] == '\u2002')
					{
						c0000f7.m000245(p0, c0001fe, text[0]);
						continue;
					}
					p0000a.p000355.Append(text);
					continue;
				}
				case "tab":
					p0000a.p000355.Append(ControlChar.Tab);
					continue;
				case "cr":
					p0000a.p000355.Append(ControlChar.ParagraphBreak);
					continue;
				case "br":
					p0000a.p000355.Append(c0000f7.m00024b(p0000a, c0001fe));
					continue;
				case "softHyphen":
					p0000a.p000355.Append(ControlChar.f000f27);
					continue;
				case "noBreakHyphen":
					p0000a.p000355.Append(ControlChar.f000f26);
					continue;
				case "sym":
					c0000f7.m000246(p0, c0001fe);
					continue;
				case "endnoteReference":
					c0000f7.m000247(p0, c0001fe, FootnoteType.Endnote);
					continue;
				case "footnoteReference":
					c0000f7.m000247(p0, c0001fe, FootnoteType.Footnote);
					continue;
				case "footnoteRef":
				case "endnoteRef":
					c0000f7.m000245(p0, c0001fe, '\u0002');
					continue;
				case "separator":
					c0000f7.m000245(p0, c0001fe, '\u0003');
					continue;
				case "continuationSeparator":
					c0000f7.m000245(p0, c0001fe, '\u0004');
					continue;
				case "commentReference":
					c0000f7.m000243(p0, c0001fe);
					continue;
				case "annotationRef":
					c0000f7.m000245(p0, c0001fe, '\u0005');
					continue;
				case "fldChar":
					c0000f7.m000249(p0, c0001fe);
					continue;
				case "pict":
				case "object":
					c0000f7.m000248(p0, c0001fe);
					continue;
				case "drawing":
					c0000f7.m0002d1(p0, c0001fe);
					continue;
				case "pgNum":
					c0000f7.m00024a(p0, c0001fe);
					continue;
				}
				p0000a.m00087d();
			}
			c0000f7.m000244(p0, c0001fe);
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000918C4 File Offset: 0x0008FAC4
		private static void m000244(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			string text = p0000a.p000355.ToString();
			if (c0001c3.m00064e(text))
			{
				Run p2 = new Run(p0.p00001f, text, p1);
				p0.m0010c0(p2);
				p0000a.p000355.Length = 0;
			}
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x00091910 File Offset: 0x0008FB10
		private static void m000245(c0004c1 p0, c0001fe p1, char p2)
		{
			c0000f7.m000244(p0, p1);
			p0.m0010c0(new SpecialChar(p0.p00001f, p2, p1));
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x0009192C File Offset: 0x0008FB2C
		private static void m000246(c0004c1 p0, c0001fe p1)
		{
			c0000f7.m000244(p0, p1);
			c0001fe c0001fe = (c0001fe)p1.Clone();
			char c = p0.p0000a5.m000246(c0001fe);
			p0.m0010c0(new Run(p0.p00001f, c.ToString(), c0001fe));
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00091974 File Offset: 0x0008FB74
		private static void m000247(c0004c1 p0, c0001fe p1, FootnoteType p2)
		{
			c0000f7.m000244(p0, p1);
			int p3 = -1;
			bool flag = false;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "customMarkFollows"))
					{
						if (p0001e == "id")
						{
							p3 = c000239.m00076c(p0000a.p000158);
						}
					}
					else if (p0000a.p000158 == "1")
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				return;
			}
			Footnote footnote = p0.m000364(p2, p3);
			if (footnote != null)
			{
				footnote.m001386(p1);
				p0.m0010c0(footnote);
			}
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00091A08 File Offset: 0x0008FC08
		private static void m000243(c0004c1 p0, c0001fe p1)
		{
			c0000f7.m000244(p0, p1);
			int p2 = p0.p0000a5.m00087f("id", 0);
			Comment comment = p0.m0013aa(p2);
			if (comment != null)
			{
				comment.m001386(p1);
				p0.m0010c0(comment);
			}
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00091A48 File Offset: 0x0008FC48
		private static void m000248(c0004c1 p0, c0001fe p1)
		{
			c0000f7.m000244(p0, p1);
			ShapeBase shapeBase = c00019e.m00001a(p0);
			if (shapeBase != null)
			{
				shapeBase.p00017e = p1;
				p0.m0010c0(shapeBase);
			}
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x00091A74 File Offset: 0x0008FC74
		private static void m0002d1(c0004c1 p0, c0001fe p1)
		{
			c0000f7.m000244(p0, p1);
			c0000f0 c0000f = new c0000f0(p0);
			ShapeBase shapeBase = c0000f.m0002d1();
			if (shapeBase != null)
			{
				shapeBase.p00017e = p1;
				p0.m0010c0(shapeBase);
				p0.m0004a8(shapeBase);
			}
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00091AB0 File Offset: 0x0008FCB0
		private static void m000249(c0004c1 p0, c0001fe p1)
		{
			c0000f7.m000244(p0, p1);
			c0000f4.m00001a(p0, p1);
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00091AC0 File Offset: 0x0008FCC0
		private static void m00024a(c0004c1 p0, c0001fe p1)
		{
			c0000f7.m000244(p0, p1);
			p0.m0010c0(new FieldStart(p0.p00001f, (c0001fe)p1.Clone(), FieldType.FieldPage));
			p0.m0010c0(new Run(p0.p00001f, "PAGE", (c0001fe)p1.Clone()));
			p0.m0010c0(new FieldSeparator(p0.p00001f, (c0001fe)p1.Clone(), FieldType.FieldPage, null));
			p0.m0010c0(new Run(p0.p00001f, "XXX", (c0001fe)p1.Clone()));
			p0.m0010c0(new FieldEnd(p0.p00001f, (c0001fe)p1.Clone(), FieldType.FieldPage, true));
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00091B74 File Offset: 0x0008FD74
		private static char m00024b(c0004c6 p0, c0001fe p1)
		{
			char result = '\v';
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (p0001e == "clear")
						{
							p1.SetAttr(45, c000112.m000377(p0.p000158));
						}
					}
					else
					{
						result = c000112.m000379(p0.p000158);
					}
				}
			}
			return result;
		}
	}
}
