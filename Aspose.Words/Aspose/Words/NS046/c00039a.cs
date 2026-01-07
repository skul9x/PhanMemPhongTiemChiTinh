using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Markup;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS016;
using Aspose.Words.NS019;
using Aspose.Words.NS055;
using Aspose.Words.Tables;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F2 RID: 1010
	internal class c00039a
	{
		// Token: 0x060023FB RID: 9211 RVA: 0x000C33BC File Offset: 0x000C15BC
		internal c00039a(c000395 context)
		{
			this.f000129 = context;
			this.m000abc(this.p00001f);
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x000C33FC File Offset: 0x000C15FC
		internal void m0005b9()
		{
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x000C3400 File Offset: 0x000C1600
		internal void m0005ba()
		{
			if (this.p000288.NodeType == NodeType.Paragraph)
			{
				this.p00001f.p000075 = true;
			}
			this.m0005bc(true);
			c00007f.m000146(this.f000129.p00001f);
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x000C3434 File Offset: 0x000C1634
		internal void m0005bb()
		{
			if (this.p000288.NodeType == NodeType.Document)
			{
				this.m000abb(new Section(this.p00001f, (c0001e0)this.p000261.p0000ae.Clone()));
			}
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x000C346C File Offset: 0x000C166C
		internal void m0005bc(bool p0)
		{
			if (this.p000288.NodeType == NodeType.Document)
			{
				return;
			}
			this.f0013ea = p0;
			this.m0005be();
			if (this.p000288.NodeType == NodeType.Section)
			{
				this.m000abd();
			}
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x000C34A0 File Offset: 0x000C16A0
		internal void m0005bd()
		{
			this.f0013ea = false;
			this.m0005bb();
			if (this.p000288.NodeType == NodeType.Section)
			{
				this.m000abb(new Body(this.p00001f));
			}
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x000C34D0 File Offset: 0x000C16D0
		internal void m0005be()
		{
			if (this.f000129.p00028b || this.p000288.NodeType == NodeType.Table)
			{
				this.m000ab3();
			}
			else
			{
				this.m0005c4();
			}
			if (this.p000288.NodeType == NodeType.Body)
			{
				this.m000abd();
			}
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x000C3510 File Offset: 0x000C1710
		internal void m0005bf(HeaderFooterType p0)
		{
			this.f0013ea = false;
			if (this.p000288.NodeType == NodeType.Document)
			{
				this.m0005bb();
			}
			if (this.p000288.NodeType == NodeType.Section)
			{
				this.m000abb(new HeaderFooter(this.p00001f, p0));
				return;
			}
			this.m000abc(new HeaderFooter(this.p00001f, p0));
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x000C356C File Offset: 0x000C176C
		internal void m0005c0()
		{
			this.f0013ea = true;
			if (this.f000129.p00028b || this.p000288.NodeType == NodeType.Table)
			{
				this.m000ab3();
			}
			else
			{
				this.m0005c4();
			}
			if (this.p000288.NodeType == NodeType.HeaderFooter)
			{
				this.m000abd();
			}
			this.f0013ea = false;
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x000C35C4 File Offset: 0x000C17C4
		internal void m0005c1(enum0000ad p0)
		{
			if (this.p000288 != this.p00001f)
			{
				throw new InvalidOperationException("Footnote separators are expected to be processed at the document level.");
			}
			c0000af c0000af = new c0000af(this.p00001f, p0);
			this.p00001f.p00061c.set_p000013(p0, c0000af);
			this.m000abc(c0000af);
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x000C3610 File Offset: 0x000C1810
		internal void m0005c2()
		{
			this.m000abd();
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x000C3618 File Offset: 0x000C1818
		internal void m0005c3()
		{
			if (this.p000288.NodeType != NodeType.Paragraph && this.p000288.NodeType != NodeType.SmartTag)
			{
				if (!this.f000129.p00028b)
				{
					if (this.p000288.NodeType == NodeType.Row)
					{
						this.m000ab9();
					}
					if (this.p000288.NodeType == NodeType.Table)
					{
						this.m000ab3();
					}
				}
				if (this.f000129.p00028b)
				{
					this.m000ab2();
					this.m000ab9();
				}
				else
				{
					this.m0005bd();
				}
				this.m000abb(new Paragraph(this.p00001f));
				return;
			}
			if (this.p000289.p00028d < this.f000129.p000609)
			{
				this.m0005c4();
				this.m000ab2();
				this.m000ab9();
				this.m000abb(new Paragraph(this.p00001f));
			}
		}

		// Token: 0x06002408 RID: 9224 RVA: 0x000C36EC File Offset: 0x000C18EC
		internal void m0005c4()
		{
			if (this.p000288.NodeType == NodeType.SmartTag)
			{
				this.m0005db();
			}
			if (this.p000288.NodeType != NodeType.Paragraph && !this.f0013ea)
			{
				this.m0005c3();
			}
			if (this.p000288.NodeType == NodeType.Paragraph)
			{
				Paragraph paragraph = (Paragraph)this.p000288;
				c00023a.m000770(this.p000261.p00017d);
				paragraph.p00017d = this.p000261.m00134b();
				paragraph.p000642 = this.p000261.m00134a();
				this.m000abd();
			}
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x000C377C File Offset: 0x000C197C
		internal void m0005c5(string p0)
		{
			if (!this.m000aa7())
			{
				this.f0013ea = false;
				this.m0005c3();
				this.p000288.m001367(new Run(this.p00001f, p0, this.p000261.m001349()));
			}
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x000C37B8 File Offset: 0x000C19B8
		private bool m000aa7()
		{
			if (this.p000288.NodeType != NodeType.Row)
			{
				return false;
			}
			if (this.p000289.p00028c)
			{
				return false;
			}
			Row row = (Row)this.p000288;
			return this.p000289.p0000ba.p0006b1 != null && row.ChildNodes.Count == this.p000289.p0000ba.p0006b1.Count;
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x000C3828 File Offset: 0x000C1A28
		internal void m0005c6(char p0)
		{
			this.m0005c3();
			this.p000288.m001367(new SpecialChar(this.p00001f, p0, this.p000261.m001349()));
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x000C3854 File Offset: 0x000C1A54
		internal void m0005c7(c0004d2 p0)
		{
			this.m0005c3();
			this.p000288.m001367(new FormField(this.p00001f, p0, this.p000261.m001349()));
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x000C3880 File Offset: 0x000C1A80
		internal void m0005c8()
		{
			this.m0005c3();
			FieldStart fieldStart = new FieldStart(this.p00001f, c00039a.f0013e7, FieldType.FieldNone);
			this.p000288.m001367(fieldStart);
			this.f0013e9.Push(fieldStart);
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x000C38C0 File Offset: 0x000C1AC0
		internal void m0005c9(c0001f0 p0)
		{
			this.m0005c3();
			FieldSeparator fieldSeparator = new FieldSeparator(this.p00001f, c00039a.f0013e7, FieldType.FieldNone, p0);
			this.p000288.m001367(fieldSeparator);
			this.f0013e9.Push(fieldSeparator);
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x000C3900 File Offset: 0x000C1B00
		internal void m0005ca()
		{
			this.m0005c3();
			FieldEnd p = new FieldEnd(this.p00001f, c00039a.f0013e7, FieldType.FieldNone, false);
			this.p000288.m001367(p);
			c0004d3 p2 = this.m000aa8(p);
			p2.m000ca1(Field.m000c06(p2.m000ca0()));
			bool flag = Field.m000c08(p2.p00037b);
			if (flag && p2.f001740 == null)
			{
				p2.f001740 = new FieldSeparator(this.p00001f, c00039a.f0013e7, p2.p00037b, null);
				this.p000288.InsertBefore(p2.f001740, p2.f000794);
			}
			else if (!flag && p2.f001740 != null)
			{
				CompositeNode.m00136c(p2.f001740, p2.f000794);
				p2.f001740 = null;
			}
			p2.f000794.m00140f(p2.f001740 != null);
			Run run = (Run)p2.f000cde.m000c38(NodeType.Run);
			p2.f000cde.p00017e = (c0001fe)run.p00017e.Clone();
			p2.f000794.p00017e = (c0001fe)run.p00017e.Clone();
			if (p2.f001740 != null)
			{
				p2.f001740.p00017e = (c0001fe)run.p00017e.Clone();
			}
			FieldType p00037b = p2.p00037b;
			if (p00037b <= FieldType.FieldIncludePicture)
			{
				switch (p00037b)
				{
				case FieldType.FieldLink:
					c00039a.m000aae(p2);
					break;
				case FieldType.FieldSymbol:
					break;
				case FieldType.FieldEmbed:
					c00039a.m000aad(p2, ShapeType.OleObject);
					return;
				default:
					if (p00037b != FieldType.FieldIncludePicture)
					{
						return;
					}
					c00039a.m000aac(p2);
					return;
				}
				return;
			}
			switch (p00037b)
			{
			case FieldType.FieldOCX:
				c00039a.m000aad(p2, ShapeType.OleControl);
				return;
			case FieldType.FieldHyperlink:
				c00039a.m000aaa(p2);
				return;
			default:
				if (p00037b != FieldType.FieldShape)
				{
					return;
				}
				c00039a.m000aab(p2);
				return;
			}
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000C3AC8 File Offset: 0x000C1CC8
		private c0004d3 m000aa8(FieldEnd p0)
		{
			c0004d3 result = default(c0004d3);
			result.f000794 = p0;
			if (this.m000aa9(NodeType.FieldSeparator))
			{
				result.f001740 = (FieldSeparator)this.f0013e9.Pop();
			}
			if (this.m000aa9(NodeType.FieldStart))
			{
				result.f000cde = (FieldStart)this.f0013e9.Pop();
			}
			return result;
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x000C3B28 File Offset: 0x000C1D28
		private bool m000aa9(NodeType p0)
		{
			if (this.f0013e9.Count == 0)
			{
				return false;
			}
			Node node = (Node)this.f0013e9.Peek();
			return node.NodeType == p0;
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000C3B60 File Offset: 0x000C1D60
		private static void m000aaa(c0004d3 p0)
		{
			Node nextSibling = p0.f001740.NextSibling;
			if (nextSibling is ShapeBase && nextSibling.NextSibling == p0.f000794)
			{
				ShapeBase shapeBase = (ShapeBase)nextSibling;
				c0004d5 c0004d = c0004d5.m000171(p0.m000c9f());
				shapeBase.HRef = c0004d.p000364;
				if (c0001c3.m00064e(c0004d.p000380))
				{
					shapeBase.ScreenTip = c0004d.p000380;
				}
				if (c0001c3.m00064e(c0004d.p000138))
				{
					shapeBase.Target = c0004d.p000138;
				}
				c00039a.m000212(p0);
			}
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000C3BEC File Offset: 0x000C1DEC
		private static void m000aab(c0004d3 p0)
		{
			Node nextSibling = p0.f001740.NextSibling;
			if (nextSibling is ShapeBase)
			{
				ShapeBase shapeBase = (ShapeBase)nextSibling;
				shapeBase.WrapType = WrapType.Inline;
			}
			c00039a.m000212(p0);
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x000C3C24 File Offset: 0x000C1E24
		private static void m000aac(c0004d3 p0)
		{
			Node nextSibling = p0.f001740.NextSibling;
			NodeType nodeType = nextSibling.NodeType;
			Shape shape;
			switch (nodeType)
			{
			case NodeType.GroupShape:
				shape = (Shape)nextSibling.NextSibling;
				break;
			case NodeType.Shape:
				shape = (Shape)nextSibling;
				break;
			default:
				if (nodeType != NodeType.FieldEnd)
				{
					throw new InvalidOperationException(string.Intern("Unknown structure of an INCLUDEPICTURE field."));
				}
				shape = new Shape(p0.f001740.ParentNode.Document, ShapeType.Image);
				shape.Width = 1.0;
				shape.Height = 1.0;
				shape.WrapType = WrapType.Inline;
				p0.f001740.ParentNode.InsertAfter(shape, p0.f001740);
				break;
			}
			c0004de c0004de = c0004de.m000171(p0.m000c9f());
			shape.ImageData.SourceFullName = c0004de.p000386;
			c00039a.m000212(p0);
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x000C3D08 File Offset: 0x000C1F08
		private static void m000aad(c0004d3 p0, ShapeType p1)
		{
			Shape shape = c00039a.m000aaf(p0.f001740);
			shape.m001378(p1);
			shape.OleFormat.p0002e7 = p0.f001740.p0002e7;
			c0004df c0004df = c0004df.m000171(p0.m000c9f());
			shape.OleFormat.ProgId = c0004df.p00035d;
			c00039a.m000212(p0);
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x000C3D64 File Offset: 0x000C1F64
		private static void m000aae(c0004d3 p0)
		{
			Shape shape = c00039a.m000aaf(p0.f001740);
			if (shape == null)
			{
				return;
			}
			shape.m001378(ShapeType.OleObject);
			shape.OleFormat.p0002e7 = p0.f001740.p0002e7;
			c0004e0 c0004e = c0004e0.m000171(p0.m000c9f());
			OleFormat oleFormat = shape.OleFormat;
			oleFormat.ProgId = c0004e.p00035d;
			oleFormat.SourceFullName = c0004e.p000386;
			oleFormat.AutoUpdate = c0004e.p000389;
			oleFormat.p0002ea = c0004e.p0002ea;
			oleFormat.p0002e9 = c0004e.p0002e9;
			if (c0001c3.m00064e(c0004e.p000388))
			{
				oleFormat.SourceItem = c0004e.p000388;
			}
			c00039a.m000212(p0);
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x000C3E10 File Offset: 0x000C2010
		private static void m000212(c0004d3 p0)
		{
			Node nextSibling;
			for (Node node = p0.f000cde; node != p0.f000794.NextSibling; node = nextSibling)
			{
				nextSibling = node.NextSibling;
				switch (node.NodeType)
				{
				case NodeType.GroupShape:
				case NodeType.Shape:
					break;
				default:
					node.Remove();
					break;
				}
			}
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000C3E60 File Offset: 0x000C2060
		private static Shape m000aaf(FieldSeparator p0)
		{
			return p0.NextSibling as Shape;
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000C3E70 File Offset: 0x000C2070
		internal void m000ab0(ShapeBase p0)
		{
			if (this.p000288.NodeType != NodeType.GroupShape)
			{
				this.m0005c3();
			}
			this.m000abb(p0);
			p0.p00017e = this.p000261.m001349();
			p0.p000626 = false;
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000C3EA8 File Offset: 0x000C20A8
		internal void m000ab1(ShapeBase p0)
		{
			this.m000abd();
			if (p0.p000620)
			{
				p0.Remove();
			}
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000C3EC0 File Offset: 0x000C20C0
		internal void m0005cc()
		{
			this.f000129.m00133d(true);
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x000C3ED0 File Offset: 0x000C20D0
		internal void m0005cd()
		{
			this.f000129.m00133e();
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x000C3EE0 File Offset: 0x000C20E0
		internal void m0005d0(Footnote p0)
		{
			this.f000129.m00133d(true);
			this.m0005c3();
			this.m000abb(p0);
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x000C3EFC File Offset: 0x000C20FC
		internal void m0005d1()
		{
			this.m0005c4();
			this.m000abd();
			this.f000129.m00133e();
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000C3F18 File Offset: 0x000C2118
		internal void m0005d2(Comment p0)
		{
			this.f000129.m00133d(true);
			this.m0005c3();
			this.m000abb(p0);
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x000C3F34 File Offset: 0x000C2134
		internal void m0005d3()
		{
			this.m0005c4();
			this.m000abd();
			this.f000129.m00133e();
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x000C3F50 File Offset: 0x000C2150
		internal void m0005ce(BookmarkStart p0)
		{
			this.m0005c3();
			this.p000288.m001367(p0);
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x000C3F68 File Offset: 0x000C2168
		internal void m0005cf(BookmarkEnd p0)
		{
			if (this.m000aa7())
			{
				Row row = (Row)this.p000288;
				Cell cell = (Cell)row.LastChild;
				Paragraph paragraph = (Paragraph)cell.LastChild;
				paragraph.m001367(p0);
				return;
			}
			this.m0005c3();
			this.p000288.m001367(p0);
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x000C3FC0 File Offset: 0x000C21C0
		private void m000ab2()
		{
			while (this.p000289.p00028d < this.f000129.p000609)
			{
				this.m0005d4();
			}
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x000C3FE4 File Offset: 0x000C21E4
		private void m000ab3()
		{
			while (this.p000288.NodeType == NodeType.Table)
			{
				this.m0005d5();
			}
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x000C3FFC File Offset: 0x000C21FC
		internal void m000ab4()
		{
			while (this.p000289.p00028d > this.f000129.p000609)
			{
				this.m0005d5();
			}
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x000C4020 File Offset: 0x000C2220
		internal void m0005d4()
		{
			if (this.p000288.NodeType != NodeType.Table)
			{
				if (this.p000288.NodeType == NodeType.Row)
				{
					this.m000ab9();
				}
				else
				{
					this.m0005bd();
				}
				this.m000abb(new Table(this.p00001f));
				if (this.p000289.p00028d < this.f000129.p000609)
				{
					this.f000129.m00133d(false);
					return;
				}
			}
			else
			{
				this.m000ab9();
				this.m000abb(new Table(this.p00001f));
				if (this.p000289.p00028d < this.f000129.p000609)
				{
					this.f000129.m00133d(false);
				}
			}
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x000C40C8 File Offset: 0x000C22C8
		internal void m0005d5()
		{
			if (this.p000288.NodeType == NodeType.Cell)
			{
				this.m000abd();
			}
			this.m000ab6();
			if (this.p000288.NodeType == NodeType.Table)
			{
				this.m000abd();
				this.f000129.m00133e();
			}
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x000C4104 File Offset: 0x000C2304
		internal void m000ab5()
		{
			if (this.p000288.NodeType != NodeType.Row)
			{
				if (this.p000288.NodeType != NodeType.Table)
				{
					this.m000ab2();
				}
				this.m000abb(new Row(this.p00001f, null));
			}
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000C413C File Offset: 0x000C233C
		internal void m000ab6()
		{
			if (this.p000288.NodeType != NodeType.Row)
			{
				return;
			}
			Row row = (Row)this.p000288;
			c000066 p0000ba = this.p000289.p0000ba;
			if (p0000ba.p0006b1 != null)
			{
				c00023a.m000773(p0000ba);
				row.p0000ba = p0000ba;
				c00039a.m000ab7(row);
				c00039a.m000ab8(row);
				c000069 p0006b = row.p0000ba.p0006b1;
				row.p0000ba.m0013f7();
				this.p000289.p0000ba = (c000066)this.p000289.p0000ba.Clone();
				this.p000289.p0000ba.SetAttr(4122, p0006b);
			}
			else
			{
				row.p0000ba = new c000066();
				foreach (object obj in row)
				{
					Cell cell = (Cell)obj;
					cell.p000180 = new c000068();
				}
			}
			this.f000129.p000609 = 0;
			this.m000abd();
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000C4250 File Offset: 0x000C2450
		private static void m000ab7(Row p0)
		{
			c000069 p0006b = p0.p0000ba.p0006b1;
			Cell cell = (Cell)p0.FirstChild;
			int num = 0;
			while (cell != null && num < p0006b.Count)
			{
				cell.p000180 = p0006b.get_p000013(num);
				cell = (Cell)cell.NextSibling;
				num++;
			}
			if (cell != null)
			{
				CompositeNode.m00136c(cell, null);
			}
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000C42AC File Offset: 0x000C24AC
		private static void m000ab8(Row p0)
		{
			if (!p0.p0000ba.p000576)
			{
				return;
			}
			c00026c p = p0.p0000ba.p000577;
			c000066 c = (c000066)p.p0005ca;
			c000069 p0006b = c.p0006b1;
			if (p0006b == null)
			{
				p0.p0000ba.m0012b1(false);
				return;
			}
			int num = 0;
			for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
			{
				if (node.NodeType == NodeType.Cell)
				{
					Cell cell = (Cell)node;
					c000068 revPr = p0006b.get_p000013(num);
					c00026c p2 = new c00026c(revPr, p.p0000a8, p.p0003a1);
					cell.p000180.p000577 = p2;
					num++;
				}
			}
			if (num != p0006b.Count)
			{
				throw new InvalidOperationException(string.Intern("Number of cells does not match the number of cells properties."));
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000C4370 File Offset: 0x000C2570
		internal void m000ab9()
		{
			if (this.p000288.NodeType != NodeType.Cell)
			{
				this.m000ab5();
				this.m000abb(new Cell(this.p00001f, null));
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000C4398 File Offset: 0x000C2598
		internal void m000aba()
		{
			if (this.p000288.NodeType == NodeType.Table)
			{
				this.m000ab4();
			}
			this.m0005c4();
			if (this.p000288.NodeType == NodeType.Cell)
			{
				this.m000abd();
			}
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x000C43C8 File Offset: 0x000C25C8
		internal void m0005da(SmartTag p0)
		{
			this.m0005c3();
			this.m000abb(p0);
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000C43D8 File Offset: 0x000C25D8
		internal void m0005db()
		{
			if (this.p000288.NodeType != NodeType.SmartTag)
			{
				return;
			}
			this.m000abd();
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000C43F0 File Offset: 0x000C25F0
		private void m000abb(CompositeNode p0)
		{
			this.p000288.m001367(p0);
			this.m000abc(p0);
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000C4408 File Offset: 0x000C2608
		private void m000abc(CompositeNode p0)
		{
			this.f0013e8.Push(p0);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000C4418 File Offset: 0x000C2618
		private void m000abd()
		{
			this.f0013e8.Pop();
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x000C4428 File Offset: 0x000C2628
		internal CompositeNode p000288
		{
			get
			{
				return (CompositeNode)this.f0013e8.Peek();
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x000C443C File Offset: 0x000C263C
		private Document p00001f
		{
			get
			{
				return this.f000129.p00001f;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06002435 RID: 9269 RVA: 0x000C444C File Offset: 0x000C264C
		private c00039c p000261
		{
			get
			{
				return this.f000129.p000287.p000261;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x000C4460 File Offset: 0x000C2660
		private c00039b p000289
		{
			get
			{
				return this.f000129.p000289;
			}
		}

		// Token: 0x04001E4D RID: 7757
		private static readonly c0001fe f0013e7 = new c0001fe();

		// Token: 0x04001E4E RID: 7758
		private readonly c000395 f000129;

		// Token: 0x04001E4F RID: 7759
		private readonly Stack f0013e8 = new Stack();

		// Token: 0x04001E50 RID: 7760
		private readonly Stack f0013e9 = new Stack();

		// Token: 0x04001E51 RID: 7761
		private bool f0013ea;
	}
}
