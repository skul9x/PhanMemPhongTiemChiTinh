using System;
using System.Collections;
using System.Drawing;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS019;
using Aspose.Words.NS043;
using Aspose.Words.NS055;
using Aspose.Words.Tables;

namespace Aspose.Words
{
	// Token: 0x02000024 RID: 36
	public class DocumentBuilder : i00019f, i0001ab, i0001ff
	{
		// Token: 0x06000220 RID: 544 RVA: 0x00006844 File Offset: 0x00004A44
		public DocumentBuilder()
		{
			this.Document = new Document();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00006858 File Offset: 0x00004A58
		public DocumentBuilder(Document doc)
		{
			this.Document = doc;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00006868 File Offset: 0x00004A68
		public void MoveToDocumentStart()
		{
			this.m00072e(0, StoryType.MainText, 0, 0);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00006874 File Offset: 0x00004A74
		public void MoveToDocumentEnd()
		{
			this.m00072e(-1, StoryType.MainText, -1, -1);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00006880 File Offset: 0x00004A80
		public void MoveToSection(int sectionIndex)
		{
			this.m00072e(sectionIndex, StoryType.MainText, 0, 0);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000688C File Offset: 0x00004A8C
		public void MoveToHeaderFooter(HeaderFooterType headerFooterType)
		{
			this.m00072e(this.CurrentSection, c00007f.m000142(headerFooterType), 0, 0);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000068A4 File Offset: 0x00004AA4
		private void m00072e(int p0, StoryType p1, int p2, int p3)
		{
			this.f0004d9.EnsureMinimum();
			Section section = (Section)this.f0004d9.GetChild(NodeType.Section, p0, false);
			if (section == null)
			{
				throw new ArgumentOutOfRangeException("sectionIdx");
			}
			this.m00072e(section, p1, p2, p3);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000068EC File Offset: 0x00004AEC
		private void m00072e(Section p0, StoryType p1, int p2, int p3)
		{
			p0.EnsureMinimum();
			Story story;
			if (p1 == StoryType.MainText)
			{
				story = p0.Body;
			}
			else
			{
				HeaderFooterType headerFooterType = c00007f.m000143(p1);
				story = p0.HeadersFooters[headerFooterType];
				if (story == null)
				{
					story = (HeaderFooter)p0.AppendChild(new HeaderFooter(this.f0004d9, headerFooterType));
				}
				if (story.FirstParagraph == null)
				{
					story.AppendChild(new Paragraph(this.f0004d9));
				}
			}
			this.m00072e(story, p2, p3);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00006960 File Offset: 0x00004B60
		private void m00072e(Story p0, int p1, int p2)
		{
			Paragraph paragraph = (Paragraph)p0.GetChild(NodeType.Paragraph, p1, true);
			if (paragraph == null)
			{
				throw new ArgumentOutOfRangeException("paraIdx");
			}
			this.m00072e(paragraph, p2);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00006994 File Offset: 0x00004B94
		internal void m00072e(Paragraph p0, int p1)
		{
			if (p1 == 0)
			{
				this.m00072e(p0, p0.FirstChild);
				return;
			}
			if (p1 == -1)
			{
				this.m00072e(p0, null);
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000069B4 File Offset: 0x00004BB4
		public bool MoveToMergeField(string fieldName)
		{
			return this.MoveToMergeField(fieldName, true, true);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000069C0 File Offset: 0x00004BC0
		public bool MoveToMergeField(string fieldName, bool isAfter, bool isDeleteField)
		{
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			c0004cc c0004cc = c0004d0.m000c9d(this.f0004d9, fieldName);
			if (c0004cc == null)
			{
				return false;
			}
			this.MoveToField(c0004cc, isAfter);
			if (isDeleteField)
			{
				c0004cc.Remove();
			}
			return true;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00006A00 File Offset: 0x00004C00
		public void MoveToField(Field field, bool isAfter)
		{
			Node node;
			if (isAfter)
			{
				node = field.End.NextSibling;
				if (node == null)
				{
					node = field.Start.ParentParagraph;
				}
			}
			else
			{
				node = field.Start;
			}
			this.MoveTo(node);
			this.m000bf6(field.m000c02().p00017e, true);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00006A50 File Offset: 0x00004C50
		public bool MoveToBookmark(string bookmarkName)
		{
			return this.MoveToBookmark(bookmarkName, true, true);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00006A5C File Offset: 0x00004C5C
		public bool MoveToBookmark(string bookmarkName, bool isStart, bool isAfter)
		{
			if (bookmarkName == null)
			{
				throw new ArgumentNullException("bookmarkName");
			}
			Node node;
			if (isStart)
			{
				node = c000137.m0012b7(this.f0004d9, bookmarkName);
			}
			else
			{
				node = c000137.m0012b8(this.f0004d9, bookmarkName);
			}
			if (node == null)
			{
				return false;
			}
			if (isAfter)
			{
				this.m00072e((Paragraph)node.ParentNode, node.NextSibling);
			}
			else
			{
				this.m00072e((Paragraph)node.ParentNode, node);
			}
			return true;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00006ACC File Offset: 0x00004CCC
		public void MoveToParagraph(int paragraphIndex, int characterIndex)
		{
			this.m00072e(this.CurrentStory, paragraphIndex, characterIndex);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00006ADC File Offset: 0x00004CDC
		public void MoveToCell(int tableIndex, int rowIndex, int columnIndex, int characterIndex)
		{
			if (characterIndex != 0 && characterIndex != -1)
			{
				throw new ArgumentOutOfRangeException("characterIndex");
			}
			Row row = this.m000bf5(tableIndex, rowIndex);
			Cell cell = (Cell)row.GetChild(NodeType.Cell, columnIndex, false);
			if (cell == null)
			{
				throw new ArgumentOutOfRangeException("columnIndex");
			}
			cell.EnsureMinimum();
			if (characterIndex == 0)
			{
				this.m00072e(cell.FirstParagraph, 0);
				return;
			}
			if (characterIndex == -1)
			{
				this.m00072e(cell.LastParagraph, -1);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00006B50 File Offset: 0x00004D50
		internal void m00072e(Paragraph p0, Node p1)
		{
			if (p1 != null)
			{
				this.MoveTo(p1);
				return;
			}
			this.MoveTo(p0);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00006B64 File Offset: 0x00004D64
		public void MoveTo(Node node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.Document != this.Document)
			{
				throw new ArgumentException(string.Intern("The node belongs to a different document."));
			}
			if (node.ParentNode == null)
			{
				throw new ArgumentException(string.Intern("Parent cannot be null."));
			}
			if (node.NodeType != NodeType.Paragraph && !c000292.m00087b(node.NodeType))
			{
				throw new InvalidOperationException("The node must be a paragraph or an inline node.");
			}
			this.f0015a4 = node;
			if (this.CurrentParagraph.IsInCell)
			{
				this.m000be3();
			}
			else
			{
				this.m000be4();
			}
			if (this.IsAtEndOfParagraph)
			{
				this.m000be2();
				return;
			}
			if (!this.m000be1())
			{
				this.m000be2();
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00006C1C File Offset: 0x00004E1C
		private bool m000be1()
		{
			Node nextSibling = this.f0015a4;
			while (nextSibling != null && !(nextSibling is i000289))
			{
				nextSibling = nextSibling.NextSibling;
			}
			if (nextSibling != null)
			{
				i000289 i = (i000289)nextSibling;
				this.m000bf6(i.m000871(), true);
				return true;
			}
			return false;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00006C60 File Offset: 0x00004E60
		private void m000be2()
		{
			this.m000bf6(this.CurrentParagraph.p000642, true);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00006C74 File Offset: 0x00004E74
		private void m000be3()
		{
			Cell cell = (Cell)this.CurrentParagraph.ParentNode;
			Row parentRow = cell.ParentRow;
			this.f0006c2 = parentRow.p0000ba;
			this.f000add = cell.p000180;
			this.f0015a6 = true;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00006CB8 File Offset: 0x00004EB8
		internal void m000be4()
		{
			if (!this.f0015a6)
			{
				return;
			}
			this.f0006c2 = (c000066)this.f0006c2.Clone();
			this.f000add = (c000068)this.f000add.Clone();
			this.f0015a6 = false;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00006CF8 File Offset: 0x00004EF8
		public Row DeleteRow(int tableIndex, int rowIndex)
		{
			Row row = this.m000bf5(tableIndex, rowIndex);
			Table table = (Table)row.ParentNode;
			if (this.p0002d7 != null)
			{
				throw new InvalidOperationException(string.Intern("Cannot delete a table row while building a table."));
			}
			if (this.f0015a4.m000c37(row))
			{
				if (row != table.LastRow)
				{
					this.MoveToCell(tableIndex, rowIndex + 1, 0, 0);
				}
				else
				{
					Paragraph p = (Paragraph)table.NextSibling;
					this.m00072e(p, 0);
				}
			}
			row.Remove();
			if (!table.HasChildNodes)
			{
				table.Remove();
			}
			return row;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00006D88 File Offset: 0x00004F88
		public void Write(string text)
		{
			this.m0000cc(text, false);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00006D94 File Offset: 0x00004F94
		public void Writeln(string text)
		{
			this.m0000cc(text, true);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00006DA0 File Offset: 0x00004FA0
		public void Writeln()
		{
			this.InsertParagraph();
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00006DAC File Offset: 0x00004FAC
		public Paragraph InsertParagraph()
		{
			Paragraph paragraph = new Paragraph(this.f0004d9, this.m000bea(), this.m000be9());
			this.CurrentParagraph.ParentNode.InsertAfter(paragraph, this.CurrentParagraph);
			if (this.IsAtEndOfParagraph)
			{
				this.MoveTo(paragraph);
			}
			else
			{
				paragraph.m000b8a(this.f0015a4, null, paragraph.LastChild);
			}
			return this.CurrentParagraph;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00006E14 File Offset: 0x00005014
		public void InsertBreak(BreakType breakType)
		{
			switch (breakType)
			{
			case BreakType.ParagraphBreak:
				this.InsertParagraph();
				return;
			case BreakType.PageBreak:
				this.m000bf4();
				this.m000bed(ControlChar.PageBreak);
				return;
			case BreakType.ColumnBreak:
				this.m000bf4();
				this.m000bed(ControlChar.ColumnBreak);
				return;
			case BreakType.SectionBreakContinuous:
				this.m000bee(SectionStart.Continuous);
				return;
			case BreakType.SectionBreakNewColumn:
				this.m000bee(SectionStart.NewColumn);
				return;
			case BreakType.SectionBreakNewPage:
				this.m000bee(SectionStart.NewPage);
				return;
			case BreakType.SectionBreakEvenPage:
				this.m000bee(SectionStart.EvenPage);
				return;
			case BreakType.SectionBreakOddPage:
				this.m000bee(SectionStart.OddPage);
				return;
			case BreakType.LineBreak:
				this.m000bed(ControlChar.LineBreak);
				return;
			default:
				throw new InvalidOperationException(string.Intern("Unknown break type."));
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00006EC4 File Offset: 0x000050C4
		public void InsertTableOfContents(string switches)
		{
			if (!c0001c3.m00064e(switches))
			{
				throw new ArgumentException(string.Intern("switches is required."));
			}
			this.InsertField(string.Format("TOC {0}", switches), "");
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00006EF8 File Offset: 0x000050F8
		public FieldStart InsertField(string fieldCode, string fieldValue)
		{
			if (!c0001c3.m00064e(fieldCode))
			{
				throw new ArgumentException(string.Intern("fieldCode is required."));
			}
			FieldType p = Field.m000c07(fieldCode);
			FieldStart result = this.m000bef(p);
			this.m000bf0(p, fieldCode);
			if (Field.m000c08(p))
			{
				this.m000bf2(p);
				if (!c0001c3.m00064e(fieldValue) && DocumentBuilder.m000be5(p))
				{
					fieldValue = "XXX";
				}
				if (fieldValue != null)
				{
					this.m000bed(fieldValue);
				}
				this.m000bf1(p, true);
			}
			else
			{
				this.m000bf1(p, false);
			}
			return result;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00006F80 File Offset: 0x00005180
		private static bool m000be5(FieldType p0)
		{
			return p0 == FieldType.FieldPage || p0 == FieldType.FieldNumPages || p0 == FieldType.FieldSectionPages || p0 == FieldType.FieldSection;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00006F98 File Offset: 0x00005198
		public FieldStart InsertHyperlink(string displayText, string urlOrBookmark, bool isBookmark)
		{
			c0001c3.m000650(displayText, "displayText");
			c0001c3.m000650(urlOrBookmark, "hrefOrBookmark");
			FieldStart result = this.m000be7(urlOrBookmark, isBookmark, "");
			this.Write(displayText);
			this.m000be8();
			return result;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00006FD8 File Offset: 0x000051D8
		public FormField InsertTextInput(string name, TextFormFieldType type, string format, string fieldValue, int maxLength)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (fieldValue == null)
			{
				throw new ArgumentNullException("fieldValue");
			}
			if (maxLength < 0)
			{
				throw new ArgumentOutOfRangeException("maxLength");
			}
			this.m000bef(FieldType.FieldFormTextInput);
			if (c0001c3.m00064e(name))
			{
				this.StartBookmark(name);
			}
			this.m000bf0(FieldType.FieldFormTextInput, " FORMTEXT ");
			Node p = this.m000bf2(FieldType.FieldFormTextInput);
			string text = c0001c3.m00064e(fieldValue) ? fieldValue : FormField.f001fc4;
			Run node = new Run(this.f0004d9, text, this.m000be9());
			this.InsertNode(node);
			this.m000bf1(FieldType.FieldFormTextInput, true);
			if (c0001c3.m00064e(name))
			{
				this.EndBookmark(name);
			}
			FormField formField = this.m000bf3(p);
			formField.Name = name;
			formField.TextInputType = type;
			formField.TextInputFormat = format;
			formField.Result = fieldValue;
			formField.MaxLength = maxLength;
			return formField;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000070C8 File Offset: 0x000052C8
		public FormField InsertCheckBox(string name, bool defaultValue, int size)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (size < 0)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			this.m000bef(FieldType.FieldFormCheckBox);
			if (c0001c3.m00064e(name))
			{
				this.StartBookmark(name);
			}
			this.m000bf0(FieldType.FieldFormCheckBox, " FORMCHECKBOX ");
			Node p = this.m000bf1(FieldType.FieldFormCheckBox, false);
			if (c0001c3.m00064e(name))
			{
				this.EndBookmark(name);
			}
			FormField formField = this.m000bf3(p);
			formField.Name = name;
			formField.Checked = defaultValue;
			if (size != 0)
			{
				formField.IsCheckBoxExactSize = true;
				formField.CheckBoxSize = (double)size;
			}
			else
			{
				formField.IsCheckBoxExactSize = false;
				formField.CheckBoxSize = 10.0;
			}
			return formField;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00007174 File Offset: 0x00005374
		public FormField InsertComboBox(string name, string[] items, int selectedIndex)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			if (items.Length > 25)
			{
				throw new ArgumentException("items");
			}
			if (selectedIndex < 0 || selectedIndex >= items.Length)
			{
				throw new ArgumentOutOfRangeException("selectedIndex");
			}
			this.m000bef(FieldType.FieldFormDropDown);
			if (c0001c3.m00064e(name))
			{
				this.StartBookmark(name);
			}
			this.m000bf0(FieldType.FieldFormDropDown, " FORMDROPDOWN ");
			Node p = this.m000bf1(FieldType.FieldFormDropDown, false);
			if (c0001c3.m00064e(name))
			{
				this.EndBookmark(name);
			}
			FormField formField = this.m000bf3(p);
			formField.Name = name;
			formField.DropDownSelectedIndex = selectedIndex;
			for (int i = 0; i < items.Length; i++)
			{
				formField.DropDownItems.Add(items[i]);
			}
			return formField;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000723C File Offset: 0x0000543C
		public Footnote InsertFootnote(FootnoteType footnoteType, string footnoteText)
		{
			Footnote footnote = new Footnote(this.f0004d9, footnoteType);
			footnote.Font.StyleIdentifier = StyleIdentifier.FootnoteReference;
			this.InsertNode(footnote);
			Paragraph paragraph = new Paragraph(this.f0004d9);
			paragraph.ParagraphFormat.StyleIdentifier = StyleIdentifier.FootnoteText;
			footnote.Paragraphs.Add(paragraph);
			paragraph.AppendChild(new SpecialChar(this.f0004d9, '\u0002', new c0001fe())
			{
				Font = 
				{
					StyleIdentifier = StyleIdentifier.FootnoteReference
				}
			});
			if (c0001c3.m00064e(footnoteText))
			{
				Node node = this.f0015a4;
				this.MoveTo(paragraph);
				this.Write(" ");
				this.Write(footnoteText);
				this.f0015a4 = node;
			}
			return footnote;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000072E8 File Offset: 0x000054E8
		public Shape InsertImage(Image image)
		{
			return this.InsertImage(image, -1.0, -1.0);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00007304 File Offset: 0x00005504
		public Shape InsertImage(string fileName)
		{
			return this.InsertImage(fileName, -1.0, -1.0);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00007320 File Offset: 0x00005520
		public Shape InsertImage(Stream stream)
		{
			return this.InsertImage(stream, -1.0, -1.0);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000733C File Offset: 0x0000553C
		public Shape InsertImage(byte[] imageBytes)
		{
			return this.InsertImage(imageBytes, -1.0, -1.0);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00007358 File Offset: 0x00005558
		public Shape InsertImage(Image image, double width, double height)
		{
			return this.InsertImage(image, RelativeHorizontalPosition.Column, 0.0, RelativeVerticalPosition.Paragraph, 0.0, width, height, WrapType.Inline);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00007384 File Offset: 0x00005584
		public Shape InsertImage(string fileName, double width, double height)
		{
			return this.InsertImage(fileName, RelativeHorizontalPosition.Column, 0.0, RelativeVerticalPosition.Paragraph, 0.0, width, height, WrapType.Inline);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000073B0 File Offset: 0x000055B0
		public Shape InsertImage(Stream stream, double width, double height)
		{
			return this.InsertImage(stream, RelativeHorizontalPosition.Column, 0.0, RelativeVerticalPosition.Paragraph, 0.0, width, height, WrapType.Inline);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000073DC File Offset: 0x000055DC
		public Shape InsertImage(byte[] imageBytes, double width, double height)
		{
			return this.InsertImage(imageBytes, RelativeHorizontalPosition.Column, 0.0, RelativeVerticalPosition.Paragraph, 0.0, width, height, WrapType.Inline);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00007408 File Offset: 0x00005608
		public Shape InsertImage(Image image, RelativeHorizontalPosition horzPos, double left, RelativeVerticalPosition vertPos, double top, double width, double height, WrapType wrapType)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			Shape result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				c0002a0.m000883(image, memoryStream);
				result = this.InsertImage(memoryStream, horzPos, left, vertPos, top, width, height, wrapType);
			}
			return result;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00007464 File Offset: 0x00005664
		public Shape InsertImage(string fileName, RelativeHorizontalPosition horzPos, double left, RelativeVerticalPosition vertPos, double top, double width, double height, WrapType wrapType)
		{
			c0001c3.m000651(fileName, "fileName");
			Shape result;
			using (Stream stream = c0001c4.m000676(fileName))
			{
				result = this.InsertImage(stream, horzPos, left, vertPos, top, width, height, wrapType);
			}
			return result;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000074B4 File Offset: 0x000056B4
		public Shape InsertImage(Stream stream, RelativeHorizontalPosition horzPos, double left, RelativeVerticalPosition vertPos, double top, double width, double height, WrapType wrapType)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			byte[] imageBytes = c0001c3.m000647(stream);
			return this.InsertImage(imageBytes, horzPos, left, vertPos, top, width, height, wrapType);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000074EC File Offset: 0x000056EC
		public Shape InsertImage(byte[] imageBytes, RelativeHorizontalPosition horzPos, double left, RelativeVerticalPosition vertPos, double top, double width, double height, WrapType wrapType)
		{
			if (imageBytes == null)
			{
				throw new ArgumentNullException("imageBytes");
			}
			Shape shape = new Shape(this.f0004d9, ShapeType.Image);
			shape.p00017e = this.m000be9();
			shape.ImageData.SetImage(imageBytes);
			shape.RelativeHorizontalPosition = horzPos;
			shape.Left = left;
			shape.RelativeVerticalPosition = vertPos;
			shape.Top = top;
			shape.WrapType = wrapType;
			this.InsertNode(shape);
			ImageSize imageSize = shape.ImageData.ImageSize;
			shape.m001379((width < 0.0) ? imageSize.WidthPoints : width);
			shape.m00137b((height < 0.0) ? imageSize.HeightPoints : height);
			return shape;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000075A4 File Offset: 0x000057A4
		public void InsertHtml(string html)
		{
			c00033c c00033c = new c00033c();
			c00033c.m00001a(html, this);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000075C0 File Offset: 0x000057C0
		public Cell InsertCell()
		{
			if (this.p0002d7 == null)
			{
				this.StartTable();
			}
			if (this.p0002d7.p0000b4 == enum000144.f0006ba)
			{
				this.p0002d7.m0001cf();
			}
			if (this.p0002d7.p0000b4 == enum000144.f0006bc)
			{
				this.p0002d7.m0003c3();
			}
			return this.p0002d7.m0003c2();
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000761C File Offset: 0x0000581C
		public Table StartTable()
		{
			int tableLevel = this.f0015a9.Count + 1;
			this.f0015a9.Push(new c00013c(this, tableLevel));
			return this.p0002d7.m0003c0();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00007654 File Offset: 0x00005854
		public Table EndTable()
		{
			if (this.p0002d7 == null)
			{
				throw new InvalidOperationException(string.Intern("Cannot end a table while not building a table."));
			}
			Table result = this.p0002d7.m0003c1();
			this.f0015a9.Pop();
			return result;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00007694 File Offset: 0x00005894
		public Row EndRow()
		{
			if (this.p0002d7 == null)
			{
				throw new InvalidOperationException(string.Intern("Cannot end a row while not building a table."));
			}
			return this.p0002d7.m0001d0();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000076BC File Offset: 0x000058BC
		public BookmarkStart StartBookmark(string bookmarkName)
		{
			BookmarkStart bookmarkStart = new BookmarkStart(this.f0004d9, bookmarkName, 0);
			this.InsertNode(bookmarkStart);
			return bookmarkStart;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000076E0 File Offset: 0x000058E0
		public BookmarkEnd EndBookmark(string bookmarkName)
		{
			BookmarkEnd bookmarkEnd = new BookmarkEnd(this.f0004d9, bookmarkName);
			this.InsertNode(bookmarkEnd);
			return bookmarkEnd;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00007704 File Offset: 0x00005904
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000770C File Offset: 0x0000590C
		public Document Document
		{
			get
			{
				return this.f0004d9;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value == this.f0004d9)
				{
					return;
				}
				this.f0004d9 = value;
				this.f0015a4 = null;
				this.f000adb = new c0001fe();
				this.f0015a5 = null;
				this.f000a0a = null;
				this.f0015a6 = false;
				this.f0006c2 = new c000066();
				this.f0006c2.p0006a8 = true;
				this.f0006c2.p00066d = 108;
				this.f0006c2.p00066f = 108;
				this.f000add = new c000068();
				this.f000add.p0000e9 = 1440;
				this.f000add.p000030 = c0001b8.m001086(1440);
				this.f0015a7 = null;
				this.f0015a8 = null;
				this.f0015a9 = new Stack();
				this.MoveToDocumentStart();
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600025A RID: 602 RVA: 0x000077DC File Offset: 0x000059DC
		public Font Font
		{
			get
			{
				if (this.f000a0a == null)
				{
					this.f000a0a = new Font(this, this.Document.Styles);
				}
				return this.f000a0a;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00007804 File Offset: 0x00005A04
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00007814 File Offset: 0x00005A14
		public bool Bold
		{
			get
			{
				return this.Font.Bold;
			}
			set
			{
				this.Font.Bold = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00007824 File Offset: 0x00005A24
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00007834 File Offset: 0x00005A34
		public bool Italic
		{
			get
			{
				return this.Font.Italic;
			}
			set
			{
				this.Font.Italic = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00007844 File Offset: 0x00005A44
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00007854 File Offset: 0x00005A54
		public Underline Underline
		{
			get
			{
				return this.Font.Underline;
			}
			set
			{
				this.Font.Underline = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00007864 File Offset: 0x00005A64
		public ParagraphFormat ParagraphFormat
		{
			get
			{
				return this.CurrentParagraph.ParagraphFormat;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00007874 File Offset: 0x00005A74
		public ListFormat ListFormat
		{
			get
			{
				return this.CurrentParagraph.ListFormat;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00007884 File Offset: 0x00005A84
		public PageSetup PageSetup
		{
			get
			{
				return this.CurrentSection.PageSetup;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00007894 File Offset: 0x00005A94
		public RowFormat RowFormat
		{
			get
			{
				if (this.f0015a7 == null)
				{
					this.f0015a7 = new RowFormat(this);
				}
				return this.f0015a7;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000265 RID: 613 RVA: 0x000078B0 File Offset: 0x00005AB0
		public CellFormat CellFormat
		{
			get
			{
				if (this.f0015a8 == null)
				{
					this.f0015a8 = new CellFormat(this);
				}
				return this.f0015a8;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000078CC File Offset: 0x00005ACC
		internal void m000be6(Node p0)
		{
			this.CurrentParagraph.ParentNode.InsertBefore(p0, this.CurrentParagraph);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000078E8 File Offset: 0x00005AE8
		public void PushFont()
		{
			this.p0002d8.Push(this.m000be9());
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000078FC File Offset: 0x00005AFC
		public void PopFont()
		{
			if (this.p0002d8.Count > 0)
			{
				this.m000bf6(this.p0002d8.Pop() as c0001fe, false);
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00007924 File Offset: 0x00005B24
		internal FieldStart m000be7(string p0, bool p1, string p2)
		{
			FieldStart result = this.m000bef(FieldType.FieldHyperlink);
			c0004d5 c0004d = new c0004d5();
			c0004d.p000138 = p2;
			if (p1)
			{
				c0004d.p00037f = p0;
			}
			else
			{
				c0004d.p00037e = c0001c4.m000669(p0);
				c0004d.p00037f = c0001c4.m00066a(p0);
			}
			this.m000bf0(FieldType.FieldHyperlink, c0004d.ToString());
			this.m000bf2(FieldType.FieldHyperlink);
			return result;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00007984 File Offset: 0x00005B84
		internal FieldStart m000be7(string p0, string p1)
		{
			bool flag = c0001c4.m000675(p0);
			string p2 = flag ? c0001c4.m00066a(p0) : p0;
			return this.m000be7(p2, flag, p1);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000079B0 File Offset: 0x00005BB0
		internal FieldEnd m000be8()
		{
			return this.m000bf1(FieldType.FieldHyperlink, true);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x000079BC File Offset: 0x00005BBC
		internal c0001fe m000be9()
		{
			return (c0001fe)this.f000adb.Clone();
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000079D0 File Offset: 0x00005BD0
		internal c00028a m000bea()
		{
			return (c00028a)this.CurrentParagraph.p00017d.Clone();
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000079E8 File Offset: 0x00005BE8
		internal c000066 m000beb()
		{
			return (c000066)this.f0006c2.Clone();
		}

		// Token: 0x0600026F RID: 623 RVA: 0x000079FC File Offset: 0x00005BFC
		internal c000068 m000bec()
		{
			return (c000068)this.f000add.Clone();
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00007A10 File Offset: 0x00005C10
		public bool IsAtStartOfParagraph
		{
			get
			{
				Node node = this.CurrentParagraph.FirstChild;
				while (node != null && node != this.f0015a4)
				{
					if (node.NodeType != NodeType.BookmarkStart && node.NodeType != NodeType.BookmarkEnd)
					{
						return false;
					}
					node = node.NextSibling;
				}
				return true;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00007A58 File Offset: 0x00005C58
		public bool IsAtEndOfParagraph
		{
			get
			{
				return this.f0015a4.NodeType == NodeType.Paragraph;
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00007A68 File Offset: 0x00005C68
		private void m0000cc(string p0, bool p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("text");
			}
			string text = c00007f.m00013c(p0);
			int i = 0;
			while (i <= text.Length)
			{
				int num = text.IndexOf('\r', i);
				if (num != -1)
				{
					int num2 = num - i;
					if (num2 > 0)
					{
						this.m000bed(text.Substring(i, num2));
					}
					this.InsertParagraph();
					i = num + 1;
				}
				else
				{
					int num3 = text.Length - i;
					if (num3 > 0)
					{
						this.m000bed(text.Substring(i, num3));
					}
					if (p1)
					{
						this.InsertParagraph();
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00007AF4 File Offset: 0x00005CF4
		private Run m000bed(string p0)
		{
			Run run = new Run(this.f0004d9, p0, this.m000be9());
			this.InsertNode(run);
			return run;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00007B1C File Offset: 0x00005D1C
		public void InsertNode(Node node)
		{
			if (this.p0002d7 != null && this.p0002d7.p0000b4 == enum000144.f0006ba)
			{
				this.EndTable();
			}
			if (this.IsAtEndOfParagraph)
			{
				this.CurrentParagraph.AppendChild(node);
				return;
			}
			this.f0015a4.ParentNode.InsertBefore(node, this.f0015a4);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00007B74 File Offset: 0x00005D74
		private void m000bee(SectionStart p0)
		{
			this.m000bf4();
			this.InsertParagraph();
			c0001e0 sectPr = (c0001e0)this.CurrentSection.p0000ae.Clone();
			Section section = new Section(this.f0004d9, sectPr);
			section.PageSetup.SectionStart = p0;
			section.AppendChild(new Body(this.f0004d9));
			this.f0004d9.InsertAfter(section, this.CurrentSection);
			section.Body.m000b8a(this.CurrentParagraph, null, section.Body.LastChild);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00007C00 File Offset: 0x00005E00
		private FieldStart m000bef(FieldType p0)
		{
			FieldStart fieldStart = new FieldStart(this.f0004d9, this.m000be9(), p0);
			this.InsertNode(fieldStart);
			return fieldStart;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00007C28 File Offset: 0x00005E28
		private Run m000bf0(FieldType p0, string p1)
		{
			return this.m000bed(p1);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00007C40 File Offset: 0x00005E40
		private FieldEnd m000bf1(FieldType p0, bool p1)
		{
			FieldEnd fieldEnd = new FieldEnd(this.f0004d9, this.m000be9(), p0, p1);
			this.InsertNode(fieldEnd);
			return fieldEnd;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00007C6C File Offset: 0x00005E6C
		private FieldSeparator m000bf2(FieldType p0)
		{
			FieldSeparator fieldSeparator = new FieldSeparator(this.f0004d9, this.m000be9(), p0, null);
			this.InsertNode(fieldSeparator);
			return fieldSeparator;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00007C98 File Offset: 0x00005E98
		private FormField m000bf3(Node p0)
		{
			FormField formField = new FormField(this.f0004d9, new c0004d2(), this.m000be9());
			this.CurrentParagraph.InsertBefore(formField, p0);
			return formField;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00007CCC File Offset: 0x00005ECC
		private void m000bf4()
		{
			if (this.CurrentParagraph.ParentStory.StoryType != StoryType.MainText)
			{
				throw new InvalidOperationException(string.Intern("Cannot insert the requested break outside of the main story."));
			}
			if (this.p0002d7 != null)
			{
				throw new InvalidOperationException(string.Intern("Cannot insert the requested break inside a table."));
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00007D18 File Offset: 0x00005F18
		private Row m000bf5(int p0, int p1)
		{
			NodeCollection childNodes = this.CurrentStory.GetChildNodes(NodeType.Table, true, false);
			Table table = (Table)childNodes[p0];
			if (table == null)
			{
				throw new ArgumentOutOfRangeException("tableIndex");
			}
			Row row = (Row)table.GetChild(NodeType.Row, p1, false);
			if (row == null)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			return row;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00007D70 File Offset: 0x00005F70
		private void m000bf6(c0001fe p0, bool p1)
		{
			this.f000adb = (p1 ? ((c0001fe)p0.Clone()) : p0);
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00007D8C File Offset: 0x00005F8C
		public Node CurrentNode
		{
			get
			{
				if (!this.IsAtEndOfParagraph)
				{
					return this.f0015a4;
				}
				return null;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00007DA0 File Offset: 0x00005FA0
		public Paragraph CurrentParagraph
		{
			get
			{
				if (this.IsAtEndOfParagraph)
				{
					return (Paragraph)this.f0015a4;
				}
				return (Paragraph)this.f0015a4.GetAncestor(NodeType.Paragraph);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00007DC8 File Offset: 0x00005FC8
		public Story CurrentStory
		{
			get
			{
				return this.CurrentParagraph.ParentStory;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00007DD8 File Offset: 0x00005FD8
		public Section CurrentSection
		{
			get
			{
				return (Section)this.CurrentStory.ParentNode;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00007DEC File Offset: 0x00005FEC
		private c00013c p0002d7
		{
			get
			{
				if (this.f0015a9.Count <= 0)
				{
					return null;
				}
				return this.f0015a9.Peek() as c00013c;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00007E10 File Offset: 0x00006010
		private Stack p0002d8
		{
			get
			{
				if (this.f0015a5 == null)
				{
					this.f0015a5 = new Stack();
				}
				return this.f0015a5;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00007E2C File Offset: 0x0000602C
		object i0001ff.m0006cd(int p0)
		{
			return this.f000adb.m0006ed(p0);
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00007E3C File Offset: 0x0000603C
		int i0001ff.p0002d9
		{
			get
			{
				return this.f000adb.p000006;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00007E4C File Offset: 0x0000604C
		void i0001ff.m0006ce(int p0, out int p1, out object p2)
		{
			p1 = this.f000adb.m00006c(p0);
			p2 = this.f000adb.m00006b(p0);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00007E6C File Offset: 0x0000606C
		object i0001ff.m0006cf(int p0)
		{
			object obj = this.Font.Style.m000c63(p0, false);
			if (obj != null)
			{
				return obj;
			}
			return this.ParagraphFormat.Style.m000c63(p0, true);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00007EA4 File Offset: 0x000060A4
		void i0001ff.m0006d0(int p0, object p1)
		{
			this.f000adb.SetAttr(p0, p1);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00007EB4 File Offset: 0x000060B4
		void i0001ff.m0006d1()
		{
			this.f000adb.ClearAttrs();
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00007EC4 File Offset: 0x000060C4
		object i00019f.m0005a7(int p0)
		{
			return this.f0006c2.m0006ed(p0);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00007ED4 File Offset: 0x000060D4
		object i00019f.m0005a8(int p0)
		{
			return this.f0006c2.m0006ee(p0);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00007EE4 File Offset: 0x000060E4
		void i00019f.m0005a9(int p0, object p1)
		{
			this.f0006c2.SetAttr(p0, p1);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00007EF4 File Offset: 0x000060F4
		void i00019f.m0005aa()
		{
			this.f0006c2.ClearAttrs();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00007F04 File Offset: 0x00006104
		object i0001ab.m0005b5(int p0)
		{
			return this.f000add.m0006ed(p0);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00007F14 File Offset: 0x00006114
		object i0001ab.m0005b6(int p0)
		{
			return this.f000add.m0006ee(p0);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00007F24 File Offset: 0x00006124
		void i0001ab.m0005b7(int p0, object p1)
		{
			this.f000add.SetAttr(p0, p1);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00007F34 File Offset: 0x00006134
		void i0001ab.m0005b8()
		{
			this.f000add.ClearAttrs();
		}

		// Token: 0x04000124 RID: 292
		private Document f0004d9;

		// Token: 0x04000125 RID: 293
		private Node f0015a4;

		// Token: 0x04000126 RID: 294
		private c0001fe f000adb;

		// Token: 0x04000127 RID: 295
		private Font f000a0a;

		// Token: 0x04000128 RID: 296
		private Stack f0015a5;

		// Token: 0x04000129 RID: 297
		private bool f0015a6;

		// Token: 0x0400012A RID: 298
		private c000066 f0006c2;

		// Token: 0x0400012B RID: 299
		private c000068 f000add;

		// Token: 0x0400012C RID: 300
		private RowFormat f0015a7;

		// Token: 0x0400012D RID: 301
		private CellFormat f0015a8;

		// Token: 0x0400012E RID: 302
		private Stack f0015a9;
	}
}
