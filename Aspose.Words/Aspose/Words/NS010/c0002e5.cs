using System;
using System.Collections;
using System.IO;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Markup;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS019;
using Aspose.Words.NS055;
using Aspose.Words.Properties;
using Aspose.Words.Tables;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F2 RID: 242
	internal class c0002e5 : DocumentVisitor
	{
		// Token: 0x06000A01 RID: 2561 RVA: 0x00027958 File Offset: 0x00025B58
		public void m00124e(Document p0, c000216 p1)
		{
			this.f001788 = p1;
			this.f001e82 = new c0002e8(p0);
			p0.Accept(this);
			if (p0.GlossaryDocument != null)
			{
				p0.GlossaryDocument.Accept(this);
			}
			this.f001e82.m000707();
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00027998 File Offset: 0x00025B98
		public override VisitorAction VisitDocumentStart(Document doc)
		{
			this.m001301();
			this.m001303();
			this.m001304();
			doc.EnsureMinimum();
			return VisitorAction.Continue;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x000279B4 File Offset: 0x00025BB4
		public override VisitorAction VisitDocumentEnd(Document doc)
		{
			this.m001302(doc);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x000279C0 File Offset: 0x00025BC0
		public override VisitorAction VisitGlossaryDocumentStart(GlossaryDocument glossary)
		{
			this.m001301();
			return VisitorAction.Continue;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000279CC File Offset: 0x00025BCC
		public override VisitorAction VisitGlossaryDocumentEnd(GlossaryDocument glossary)
		{
			this.m001302(glossary);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000279D8 File Offset: 0x00025BD8
		private void m001301()
		{
			this.f001e85 = new Stack();
			this.f001e86 = new Hashtable();
			if (this.f001788.f000ae0 == SaveFormat.Odt)
			{
				this.f001e87 = new c0002ee();
			}
			this.f00178d = false;
			this.f001e88 = false;
			this.f001e89 = 0;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00027A2C File Offset: 0x00025C2C
		private void m001302(DocumentBase p0)
		{
			foreach (object obj in this.f001e86.Values)
			{
				c0002f0 c0002f = (c0002f0)obj;
				c0002f.m000950();
			}
			if (this.f001e87 != null)
			{
				this.f001e87.m000707(p0);
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00027AA0 File Offset: 0x00025CA0
		private void m001303()
		{
			if (c0001c3.m00064e(this.f001788.f000adf))
			{
				bool f000a = c0002ef.m00094d(Path.GetExtension(this.f001788.f000adf));
				this.f001788.f000ade.p000619.f000a02 = f000a;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00027AEC File Offset: 0x00025CEC
		private void m001304()
		{
			DocumentSecurity documentSecurity = DocumentSecurity.None;
			if (this.f001788.f000ade.p000619.f0009bf.ReadOnlyRecommended)
			{
				documentSecurity |= DocumentSecurity.ReadOnlyRecommended;
			}
			if (this.f001788.f000ade.p000619.f0009bf.IsWriteProtected)
			{
				documentSecurity |= DocumentSecurity.ReadOnlyEnforced;
			}
			switch (this.f001788.f000ade.ProtectionType)
			{
			case ProtectionType.NoProtection:
			case ProtectionType.AllowOnlyRevisions:
			case ProtectionType.AllowOnlyFormFields:
				break;
			case ProtectionType.AllowOnlyComments:
			case ProtectionType.ReadOnly:
				documentSecurity |= DocumentSecurity.ReadOnlyExceptAnnotations;
				break;
			default:
				throw new InvalidOperationException("Unknown protection type.");
			}
			this.f001788.f000ade.BuiltInDocumentProperties.Security = documentSecurity;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00027B94 File Offset: 0x00025D94
		public override VisitorAction VisitSectionStart(Section section)
		{
			this.f001e89++;
			section.EnsureMinimum();
			return base.VisitSectionStart(section);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00027BB4 File Offset: 0x00025DB4
		public override VisitorAction VisitBodyStart(Body body)
		{
			this.m00130a(body.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00027BC4 File Offset: 0x00025DC4
		public override VisitorAction VisitBodyEnd(Body body)
		{
			this.m00130b(body.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00027BD4 File Offset: 0x00025DD4
		public override VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			this.f00178d = true;
			this.m00130a(headerFooter.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00027BEC File Offset: 0x00025DEC
		public override VisitorAction VisitHeaderFooterEnd(HeaderFooter headerFooter)
		{
			this.f00178d = false;
			this.m00130b(headerFooter.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00027C04 File Offset: 0x00025E04
		public override VisitorAction VisitParagraphStart(Paragraph paragraph)
		{
			this.m000947(paragraph.p000642);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00027C14 File Offset: 0x00025E14
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			if (this.p0005e9 != StoryType.MainText)
			{
				throw new InvalidOperationException("Comments are only allowed inside the main text of the document.");
			}
			comment.EnsureMinimum();
			this.m00130a(comment.StoryType);
			this.m000947(comment.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00027C4C File Offset: 0x00025E4C
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			this.m00130b(comment.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00027C5C File Offset: 0x00025E5C
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			if (this.p0005e9 != StoryType.MainText)
			{
				throw new InvalidOperationException("Footnotes are only allowed inside the main text of the document.");
			}
			if (footnote.FootnoteType == FootnoteType.Footnote)
			{
				this.f001788.f000ae3 = true;
			}
			else
			{
				this.f001788.f000ae4 = true;
			}
			footnote.EnsureMinimum();
			this.m00130a(footnote.StoryType);
			this.m000947(footnote.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00027CC0 File Offset: 0x00025EC0
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			this.m00130b(footnote.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00027CD0 File Offset: 0x00025ED0
		public override VisitorAction VisitCellStart(Cell cell)
		{
			cell.EnsureMinimum();
			cell.p000180.m0013fa();
			return VisitorAction.Continue;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00027CE8 File Offset: 0x00025EE8
		public override VisitorAction VisitRowEnd(Row row)
		{
			if (!row.HasChildNodes)
			{
				row.Remove();
				return VisitorAction.Continue;
			}
			Cell firstCell = row.FirstCell;
			if (firstCell.p000180.p0000b7 == CellMerge.Previous)
			{
				firstCell.p000180.p0000b7 = CellMerge.First;
			}
			Cell lastCell = row.LastCell;
			if (lastCell.p000180.p0000b7 == CellMerge.First)
			{
				lastCell.p000180.p0000b7 = CellMerge.None;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00027D48 File Offset: 0x00025F48
		private static bool m001305(LoadFormat p0)
		{
			switch (p0)
			{
			case LoadFormat.WordML:
			case LoadFormat.Docx:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00027D6C File Offset: 0x00025F6C
		private static bool m001305(SaveFormat p0)
		{
			switch (p0)
			{
			case SaveFormat.WordML:
			case SaveFormat.Docx:
			case SaveFormat.Docm:
				return true;
			}
			return false;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00027D9C File Offset: 0x00025F9C
		public override VisitorAction VisitTableStart(Table table)
		{
			if (c0002e5.m001305(this.f001788.f000ade.OriginalLoadFormat) && !c0002e5.m001305(this.f001788.f000ae0))
			{
				this.p0005eb.m000814(table);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00027DD4 File Offset: 0x00025FD4
		public override VisitorAction VisitTableEnd(Table table)
		{
			if (!table.HasChildNodes)
			{
				table.Remove();
				return VisitorAction.Continue;
			}
			foreach (object obj in table.FirstRow)
			{
				Cell cell = (Cell)obj;
				if (cell.p000180.p0000b8 == CellMerge.Previous)
				{
					cell.p000180.p0000b8 = CellMerge.None;
				}
			}
			foreach (object obj2 in table.LastRow)
			{
				Cell cell2 = (Cell)obj2;
				if (cell2.p000180.p0000b8 == CellMerge.First)
				{
					cell2.p000180.p0000b8 = CellMerge.None;
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00027EB4 File Offset: 0x000260B4
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			c0002e5.m001306(shape);
			this.m001307(shape);
			this.m00130a(shape.StoryType);
			this.m000947(shape.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00027EDC File Offset: 0x000260DC
		private static void m001306(CompositeNode p0)
		{
			if (p0.LastChild != null && p0.LastChild.NodeType != NodeType.Paragraph)
			{
				p0.AppendChild(new Paragraph(p0.Document));
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00027F08 File Offset: 0x00026108
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			this.m00130b(shape.StoryType);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00027F18 File Offset: 0x00026118
		public override VisitorAction VisitGroupShapeStart(GroupShape groupShape)
		{
			this.m001307(groupShape);
			this.m000947(groupShape.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00027F30 File Offset: 0x00026130
		private void m001307(ShapeBase p0)
		{
			switch (this.p0005e9)
			{
			case StoryType.Endnotes:
			case StoryType.Comments:
			case StoryType.Textbox:
				if (p0.WrapType != WrapType.Inline)
				{
					p0.WrapType = WrapType.Inline;
				}
				break;
			}
			p0.m00137d();
			this.f001e82.m00093f(p0, this.f00178d);
			this.p0005ea.m00093d(p0);
			this.f001788.m0004a8(p0, this.f00178d);
			if (p0.p0001bb)
			{
				Shape shape = (Shape)p0;
				c0001f0 p0002e = shape.OleFormat.p0002e7;
				if (p0002e != null)
				{
					this.f001788.f000ae1[p0002e.p000168] = p0002e.p00005d;
					switch (shape.p0006cd)
					{
					case enum00008d.f0001e3:
						this.f001788.f000ae2[p0002e.p000168] = p0002e.p00005d;
						break;
					case enum00008d.f0001e4:
						break;
					case enum00008d.f0001e5:
						this.f001788.f000ae5 = true;
						break;
					default:
						throw new InvalidOperationException(string.Intern("Unexpected OLE object type."));
					}
				}
			}
			if (p0.ShapeType == ShapeType.CustomShape && p0.p00027b.m0006ed(326) == null)
			{
				p0.p00027b.SetAttr(326, new c0002a2[0]);
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002806C File Offset: 0x0002626C
		public override VisitorAction VisitFormField(FormField formField)
		{
			formField.p00017e.p000591 = true;
			this.m000947(formField.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00028088 File Offset: 0x00026288
		public override VisitorAction VisitRun(Run run)
		{
			if (run.Text == "")
			{
				run.Remove();
			}
			if (this.f001e88)
			{
				run.p00017e.p000591 = true;
			}
			this.m000947(run.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000280C4 File Offset: 0x000262C4
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			if (Field.m000c04(fieldStart.FieldType))
			{
				fieldStart.p00017e.p000591 = true;
				this.f001e88 = true;
			}
			if (FieldType.FieldSection == fieldStart.FieldType)
			{
				Hashtable hashtable = c0004dc.m000caa(fieldStart.ParentNode);
				Field field = hashtable[fieldStart] as Field;
				if (field != null)
				{
					field.Result = this.f001e89.ToString();
				}
			}
			this.m000947(fieldStart.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00028138 File Offset: 0x00026338
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (Field.m000c04(fieldEnd.FieldType))
			{
				fieldEnd.p00017e.p000591 = true;
				this.f001e88 = false;
			}
			this.m000947(fieldEnd.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00028168 File Offset: 0x00026368
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			c0001f0 p0002e = fieldSeparator.p0002e7;
			if (p0002e != null)
			{
				this.f001788.f000ae1[p0002e.p000168] = p0002e.p00005d;
			}
			this.m000947(fieldSeparator.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000281A8 File Offset: 0x000263A8
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			this.m000947(specialChar.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000281B8 File Offset: 0x000263B8
		public override VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			return this.p0005e8.m00094e(bookmarkStart);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x000281C8 File Offset: 0x000263C8
		public override VisitorAction VisitBookmarkEnd(BookmarkEnd bookmarkEnd)
		{
			return this.p0005e8.m00094f(bookmarkEnd);
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x000281D8 File Offset: 0x000263D8
		private c0002f0 p0005e8
		{
			get
			{
				c0002f0 c0002f = (c0002f0)this.f001e86[this.p0005e9];
				if (c0002f == null)
				{
					c0002f = new c0002f0();
					this.f001e86[this.p0005e9] = c0002f;
				}
				return c0002f;
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00028224 File Offset: 0x00026424
		public override VisitorAction VisitSmartTagStart(SmartTag smartTag)
		{
			if (!c0001c3.m00064e(smartTag.Uri))
			{
				smartTag.Uri = "urn:schemas-microsoft-com:office:smarttags";
			}
			this.m001308(smartTag);
			this.m001309(smartTag.Uri);
			foreach (object obj in smartTag.Properties)
			{
				CustomXmlProperty customXmlProperty = (CustomXmlProperty)obj;
				this.m001309(customXmlProperty.Uri);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x000282B0 File Offset: 0x000264B0
		private void m001308(SmartTag p0)
		{
			string key = p0.Uri + p0.Element;
			if (!this.f001788.f000ae7.Contains(key))
			{
				this.f001788.f000ae7.Add(key, p0);
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x000282F4 File Offset: 0x000264F4
		private void m001309(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			if (!this.f001788.f000ae6.Contains(p0))
			{
				int count = this.f001788.f000ae6.Count;
				this.f001788.f000ae6.Add(p0, count);
			}
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00028348 File Offset: 0x00026548
		private void m00130a(StoryType p0)
		{
			this.f001e85.Push(p0);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0002835C File Offset: 0x0002655C
		private void m00130b(StoryType p0)
		{
			this.f001e85.Pop();
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0002836C File Offset: 0x0002656C
		private StoryType p0005e9
		{
			get
			{
				return (StoryType)this.f001e85.Peek();
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00028380 File Offset: 0x00026580
		private void m000947(c0001fe p0)
		{
			if (this.f001e87 != null)
			{
				this.f001e87.m000947(p0);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00028398 File Offset: 0x00026598
		private c0002e6 p0005ea
		{
			get
			{
				if (this.f001e83 == null)
				{
					this.f001e83 = new c0002e6();
				}
				return this.f001e83;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x000283B4 File Offset: 0x000265B4
		private c0002e7 p0005eb
		{
			get
			{
				if (this.f001e84 == null)
				{
					this.f001e84 = new c0002e7();
				}
				return this.f001e84;
			}
		}

		// Token: 0x0400088D RID: 2189
		private c000216 f001788;

		// Token: 0x0400088E RID: 2190
		private c0002e8 f001e82;

		// Token: 0x0400088F RID: 2191
		private c0002e6 f001e83;

		// Token: 0x04000890 RID: 2192
		private c0002e7 f001e84;

		// Token: 0x04000891 RID: 2193
		private Stack f001e85;

		// Token: 0x04000892 RID: 2194
		private Hashtable f001e86;

		// Token: 0x04000893 RID: 2195
		private c0002ee f001e87;

		// Token: 0x04000894 RID: 2196
		private bool f00178d;

		// Token: 0x04000895 RID: 2197
		private bool f001e88;

		// Token: 0x04000896 RID: 2198
		private int f001e89;
	}
}
