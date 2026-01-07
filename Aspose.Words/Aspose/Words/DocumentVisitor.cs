using System;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Markup;
using Aspose.Words.Tables;

namespace Aspose.Words
{
	// Token: 0x02000025 RID: 37
	public abstract class DocumentVisitor
	{
		// Token: 0x06000293 RID: 659 RVA: 0x00007F4C File Offset: 0x0000614C
		public virtual VisitorAction VisitDocumentStart(Document doc)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00007F50 File Offset: 0x00006150
		public virtual VisitorAction VisitDocumentEnd(Document doc)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00007F54 File Offset: 0x00006154
		public virtual VisitorAction VisitSectionStart(Section section)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00007F58 File Offset: 0x00006158
		public virtual VisitorAction VisitSectionEnd(Section section)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00007F5C File Offset: 0x0000615C
		public virtual VisitorAction VisitBodyStart(Body body)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00007F60 File Offset: 0x00006160
		public virtual VisitorAction VisitBodyEnd(Body body)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00007F64 File Offset: 0x00006164
		public virtual VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00007F68 File Offset: 0x00006168
		public virtual VisitorAction VisitHeaderFooterEnd(HeaderFooter headerFooter)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00007F6C File Offset: 0x0000616C
		public virtual VisitorAction VisitParagraphStart(Paragraph paragraph)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00007F70 File Offset: 0x00006170
		public virtual VisitorAction VisitParagraphEnd(Paragraph paragraph)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00007F74 File Offset: 0x00006174
		public virtual VisitorAction VisitTableStart(Table table)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00007F78 File Offset: 0x00006178
		public virtual VisitorAction VisitTableEnd(Table table)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00007F7C File Offset: 0x0000617C
		public virtual VisitorAction VisitRowStart(Row row)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00007F80 File Offset: 0x00006180
		public virtual VisitorAction VisitRowEnd(Row row)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00007F84 File Offset: 0x00006184
		public virtual VisitorAction VisitCellStart(Cell cell)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00007F88 File Offset: 0x00006188
		public virtual VisitorAction VisitCellEnd(Cell cell)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00007F8C File Offset: 0x0000618C
		public virtual VisitorAction VisitRun(Run run)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00007F90 File Offset: 0x00006190
		public virtual VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00007F94 File Offset: 0x00006194
		public virtual VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00007F98 File Offset: 0x00006198
		public virtual VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00007F9C File Offset: 0x0000619C
		public virtual VisitorAction VisitFormField(FormField formField)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00007FA0 File Offset: 0x000061A0
		public virtual VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00007FA4 File Offset: 0x000061A4
		public virtual VisitorAction VisitBookmarkEnd(BookmarkEnd bookmarkEnd)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00007FA8 File Offset: 0x000061A8
		public virtual VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00007FAC File Offset: 0x000061AC
		public virtual VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00007FB0 File Offset: 0x000061B0
		public virtual VisitorAction VisitCommentStart(Comment comment)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00007FB4 File Offset: 0x000061B4
		public virtual VisitorAction VisitCommentEnd(Comment comment)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00007FB8 File Offset: 0x000061B8
		public virtual VisitorAction VisitShapeStart(Shape shape)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00007FBC File Offset: 0x000061BC
		public virtual VisitorAction VisitShapeEnd(Shape shape)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00007FC0 File Offset: 0x000061C0
		public virtual VisitorAction VisitGroupShapeStart(GroupShape groupShape)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00007FC4 File Offset: 0x000061C4
		public virtual VisitorAction VisitGroupShapeEnd(GroupShape groupShape)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00007FC8 File Offset: 0x000061C8
		public virtual VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00007FCC File Offset: 0x000061CC
		public virtual VisitorAction VisitSmartTagStart(SmartTag smartTag)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00007FD0 File Offset: 0x000061D0
		public virtual VisitorAction VisitSmartTagEnd(SmartTag smartTag)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00007FD4 File Offset: 0x000061D4
		public virtual VisitorAction VisitGlossaryDocumentStart(GlossaryDocument glossary)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00007FD8 File Offset: 0x000061D8
		public virtual VisitorAction VisitGlossaryDocumentEnd(GlossaryDocument glossary)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00007FDC File Offset: 0x000061DC
		public virtual VisitorAction VisitBuildingBlockStart(BuildingBlock block)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00007FE0 File Offset: 0x000061E0
		public virtual VisitorAction VisitBuildingBlockEnd(BuildingBlock block)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00007FE4 File Offset: 0x000061E4
		internal void m000bf7()
		{
			this.f0015aa++;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00007FF4 File Offset: 0x000061F4
		internal void m000bf8()
		{
			this.f0015aa--;
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00008004 File Offset: 0x00006204
		internal bool p0002da
		{
			get
			{
				return this.f0015aa > 0;
			}
		}

		// Token: 0x0400012F RID: 303
		private int f0015aa;
	}
}
