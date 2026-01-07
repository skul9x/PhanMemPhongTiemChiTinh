using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS026;
using Aspose.Words.NS055;
using Aspose.Words.NS067;
using Aspose.Words.NS069;
using Aspose.Words.Tables;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E4 RID: 740
	internal class c0002f2
	{
		// Token: 0x060019F3 RID: 6643 RVA: 0x00077C48 File Offset: 0x00075E48
		internal c0002f2(Document document, c0000ba options)
		{
			this.f000f96 = new c0002f5(document, -1);
			this.f000f9b = options;
			this.f0004fc = c0004dc.m000caa(document);
			this.f000f92 = new c000217(document);
			this.m000973(document);
			this.f000f9a = new c0002f6(document);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00077CF4 File Offset: 0x00075EF4
		internal bool m000951()
		{
			if (this.f000f97)
			{
				this.f000f97 = false;
			}
			else
			{
				this.f000f47 = this.f000139;
			}
			if (this.m000720(false))
			{
				return true;
			}
			while (NodeType.Document != this.f000f96.p00020a.NodeType || !this.f000f96.p000256)
			{
				this.m000976();
				this.m000952();
				this.m000976();
				this.m000955();
				this.m000976();
				this.m000954();
				this.m000976();
				this.m000953();
				this.m000976();
				this.m000956();
				this.m000976();
				if (this.m000957())
				{
					return true;
				}
				this.m000976();
				if (this.m00074b())
				{
					return true;
				}
				this.m000976();
				this.m00095a();
				this.m000976();
				if (this.m000959())
				{
					return true;
				}
				this.m000976();
				if (this.m00095b())
				{
					return true;
				}
				this.m000976();
				if (this.m00095c())
				{
					return true;
				}
				this.m000976();
				if (this.m00095d())
				{
					return true;
				}
				this.m000976();
				if (this.m00095e())
				{
					return true;
				}
				this.m000976();
				if (this.m00095f())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x00077E1C File Offset: 0x0007601C
		internal c00057a p000027
		{
			get
			{
				return this.f000139;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x00077E24 File Offset: 0x00076024
		internal c0005d8 p000250
		{
			get
			{
				return this.f00010c;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x00077E2C File Offset: 0x0007602C
		internal ArrayList p000251
		{
			get
			{
				return this.f000f91;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x00077E34 File Offset: 0x00076034
		internal c000589 p000252
		{
			get
			{
				return this.f000f9a.p000252;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x00077E44 File Offset: 0x00076044
		internal c000591 p000253
		{
			get
			{
				return this.f000f9a.p000253;
			}
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00077E54 File Offset: 0x00076054
		private void m000952()
		{
			if (NodeType.Document == this.f000f96.p00020a.NodeType)
			{
				this.f000f96.m00097d(false);
			}
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x00077E78 File Offset: 0x00076078
		private void m000953()
		{
			if (this.f000f96.p00020a.NodeType != NodeType.HeaderFooter)
			{
				return;
			}
			StoryType storyType = ((HeaderFooter)this.f000f96.p00020a).StoryType;
			if (this.f000f96.p000255)
			{
				if (this.f000f99)
				{
					this.f000f47 = null;
					this.f000fa2 = storyType;
					this.f000fa0 = this.f000fa1;
				}
				else
				{
					this.f000f96.m00097f();
				}
			}
			else
			{
				this.f000f47 = null;
				this.f000fa2 = StoryType.MainText;
				this.f000fa0 = null;
			}
			this.f000f96.m00097d(true);
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00077F10 File Offset: 0x00076110
		private void m000954()
		{
			if (this.f000f96.p00020a.NodeType != NodeType.Body)
			{
				return;
			}
			if (this.f000f99)
			{
				if (this.f000f96.p000255)
				{
					this.f000f96.m00097f();
					this.f000f96.m00097d(true);
					return;
				}
			}
			else
			{
				this.f000fa2 = StoryType.MainText;
				this.f000fa0 = null;
				this.f000f96.m00097d(true);
			}
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00077F7C File Offset: 0x0007617C
		private void m000955()
		{
			if (this.f000f96.p00020a.NodeType != NodeType.Section)
			{
				return;
			}
			if (this.f000f96.p000256)
			{
				if (this.f000f99)
				{
					this.m000970();
					this.f000f99 = false;
				}
				else
				{
					this.m00096e(StoryType.MainText);
					this.f000f99 = true;
					this.f000f96.m000980();
				}
			}
			this.f000f96.m00097d(true);
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00077FE8 File Offset: 0x000761E8
		private void m000956()
		{
			if (!this.f000f96.p000255)
			{
				return;
			}
			bool flag = true;
			switch (this.f000f96.p00020a.NodeType)
			{
			case NodeType.Table:
				this.f000f9d.m000152(new c000082((Table)this.f000f96.p00020a));
				break;
			case NodeType.Row:
			{
				c000082 p = this.f000f9d.p000048;
				p.m00014e((Row)this.f000f96.p00020a);
				this.f000f9c.Push(new c0002f2.c0002f3(p.p000044, p.p000046, 0));
				break;
			}
			case NodeType.Cell:
				this.f000f9c.Push(new c0002f2.c0002f3(0, 0, this.f000f9d.p000048.m000150()));
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				this.f000f96.m00097d(true);
			}
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x000780D4 File Offset: 0x000762D4
		private bool m000957()
		{
			if (!this.f000f96.p000256)
			{
				return false;
			}
			switch (this.f000f96.p00020a.NodeType)
			{
			case NodeType.Table:
				this.f000f9d.Pop();
				this.f000f96.m00097d(true);
				break;
			case NodeType.Row:
			{
				Row row = (Row)this.f000f96.p00020a;
				this.m000961(new c0005bc(row.IsLastRow ? 21595 : 21586));
				this.f000f96.m00097d(true);
				return true;
			}
			case NodeType.Cell:
				this.f000f96.m00097d(true);
				break;
			}
			return false;
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00078184 File Offset: 0x00076384
		private bool m00074b()
		{
			if (NodeType.Paragraph != this.f000f96.p00020a.NodeType)
			{
				return false;
			}
			Paragraph paragraph = (Paragraph)this.f000f96.p00020a;
			if (!this.f000f96.p000255)
			{
				if (paragraph.IsEndOfDocument)
				{
					this.m000961(this.f000fa1 = new c0005bc(21639));
				}
				else if (paragraph.IsEndOfSection)
				{
					this.m000961(this.f000fa1 = new c0005bc(21857));
				}
				else if (paragraph.IsEndOfHeaderFooter || paragraph.p00064b || paragraph.p00064c || paragraph.p00064d)
				{
					this.m000961(new c0005bc(21639));
				}
				else if (paragraph.IsEndOfCell)
				{
					this.m000961(new c0005bc(21577));
				}
				else
				{
					this.m000961(new c0005bc(21537));
				}
				this.f000f96.m00097d(true);
				return true;
			}
			if (paragraph.IsListItem && this.f000f9f == null && !c0002f2.m000977(paragraph))
			{
				this.f000f9f = new c0005e3(this.f000f96.p00020a);
				c00028a c00028a = paragraph.m000c26(true);
				this.f000f92.m000a0a(c00028a);
				this.f000f9f.p000696 = this.f000f92.p0005bc;
				this.f000f9f.p000698 = this.f000f92.p0005bd;
				ListLevel listLevel = paragraph.Document.Lists.m000c1e(c00028a.p0002f2, c00028a.p000093);
				if (listLevel.p0002f9)
				{
					this.f000f9f.p000697 = (Shape)listLevel.p0002fa.Clone(true);
					float num = (float)paragraph.p000644 * 0.97f;
					SizeF sizeInPoints = this.f000f9f.p000697.SizeInPoints;
					float num2 = num / sizeInPoints.Height;
					float num3 = sizeInPoints.Width * num2;
					this.f000f9f.p000697.Height = (double)num;
					this.f000f9f.p000697.Width = (double)num3;
				}
				int p0002f = c00028a.p0002f2;
				c0005e3 p = this.f000f93[p0002f] as c0005e3;
				this.f000f9f.p000699 = p;
				this.f000f93[p0002f] = this.f000f9f;
				this.m000961(this.f000f9f);
				return true;
			}
			this.f000f9f = null;
			this.f000f96.m00097d(true);
			return false;
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00078418 File Offset: 0x00076618
		private bool m000958(Node p0)
		{
			if (this.f000f9b.p000081)
			{
				return false;
			}
			Inline inline = p0 as Inline;
			if (inline != null)
			{
				return inline.Font.Hidden;
			}
			ShapeBase shapeBase = p0 as ShapeBase;
			if (shapeBase != null)
			{
				return shapeBase.p000142.Hidden;
			}
			return p0 is Paragraph && this.f000f9e.ContainsKey(p0);
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00078478 File Offset: 0x00076678
		private bool m000959()
		{
			switch (this.f000f96.p00020a.NodeType)
			{
			case NodeType.BookmarkStart:
			{
				BookmarkStart bookmarkStart = (BookmarkStart)this.f000f96.p00020a;
				this.f000139 = new c0005d7(bookmarkStart);
				this.m00018f();
				this.m000963(this.f000f96.p00020a);
				this.f0004fd.Add(bookmarkStart.Name, this.f000139);
				this.f000f96.m00097d(true);
				return true;
			}
			case NodeType.BookmarkEnd:
			{
				BookmarkEnd bookmarkEnd = (BookmarkEnd)this.f000f96.p00020a;
				c00057a c00057a = this.f0004fd[bookmarkEnd.Name] as c00057a;
				if (c00057a == null)
				{
					this.f000f96.m00097d(true);
					return false;
				}
				this.f000139 = new c0005d7(bookmarkEnd);
				this.f000139.p00065b = c00057a;
				c00057a.p00065b = this.f000139;
				this.m00018f();
				this.m000963(this.f000f96.p00020a);
				this.f000f96.m00097d(true);
				return true;
			}
			default:
				return false;
			}
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0007858C File Offset: 0x0007678C
		private void m00095a()
		{
			if (this.f000f96.p00020a.NodeType == NodeType.SmartTag)
			{
				this.f000f96.m00097d(false);
			}
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x000785B0 File Offset: 0x000767B0
		private bool m00095b()
		{
			if (this.f000f96.p00020a.NodeType != NodeType.FormField)
			{
				return false;
			}
			this.m00095b((FormField)this.f000f96.p00020a);
			if (this.f000139 != null)
			{
				this.m00018f();
				this.m000963(this.f000f96.p00020a);
			}
			Node p00020a = c0002f2.m00097a(this.f000f96.p00020a, new NodeType[]
			{
				NodeType.FormField,
				NodeType.FieldEnd
			});
			this.f000f96.p00020a = p00020a;
			return null != this.f000139;
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00078644 File Offset: 0x00076844
		private bool m00095c()
		{
			switch (this.f000f96.p00020a.NodeType)
			{
			case NodeType.FieldStart:
			{
				this.f000139 = new c0005d5((FieldChar)this.f000f96.p00020a);
				Field field = this.f0004fc[this.f000f96.p00020a] as Field;
				if (field != null)
				{
					c0005d5 c0005d = (c0005d5)this.f000139;
					if (field.Type == FieldType.FieldHyperlink)
					{
						c0005d.p000495 = ((c0004d1)field).p000364;
					}
					if (field.Type == FieldType.FieldPageRef)
					{
						c0005d.p00007a = this.f0004fd;
					}
					if (field.Type == FieldType.FieldPageRef || field.Type == FieldType.FieldSectionPages || field.Type == FieldType.FieldNumPages)
					{
						c0005d.p000251 = this.f000f91;
					}
				}
				this.m000961(this.f000139);
				this.m000971(this.f000139);
				this.f000f96.p00020a = this.m000960(this.f000f96.p00020a);
				if (this.f000f96.p00020a.NodeType == NodeType.FieldSeparator)
				{
					this.f000f96.m00097d(true);
				}
				else if (this.f000f96.p00020a.PreviousSibling != null && NodeType.FormField == this.f000f96.p00020a.PreviousSibling.NodeType)
				{
					this.f000f96.p00020a = this.f000f96.p00020a.PreviousSibling;
				}
				return true;
			}
			case NodeType.FieldSeparator:
				throw new InvalidOperationException(string.Intern("Field Separator nodes should be skipped when inserting into the layout."));
			case NodeType.FieldEnd:
				this.f000139 = new c0005d5((FieldChar)this.f000f96.p00020a);
				this.m000961(this.f000139);
				this.m000972(this.f000139);
				this.f000f96.m00097d(true);
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00078814 File Offset: 0x00076A14
		private void m00095b(FormField p0)
		{
			FieldType type = p0.Type;
			switch (type)
			{
			case FieldType.FieldFormTextInput:
				break;
			case FieldType.FieldFormCheckBox:
			{
				this.f000139 = new c00057d(p0.Checked ? "" : "");
				this.m00096a(p0, false);
				c000590 c = c000590.m000f67(this.f000139.p00022b);
				c.p0000a1 = "Wingdings 2";
				c.p00013c = (p0.IsCheckBoxExactSize ? c000603.m00109a((float)(p0.CheckBoxSize * 1.100000023841858)) : c000603.m00109e((float)p0.m000875(true).p00013c));
				this.f000139.p00022b = (this.f000f98 = c000590.m000f62(c, c.f001f65));
				return;
			}
			default:
				if (type == FieldType.FieldFormDropDown)
				{
					if (!c0001c3.m00064e(p0.Result))
					{
						this.f000139 = null;
						return;
					}
					this.f000139 = new c00057d(p0.Result);
					this.m00096a(p0, false);
					return;
				}
				break;
			}
			throw new InvalidOperationException(string.Intern("Unknown form field type."));
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00078920 File Offset: 0x00076B20
		private bool m00095d()
		{
			if (NodeType.Shape != this.f000f96.p00020a.NodeType && NodeType.GroupShape != this.f000f96.p00020a.NodeType)
			{
				return false;
			}
			ShapeBase shapeBase = (ShapeBase)this.f000f96.p00020a;
			if (!this.f000f96.p000256)
			{
				this.f000139 = new c0005ac(shapeBase);
				if (c0001c3.m00064e(shapeBase.HRef))
				{
					((c0005ac)this.f000139).p000364 = shapeBase.HRef;
				}
				this.m000961(this.f000139);
				if (shapeBase.HasChildNodes)
				{
					this.m00096e(StoryType.Textbox);
				}
				this.f000f96.m00097d(true);
				return true;
			}
			if (NodeType.GroupShape == shapeBase.NodeType && this.f000139.p000238 == 25604)
			{
				this.f000139 = new c0005bc(21639);
				this.m00018f();
				this.m000963(this.f000f96.p00020a);
				this.f000139.p00022b = c000590.m000f62(new c000590(this.p000252, this.p000253), this.p000253);
				this.f000139.p000662 = c00058e.m000f62(new c00058e(this.p000252));
				return true;
			}
			if (shapeBase.HasChildNodes)
			{
				this.m000970();
			}
			this.f000f96.m00097d(true);
			return false;
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00078A8C File Offset: 0x00076C8C
		private bool m00095e()
		{
			StoryType p;
			switch (this.f000f96.p00020a.NodeType)
			{
			case NodeType.Comment:
				p = StoryType.Comments;
				this.f000139 = new c0005e5(this.f000f96.p00020a);
				break;
			case NodeType.Footnote:
				p = ((Footnote)this.f000f96.p00020a).StoryType;
				this.f000139 = new c0005e6(this.f000f96.p00020a);
				break;
			default:
				return false;
			}
			if (this.f000f96.p000255)
			{
				this.m00018f();
				this.m000962(this.f000f96.p00020a, false);
				this.m00096e(p);
				this.f000f96.m00097d(true);
				return true;
			}
			this.m000970();
			this.f000f96.m00097d(true);
			return false;
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00078B58 File Offset: 0x00076D58
		private bool m00095f()
		{
			if (NodeType.Run != this.f000f96.p00020a.NodeType && NodeType.SpecialChar != this.f000f96.p00020a.NodeType)
			{
				return false;
			}
			this.f000f90 = this.f000f96.p00020a;
			this.f000f8f = this.f000f96.p000193;
			if (this.f000f96.p000193 == 0)
			{
				this.f000f95 = this.f000f96.p00020a.GetText();
			}
			bool flag = true;
			int p = this.f000f96.p000193;
			char c = this.f000f95[p];
			if (c <= ' ')
			{
				switch (c)
				{
				case '\u0002':
				case '\u0005':
					this.m000961(new c0005e7(this.f000f96.p00020a));
					goto IL_200;
				case '\u0003':
				case '\u0004':
				case '\u0006':
				case '\a':
				case '\b':
				case '\n':
					goto IL_1F6;
				case '\t':
					this.m000961(new c0005e4());
					goto IL_200;
				case '\v':
				case '\r':
					this.m000961(new c0005bc(21514));
					goto IL_200;
				case '\f':
					this.m000961(new c0005bc(21788));
					goto IL_200;
				case '\u000e':
					this.m000961(new c0005bc(21779));
					goto IL_200;
				default:
					switch (c)
					{
					case '\u001e':
					case '\u001f':
						break;
					case ' ':
						this.m000974();
						flag = false;
						goto IL_200;
					default:
						goto IL_1F6;
					}
					break;
				}
			}
			else if (c != '\u00a0')
			{
				switch (c)
				{
				case '\u2002':
				case '\u2003':
				case '\u2005':
					break;
				case '\u2004':
					goto IL_1F6;
				default:
					switch (c)
					{
					case '‌':
					case '‍':
					case '–':
					case '—':
						break;
					case '‎':
					case '‏':
						this.m000961(new c00057d(this.f000f95.Substring(p, 1)));
						goto IL_200;
					case '‐':
					case '‑':
					case '‒':
						goto IL_1F6;
					default:
						goto IL_1F6;
					}
					break;
				}
			}
			this.m000961(new c0005e8(c0002f2.m00097c(this.f000f95[p])));
			goto IL_200;
			IL_1F6:
			this.m000720(true);
			flag = false;
			IL_200:
			if (flag)
			{
				this.f000f96.m00097d(false);
			}
			return null != this.f000139;
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00078D84 File Offset: 0x00076F84
		private FieldChar m000960(Node p0)
		{
			Field field = (Field)this.f0004fc[p0];
			if (field.Separator != null)
			{
				return field.Separator;
			}
			return field.End;
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00078DB8 File Offset: 0x00076FB8
		private void m000961(c00057a p0)
		{
			this.f000139 = p0;
			this.m00018f();
			this.m000962(this.f000f96.p00020a, false);
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00078DDC File Offset: 0x00076FDC
		private void m00018f()
		{
			this.f00010c = new c0005d8(this.f000f47, this.f000fa2, this.f000fa0);
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00078DFC File Offset: 0x00076FFC
		private void m000962(Node p0, bool p1)
		{
			if (21639 == this.f000139.p000238)
			{
				this.m000964(p0);
			}
			if (this.f000139.p000238.p0001f7)
			{
				this.m000965(p0);
			}
			if (this.f000139.p000238.p0001f4)
			{
				if (21577 != this.f000139.p000238)
				{
					this.m000967(p0);
					if (this.f000139.p000238 == 21595)
					{
						this.m000966(p0);
					}
				}
				else
				{
					this.m000968(p0);
				}
			}
			if (this.f000139.p000238.p0001f8)
			{
				this.m000969(p0);
			}
			if (this.f000139 is c0005e3)
			{
				c000590 c = this.f000f9a.m000985((Paragraph)this.f000f96.p00020a);
				this.f000139.p00022b = c000590.m000f62(c, c.f001f65);
			}
			else
			{
				switch (p0.NodeType)
				{
				case NodeType.BookmarkStart:
				case NodeType.FieldEnd:
				case NodeType.FormField:
					goto IL_168;
				case NodeType.GroupShape:
				case NodeType.Shape:
					this.m00096b(p0);
					break;
				case NodeType.FieldSeparator:
					throw new InvalidOperationException(string.Intern("Field End and Separator cannot have properties."));
				}
				this.m00096a(p0, p1);
			}
			IL_168:
			this.m000963(p0);
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00078F78 File Offset: 0x00077178
		private void m000963(Node p0)
		{
			this.f000139.p00028d = c0002f2.m00097b(p0);
			if (0 < this.f000139.p00028d && (this.f000139.p000238 == 21788 || this.f000139.p000238 == 21779))
			{
				this.f000139 = null;
			}
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00078FE4 File Offset: 0x000771E4
		private void m000964(Node p0)
		{
			Paragraph paragraph = (Paragraph)p0;
			if (!paragraph.IsEndOfDocument)
			{
				return;
			}
			Document p = (Document)paragraph.ParentNode.ParentNode.ParentNode;
			this.f000139.p000664 = c00058f.m000f62(this.f000f9a.m00098c(p));
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00079034 File Offset: 0x00077234
		private void m000965(Node p0)
		{
			Paragraph paragraph = (Paragraph)p0;
			if (paragraph.ParentNode.NodeType == NodeType.Body)
			{
				this.f000139.p000663 = c0005aa.m000f62(this.f000f9a.m00098b((Section)paragraph.ParentNode.ParentNode));
			}
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00079084 File Offset: 0x00077284
		private void m000966(Node p0)
		{
			c000579 c = this.f000f9a.m00098a((Table)p0.ParentNode);
			if (this.f000f9b.p000084)
			{
				int num = this.f000f9d.p000048.p000043.Length;
				c.p00044f = new int[num];
				for (int i = 0; i < num; i++)
				{
					c.p00044f[i] = c000603.m00109c((float)this.f000f9d.p000048.p000043[i]);
				}
			}
			else
			{
				c.p00044f = new int[0];
			}
			this.f000139.p0000ba = c000579.m000f62(c);
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00079120 File Offset: 0x00077320
		private void m000967(Node p0)
		{
			c00057c c00057c = this.f000f9a.m000989((Row)p0);
			c0002f2.c0002f3 c0002f = (c0002f2.c0002f3)this.f000f9c.Pop();
			c00057c.p000045 = c0002f.f000fa3;
			c00057c.p000047 = c0002f.f000fa4;
			this.f000139.p00017f = c00057c.m000f62(c00057c);
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0007917C File Offset: 0x0007737C
		private void m000968(Node p0)
		{
			c00057b c00057b = this.f000f9a.m000988(p0);
			c00057b.p00034e = ((c0002f2.c0002f3)this.f000f9c.Pop()).f000fa5;
			this.f000139.p000180 = c00057b.m000f62(c00057b);
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x000791C8 File Offset: 0x000773C8
		private void m000969(Node p0)
		{
			this.f000139.p000662 = c00058e.m000f62(this.f000f9a.m000987(p0));
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000791E8 File Offset: 0x000773E8
		private void m00096a(Node p0, bool p1)
		{
			c0001fe c0001fe = null;
			if (p0.NodeType == NodeType.FieldStart)
			{
				Field field = this.f0004fc[p0] as Field;
				if (field != null)
				{
					c0001fe = field.m000c02().m000875(true);
				}
			}
			else
			{
				c0001fe = c0002f6.m00098f(p0);
			}
			if (c0001fe == null)
			{
				c0001fe = new c0001fe();
			}
			this.f000139.p00022b = c0002f2.m00096c(c0001fe, p1, this.f000f68, this.f000f9a);
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00079254 File Offset: 0x00077454
		private void m00096b(Node p0)
		{
			ShapeBase shapeBase = p0 as ShapeBase;
			if (shapeBase != null)
			{
				this.f000139.p00027b = c000578.m000f62(this.f000f9a.m000986(shapeBase));
			}
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00079288 File Offset: 0x00077488
		internal static c000590 m00096c(c0001fe p0, bool p1, enum0001bd p2, c0002f6 p3)
		{
			if (p0 == null)
			{
				return null;
			}
			c000589 p4 = p3.p000252;
			c000591 p5 = p3.p000253;
			c000590 c = new c000590(p4, p5);
			c000597 c2 = new c000597(p4);
			if (p0.p000218 != null)
			{
				c2.p000419 = c0002f6.m000983(p0.p000218.ForegroundPatternColor);
				c2.p000116 = c0002f6.m000983(p0.p000218.BackgroundPatternColor);
				c2.p000418 = p0.p000218.Texture;
			}
			c2 = c000597.m000f62(c2);
			c000598 c3 = new c000598(p4);
			if (p0.p0005b3 != null)
			{
				c3.p00041a = (float)p0.p0005b3.LineWidth;
				c3.p0000e7 = p0.p0005b3.LineStyle;
				c3.p0000e8 = c0002f6.m000983(p0.p0005b3.Color);
				c3.p0000d3 = (float)p0.p0005b3.DistanceFromText;
				c3.p00041b = p0.p0005b3.Shadow;
				c3.p00041c = p0.p0005b3.p0002c6;
			}
			c3 = c000598.m000f62(c3);
			FontStyle p0000ce = (p0.p00059b ? FontStyle.Italic : FontStyle.Regular) | (p0.p00059a ? FontStyle.Bold : FontStyle.Regular);
			enum00059a p00068b = p0.p00059f ? enum00059a.f00172f : ((p0.p00059e && p1) ? enum00059a.f001a84 : enum00059a.f0000e3);
			enum00059b p00068c = (p0.p0002ef == enum000061.f0000ea) ? enum00059b.f0000ea : ((p0.p0002ef == enum000061.f0000e9) ? enum00059b.f0000e9 : enum00059b.f0000e3);
			enum00059c p00068d = p0.p0005a3 ? enum00059c.f0010a0 : (p0.p0005a4 ? enum00059c.f0010a1 : ((p0.p0004e1 && p0.p00059d) ? enum00059c.f001a85 : (p0.p0004e1 ? enum00059c.f00109c : (p0.p00059d ? enum00059c.f000a3d : enum00059c.f0000e3))));
			enum00059d p00068e = p0.p00059c ? enum00059d.f001a86 : (p0.p0005ae ? enum00059d.f000c97 : enum00059d.f0000e3);
			switch (p2)
			{
			case enum0001bd.f00092d:
				c.p0000a1 = p0.p0005a8;
				break;
			case enum0001bd.f00092e:
				c.p0000a1 = p0.p0005a7;
				break;
			case enum0001bd.f00092f:
				c.p0000a1 = p0.p0005a9;
				break;
			case enum0001bd.f000930:
				c.p0000a1 = p0.p0000a1;
				break;
			default:
				throw new InvalidOperationException();
			}
			c.p00068a = p3.m000982(c.p0000a1);
			c.p00013c = c000603.m00109e((float)p0.p00013c);
			c.p0000ce = p0000ce;
			c.p0000e8 = c0002f6.m000983(p0.p0000e8);
			c.p00068b = p00068b;
			c.p00068c = p00068c;
			c.p00068d = p00068d;
			c.p00068e = p00068e;
			c.p00068f = p0.p000341;
			c.p000250 = -c000603.m00109e((float)p0.p000250);
			c.p0005a1 = p0.p0005a1;
			c.p0005b7 = c0002f6.m000983(p0.p0005b7);
			c.p000597 = c0002f6.m000983(p0.p000597);
			c.p000218 = c2;
			c.p0005b3 = c3;
			return c000590.m000f62(c, c.f001f65);
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0007955C File Offset: 0x0007775C
		private bool m00096d()
		{
			this.f000f8f = this.f000f96.p000193;
			this.f000f90 = this.f000f96.p00020a;
			bool flag = this.f000f95.Length <= this.f000f96.p000193 + 1;
			bool result = this.f000f96.m00097d(false);
			if (flag)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x000795BC File Offset: 0x000777BC
		private void m00096e(StoryType p0)
		{
			c0005d8 c0005d = new c0005d8(this.f000139, this.f000fa2, this.f000fa0);
			this.f0001e7.Push(c0005d);
			this.f000f47 = null;
			this.f000fa0 = this.f000139;
			this.f000fa2 = p0;
			this.f000f97 = (p0 != StoryType.MainText);
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x0007961C File Offset: 0x0007781C
		private c0005d8 m00096f()
		{
			return (c0005d8)this.f0001e7.Peek();
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x00079630 File Offset: 0x00077830
		private void m000970()
		{
			c0005d8 c0005d = (c0005d8)this.f0001e7.Pop();
			this.f000f47 = c0005d.f001a3b;
			this.f000fa0 = c0005d.f001aec;
			this.f000fa2 = c0005d.f001aeb;
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x00079678 File Offset: 0x00077878
		private void m000971(c00057a p0)
		{
			this.f000005.Push(p0);
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x00079688 File Offset: 0x00077888
		private void m000972(c00057a p0)
		{
			c0005d6 c0005d = (c0005d6)this.f000005.Pop();
			p0.p00065b = c0005d;
			c0005d.p00065b = p0;
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000796B4 File Offset: 0x000778B4
		private void m000973(Node p0)
		{
			this.f000f9e = c0002f2.m000978(p0);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.f000f9e)
			{
				Paragraph paragraph = (Paragraph)((DictionaryEntry)obj).Key;
				if (paragraph.IsEndOfCell || paragraph.p000639 || paragraph.p00063b || paragraph.p00064b || paragraph.p00064c || paragraph.IsEndOfHeaderFooter || paragraph.IsEndOfSection || paragraph.IsEndOfDocument || paragraph.p00064d)
				{
					arrayList.Add(paragraph);
				}
				else if (paragraph.PreviousSibling != null && paragraph.PreviousSibling.NodeType == NodeType.Table && paragraph.NextSibling != null && paragraph.NextSibling.NodeType == NodeType.Table)
				{
					arrayList.Add(paragraph);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Paragraph key = (Paragraph)obj2;
				this.f000f9e.Remove(key);
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x00079808 File Offset: 0x00077A08
		private void m000974()
		{
			Node p00020a = this.f000f96.p00020a;
			int p = this.f000f96.p000193;
			while (' ' == this.f000f95[this.f000f96.p000193] && this.m00096d())
			{
			}
			this.f000139 = new c0005a3(((this.f000f96.p00020a != p00020a) ? this.f000f95.Length : this.f000f96.p000193) - p);
			this.m00018f();
			this.m000962(p00020a, ((Run)p00020a).Font.SmallCaps);
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000798A4 File Offset: 0x00077AA4
		private bool m000720(bool p0)
		{
			if (p0)
			{
				Inline inline = (Inline)this.f000f96.p00020a;
				int p = this.f000f96.p000193;
				bool isSmallCapsLowerCase;
				this.m000975(out isSmallCapsLowerCase);
				string text = this.f000f95.Substring(p, ((this.f000f96.p00020a != inline) ? this.f000f95.Length : this.f000f96.p000193) - p);
				this.f000f94 = new c0002f4(inline, text, isSmallCapsLowerCase);
			}
			if (this.f000f94 == null)
			{
				return false;
			}
			Inline p00020a = this.f000f94.p00020a;
			bool p2 = this.f000f94.p000254;
			string spanText;
			if (!this.f000f94.m000951(out spanText, out this.f000f68))
			{
				throw new Exception();
			}
			if (this.f000f94.p00003f)
			{
				this.f000f94 = null;
			}
			this.f000139 = new c00057d(spanText);
			this.m00018f();
			this.m000962(p00020a, p2);
			return true;
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x00079990 File Offset: 0x00077B90
		private void m000975(out bool p0)
		{
			Inline inline = (Inline)this.f000f96.p00020a;
			bool smallCaps = inline.Font.SmallCaps;
			p0 = (smallCaps && char.IsLower(this.f000f95[this.f000f96.p000193]));
			while (c0002f2.m000979(this.f000f95[this.f000f96.p000193]) && (!smallCaps || p0 == char.IsLower(this.f000f95[this.f000f96.p000193])))
			{
				if (!this.m00096d())
				{
					return;
				}
			}
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x00079A28 File Offset: 0x00077C28
		private void m000976()
		{
			while (this.m000958(this.f000f96.p00020a))
			{
				if (!this.f000f96.m00097d(true))
				{
					return;
				}
			}
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x00079A50 File Offset: 0x00077C50
		private static bool m000977(Paragraph p0)
		{
			for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
			{
				NodeType nodeType = node.NodeType;
				switch (nodeType)
				{
				case NodeType.BookmarkStart:
				case NodeType.BookmarkEnd:
				case NodeType.Comment:
					break;
				case NodeType.GroupShape:
				case NodeType.Shape:
					return false;
				default:
					if (nodeType != NodeType.SmartTag)
					{
						return false;
					}
					break;
				}
			}
			return p0.IsEndOfSection && !p0.IsEndOfDocument;
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x00079AB0 File Offset: 0x00077CB0
		private static Hashtable m000978(Node p0)
		{
			Hashtable hashtable = new Hashtable();
			c0002f5 c0002f = new c0002f5(p0);
			while (c0002f.m00097d(true))
			{
				if (!c0002f.p000256)
				{
					ShapeBase shapeBase = c0002f.p00020a as ShapeBase;
					if (shapeBase != null)
					{
						if (shapeBase.ParentNode.NodeType == NodeType.Paragraph)
						{
							bool flag = (bool)hashtable[shapeBase.ParentNode];
							flag &= shapeBase.p000142.Hidden;
							hashtable[shapeBase.ParentNode] = flag;
						}
					}
					else
					{
						Inline inline = c0002f.p00020a as Inline;
						if (inline != null)
						{
							if (inline.ParentNode.NodeType == NodeType.Paragraph)
							{
								bool flag2 = (bool)hashtable[inline.ParentNode];
								flag2 &= inline.Font.Hidden;
								hashtable[inline.ParentNode] = flag2;
							}
						}
						else
						{
							Paragraph paragraph = c0002f.p00020a as Paragraph;
							if (paragraph != null)
							{
								hashtable.Add(paragraph, true);
							}
						}
					}
				}
				else
				{
					Paragraph paragraph2 = c0002f.p00020a as Paragraph;
					if (paragraph2 != null)
					{
						bool flag3 = (bool)hashtable[paragraph2];
						if (flag3 && !paragraph2.HasChildNodes)
						{
							flag3 = paragraph2.ParagraphBreakFont.Hidden;
						}
						if (!flag3)
						{
							hashtable.Remove(paragraph2);
						}
					}
				}
			}
			return hashtable;
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x00079C0C File Offset: 0x00077E0C
		private static bool m000979(char p0)
		{
			if (p0 <= ' ')
			{
				switch (p0)
				{
				case '\t':
				case '\v':
				case '\f':
				case '\r':
				case '\u000e':
					break;
				case '\n':
					return true;
				default:
					switch (p0)
					{
					case '\u001e':
					case '\u001f':
					case ' ':
						break;
					default:
						return true;
					}
					break;
				}
			}
			else if (p0 != '\u00a0')
			{
				switch (p0)
				{
				case '\u2002':
				case '\u2003':
				case '\u2005':
					break;
				case '\u2004':
					return true;
				default:
					switch (p0)
					{
					case '‌':
					case '‍':
					case '‎':
					case '‏':
					case '–':
					case '—':
						break;
					case '‐':
					case '‑':
					case '‒':
						return true;
					default:
						return true;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x00079CB4 File Offset: 0x00077EB4
		private static Node m00097a(Node p0, params NodeType[] p1)
		{
			while ((p0 = p0.NextSibling) != null && 0 > Array.IndexOf<NodeType>(p1, p0.NodeType))
			{
			}
			return p0;
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x00079CD4 File Offset: 0x00077ED4
		private static int m00097b(Node p0)
		{
			int num = 0;
			do
			{
				if (p0.NodeType == NodeType.Table)
				{
					num++;
				}
				p0 = p0.ParentNode;
			}
			while (p0 != null && p0.NodeType != NodeType.Section && p0.NodeType != NodeType.HeaderFooter && p0.NodeType != NodeType.Comment && p0.NodeType != NodeType.Footnote && p0.NodeType != NodeType.Shape && p0.NodeType != NodeType.GroupShape);
			return num;
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x00079D38 File Offset: 0x00077F38
		private static c00058a m00097c(char p0)
		{
			if (p0 <= '\u00a0')
			{
				switch (p0)
				{
				case '\u001e':
					return 9238;
				case '\u001f':
					return 11799;
				default:
					if (p0 == '\u00a0')
					{
						return 9747;
					}
					break;
				}
			}
			else
			{
				switch (p0)
				{
				case '\u2002':
					return 10769;
				case '\u2003':
					return 10768;
				case '\u2004':
					break;
				case '\u2005':
					return 10770;
				default:
					switch (p0)
					{
					case '‌':
						return 9752;
					case '‍':
						return 9753;
					default:
						switch (p0)
						{
						case '–':
							return 11285;
						case '—':
							return 11284;
						}
						break;
					}
					break;
				}
			}
			throw new ArgumentException("Unrecognized character");
		}

		// Token: 0x040017DA RID: 6106
		private int f000f8f;

		// Token: 0x040017DB RID: 6107
		private Node f000f90;

		// Token: 0x040017DC RID: 6108
		private readonly ArrayList f000f91 = new ArrayList();

		// Token: 0x040017DD RID: 6109
		private readonly c000217 f000f92;

		// Token: 0x040017DE RID: 6110
		private readonly Hashtable f000f93 = new Hashtable();

		// Token: 0x040017DF RID: 6111
		private readonly Stack f000005 = new Stack();

		// Token: 0x040017E0 RID: 6112
		private readonly Stack f0001e7 = new Stack();

		// Token: 0x040017E1 RID: 6113
		private c0002f4 f000f94;

		// Token: 0x040017E2 RID: 6114
		private string f000f95;

		// Token: 0x040017E3 RID: 6115
		private c0002f5 f000f96;

		// Token: 0x040017E4 RID: 6116
		private bool f000f97;

		// Token: 0x040017E5 RID: 6117
		private c000590 f000f98;

		// Token: 0x040017E6 RID: 6118
		private bool f000f99;

		// Token: 0x040017E7 RID: 6119
		private enum0001bd f000f68;

		// Token: 0x040017E8 RID: 6120
		private readonly c0002f6 f000f9a;

		// Token: 0x040017E9 RID: 6121
		private readonly Hashtable f0004fc;

		// Token: 0x040017EA RID: 6122
		private readonly c0000ba f000f9b;

		// Token: 0x040017EB RID: 6123
		private readonly Stack f000f9c = new Stack();

		// Token: 0x040017EC RID: 6124
		private readonly c000084 f000f9d = new c000084();

		// Token: 0x040017ED RID: 6125
		private readonly Hashtable f0004fd = new Hashtable();

		// Token: 0x040017EE RID: 6126
		private Hashtable f000f9e = new Hashtable();

		// Token: 0x040017EF RID: 6127
		private c0005e3 f000f9f;

		// Token: 0x040017F0 RID: 6128
		private c00057a f000139;

		// Token: 0x040017F1 RID: 6129
		private c00057a f000f47;

		// Token: 0x040017F2 RID: 6130
		private c00057a f000fa0;

		// Token: 0x040017F3 RID: 6131
		private c00057a f000fa1;

		// Token: 0x040017F4 RID: 6132
		private c0005d8 f00010c;

		// Token: 0x040017F5 RID: 6133
		private StoryType f000fa2;

		// Token: 0x020002E5 RID: 741
		private struct c0002f3
		{
			// Token: 0x06001A29 RID: 6697 RVA: 0x00079E30 File Offset: 0x00078030
			internal c0002f3(int rowBefore, int rowAfter, int cellColumnsCount)
			{
				this.f000fa3 = rowBefore;
				this.f000fa4 = rowAfter;
				this.f000fa5 = cellColumnsCount;
			}

			// Token: 0x040017F6 RID: 6134
			internal readonly int f000fa3;

			// Token: 0x040017F7 RID: 6135
			internal readonly int f000fa4;

			// Token: 0x040017F8 RID: 6136
			internal readonly int f000fa5;
		}
	}
}
