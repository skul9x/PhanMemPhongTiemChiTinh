using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS045;

namespace Aspose.Words.NS064
{
	// Token: 0x020004EC RID: 1260
	internal class c000563 : DocumentVisitor, i000218, i000219
	{
		// Token: 0x06002D8D RID: 11661 RVA: 0x001084E8 File Offset: 0x001066E8
		void i000218.m0006fa(c000216 p0)
		{
			this.f0004d9 = p0.f000ade;
			this.f00012d = new c000367(p0.f000a71, this.f0004d9.SaveOptions.ExportPrettyFormat);
			this.f0017ac = new c000222(this);
			p0.f000ade.Accept(this);
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x0010853C File Offset: 0x0010673C
		public override VisitorAction VisitDocumentStart(Document doc)
		{
			this.f00012d.m000706("FlowDocument");
			this.f00012d.m000a3a("xmlns", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
			this.f00012d.m000a3a("xmlns:x", "http://schemas.microsoft.com/winfx/2006/xaml");
			this.f00012d.m000a3a("xml:space", "preserve");
			return VisitorAction.Continue;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x0010859C File Offset: 0x0010679C
		public override VisitorAction VisitDocumentEnd(Document doc)
		{
			this.f00012d.m000707();
			return VisitorAction.Continue;
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x001085AC File Offset: 0x001067AC
		public override VisitorAction VisitSectionStart(Section section)
		{
			this.f00012d.m000708("Section");
			return VisitorAction.Continue;
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x001085C0 File Offset: 0x001067C0
		public override VisitorAction VisitSectionEnd(Section section)
		{
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x001085D0 File Offset: 0x001067D0
		public override VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			return VisitorAction.SkipThisNode;
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x001085D4 File Offset: 0x001067D4
		public override VisitorAction VisitParagraphStart(Paragraph paragraph)
		{
			this.f00012d.m000708("Paragraph");
			return VisitorAction.Continue;
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x001085E8 File Offset: 0x001067E8
		public override VisitorAction VisitParagraphEnd(Paragraph paragraph)
		{
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x001085F8 File Offset: 0x001067F8
		public override VisitorAction VisitRun(Run run)
		{
			this.f0017ac.m00071f(run);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x00108608 File Offset: 0x00106808
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			this.f0017ac.m00071f(specialChar);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x00108618 File Offset: 0x00106818
		void i000219.m0006fb(Font p0, string p1, enum0001bd p2)
		{
			this.m000d14(p0, p1);
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x00108624 File Offset: 0x00106824
		void i000219.m0006fc(Font p0)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x0010862C File Offset: 0x0010682C
		public void m0006fd(Font p0)
		{
			this.m000d14("LineBreak", p0, "");
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x00108640 File Offset: 0x00106840
		void i000219.m0006fe(Font p0)
		{
			this.m0006fd(p0);
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x0010864C File Offset: 0x0010684C
		void i000219.m0006ff(Font p0)
		{
			this.m0006fd(p0);
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x00108658 File Offset: 0x00106858
		void i000219.m000700(Font p0)
		{
			this.m000d14(p0, ControlChar.Tab);
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x00108668 File Offset: 0x00106868
		void i000219.m000701(Font p0)
		{
			this.m000d14(p0, ControlChar.NonBreakingSpace);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x00108678 File Offset: 0x00106878
		void i000219.m000702(Font p0)
		{
			this.m000d14(p0, ControlChar.f0015a2);
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x00108688 File Offset: 0x00106888
		void i000219.m000703(Font p0)
		{
			this.m000d14(p0, ControlChar.f0015a3);
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x00108698 File Offset: 0x00106898
		private void m000d14(Font p0, string p1)
		{
			this.m000d14("Run", p0, p1);
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x001086A8 File Offset: 0x001068A8
		private void m000d14(string p0, Font p1, string p2)
		{
			this.f00012d.m00070b("<");
			this.f00012d.m00070b(p0);
			this.m000e9e(p1);
			if (c0001c3.m00064e(p2))
			{
				this.f00012d.m00070b(">");
				this.f00012d.m00070f(p2);
				this.f00012d.m00070b("</");
				this.f00012d.m00070b(p0);
				this.f00012d.m00070b(">");
				return;
			}
			this.f00012d.m00070b("/>");
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x0010873C File Offset: 0x0010693C
		private void m000e9e(Font p0)
		{
			if (p0.Bidi)
			{
				this.f00012d.m00070b(" FlowDirection=\"RightToLeft\"");
			}
		}

		// Token: 0x040024E0 RID: 9440
		private Document f0004d9;

		// Token: 0x040024E1 RID: 9441
		private c000367 f00012d;

		// Token: 0x040024E2 RID: 9442
		private c000222 f0017ac;
	}
}
