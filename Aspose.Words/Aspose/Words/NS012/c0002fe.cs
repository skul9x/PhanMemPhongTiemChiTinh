using System;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Lists;
using Aspose.Words.NS026;

namespace Aspose.Words.NS012
{
	// Token: 0x02000172 RID: 370
	internal class c0002fe : DocumentVisitor
	{
		// Token: 0x06000EF4 RID: 3828 RVA: 0x0003AB90 File Offset: 0x00038D90
		public override VisitorAction VisitDocumentStart(Document doc)
		{
			this.f000f92 = new c000217(doc);
			return VisitorAction.Continue;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0003ABA0 File Offset: 0x00038DA0
		public override VisitorAction VisitDocumentEnd(Document doc)
		{
			this.m001319();
			doc.BuiltInDocumentProperties.Characters = this.f001ea6;
			doc.BuiltInDocumentProperties.CharactersWithSpaces = this.f001ea6 + this.f001ea5;
			doc.BuiltInDocumentProperties.Words = this.f001ea7;
			doc.BuiltInDocumentProperties.Paragraphs = this.f001ea8;
			return VisitorAction.Stop;
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0003AC00 File Offset: 0x00038E00
		public override VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0003AC0C File Offset: 0x00038E0C
		public override VisitorAction VisitHeaderFooterEnd(HeaderFooter headerFooter)
		{
			base.m000bf8();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0003AC18 File Offset: 0x00038E18
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0003AC24 File Offset: 0x00038E24
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			base.m000bf8();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0003AC30 File Offset: 0x00038E30
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0003AC3C File Offset: 0x00038E3C
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			base.m000bf8();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0003AC48 File Offset: 0x00038E48
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0003AC54 File Offset: 0x00038E54
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			base.m000bf8();
			return VisitorAction.Continue;
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0003AC60 File Offset: 0x00038E60
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (!fieldEnd.HasSeparator)
			{
				base.m000bf8();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0003AC74 File Offset: 0x00038E74
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			if (!base.p0002da && para.ParagraphFormat.IsListItem)
			{
				this.f000f92.m000a0a(para.p00017d);
				string p0005bc = this.f000f92.p0005bc;
				if (p0005bc != string.Empty)
				{
					this.f001ea6 += p0005bc.Length;
					this.f001ea7++;
					if (this.f000f92.p0005bd != ListTrailingCharacter.Nothing)
					{
						this.f001ea5++;
					}
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0003AD00 File Offset: 0x00038F00
		public override VisitorAction VisitParagraphEnd(Paragraph para)
		{
			if (!base.p0002da)
			{
				this.m001319();
				this.m00131a();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0003AD18 File Offset: 0x00038F18
		public override VisitorAction VisitSectionEnd(Section section)
		{
			if (!base.p0002da)
			{
				this.m001319();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0003AD2C File Offset: 0x00038F2C
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			if (specialChar.GetText() == '\u2002'.ToString())
			{
				this.m001318();
				this.f00015e = true;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0003AD64 File Offset: 0x00038F64
		public override VisitorAction VisitRun(Run run)
		{
			if (!base.p0002da)
			{
				for (int i = 0; i < run.Text.Length; i++)
				{
					char p = run.Text[i];
					if (c0002fe.m00131b(p))
					{
						this.f001ea5++;
						this.m001319();
					}
					else if (c0002fe.m00131c(p))
					{
						this.m001318();
						this.m001319();
					}
					else if (c0002fe.m00131d(p))
					{
						this.m001318();
						this.f00015e = true;
						this.f001ea9 = true;
					}
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0003ADF4 File Offset: 0x00038FF4
		private void m001318()
		{
			this.f001ea6++;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0003AE04 File Offset: 0x00039004
		private void m001319()
		{
			if (this.f00015e)
			{
				this.f001ea7++;
				this.f00015e = false;
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0003AE24 File Offset: 0x00039024
		private void m00131a()
		{
			if (this.f001ea9)
			{
				this.f001ea8++;
				this.f001ea9 = false;
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0003AE44 File Offset: 0x00039044
		private static bool m00131b(char p0)
		{
			return char.IsWhiteSpace(p0) && c0002fe.m00131d(p0);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0003AE58 File Offset: 0x00039058
		private static bool m00131c(char p0)
		{
			switch (p0)
			{
			case '–':
			case '—':
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0003AE80 File Offset: 0x00039080
		private static bool m00131d(char p0)
		{
			switch (p0)
			{
			case '\f':
			case '\u000e':
				return false;
			}
			return true;
		}

		// Token: 0x04000B48 RID: 2888
		private int f001ea5;

		// Token: 0x04000B49 RID: 2889
		private int f001ea6;

		// Token: 0x04000B4A RID: 2890
		private int f001ea7;

		// Token: 0x04000B4B RID: 2891
		private int f001ea8;

		// Token: 0x04000B4C RID: 2892
		private bool f00015e;

		// Token: 0x04000B4D RID: 2893
		private bool f001ea9;

		// Token: 0x04000B4E RID: 2894
		private c000217 f000f92;
	}
}
