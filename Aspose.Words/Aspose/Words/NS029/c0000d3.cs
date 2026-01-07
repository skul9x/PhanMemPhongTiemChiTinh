using System;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS028;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000302 RID: 770
	internal class c0000d3
	{
		// Token: 0x06001B33 RID: 6963 RVA: 0x00083F88 File Offset: 0x00082188
		private c0000d3()
		{
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x00083F90 File Offset: 0x00082190
		internal static void m00001a(c0004c1 p0)
		{
			c0001fe c0001fe = new c0001fe();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("r"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "rPr":
					c0000c4.m00001a(p0, c0001fe);
					continue;
				case "t":
				case "instrText":
				case "delText":
				case "delInstrText":
					c0000d3.m00007b(p0, c0001fe);
					continue;
				case "tab":
					p0000a.p000355.Append(ControlChar.Tab);
					continue;
				case "cr":
					p0000a.p000355.Append(ControlChar.ParagraphBreak);
					continue;
				case "br":
					p0000a.p000355.Append(c0000d3.m00024b(c0001fe, p0000a));
					continue;
				case "softHyphen":
					p0000a.p000355.Append(ControlChar.f000f27);
					continue;
				case "noBreakHyphen":
					p0000a.p000355.Append(ControlChar.f000f26);
					continue;
				case "sym":
					c0000d3.m000246(p0, c0001fe);
					continue;
				case "footnote":
					c0000d3.m000247(c0001fe, p0, FootnoteType.Footnote);
					continue;
				case "endnote":
					c0000d3.m000247(c0001fe, p0, FootnoteType.Endnote);
					continue;
				case "footnoteRef":
				case "endnoteRef":
					c0000d3.m000245(p0, c0001fe, '\u0002');
					continue;
				case "separator":
					c0000d3.m000245(p0, c0001fe, '\u0003');
					continue;
				case "continuationSeparator":
					c0000d3.m000245(p0, c0001fe, '\u0004');
					continue;
				case "annotation":
					c0000d3.m000243(p0, c0001fe);
					continue;
				case "annotationRef":
					c0000d3.m000245(p0, c0001fe, '\u0005');
					continue;
				case "fldChar":
					c0000d3.m000249(p0, c0001fe);
					continue;
				case "pict":
					c0000d3.m000248(p0, c0001fe);
					continue;
				case "pgNum":
					c0000d3.m00024a(p0, c0001fe);
					continue;
				}
				p0000a.m00087d();
			}
			c0000d3.m000244(p0, c0001fe);
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x00084274 File Offset: 0x00082474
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

		// Token: 0x06001B36 RID: 6966 RVA: 0x000842C0 File Offset: 0x000824C0
		private static void m00007b(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			string p0001e = p0000a.p0001e3;
			while (p0000a.m00087c(p0001e, true))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (!(p0001e2 == ""))
					{
						if (p0001e2 == "pict")
						{
							c0000d3.m000248(p0, p1);
						}
					}
					else
					{
						string p2 = p0000a.p000158;
						if (p2.Length == 1 && p2[0] == '\u2002')
						{
							c0000d3.m000245(p0, p1, p2[0]);
						}
						else
						{
							p0000a.p000355.Append(p2);
						}
					}
				}
			}
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x00084358 File Offset: 0x00082558
		private static void m000245(c0004c1 p0, c0001fe p1, char p2)
		{
			c0000d3.m000244(p0, p1);
			p0.m0010c0(new SpecialChar(p0.p00001f, p2, p1));
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x00084374 File Offset: 0x00082574
		private static void m000246(c0004c1 p0, c0001fe p1)
		{
			c0000d3.m000244(p0, p1);
			c0001fe c0001fe = (c0001fe)p1.Clone();
			char c = p0.p0000a5.m000246(c0001fe);
			p0.m0010c0(new Run(p0.p00001f, c.ToString(), c0001fe));
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000843BC File Offset: 0x000825BC
		private static void m000247(c0001fe p0, c0004c1 p1, FootnoteType p2)
		{
			c0000d3.m000244(p1, p0);
			Footnote footnote = new Footnote(p1.p00001f, p2, true, p0);
			bool flag = false;
			c0004c6 p0000a = p1.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && !(p0001e == "type") && p0001e == "suppressRef" && p0000a.p000158 == "on")
				{
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			c0000d1.m00001a(p1, footnote);
			footnote.m001386(p0);
			p1.m0010c0(footnote);
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x00084444 File Offset: 0x00082644
		private static void m000243(c0004c1 p0, c0001fe p1)
		{
			c0000d3.m000244(p0, p1);
			Comment comment = c0000d2.m000243(p1, p0);
			comment.m001386(p1);
			p0.m0010c0(comment);
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x00084470 File Offset: 0x00082670
		private static void m000248(c0004c1 p0, c0001fe p1)
		{
			c0000d3.m000244(p0, p1);
			ShapeBase shapeBase = c00019e.m00001a(p0);
			if (shapeBase != null)
			{
				shapeBase.p00017e = p1;
				p0.m0010c0(shapeBase);
			}
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x0008449C File Offset: 0x0008269C
		private static void m000249(c0004c1 p0, c0001fe p1)
		{
			c0000d3.m000244(p0, p1);
			c0000c5.m00001a(p0, p1);
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000844AC File Offset: 0x000826AC
		private static void m00024a(c0004c1 p0, c0001fe p1)
		{
			c0000d3.m000244(p0, p1);
			p0.m0010c0(new FieldStart(p0.p00001f, (c0001fe)p1.Clone(), FieldType.FieldPage));
			p0.m0010c0(new Run(p0.p00001f, "PAGE", (c0001fe)p1.Clone()));
			p0.m0010c0(new FieldSeparator(p0.p00001f, (c0001fe)p1.Clone(), FieldType.FieldPage, null));
			p0.m0010c0(new Run(p0.p00001f, "XXX", (c0001fe)p1.Clone()));
			p0.m0010c0(new FieldEnd(p0.p00001f, (c0001fe)p1.Clone(), FieldType.FieldPage, true));
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x00084560 File Offset: 0x00082760
		private static char m00024b(c0001fe p0, c0004c6 p1)
		{
			char result = '\v';
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (p0001e == "clear")
						{
							p0.SetAttr(45, c0000c3.m0001f8(p1.p000158));
						}
					}
					else
					{
						result = c0000c3.m0001fc(p1.p000158);
					}
				}
			}
			return result;
		}
	}
}
