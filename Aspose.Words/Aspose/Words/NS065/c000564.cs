using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS019;
using Aspose.Words.NS055;
using Aspose.Words.Properties;
using Aspose.Words.Tables;

namespace Aspose.Words.NS065
{
	// Token: 0x020004ED RID: 1261
	internal class c000564 : DocumentVisitor, i000218, i000219
	{
		// Token: 0x06002DA4 RID: 11684 RVA: 0x0010876C File Offset: 0x0010696C
		void i000218.m0006fa(c000216 p0)
		{
			this.f001788 = p0;
			this.f0004d9 = p0.f000ade;
			p0.m0006f7();
			c00007f.m000146(this.f0004d9);
			this.f00012d = new c000565();
			this.f00012d.m000706(p0.f000a71);
			SaveOptions saveOptions = this.f0004d9.SaveOptions;
			if (saveOptions.PdfExportBookmarkLevel > 0)
			{
				this.f00012d.m0009c8("IsBookmarked", true);
				this.f00012d.m0009c8("BookMarkLevel", saveOptions.PdfExportBookmarkLevel);
			}
			this.f00012d.m0009c8("TabStopPosition", c00026e.m000806(this.f0004d9.p000619.f0009c0));
			this.f00012d.m0009c8("IsCoreFontUsed", false);
			this.f00012d.m0009c8("IsPageNumberForDocument", true);
			Color p = this.m000e9f();
			if (!p.IsEmpty)
			{
				this.f00012d.m0009c8("BackgroundColor", p);
			}
			BuiltInDocumentProperties builtInDocumentProperties = this.f0004d9.BuiltInDocumentProperties;
			this.f00012d.m0009c8("Author", builtInDocumentProperties.Author);
			this.f00012d.m0009c8("Title", builtInDocumentProperties.Title);
			this.f00012d.m0009c8("Producer", builtInDocumentProperties.Company);
			this.f00012d.m0009c8("Keywords", builtInDocumentProperties.Keywords);
			this.f00012d.m0009c8("Subject", builtInDocumentProperties.Subject);
			if (c0001c3.m00064e(builtInDocumentProperties.Category) || c0001c3.m00064e(builtInDocumentProperties.Comments))
			{
				this.f00012d.m000abb("XmpMetadata");
				this.m000ea0("pdf:Category", builtInDocumentProperties.Category);
				this.m000ea0("pdf:Comments", builtInDocumentProperties.Comments);
				this.f00012d.m000abd();
			}
			this.f0019e8 = c0004dc.m000caa(this.f0004d9);
			this.f00195f = new c000566(this);
			this.f001962 = new c000567(this);
			this.f00195c = new c000568(this);
			this.f0017ac = new c000222(this);
			this.m000ea1();
			for (Node node = this.f0004d9.FirstChild; node != null; node = node.NextSibling)
			{
				this.m000daf((Section)node);
			}
			this.f00012d.m000707();
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x001089A4 File Offset: 0x00106BA4
		internal Color m000e9f()
		{
			Color result = Color.Empty;
			if (this.f0004d9.ViewOptions.DisplayBackgroundShape)
			{
				Shape p00001e = this.f0004d9.p00001e;
				if (p00001e != null)
				{
					Fill fill = p00001e.Fill;
					if (fill.On)
					{
						Color color = fill.Color;
						if (color != Color.White)
						{
							result = color;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x00108A00 File Offset: 0x00106C00
		private void m000ea0(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				this.f00012d.m000abb("MetadataItem");
				this.f00012d.m0009c8("XmlNamespace", "xmlns:pdf='http://ns.adobe.com/pdf/1.3/'");
				this.f00012d.m0009c8("Name", p0);
				this.f00012d.m0009c8("Value", p1);
				this.f00012d.m000abd();
			}
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x00108A68 File Offset: 0x00106C68
		private void m000ea1()
		{
			this.f0019f0 = CollectionsUtil.CreateCaseInsensitiveHashtable();
			this.f0019f1 = new Hashtable();
			NodeCollection childNodes = this.f0004d9.GetChildNodes(NodeType.BookmarkStart, true, false);
			foreach (object obj in childNodes)
			{
				BookmarkStart bookmarkStart = (BookmarkStart)obj;
				string key = bookmarkStart.Name.StartsWith("#") ? bookmarkStart.Name.Substring(1) : bookmarkStart.Name;
				Paragraph paragraph = (Paragraph)bookmarkStart.GetAncestor(NodeType.Paragraph);
				string text = this.m000ea4(paragraph);
				if (!c0001c3.m00064e(text))
				{
					text = this.m000ea2();
					this.f0019f1.Add(paragraph, text);
				}
				this.f0019f0.Add(key, text);
			}
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x00108B54 File Offset: 0x00106D54
		internal string m000ea2()
		{
			return string.Format("paraId_{0}", ++this.f0019f2);
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x00108B84 File Offset: 0x00106D84
		private string m000ea3(string p0)
		{
			return (string)this.f0019f0[p0];
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x00108B98 File Offset: 0x00106D98
		internal string m000ea4(Paragraph p0)
		{
			return (string)this.f0019f1[p0];
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x00108BAC File Offset: 0x00106DAC
		private void m000daf(Section p0)
		{
			this.f0019e9 = p0;
			if (!base.p0002da)
			{
				this.f00012d.m000abb("Section");
				c00056b.m000f1d(p0.PageSetup, this.f00012d);
				this.f00195f.m0008b4(p0);
			}
			Body body = p0.Body;
			if (this.f0019ea && c000564.m000ea5(p0) && c000564.m000ea6(body))
			{
				this.f0019ea = false;
			}
			else
			{
				this.f0019ea = true;
				body.Accept(this);
			}
			if (!base.p0002da)
			{
				this.f00012d.m000abd();
			}
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x00108C40 File Offset: 0x00106E40
		private static bool m000ea5(Section p0)
		{
			Section section = (Section)p0.NextSibling;
			return section == null || section.PageSetup.SectionStart != SectionStart.Continuous;
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x00108C70 File Offset: 0x00106E70
		private static bool m000ea6(Body p0)
		{
			Node lastChild = p0.LastChild;
			bool flag = lastChild == null;
			if (!flag)
			{
				Node p0002ff = lastChild.p0002ff;
				flag = (p0002ff == lastChild);
				if (flag)
				{
					Paragraph paragraph = p0002ff as Paragraph;
					if (paragraph != null)
					{
						for (Node node = paragraph.FirstChild; node != null; node = node.NextSibling)
						{
							if (node.NodeType != NodeType.BookmarkEnd)
							{
								flag = false;
								break;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x00108CCC File Offset: 0x00106ECC
		public override VisitorAction VisitTableStart(Table table)
		{
			if (this.f0019f4 == null && this.m000ea7(table))
			{
				Paragraph paragraph = table.NextSibling as Paragraph;
				if (paragraph != null)
				{
					paragraph.Accept(this);
					this.f0019f4 = paragraph;
				}
			}
			return this.f001962.m000e77(table, this.f00195c.p0003e2);
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x00108D20 File Offset: 0x00106F20
		internal bool m000ea7(Table p0)
		{
			if (!this.f0004d9.SaveOptions.PdfExportFloatingTables)
			{
				return false;
			}
			if (p0.p000572)
			{
				return false;
			}
			if (p0.FirstRow == null)
			{
				return false;
			}
			c000066 p0000ba = p0.FirstRow.p0000ba;
			return p0000ba.p0005e7 && c000568.m000ef8(p0000ba.p000325);
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x00108D78 File Offset: 0x00106F78
		public override VisitorAction VisitTableEnd(Table table)
		{
			return this.f001962.m000e79(table);
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x00108D88 File Offset: 0x00106F88
		public override VisitorAction VisitRowStart(Row row)
		{
			return this.f001962.m000e7a(row);
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x00108D98 File Offset: 0x00106F98
		public override VisitorAction VisitRowEnd(Row row)
		{
			return this.f001962.m000e7b(row);
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x00108DA8 File Offset: 0x00106FA8
		public override VisitorAction VisitCellStart(Cell cell)
		{
			return this.f001962.m000e7c(cell);
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x00108DB8 File Offset: 0x00106FB8
		public override VisitorAction VisitCellEnd(Cell cell)
		{
			return this.f001962.m000e7d(cell);
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x00108DC8 File Offset: 0x00106FC8
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			if (this.f0019f4 == para)
			{
				this.f0019f4 = null;
				return VisitorAction.SkipThisNode;
			}
			if (this.f0019ee)
			{
				return VisitorAction.Continue;
			}
			VisitorAction result = this.f00195c.m000af1(para);
			if (!base.p0002da)
			{
				this.m000eb1();
			}
			return result;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x00108E10 File Offset: 0x00107010
		public override VisitorAction VisitParagraphEnd(Paragraph para)
		{
			if (this.f0019ee)
			{
				return VisitorAction.Continue;
			}
			return this.f00195c.m000e1a(para);
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x00108E28 File Offset: 0x00107028
		public override VisitorAction VisitRun(Run run)
		{
			if (!base.p0002da)
			{
				this.f0019f5 = run;
				this.f0017ac.m00071f(run);
				this.f0019f5 = null;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x00108E50 File Offset: 0x00107050
		public override VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			string name = bookmarkStart.Name;
			if (name != "")
			{
				string p0003e = this.f00012d.p0003e0;
				if (p0003e == "Text" || p0003e == "Heading")
				{
					this.m000eb0(name);
				}
				else
				{
					if (this.f0019f3 == null)
					{
						this.f0019f3 = new ArrayList(4);
					}
					this.f0019f3.Add(name);
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x00108EC4 File Offset: 0x001070C4
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			if (!base.p0002da)
			{
				this.f0017ac.m00071f(specialChar);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x00108EDC File Offset: 0x001070DC
		public override VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			this.f00178d = true;
			return VisitorAction.Continue;
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x00108EE8 File Offset: 0x001070E8
		public override VisitorAction VisitHeaderFooterEnd(HeaderFooter headerFooter)
		{
			this.f00178d = false;
			return VisitorAction.Continue;
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x00108EF4 File Offset: 0x001070F4
		void i000219.m0006fb(Font p0, string p1, enum0001bd p2)
		{
			this.m000eaa(p0, p1, p2);
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x00108F00 File Offset: 0x00107100
		void i000219.m0006fc(Font p0)
		{
			this.m000eab(p0, " ", enum0001bd.f000930, false, true, true);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x00108F14 File Offset: 0x00107114
		void i000219.m0006fd(Font p0)
		{
			this.m000ea8(p0, "#$NL");
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x00108F24 File Offset: 0x00107124
		void i000219.m0006fe(Font p0)
		{
			bool flag = !this.p00028b;
			this.m000ea8(p0, flag ? "#$NP" : " ");
			if (flag)
			{
				Paragraph p = this.f00195c.p000257;
				if (p.p000652)
				{
					this.VisitParagraphEnd(p);
					this.VisitParagraphStart(p);
				}
			}
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x00108F78 File Offset: 0x00107178
		void i000219.m0006ff(Font p0)
		{
			this.m000ea8(p0, (!this.p00028b) ? "#$NC" : " ");
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x00108F98 File Offset: 0x00107198
		void i000219.m000700(Font p0)
		{
			this.m000ea8(p0, "#$TAB");
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x00108FA8 File Offset: 0x001071A8
		void i000219.m000701(Font p0)
		{
			this.m000ea8(p0, "#$NBS");
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x00108FB8 File Offset: 0x001071B8
		void i000219.m000702(Font p0)
		{
			this.m000ea8(p0, "-");
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x00108FC8 File Offset: 0x001071C8
		void i000219.m000703(Font p0)
		{
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x00108FCC File Offset: 0x001071CC
		internal void m000725(Paragraph p0)
		{
			this.f0017ac.m000725(p0);
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x00108FDC File Offset: 0x001071DC
		internal void m000ea8(Font p0, string p1)
		{
			this.m000eab(p0, p1, enum0001bd.f000930, false, true, false);
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x00108FEC File Offset: 0x001071EC
		internal void m000ea9(Font p0, string p1)
		{
			this.m000eab(p0, p1, enum0001bd.f000930, true, true, false);
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x00108FFC File Offset: 0x001071FC
		internal void m000eaa(Font p0, string p1, enum0001bd p2)
		{
			this.m000eab(p0, p1, p2, false, false, false);
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x0010900C File Offset: 0x0010720C
		private void m000eab(Font p0, string p1, enum0001bd p2, bool p3, bool p4, bool p5)
		{
			if (p0.Hidden)
			{
				return;
			}
			this.f00012d.m000abb("Segment");
			if (c000564.m000eae(p1))
			{
				this.f00012d.m0009c8("IsUnicode", true);
			}
			this.m000ead(p0, p1, p2, p5);
			this.m000eaf();
			if (p3)
			{
				this.m000eac();
			}
			if (!p4 && (p0.AllCaps || p0.SmallCaps))
			{
				p1 = p1.ToUpper();
			}
			this.f00012d.m0003d1(p1);
			this.f00012d.m000abd();
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x0010909C File Offset: 0x0010729C
		private void m000eac()
		{
			switch (this.f0019e9.PageSetup.PageNumberStyle)
			{
			case NumberStyle.UppercaseRoman:
				this.f00012d.m0009c8("IsRoman", true);
				this.f00012d.m0009c8("IsCapRoman", true);
				return;
			case NumberStyle.LowercaseRoman:
				this.f00012d.m0009c8("IsRoman", true);
				return;
			default:
				return;
			}
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x00109100 File Offset: 0x00107300
		private void m000ead(Font p0, string p1, enum0001bd p2, bool p3)
		{
			Style style = null;
			if (this.f0019ed)
			{
				Style style2 = this.f0004d9.Styles.m000c6b(10, true);
				if (style2 != null)
				{
					style = p0.Style;
					p0.Style = style2;
				}
			}
			string p4 = p0.m0006bc(p2);
			this.f00012d.m0009c8("FontName", c000286.m000862(p4));
			if (!p3)
			{
				this.f00012d.m000ebd(p0.Shading);
			}
			Color p5 = this.p000277.m000729(p0.Color);
			if (p5.ToArgb() != Color.Black.ToArgb())
			{
				this.f00012d.m0009c8("Color", p5);
			}
			if (!p3)
			{
				Color highlightColor = p0.HighlightColor;
				if (highlightColor.ToArgb() != 0 && !c0001c3.m000662(p1))
				{
					this.f00012d.m0009c8("BackgroundColor", highlightColor);
				}
				this.f00012d.m000727(p0.Shading);
			}
			bool flag = p0.Underline != Underline.None;
			bool strikeThrough = p0.StrikeThrough;
			if ((flag || strikeThrough) && this.f0019f5 != null && (!c0001c3.m000662(p1) || this.f0019f5.m000c38(NodeType.Run) != null))
			{
				if (flag)
				{
					this.f00012d.m0009c8("IsUnderline", true);
				}
				if (strikeThrough)
				{
					this.f00012d.m0009c8("IsStrikeOut", true);
				}
			}
			if (p0.Spacing != 0.0)
			{
				this.f00012d.m0009c8("CharSpace", p0.Spacing);
			}
			if (p0.Bold || p0.Emboss || p0.Engrave)
			{
				this.f00012d.m0009c8("IsTrueTypeFontBold", true);
			}
			if (p0.Italic)
			{
				this.f00012d.m0009c8("IsTrueTypeFontItalic", true);
			}
			if (p0.Outline)
			{
				this.f00012d.m0009c8("RenderingMode", "StrokeText");
			}
			double num = p0.Size;
			if (p0.p0002ef != enum000061.f0000e8)
			{
				num /= 1.5;
			}
			this.f00012d.m0009c8("FontSize", Math.Max(num, 2.0));
			bool flag2 = p0.Position > 0.0;
			if (p0.Superscript || flag2)
			{
				this.f00012d.m0009c8("IsBaseline", false);
			}
			if (p0.Bidi)
			{
				this.f00012d.m0009c8("IsRightToLeft", true);
			}
			if (style != null)
			{
				p0.Style = style;
			}
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x00109368 File Offset: 0x00107568
		private static bool m000eae(string p0)
		{
			int length = p0.Length;
			for (int i = 0; i < length; i++)
			{
				if (p0[i] > 'ÿ')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x0010939C File Offset: 0x0010759C
		internal void m000eaf()
		{
			c0004d1 c0004d = (c0004d1)this.m000ebc(FieldType.FieldHyperlink);
			if (c0004d != null)
			{
				this.m000eaf(c0004d.p000364);
			}
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x001093C8 File Offset: 0x001075C8
		internal void m000eaf(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			if (c0001c4.m000675(p0))
			{
				string text = this.m000ea3(p0.Substring(1));
				if (c0001c3.m00064e(text))
				{
					this.f00012d.m0009c8("LinkType", "Local");
					this.f00012d.m0009c8("TargetID", text);
					return;
				}
			}
			else
			{
				this.f00012d.m0009c8("LinkType", "Web");
				this.f00012d.m0009c8("Url", p0);
			}
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x0010944C File Offset: 0x0010764C
		internal void m000eb0(string p0)
		{
			this.f00012d.m000abb("Segment");
			this.f00012d.m0009c8("ID", p0);
			this.f00012d.m000abd();
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x0010947C File Offset: 0x0010767C
		internal void m000eb1()
		{
			if (this.f0019f3 != null && this.f0019f3.Count != 0)
			{
				foreach (object obj in this.f0019f3)
				{
					string p = (string)obj;
					this.m000eb0(p);
				}
				this.f0019f3.Clear();
			}
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x001094F8 File Offset: 0x001076F8
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			if (fieldStart.FieldType == FieldType.FieldTOC)
			{
				this.f0019ed = true;
			}
			Field field = (Field)this.f0019e8[fieldStart];
			this.f0019eb.Push(field);
			if (!base.p0002da && field != null)
			{
				FieldType type = field.Type;
				if (type <= FieldType.FieldPageRef)
				{
					if (type != FieldType.FieldNumPages)
					{
						if (type != FieldType.FieldPage)
						{
							if (type == FieldType.FieldPageRef)
							{
								string text = this.m000ea3(((c0004da)field).p000385);
								this.f0019ef = c0001c3.m00064e(text);
								if (this.f0019ef)
								{
									this.m000ea8(field.m000c02().Font, string.Format("#$REFPAGE({0})", text));
								}
							}
						}
						else
						{
							this.m000eb4(field, "$p");
						}
					}
					else
					{
						this.m000eb4(field, "$P");
					}
				}
				else if (type != FieldType.FieldMacroButton)
				{
					if (type != FieldType.FieldSymbol)
					{
						switch (type)
						{
						case FieldType.FieldSection:
							this.m000eb4(field, "$SN");
							break;
						case FieldType.FieldSectionPages:
							this.m000eb4(field, "$SP");
							break;
						}
					}
					else
					{
						this.f0017ac.m000724(field);
					}
				}
				else
				{
					this.f0017ac.m000723(field);
				}
			}
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x00109630 File Offset: 0x00107830
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			if (!this.m000eb3(fieldSeparator.FieldType))
			{
				base.m000bf8();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x00109648 File Offset: 0x00107848
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (fieldEnd.FieldType == FieldType.FieldTOC)
			{
				this.f0019ed = false;
			}
			if (fieldEnd.HasSeparator)
			{
				if (this.m000eb3(fieldEnd.FieldType))
				{
					base.m000bf8();
				}
			}
			else
			{
				base.m000bf8();
			}
			this.f0019eb.Pop();
			return VisitorAction.Continue;
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x00109698 File Offset: 0x00107898
		private bool m000eb2(FieldType p0)
		{
			return Field.m000c05(p0) && !this.f0004d9.SaveOptions.PdfExportFormFieldsAsText;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x001096B8 File Offset: 0x001078B8
		private bool m000eb3(FieldType p0)
		{
			return p0 == FieldType.FieldSymbol || p0 == FieldType.FieldPage || p0 == FieldType.FieldSectionPages || p0 == FieldType.FieldSection || p0 == FieldType.FieldNumPages || (p0 == FieldType.FieldPageRef && this.f0019ef) || p0 == FieldType.FieldSet || p0 == FieldType.FieldAsk || this.m000eb2(p0);
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x001096F4 File Offset: 0x001078F4
		private void m000eb4(Field p0, string p1)
		{
			this.m000ea9(p0.m000c02().Font, p1);
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x00109708 File Offset: 0x00107908
		public override VisitorAction VisitFootnoteStart(Footnote note)
		{
			if (!base.p0002da)
			{
				this.f0019ee = true;
				this.p000277.m000abb("Segment");
				switch (note.FootnoteType)
				{
				case FootnoteType.Footnote:
					this.p000277.m000abb("FootNote");
					this.m000eb5(this.f0004d9.FootnoteOptions, false);
					break;
				case FootnoteType.Endnote:
					this.p000277.m000abb("EndNote");
					this.m000eb5(this.f0004d9.EndnoteOptions, true);
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown footnote type."));
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x001097AC File Offset: 0x001079AC
		private void m000eb5(FootnoteOptions p0, bool p1)
		{
			this.p000277.m0009c8("NumberingContinuation", c000564.m000eb6(p0.RestartRule));
			this.p000277.m0009c8("NumberingFormat", p0.NumberStyle);
			if (p1)
			{
				this.p000277.m0009c8("EndNotePositioning", c000564.m000eb7(p0.Location));
			}
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x00109808 File Offset: 0x00107A08
		private static string m000eb6(FootnoteNumberingRule p0)
		{
			switch (p0)
			{
			case FootnoteNumberingRule.RestartSection:
				return "ContinuationInSection";
			case FootnoteNumberingRule.RestartPage:
				return "ContinuationInPage";
			}
			return "";
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x0010983C File Offset: 0x00107A3C
		private static string m000eb7(FootnoteLocation p0)
		{
			if (p0 == FootnoteLocation.EndOfDocument)
			{
				return "EndOfDoc";
			}
			return "";
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x0010985C File Offset: 0x00107A5C
		public override VisitorAction VisitFootnoteEnd(Footnote note)
		{
			if (!base.p0002da)
			{
				this.p000277.m000abd();
				this.p000277.m000abd();
				this.f0019ee = false;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x00109884 File Offset: 0x00107A84
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x00109890 File Offset: 0x00107A90
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			base.m000bf8();
			return VisitorAction.Continue;
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x0010989C File Offset: 0x00107A9C
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			return this.f00195c.m0001c1(shape);
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x001098AC File Offset: 0x00107AAC
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			return this.f00195c.m0001c2(shape);
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x001098BC File Offset: 0x00107ABC
		public override VisitorAction VisitGroupShapeStart(GroupShape group)
		{
			return this.f00195c.m0001bf(group);
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x001098CC File Offset: 0x00107ACC
		public override VisitorAction VisitGroupShapeEnd(GroupShape group)
		{
			return this.f00195c.m0001c0(group);
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x001098DC File Offset: 0x00107ADC
		public override VisitorAction VisitFormField(FormField formField)
		{
			base.m000bf8();
			VisitorAction result;
			try
			{
				FieldType type = formField.Type;
				switch (type)
				{
				case FieldType.FieldFormTextInput:
					this.m000e52(formField);
					break;
				case FieldType.FieldFormCheckBox:
					this.m000e55(formField);
					break;
				default:
					if (type != FieldType.FieldFormDropDown)
					{
						throw new Exception(string.Intern("Unknwon form field type."));
					}
					this.m000e54(formField);
					break;
				}
				result = VisitorAction.Continue;
			}
			finally
			{
				base.m000bf7();
			}
			return result;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x00109958 File Offset: 0x00107B58
		private void m000e52(FormField p0)
		{
			if (this.f0004d9.SaveOptions.PdfExportFormFieldsAsText)
			{
				return;
			}
			this.m000eb8(p0, "Text");
			this.f00012d.m0009c8("TextIsMultiLine", true);
			this.m000eb9(p0);
			if (p0.MaxLength > 0)
			{
				this.f00012d.m0009c8("TextMaxLength", p0.MaxLength);
			}
			this.f00012d.m0009c8("FieldValue", p0.Result);
			this.m000eba();
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x001099D8 File Offset: 0x00107BD8
		private void m000e54(FormField p0)
		{
			if (this.f0004d9.SaveOptions.PdfExportFormFieldsAsText)
			{
				string p0006d = p0.p0006d8;
				Run run = new Run(this.f0004d9, p0006d, p0.p00017e);
				run.m000c35(p0.ParentParagraph);
				run.Accept(this);
				return;
			}
			this.m000eb8(p0, "Combo");
			this.f00012d.m0009c8("ComboIsEditable", false);
			this.m000eb9(p0);
			this.f00012d.m0009c8("TopIndex", p0.DropDownSelectedIndex);
			foreach (object obj in p0.DropDownItems)
			{
				string p = (string)obj;
				this.f00012d.m000abb("ChoiceOption");
				this.f00012d.m0003d1(p);
				this.f00012d.m000abd();
			}
			this.m000eba();
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x00109AD8 File Offset: 0x00107CD8
		private void m000e55(FormField p0)
		{
			SaveOptions saveOptions = this.f0004d9.SaveOptions;
			if (saveOptions.PdfExportFormFieldsAsText)
			{
				char c = p0.Checked ? saveOptions.PdfExportCheckBoxSelectedSign : saveOptions.PdfExportCheckBoxEmptySign;
				Run run = new Run(this.f0004d9, new string(c, 1), (c0001fe)p0.p00017e.Clone());
				run.Font.Name = saveOptions.PdfExportCheckBoxFontName;
				if (p0.IsCheckBoxExactSize)
				{
					run.Font.Size = p0.CheckBoxSize;
				}
				run.m000c35(p0.ParentParagraph);
				run.Accept(this);
				return;
			}
			this.m000eb8(p0, "CheckBox");
			double p = p0.IsCheckBoxExactSize ? p0.CheckBoxSize : p0.Font.Size;
			this.f00012d.m0009c8("FormWidth", p);
			this.f00012d.m0009c8("FormHeight", p);
			if (p0.Result == "1")
			{
				this.f00012d.m0009c8("CheckBoxIsChecked", true);
			}
			this.m000eba();
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x00109BE8 File Offset: 0x00107DE8
		private void m000eb8(FormField p0, string p1)
		{
			this.f00012d.m000abb("Segment");
			this.f00012d.m000abb("FormField");
			this.f00012d.m0009c8("FormFieldType", p1);
			this.f00012d.m0009c8("FieldName", this.m000ebb(p0));
			if (!p0.Enabled)
			{
				this.f00012d.m0009c8("IsReadOnly", true);
			}
			this.f00012d.m0009c8("IsBordered", true);
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x00109C68 File Offset: 0x00107E68
		private void m000eb9(FormField p0)
		{
			Font font = p0.Font;
			Color color = font.Color;
			Color highlightColor = font.HighlightColor;
			this.f00012d.m0009c8("TextFontSize", font.Size);
			if (!color.IsEmpty && color != Color.Black)
			{
				this.f00012d.m0009c8("TextColor", color);
			}
			if (!highlightColor.IsEmpty && highlightColor != Color.White)
			{
				this.f00012d.m0009c8("BackgroundColor", highlightColor);
			}
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x00109CF0 File Offset: 0x00107EF0
		private void m000eba()
		{
			this.f00012d.m000abd();
			this.f00012d.m000abd();
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x00109D08 File Offset: 0x00107F08
		private string m000ebb(FormField p0)
		{
			string text = p0.Name;
			if (!c0001c3.m00064e(text))
			{
				text = "FormField";
			}
			string result = text;
			object obj = null;
			if (this.f0019ec != null)
			{
				obj = this.f0019ec[text];
			}
			else
			{
				this.f0019ec = new Hashtable(32);
				this.f0019ec.Add("FormField", 0);
			}
			int num = 0;
			if (obj != null)
			{
				num = (int)obj;
				result = string.Format("{0}_{1}", text, ++num);
			}
			this.f0019ec[text] = num;
			return result;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x00109DA0 File Offset: 0x00107FA0
		private Field m000ebc(FieldType p0)
		{
			Field p0003de = this.p0003de;
			if (p0003de == null || p0003de.Type == p0)
			{
				return p0003de;
			}
			foreach (object obj in this.f0019eb)
			{
				Field field = (Field)obj;
				if (field != null && field.Type == p0)
				{
					return field;
				}
			}
			return null;
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x00109E20 File Offset: 0x00108020
		private Field p0003de
		{
			get
			{
				if (this.f0019eb.Count <= 0)
				{
					return null;
				}
				return (Field)this.f0019eb.Peek();
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002DEC RID: 11756 RVA: 0x00109E44 File Offset: 0x00108044
		internal c000565 p000277
		{
			get
			{
				return this.f00012d;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x00109E4C File Offset: 0x0010804C
		internal bool p00028b
		{
			get
			{
				return this.f001962.p00028b;
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x00109E5C File Offset: 0x0010805C
		internal bool p0003df
		{
			get
			{
				return this.f0019ed;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x00109E64 File Offset: 0x00108064
		internal bool p00012b
		{
			get
			{
				return this.f00178d;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x00109E6C File Offset: 0x0010806C
		internal c000216 p00012c
		{
			get
			{
				return this.f001788;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x00109E74 File Offset: 0x00108074
		internal Document p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x040024E3 RID: 9443
		private c000216 f001788;

		// Token: 0x040024E4 RID: 9444
		private Document f0004d9;

		// Token: 0x040024E5 RID: 9445
		private c000565 f00012d;

		// Token: 0x040024E6 RID: 9446
		private Hashtable f0019e8;

		// Token: 0x040024E7 RID: 9447
		private c000566 f00195f;

		// Token: 0x040024E8 RID: 9448
		private c000567 f001962;

		// Token: 0x040024E9 RID: 9449
		private c000568 f00195c;

		// Token: 0x040024EA RID: 9450
		private c000222 f0017ac;

		// Token: 0x040024EB RID: 9451
		private Section f0019e9;

		// Token: 0x040024EC RID: 9452
		private bool f0019ea;

		// Token: 0x040024ED RID: 9453
		private readonly Stack f0019eb = new Stack();

		// Token: 0x040024EE RID: 9454
		private Hashtable f0019ec;

		// Token: 0x040024EF RID: 9455
		private bool f0019ed;

		// Token: 0x040024F0 RID: 9456
		private bool f0019ee;

		// Token: 0x040024F1 RID: 9457
		private bool f0019ef;

		// Token: 0x040024F2 RID: 9458
		private Hashtable f0019f0;

		// Token: 0x040024F3 RID: 9459
		private Hashtable f0019f1;

		// Token: 0x040024F4 RID: 9460
		private int f0019f2;

		// Token: 0x040024F5 RID: 9461
		private ArrayList f0019f3;

		// Token: 0x040024F6 RID: 9462
		private bool f00178d;

		// Token: 0x040024F7 RID: 9463
		private Paragraph f0019f4;

		// Token: 0x040024F8 RID: 9464
		private Run f0019f5;
	}
}
