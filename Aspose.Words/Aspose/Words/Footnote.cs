using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000055 RID: 85
	public class Footnote : InlineStory, i0001ff
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x0000D46C File Offset: 0x0000B66C
		public Footnote(DocumentBase doc, FootnoteType footnoteType) : this(doc, footnoteType, true, new c0001fe())
		{
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0000D47C File Offset: 0x0000B67C
		internal Footnote(DocumentBase doc, FootnoteType footnoteType, bool isAuto, c0001fe runPr) : base(doc, runPr)
		{
			this.f0001cf = footnoteType;
			this.f001ec2 = isAuto;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000D498 File Offset: 0x0000B698
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Footnote;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0000D49C File Offset: 0x0000B69C
		public override StoryType StoryType
		{
			get
			{
				switch (this.f0001cf)
				{
				case FootnoteType.Footnote:
					return StoryType.Footnotes;
				case FootnoteType.Endnote:
					return StoryType.Endnotes;
				default:
					throw new InvalidOperationException(string.Intern("Unknown footnote type."));
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		public FootnoteType FootnoteType
		{
			get
			{
				return this.f0001cf;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		public Font Font
		{
			get
			{
				if (this.f000a0a == null)
				{
					this.f000a0a = new Font(this, base.Document.Styles);
				}
				return this.f000a0a;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0000D508 File Offset: 0x0000B708
		internal bool p0004a0
		{
			get
			{
				return this.f001ec2;
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0000D510 File Offset: 0x0000B710
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitFootnoteStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitFootnoteEnd(this));
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0000D554 File Offset: 0x0000B754
		public override Node Clone(bool isCloneChildren)
		{
			Footnote footnote = (Footnote)base.Clone(isCloneChildren);
			footnote.f000a0a = null;
			return footnote;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0000D578 File Offset: 0x0000B778
		internal void m001412(FootnoteType p0)
		{
			this.f0001cf = p0;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0000D584 File Offset: 0x0000B784
		object i0001ff.m0006cd(int p0)
		{
			return base.p00017e.m0006ed(p0);
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0000D594 File Offset: 0x0000B794
		int i0001ff.p0002d9
		{
			get
			{
				return base.p00017e.p000006;
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
		void i0001ff.m0006ce(int p0, out int p1, out object p2)
		{
			p1 = base.p00017e.m00006c(p0);
			p2 = base.p00017e.m00006b(p0);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		object i0001ff.m0006cf(int p0)
		{
			return c000292.m0006ee(this, p0);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0000D5D0 File Offset: 0x0000B7D0
		void i0001ff.m0006d0(int p0, object p1)
		{
			base.p00017e.SetAttr(p0, p1);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		void i0001ff.m0006d1()
		{
			base.p00017e.ClearAttrs();
		}

		// Token: 0x04000333 RID: 819
		private FootnoteType f0001cf;

		// Token: 0x04000334 RID: 820
		private readonly bool f001ec2;

		// Token: 0x04000335 RID: 821
		private Font f000a0a;
	}
}
