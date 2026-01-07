using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Tables;

namespace Aspose.Words.NS012
{
	// Token: 0x02000171 RID: 369
	internal class c0002fd : DocumentVisitor
	{
		// Token: 0x06000EDE RID: 3806 RVA: 0x0003A880 File Offset: 0x00038A80
		internal void m001311(CompositeNode p0)
		{
			p0.Accept(this);
			this.m001313();
			this.m001314();
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0003A898 File Offset: 0x00038A98
		public override VisitorAction VisitSectionStart(Section section)
		{
			section.p0000ae.m0012b1(true);
			return VisitorAction.Continue;
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0003A8A8 File Offset: 0x00038AA8
		public override VisitorAction VisitRowStart(Row row)
		{
			row.p0000ba.m0012b1(true);
			return VisitorAction.Continue;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0003A8B8 File Offset: 0x00038AB8
		public override VisitorAction VisitCellStart(Cell cell)
		{
			cell.p000180.m0012b1(true);
			return VisitorAction.Continue;
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0003A8C8 File Offset: 0x00038AC8
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			para.p00017d.m0012b1(true);
			para.p00017d.m000071(1125);
			para.p000642.m0012b1(true);
			para.p000642.m000071(14);
			if (para.p000642.p000592 != null)
			{
				this.f001ea4.Add(para);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0003A928 File Offset: 0x00038B28
		public override VisitorAction VisitRun(Run run)
		{
			return this.m001312(run);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0003A934 File Offset: 0x00038B34
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			return this.m001312(fieldStart);
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0003A940 File Offset: 0x00038B40
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			return this.m001312(fieldSeparator);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0003A94C File Offset: 0x00038B4C
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			return this.m001312(fieldEnd);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0003A958 File Offset: 0x00038B58
		public override VisitorAction VisitFormField(FormField formField)
		{
			return this.m001312(formField);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0003A964 File Offset: 0x00038B64
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			return this.m001312(specialChar);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0003A970 File Offset: 0x00038B70
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			return this.m001312(footnote);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0003A97C File Offset: 0x00038B7C
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			return this.m001312(comment);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0003A988 File Offset: 0x00038B88
		public override VisitorAction VisitGroupShapeStart(GroupShape group)
		{
			return this.m001312(group);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0003A994 File Offset: 0x00038B94
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			return this.m001312(shape);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0003A9A0 File Offset: 0x00038BA0
		private VisitorAction m001312(i000289 p0)
		{
			c0001fe c0001fe = p0.m000871();
			c0001fe.m0012b1(true);
			c0001fe.m000071(14);
			if (c0001fe.p000592 != null)
			{
				this.f001ea3.Add(p0);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0003A9DC File Offset: 0x00038BDC
		private void m001313()
		{
			for (int i = 0; i < this.f001ea3.Count; i++)
			{
				Node node = (Node)this.f001ea3[i];
				node.Remove();
			}
			this.f001ea3.Clear();
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0003AA24 File Offset: 0x00038C24
		private void m001314()
		{
			for (int i = 0; i < this.f001ea4.Count; i++)
			{
				Paragraph paragraph = (Paragraph)this.f001ea4[i];
				if (paragraph.IsEndOfCell)
				{
					c0002fd.m001315(paragraph);
				}
				else if (paragraph.IsEndOfSection)
				{
					c0002fd.m001316(paragraph);
				}
				else
				{
					c0002fd.m001317(paragraph);
				}
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0003AA80 File Offset: 0x00038C80
		private static void m001315(Paragraph p0)
		{
			Cell cell = (Cell)p0.ParentNode;
			Row parentRow = cell.ParentRow;
			Table parentTable = parentRow.ParentTable;
			cell.Remove();
			if (parentRow.Cells.Count == 0)
			{
				parentRow.Remove();
			}
			if (parentTable.Rows.Count == 0)
			{
				parentTable.Remove();
			}
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0003AAD4 File Offset: 0x00038CD4
		private static void m001316(Paragraph p0)
		{
			Body body = (Body)p0.ParentNode;
			Section parentSection = body.ParentSection;
			Section section = parentSection.NextSibling as Section;
			if (section == null)
			{
				throw new InvalidOperationException(string.Intern("Next section is null."));
			}
			Body body2 = section.Body;
			Paragraph firstParagraph = body2.FirstParagraph;
			if (p0.HasChildNodes)
			{
				firstParagraph.m000b8a(p0.FirstChild, null, null);
			}
			body2.m000b8a(body.FirstChild, p0, null);
			parentSection.Remove();
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0003AB50 File Offset: 0x00038D50
		private static void m001317(Paragraph p0)
		{
			Paragraph paragraph = p0.NextSibling as Paragraph;
			if (paragraph != null && p0.HasChildNodes)
			{
				paragraph.m000b8a(p0.FirstChild, null, null);
			}
			p0.Remove();
		}

		// Token: 0x04000B46 RID: 2886
		private readonly ArrayList f001ea3 = new ArrayList();

		// Token: 0x04000B47 RID: 2887
		private readonly ArrayList f001ea4 = new ArrayList();
	}
}
