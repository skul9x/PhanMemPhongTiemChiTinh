using System;
using System.Xml;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS026;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x0200022A RID: 554
	internal class c000140
	{
		// Token: 0x0600130C RID: 4876 RVA: 0x0004DD04 File Offset: 0x0004BF04
		private c000140()
		{
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x0004DD0C File Offset: 0x0004BF0C
		internal static void m00001a(c0000d6 p0, string p1, CompositeNode p2, c00011d p3, bool p4)
		{
			c000140.m00001a(p0, p1, p2);
			if (p3 == null)
			{
				return;
			}
			Paragraph paragraph = (Paragraph)p2.LastChild;
			if (p4)
			{
				paragraph.p00017d.p0002f2 = p3.p0006bb.ListId;
				paragraph.ListFormat.List = p3.p0006bb;
				paragraph.p00017d.p000093 = p0.p000093;
				return;
			}
			c000236 p0002f = p3.p0006bb.p0002f4;
			paragraph.p00017d.p0005d3 = p0002f.p0001a0.m000c1e(p0.p000093).p00017d.p0005d3;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0004DDA0 File Offset: 0x0004BFA0
		internal static void m00001a(c0000d6 p0, string p1, CompositeNode p2)
		{
			c0000dc p00008b = p0.p00008b;
			WhitespaceHandling p0001e = p00008b.p0001e6;
			p00008b.p0001e6 = WhitespaceHandling.All;
			p0.p00008f = null;
			while (p00008b.m000881())
			{
				c000140.m0003cf(p0);
			}
			c00015e c00015e = (c00015e)p0.p00008c.get_p000013(p0.p00008f, "paragraph", p0.p000091, true);
			Paragraph paragraph;
			if (p0.p00009b != null)
			{
				paragraph = (Paragraph)p0.p00009b.Clone(true);
				p0.p00009b = null;
			}
			else
			{
				paragraph = new Paragraph(p0.p00001f);
			}
			p2.AppendChild(paragraph);
			if (p1 == "h")
			{
				c000140.m0003ce(p0, paragraph);
			}
			c000140.m0003d0(p0, paragraph, p1, c00015e, p2);
			c000140.m0003d2(p0, paragraph, c00015e);
			if (c00015e == null)
			{
				Style style = p0.p00001f.Styles[(p0.p00008f == null) ? "Standard" : p0.p00008f];
				if (style != null)
				{
					paragraph.ParagraphFormat.Style = style;
				}
			}
			else
			{
				if (c00015e.p00017d != null)
				{
					paragraph.p00017d = (c00028a)c00015e.p00017d.Clone();
				}
				if (c0001c3.m00064e(c00015e.p0000d6))
				{
					Style style2 = p0.p00001f.Styles[c00015e.p0000d6];
					if (style2 != null && style2.Type == StyleType.Paragraph)
					{
						paragraph.ParagraphFormat.Style = style2;
					}
				}
			}
			c00016b.m000498(paragraph.ParagraphFormat);
			p00008b.p0001e6 = p0001e;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x0004DF08 File Offset: 0x0004C108
		private static void m0003ce(c0000d6 p0, Paragraph p1)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			string text = p00008b.m00087e("outline-level", null);
			if (c0001c3.m00064e(text))
			{
				p1.p00017d.m0006a7(1000, int.Parse(text));
			}
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0004DF54 File Offset: 0x0004C154
		private static void m0003cf(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			string p0001e;
			if ((p0001e = p00008b.p0001e3) != null)
			{
				if (!(p0001e == "style-name"))
				{
					if (!(p0001e == "class-names") && !(p0001e == "cond-style-name"))
					{
						return;
					}
				}
				else
				{
					p0.p00008f = p00008b.p000158;
				}
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0004DFA8 File Offset: 0x0004C1A8
		internal static void m0003d0(c0000d6 p0, Paragraph p1, string p2, c00015e p3, CompositeNode p4)
		{
			c0000dc p00008b = p0.p00008b;
			string p5 = (p2 == "span") ? "text" : "paragraph";
			c000156 c = (c000156)p0.p00008c.get_p000013(p0.p00008f, p5, p0.p000091, true);
			if (c == null)
			{
				c = (c000156)p0.p00008c.get_p000013(p0.p00008f, p5, false, false);
			}
			c0001fe c0001fe = new c0001fe();
			if (c != null)
			{
				if (c.p00017e != null)
				{
					c0001fe = c.m000871(p3);
				}
				if (c.p00017e != null && (p2 == "p" || p2 == "h"))
				{
					p1.p000642 = c.p00017e;
				}
			}
			p0.p00009d = true;
			while (p00008b.m00087c(p2, true))
			{
				if (!c0000d6.m00025c(p0, p1))
				{
					string p0001e;
					switch (p0001e = p00008b.p0001e3)
					{
					case "":
						c000140.m00007b(p0, p1, c0001fe);
						continue;
					case "s":
						c000140.m0003d3(p0, p1, c0001fe);
						continue;
					case "tab":
						c000140.m0003d4(p0, p1, c0001fe);
						continue;
					case "line-break":
						c000140.m0003d1(p0, p1, c0001fe, ControlChar.LineBreak);
						continue;
					case "span":
						c000140.m0003d5(p0, p1, p3, p4);
						p0.p00009d = true;
						continue;
					case "a":
						c000140.m0003d6(p0, p1, p3, p4, c0001fe);
						continue;
					case "note":
						c000140.m0003d7(p0, p1, c0001fe);
						p0.p00009d = true;
						continue;
					case "annotation":
						c000140.m0003d8(p0, p1);
						p0.p00009d = true;
						continue;
					case "bookmark":
						p1.AppendChild(new BookmarkStart(p0.p00001f, p00008b.m00087e("name", null)));
						continue;
					case "bookmark-start":
						p1.AppendChild(new BookmarkStart(p0.p00001f, p00008b.m00087e("name", null)));
						continue;
					case "bookmark-end":
						p1.AppendChild(new BookmarkEnd(p0.p00001f, p00008b.m00087e("name", null)));
						continue;
					}
					c00013a.m00001a(p0, p1, c0001fe);
					p0.p00009d = true;
				}
				else
				{
					p0.p00009d = true;
				}
			}
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0004E278 File Offset: 0x0004C478
		private static void m0003d1(c0000d6 p0, Paragraph p1, c0001fe p2, string p3)
		{
			if (p0.p00009d || p1.Runs.Count == 0)
			{
				p1.Runs.Add(new Run(p0.p00001f, p3, p2));
				p0.p00009d = false;
				return;
			}
			p1.Runs[p1.Runs.Count - 1].Text = string.Format("{0}{1}", p1.Runs[p1.Runs.Count - 1].Text, p3);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0004E300 File Offset: 0x0004C500
		internal static void m0003d2(c0000d6 p0, Paragraph p1, c00015e p2)
		{
			if (p0.p000090)
			{
				p1.p00017d.m0006a7(1060, true);
				p0.p000090 = false;
			}
			p0.p000090 = (p2 != null && p2.p000090);
			if (p2 != null && p1.Runs.Count > 0)
			{
				if (p2.p00057c)
				{
					p1.p00064e.Text = string.Format("{0}{1}", ControlChar.ColumnBreak, p1.p00064e.Text);
				}
				if (p2.p00057b)
				{
					p1.Runs[p1.Runs.Count - 1].Text = string.Format("{0}{1}", p1.p00064e.Text, ControlChar.ColumnBreak);
				}
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0004E3C4 File Offset: 0x0004C5C4
		private static void m00007b(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			string text = p0.p00008b.p000158;
			if (c0001c3.m00064e(text))
			{
				if (text.IndexOf(ControlChar.CrLf) >= 0 || text.IndexOf(ControlChar.Lf) >= 0)
				{
					char[] separator = new char[]
					{
						'\r',
						'\n'
					};
					string[] array = text.Split(separator);
					string text2 = "";
					for (int i = 0; i < array.Length; i++)
					{
						if (c0001c3.m00064e(array[i]))
						{
							bool flag = i == 0 && p1.Runs.Count == 0;
							string text3 = array[i];
							if (p0.p00009d)
							{
								text3 = string.Format("{0}{1}", flag ? "" : " ", text3.TrimStart(new char[]
								{
									' '
								}));
							}
							text2 = string.Format("{0}{1}", text2, text3);
						}
					}
					text = text2;
				}
				if (p0.p00009d)
				{
					string text4 = text.TrimStart(new char[]
					{
						' '
					});
					bool flag2 = !c0001c3.m00064e(text4);
					bool flag3 = p1.Runs.Count > 0 && p1.LastChild is Run && (p1.LastChild as Run).Text.EndsWith(" ");
					if (flag2 && (flag3 || p1.Runs.Count == 0 || p1.LastChild is Comment))
					{
						return;
					}
					if (flag3 || (p1.Runs.Count == 0 && !p1.p0002fe))
					{
						text = text4;
					}
				}
				if (text.EndsWith(" "))
				{
					text = string.Format("{0}{1}", text.TrimEnd(new char[]
					{
						' '
					}), " ");
				}
				text = text.Replace('‑', '\u001e');
				text = text.Replace('­', '\u001f');
				c000140.m0003d1(p0, p1, p2, text);
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0004E5B8 File Offset: 0x0004C7B8
		private static void m0003d3(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			c0000dc p00008b = p0.p00008b;
			string p3 = ControlChar.f0015a1;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "c")
				{
					p3 = "".PadRight((int)ushort.Parse(p00008b.p000158), ' ');
				}
			}
			c000140.m0003d1(p0, p1, p2, p3);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0004E614 File Offset: 0x0004C814
		private static void m0003d4(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			c000140.m0003d1(p0, p1, p2, ControlChar.Tab);
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "text:tab-ref")
				{
					return;
				}
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0004E658 File Offset: 0x0004C858
		private static void m0003d5(c0000d6 p0, Paragraph p1, c00015e p2, CompositeNode p3)
		{
			string p00008f = p0.p00008f;
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style-name"))
					{
						if (!(p0001e == "class-names"))
						{
						}
					}
					else
					{
						p0.p00008f = p00008b.p000158;
					}
				}
			}
			c000140.m0003d0(p0, p1, "span", p2, p3);
			p0.p00008f = p00008f;
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0004E6C4 File Offset: 0x0004C8C4
		private static void m0003d6(c0000d6 p0, Paragraph p1, c00015e p2, CompositeNode p3, c0001fe p4)
		{
			c0000dc p00008b = p0.p00008b;
			FieldStart newChild = new FieldStart(p0.p00001f, p4, FieldType.FieldHyperlink);
			p1.AppendChild(newChild);
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "href")
				{
					Run newChild2 = new Run(p0.p00001f, string.Format("HYPERLINK \"{0}\"", p00008b.p000158));
					p1.AppendChild(newChild2);
				}
			}
			p1.AppendChild(new FieldSeparator(p0.p00001f, p4, FieldType.FieldHyperlink, null));
			c000140.m0003d0(p0, p1, "a", p2, p3);
			p1.AppendChild(new FieldEnd(p0.p00001f, p4, FieldType.FieldHyperlink, true));
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0004E774 File Offset: 0x0004C974
		private static void m0003d7(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			c0000dc p00008b = p0.p00008b;
			FootnoteType footnoteType = (p00008b.m00087e("note-class", "endnote") == "endnote") ? FootnoteType.Endnote : FootnoteType.Footnote;
			Footnote footnote = new Footnote(p0.p00001f, footnoteType, true, p2);
			p2.m0006ef(footnote.p00017e);
			while (p00008b.m000238("note"))
			{
				string p0001e;
				if ((p0001e = p0.p00008b.p0001e3) != null)
				{
					if (p0001e == "note-citation")
					{
						continue;
					}
					if (p0001e == "note-body")
					{
						c00013d.m00001a(p0, "note-body", footnote);
						continue;
					}
				}
				p0.p00008b.m00087d();
			}
			Paragraph firstParagraph = footnote.FirstParagraph;
			if (firstParagraph != null)
			{
				firstParagraph.InsertBefore(new SpecialChar(p0.p00001f, '\u0002', p2), firstParagraph.FirstChild);
			}
			p1.AppendChild(footnote);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0004E848 File Offset: 0x0004CA48
		private static void m0003d8(c0000d6 p0, Paragraph p1)
		{
			if (p1.ChildNodes.Count > 0 && p1.LastChild is Run && (p1.LastChild as Run).Text == "\n")
			{
				p1.LastChild.Remove();
			}
			c0000dc p00008b = p0.p00008b;
			Comment comment = new Comment(p0.p00001f);
			while (p00008b.m000238("annotation"))
			{
				string p0001e;
				if ((p0001e = p0.p00008b.p0001e3) != null)
				{
					if (!(p0001e == "creator"))
					{
						if (p0001e == "date")
						{
							comment.DateTime = c000158.m00041f(p00008b.m000545());
							continue;
						}
						if (p0001e == "p")
						{
							c000140.m00001a(p0, p00008b.p0001e3, comment);
							continue;
						}
						if (p0001e == "list")
						{
							c00013e.m00001a(p0, comment, null);
							continue;
						}
					}
					else
					{
						comment.Author = p00008b.m000545();
						if (c0001c3.m00064e(comment.Author))
						{
							comment.Initial = comment.Author.Substring(0, 1).ToUpper();
							continue;
						}
						continue;
					}
				}
				p0.p00008b.m00087d();
			}
			p1.AppendChild(comment);
		}
	}
}
