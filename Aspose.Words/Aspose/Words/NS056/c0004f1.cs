using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Lists;
using Aspose.Words.Markup;
using Aspose.Words.NS003;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS026;
using Aspose.Words.NS048;
using Aspose.Words.Tables;

namespace Aspose.Words.NS056
{
	// Token: 0x0200047A RID: 1146
	internal class c0004f1 : DocumentVisitor, i000218
	{
		// Token: 0x06002934 RID: 10548 RVA: 0x000E5998 File Offset: 0x000E3B98
		void i000218.m0006fa(c000216 p0)
		{
			p0.m0006f9();
			this.f001791 = p0.f000a71;
			this.f001790 = new MemoryStream();
			this.f000129 = new c0004f0(p0, this, new c0004ef(this.f001790));
			this.f001792 = new c0004e7(this.f000129);
			this.f001793 = new c0004ed(this.f000129);
			this.f001794 = new c0004ec(this.f000129);
			c00007f.m000146(this.f000129.p00001f);
			this.f001795 = new c0004f4(this.f000129);
			this.f001796 = new Stack();
			this.f000ada = null;
			this.f001798 = false;
			this.f001799 = new StringBuilder();
			this.f000f92 = new c000217(this.f000129.p00001f);
			this.m000d0b();
			this.f000129.p00001f.Accept(this);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x000E5A80 File Offset: 0x000E3C80
		private void m000d0b()
		{
			foreach (object obj in this.f000129.p00001f.Styles)
			{
				Style style = (Style)obj;
				if (style.Type == StyleType.Paragraph && style.p00033c == 4095)
				{
					style.Font.Size = style.Font.Size;
					style.Font.SizeBi = style.Font.SizeBi;
				}
			}
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x000E5B20 File Offset: 0x000E3D20
		public override VisitorAction VisitDocumentStart(Document doc)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000E5B24 File Offset: 0x000E3D24
		public override VisitorAction VisitDocumentEnd(Document doc)
		{
			this.p000277.m00019d();
			this.p000277.p000138 = new c0004ef(this.f001791);
			this.p000277.m000cc1();
			c0004f8.m000006(this.f000129);
			c0004fe.m000006(this.f000129);
			this.m000d0c();
			c000500.m000006(this.f000129);
			this.m000cda();
			this.m000d0d();
			this.p000277.m00019d();
			this.f001790.WriteTo(this.f001791);
			c000501.m000006(this.f000129);
			this.p000277.m000cc2();
			this.p000277.m00019d();
			return VisitorAction.Continue;
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x000E5BD0 File Offset: 0x000E3DD0
		private void m000d0c()
		{
			c00028d f000ae = this.f000129.p00012c.f000ae6;
			if (f000ae.Count == 0)
			{
				return;
			}
			this.p000277.m0007c7();
			this.p000277.m000cc7("\\*\\xmlnstbl");
			foreach (object obj in f000ae)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.p000277.m000cc1();
				int p = (int)dictionaryEntry.Value;
				this.p000277.m000cc3("\\xmlns", p);
				string p2 = (string)dictionaryEntry.Key;
				this.p000277.m000ccb(p2);
				this.p000277.m000cc2();
			}
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000E5CBC File Offset: 0x000E3EBC
		private void m000cda()
		{
			Shape p00001e = this.f000129.p00001f.p00001e;
			if (p00001e == null)
			{
				return;
			}
			this.p000277.m0007c7();
			this.p000277.m000cc7("\\*\\background");
			this.f001794.m000cda(p00001e);
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000E5D1C File Offset: 0x000E3F1C
		private void m000d0d()
		{
			if (this.f000129.p00001f.Variables.Count > 0)
			{
				this.p000277.m0007c7();
			}
			foreach (object obj in this.f000129.p00001f.Variables)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.p000277.m000cc7("\\*\\docvar");
				this.p000277.m000cc1();
				this.p000277.m000ccb(dictionaryEntry.Key.ToString());
				this.p000277.m000cc2();
				this.p000277.m000cc1();
				this.p000277.m000ccb(dictionaryEntry.Value.ToString());
				this.p000277.m000cc2();
				this.p000277.m000cc8();
			}
			if (this.f000129.p00001f.Variables.Count > 0)
			{
				this.p000277.m0007c7();
			}
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000E5E3C File Offset: 0x000E403C
		private void m000d0e()
		{
			this.f001796.Push(this.f001795);
			this.f001795 = new c0004f4(this.f000129);
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000E5E60 File Offset: 0x000E4060
		private void m000d0f()
		{
			this.f001795 = (c0004f4)this.f001796.Pop();
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x000E5E78 File Offset: 0x000E4078
		public override VisitorAction VisitSectionStart(Section section)
		{
			this.f00179a = false;
			this.p000277.m0007c7();
			this.f001792.m000006(section.p0000ae);
			this.p000277.m0007c7();
			this.f001797 = section.PageSetup.OddAndEvenPagesHeaderFooter;
			return VisitorAction.Continue;
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x000E5EC8 File Offset: 0x000E40C8
		public override VisitorAction VisitSectionEnd(Section section)
		{
			if (!section.Body.p0002fd)
			{
				section.Body.Accept(this);
			}
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000E5EF0 File Offset: 0x000E40F0
		public override VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			this.f000129.p00012b = true;
			this.p000277.m0007c7();
			this.p000277.m000cc7(c0003a7.m000ad6(headerFooter.HeaderFooterType, this.f001797));
			return VisitorAction.Continue;
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000E5F28 File Offset: 0x000E4128
		public override VisitorAction VisitHeaderFooterEnd(HeaderFooter headerFooter)
		{
			this.f000129.p00012b = false;
			this.p000277.m000cc8();
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000E5F50 File Offset: 0x000E4150
		public override VisitorAction VisitBodyStart(Body body)
		{
			if (this.f00179a)
			{
				return VisitorAction.Continue;
			}
			this.f00179a = true;
			if (!body.p0002fd)
			{
				return VisitorAction.SkipThisNode;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000E5F70 File Offset: 0x000E4170
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			this.p000277.m0007c7();
			this.f001795.m000d1e();
			this.p000277.m000cc3("\\pard");
			this.p000277.m000cc3("\\plain");
			this.p000277.m000cc4("\\intbl", this.f001795.p00028d > 0);
			this.p000277.m000cc3("\\itap", this.f001795.p00028d);
			this.f000ada = para.m000c26(false);
			this.f001793.m000006(this.f000ada, true, false);
			c0001fe p = para.p000640.m000875();
			this.f000129.p000390.m000006(p, true, false);
			if (this.f000ada.p0005d0)
			{
				this.m000d15();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000E6040 File Offset: 0x000E4240
		public override VisitorAction VisitParagraphEnd(Paragraph para)
		{
			this.f000ada = null;
			this.m000d10(para);
			if (para.p000639)
			{
				this.m000d11((Row)para.ParentNode.ParentNode, para.m001388(false));
			}
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000E608C File Offset: 0x000E428C
		private void m000d10(Paragraph p0)
		{
			if (p0.p00064b || p0.p00064c)
			{
				return;
			}
			this.p000277.m000cc1();
			this.f000129.p000390.m000006(p0.m001388(false), true, false);
			if (p0.IsEndOfCell)
			{
				if (this.f001795.p000395)
				{
					this.p000277.m000cc3("\\nestcell");
					this.p000277.m000cc7("\\nonesttables");
					this.p000277.m000006("\\par");
					this.p000277.m000cc8();
				}
				else
				{
					this.p000277.m000cc3("\\cell");
				}
			}
			else if (p0.IsEndOfSection)
			{
				this.p000277.m000cc3(p0.IsEndOfDocument ? "\\par" : "\\sect");
			}
			else
			{
				this.p000277.m000cc3("\\par");
			}
			this.p000277.m000cc2();
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000E6178 File Offset: 0x000E4378
		private void m000d11(Row p0, c0001fe p1)
		{
			if (this.f001795.p000395)
			{
				this.p000277.m000cc7("\\*\\nesttableprops");
				this.f001795.m0001d0(p0);
				this.f000129.p000390.m000006(p1, true, false);
				this.p000277.m000cc3("\\nestrow");
				this.p000277.m000cc8();
				return;
			}
			this.p000277.m000cc1();
			this.f001795.m0001d0(p0);
			this.f000129.p000390.m000006(p1, true, false);
			this.p000277.m000cc3("\\row");
			this.p000277.m000cc2();
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000E6224 File Offset: 0x000E4424
		public override VisitorAction VisitTableStart(Table table)
		{
			this.p000277.m0007c7();
			this.f001795.m000d1f();
			return VisitorAction.Continue;
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000E6240 File Offset: 0x000E4440
		public override VisitorAction VisitTableEnd(Table table)
		{
			this.f001795.m000d20();
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x000E625C File Offset: 0x000E445C
		public override VisitorAction VisitRowStart(Row row)
		{
			this.p000277.m0007c7();
			this.f001795.m0001cf(row);
			return VisitorAction.Continue;
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x000E6278 File Offset: 0x000E4478
		public override VisitorAction VisitRowEnd(Row row)
		{
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000E6288 File Offset: 0x000E4488
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			this.p000277.m0007c7();
			FieldType fieldType = fieldStart.FieldType;
			if (fieldType == FieldType.FieldLink)
			{
				this.f001798 = true;
			}
			else
			{
				this.f000129.p000391.m000cf0(false);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000E62C8 File Offset: 0x000E44C8
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			this.p000277.m0007c7();
			if (fieldSeparator.FieldType != FieldType.FieldLink)
			{
				this.f000129.p000391.m000cf1();
			}
			else
			{
				c0004e5.m000cb4(this.f000129, this.f001799.ToString(), fieldSeparator.p0002e7);
				this.f001798 = false;
				this.f001799.Length = 0;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000E632C File Offset: 0x000E452C
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			FieldType fieldType = fieldEnd.FieldType;
			if (fieldType == FieldType.FieldLink)
			{
				c0004e5.m000cb5(this.f000129);
			}
			else
			{
				this.f000129.p000391.m000cf2(fieldEnd.HasSeparator);
			}
			if (this.f000ada != null)
			{
				this.f001793.m000006(this.f000ada, true, false);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000E6384 File Offset: 0x000E4584
		private void m000d12()
		{
			Match match = Regex.Match(this.f001799.ToString(), "tc\\s+\"([^\"]*)\"\\s+\\\\l\\s+(\\d+)");
			if (match.Success)
			{
				this.p000277.m000006(match.Groups[1].Value);
				this.p000277.m000cc3("\\tcl", match.Groups[2].Value);
			}
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000E63EC File Offset: 0x000E45EC
		public override VisitorAction VisitFormField(FormField formField)
		{
			if (!Field.m000c05(formField.Type))
			{
				return VisitorAction.SkipThisNode;
			}
			this.p000277.m0007c7();
			this.f000129.p000391.m000cf3(formField);
			return VisitorAction.Continue;
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x000E641C File Offset: 0x000E461C
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			this.p000277.m0007c7();
			this.f001794.m000a6e(shape);
			if (shape.HasChildNodes)
			{
				this.m000d0e();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000E6444 File Offset: 0x000E4644
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			if (shape.HasChildNodes)
			{
				this.m000d0f();
			}
			this.f001794.m000cf4(shape);
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000E646C File Offset: 0x000E466C
		public override VisitorAction VisitGroupShapeStart(GroupShape groupShape)
		{
			this.p000277.m0007c7();
			this.f001794.m000a6e(groupShape);
			return VisitorAction.Continue;
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x000E6488 File Offset: 0x000E4688
		public override VisitorAction VisitGroupShapeEnd(GroupShape groupShape)
		{
			this.f001794.m000cf4(groupShape);
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x000E64A4 File Offset: 0x000E46A4
		public override VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			this.p000277.m0007c7();
			this.p000277.m000cc7("\\*\\bkmkstart");
			if (bookmarkStart.p000613)
			{
				this.p000277.m000cc3("\\bkmkcolf", bookmarkStart.p000614);
				this.p000277.m000cc3("\\bkmkcoll", bookmarkStart.p000615);
			}
			this.p000277.m000ccb(bookmarkStart.Name);
			this.p000277.m000cc8();
			return VisitorAction.Continue;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x000E6520 File Offset: 0x000E4720
		public override VisitorAction VisitBookmarkEnd(BookmarkEnd bookmarkEnd)
		{
			this.p000277.m000cc7("\\*\\bkmkend");
			this.p000277.m000ccb(bookmarkEnd.Name);
			this.p000277.m000cc8();
			this.p000277.m0007c7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x000E655C File Offset: 0x000E475C
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			this.m000d0e();
			this.m000d13(footnote);
			this.p000277.m0007c7();
			this.p000277.m000cc1();
			this.f000129.p000390.m000006(footnote.m000875(false), true, false);
			if (footnote.p0004a0)
			{
				this.p000277.m000cc3("\\chftn");
			}
			this.p000277.m000cc7("\\footnote");
			this.p000277.m000cc4("\\ftnalt", footnote.FootnoteType == FootnoteType.Endnote);
			return VisitorAction.Continue;
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x000E65E8 File Offset: 0x000E47E8
		private void m000d13(Footnote p0)
		{
			switch (p0.FootnoteType)
			{
			case FootnoteType.Footnote:
				this.f000129.p000392++;
				return;
			case FootnoteType.Endnote:
				this.f000129.p000393++;
				return;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x000E6648 File Offset: 0x000E4848
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			this.p000277.m000cc8();
			this.p000277.m000cc2();
			this.p000277.m0007c7();
			this.m000d0f();
			return VisitorAction.Continue;
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x000E6674 File Offset: 0x000E4874
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			this.m000d0e();
			this.p000277.m0007c7();
			this.p000277.m000cc9("\\*\\atnid", comment.Initial);
			this.p000277.m000cc9("\\*\\atnauthor", comment.Author);
			this.p000277.m000cc3("\\chatn");
			this.p000277.m000cc7("\\*\\annotation");
			this.p000277.m000cc9("\\*\\atndate", c000007.m000019(comment.DateTime).ToString());
			return VisitorAction.Continue;
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000E6704 File Offset: 0x000E4904
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			this.p000277.m000cc8();
			this.p000277.m0007c7();
			this.m000d0f();
			return VisitorAction.Continue;
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x000E6724 File Offset: 0x000E4924
		public override VisitorAction VisitRun(Run run)
		{
			if (this.f001798)
			{
				this.f001799.Append(run.Text);
			}
			else
			{
				this.m000d14(run.m000875(false), run.Text);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x000E6758 File Offset: 0x000E4958
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			this.m000d14(specialChar.m000875(false), specialChar.GetText());
			return VisitorAction.Continue;
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x000E6770 File Offset: 0x000E4970
		private void m000d14(c0001fe p0, string p1)
		{
			this.p000277.m0007c7();
			this.p000277.m000cc1();
			this.f000129.p000390.m000d17(p0);
			this.p000277.m000ccb(p1);
			this.p000277.m000cc2();
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x000E67B0 File Offset: 0x000E49B0
		private void m000d15()
		{
			this.p000277.m000cc7("\\listtext");
			this.p000277.m000cc3("\\pard");
			this.p000277.m000cc3("\\plain");
			ListLevel listLevel = this.f000129.p00001f.Lists.m000c1e(this.f000ada.p0002f2, this.f000ada.p000093);
			if (listLevel.f0015d8 != 4095)
			{
				this.p000277.m000cc3("\\s", listLevel.f0015d8);
			}
			this.f001793.m000006(listLevel.m000c26(), false, false);
			this.f000129.p000390.m000006(listLevel.m000875(), true, false);
			this.f000f92.m000a0a(this.f000ada);
			this.p000277.m000ccb(this.f000f92.p0005bc);
			switch (listLevel.TrailingCharacter)
			{
			case ListTrailingCharacter.Tab:
				this.p000277.m000ccb(ControlChar.Tab);
				break;
			case ListTrailingCharacter.Space:
				this.p000277.m000ccb(ControlChar.f0015a1);
				break;
			}
			this.p000277.m000cc8();
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000E68D4 File Offset: 0x000E4AD4
		public override VisitorAction VisitSmartTagStart(SmartTag smartTag)
		{
			this.p000277.m000cc7("\\*\\xmlopen");
			object obj = this.f000129.p00012c.f000ae6[smartTag.Uri];
			if (obj != null)
			{
				this.p000277.m000cc3("\\xmlns", (int)obj);
			}
			this.p000277.m000cc9("\\factoidname", smartTag.Element);
			this.m000d16(smartTag.Properties);
			this.p000277.m000cc8();
			return VisitorAction.Continue;
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x000E6954 File Offset: 0x000E4B54
		public override VisitorAction VisitSmartTagEnd(SmartTag smartTag)
		{
			this.p000277.m000cc7("\\*\\xmlclose");
			this.p000277.m000cc8();
			return VisitorAction.Continue;
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000E6974 File Offset: 0x000E4B74
		private void m000d16(CustomXmlPropertyCollection p0)
		{
			foreach (object obj in p0)
			{
				CustomXmlProperty customXmlProperty = (CustomXmlProperty)obj;
				this.p000277.m000cc7("\\xmlattr");
				object obj2 = this.f000129.p00012c.f000ae6[customXmlProperty.Uri];
				if (obj2 != null)
				{
					this.p000277.m000cc3("\\xmlattrns", (int)obj2);
				}
				this.p000277.m000cc9("\\xmlattrname", customXmlProperty.Name);
				this.p000277.m000cc9("\\xmlattrvalue", customXmlProperty.Value);
				this.p000277.m000cc8();
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002961 RID: 10593 RVA: 0x000E6A44 File Offset: 0x000E4C44
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x0400214D RID: 8525
		private c0004f0 f000129;

		// Token: 0x0400214E RID: 8526
		private MemoryStream f001790;

		// Token: 0x0400214F RID: 8527
		private Stream f001791;

		// Token: 0x04002150 RID: 8528
		private c0004e7 f001792;

		// Token: 0x04002151 RID: 8529
		private c0004ed f001793;

		// Token: 0x04002152 RID: 8530
		private c0004ec f001794;

		// Token: 0x04002153 RID: 8531
		private c0004f4 f001795;

		// Token: 0x04002154 RID: 8532
		private Stack f001796;

		// Token: 0x04002155 RID: 8533
		private c00028a f000ada;

		// Token: 0x04002156 RID: 8534
		private bool f001797;

		// Token: 0x04002157 RID: 8535
		private bool f001798;

		// Token: 0x04002158 RID: 8536
		private StringBuilder f001799;

		// Token: 0x04002159 RID: 8537
		private c000217 f000f92;

		// Token: 0x0400215A RID: 8538
		private bool f00179a;
	}
}
