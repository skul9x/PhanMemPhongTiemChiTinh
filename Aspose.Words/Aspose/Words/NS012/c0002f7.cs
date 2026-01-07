using System;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Tables;

namespace Aspose.Words.NS012
{
	// Token: 0x02000170 RID: 368
	internal class c0002f7 : DocumentVisitor
	{
		// Token: 0x06000ECD RID: 3789 RVA: 0x0003A72C File Offset: 0x0003892C
		internal bool m00130f(CompositeNode p0)
		{
			p0.Accept(this);
			return this.f001ea2;
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003A73C File Offset: 0x0003893C
		public override VisitorAction VisitSectionStart(Section section)
		{
			return this.m001310(section.p0000ae.p000576);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0003A750 File Offset: 0x00038950
		public override VisitorAction VisitRowStart(Row row)
		{
			return this.m001310(row.p0000ba.p000576);
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0003A764 File Offset: 0x00038964
		public override VisitorAction VisitCellStart(Cell cell)
		{
			return this.m001310(cell.p000180.p000576);
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0003A778 File Offset: 0x00038978
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			return this.m001310(para.p000594);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0003A788 File Offset: 0x00038988
		public override VisitorAction VisitRun(Run run)
		{
			return this.m001310(run.p00017e.p000594);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0003A79C File Offset: 0x0003899C
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			return this.m001310(fieldStart.p00017e.p000594);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0003A7B0 File Offset: 0x000389B0
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			return this.m001310(fieldSeparator.p00017e.p000594);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0003A7C4 File Offset: 0x000389C4
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			return this.m001310(fieldEnd.p00017e.p000594);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0003A7D8 File Offset: 0x000389D8
		public override VisitorAction VisitFormField(FormField formField)
		{
			return this.m001310(formField.p00017e.p000594);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0003A7EC File Offset: 0x000389EC
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			return this.m001310(specialChar.p00017e.p000594);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0003A800 File Offset: 0x00038A00
		public override VisitorAction VisitGroupShapeStart(GroupShape group)
		{
			return this.m001310(group.p00017e.p000594);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0003A814 File Offset: 0x00038A14
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			return this.m001310(shape.p00017e.p000594);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0003A828 File Offset: 0x00038A28
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			return this.m001310(footnote.p00017e.p000594);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0003A83C File Offset: 0x00038A3C
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			return this.m001310(comment.p00017e.p000594);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0003A850 File Offset: 0x00038A50
		private VisitorAction m001310(bool p0)
		{
			if (p0)
			{
				this.f001ea2 = true;
				return VisitorAction.Stop;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x04000B45 RID: 2885
		private bool f001ea2;
	}
}
