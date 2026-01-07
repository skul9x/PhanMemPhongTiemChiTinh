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

namespace Aspose.Words.NS007
{
	// Token: 0x020000D6 RID: 214
	internal class c00003d : i0001ae
	{
		// Token: 0x060008E3 RID: 2275 RVA: 0x00022E48 File Offset: 0x00021048
		internal c00003d(Document doc)
		{
			this.f0004d9 = doc;
			this.f001e11 = doc;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00022E6C File Offset: 0x0002106C
		void i0001ae.m0005b9()
		{
			c00023a.m000770(this.f0004d9.Styles);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00022E80 File Offset: 0x00021080
		void i0001ae.m0005ba(bool p0)
		{
			this.f0004d9.p000075 = p0;
			this.m00125d();
			c00007f.m000146(this.f0004d9);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00022EA0 File Offset: 0x000210A0
		private void m00125d()
		{
			Paragraph lastParagraph = this.f0004d9.LastSection.Body.LastParagraph;
			if (lastParagraph == null)
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			for (;;)
			{
				Shape shape = lastParagraph.LastChild as Shape;
				if (shape == null || !shape.IsInline || !shape.p000142.Hidden)
				{
					break;
				}
				shape.Remove();
				arrayList.Insert(0, shape);
			}
			foreach (object obj in arrayList)
			{
				Shape p = (Shape)obj;
				this.f0004d9.Lists.m000c24(p);
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00022F58 File Offset: 0x00021158
		void i0001ae.m0005bb(c0001e0 p0)
		{
			this.m000abb(new Section(this.f0004d9, p0));
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00022F6C File Offset: 0x0002116C
		void i0001ae.m0005bc()
		{
			if (this.f001e11.NodeType != NodeType.Section)
			{
				throw new InvalidOperationException(string.Intern("End of section is out of sync."));
			}
			this.m000abd();
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00022F94 File Offset: 0x00021194
		void i0001ae.m0005bd()
		{
			this.m000abb(new Body(this.f0004d9));
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00022FA8 File Offset: 0x000211A8
		void i0001ae.m0005be()
		{
			this.m00125e(NodeType.Body);
			this.m000abd();
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00022FB8 File Offset: 0x000211B8
		void i0001ae.m0005bf(HeaderFooterType p0)
		{
			this.m000abb(new HeaderFooter(this.f0004d9, p0));
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00022FCC File Offset: 0x000211CC
		void i0001ae.m0005c0()
		{
			this.m00125e(NodeType.HeaderFooter);
			this.m000abd();
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00022FDC File Offset: 0x000211DC
		private void m00125e(NodeType p0)
		{
			if (this.f001e11.NodeType == p0)
			{
				if (p0 != NodeType.HeaderFooter && p0 != NodeType.Shape)
				{
					return;
				}
				c00003d.m00125f(this.f001e11);
				return;
			}
			else
			{
				if (this.f001e11.NodeType == NodeType.Cell)
				{
					this.m000abd();
					this.m000abd();
					Table table = (Table)this.f001e11;
					this.m000abd();
					table.Remove();
					return;
				}
				if (this.f001e11.NodeType == NodeType.Row)
				{
					Row row = (Row)this.f001e11;
					this.m000abd();
					row.Remove();
					this.m000abd();
					return;
				}
				if (this.f001e11.NodeType == NodeType.Table)
				{
					this.m000abd();
					return;
				}
				throw new InvalidOperationException(string.Intern("End of story is out of sync."));
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00023098 File Offset: 0x00021298
		void i0001ae.m0005c1(enum0000ad p0)
		{
			if (this.f001e11 != this.f0004d9)
			{
				throw new InvalidOperationException("Footnote separators are expected to be processed at the document level.");
			}
			c0000af p = new c0000af(this.f0004d9, p0);
			this.f0004d9.p00061c.set_p000013(p0, p);
			this.f001e11 = p;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x000230E4 File Offset: 0x000212E4
		void i0001ae.m0005c2()
		{
			c00003d.m00125f(this.f001e11);
			this.f001e11 = this.f0004d9;
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00023100 File Offset: 0x00021300
		private static void m00125f(CompositeNode p0)
		{
			Paragraph paragraph = p0.LastChild as Paragraph;
			if (paragraph != null && !paragraph.HasChildNodes)
			{
				paragraph.Remove();
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0002312C File Offset: 0x0002132C
		void i0001ae.m0005c3()
		{
			this.m000abb(new Paragraph(this.f0004d9));
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00023140 File Offset: 0x00021340
		void i0001ae.m0005c4(c00028a p0, c0001fe p1)
		{
			while (this.f001e11.NodeType == NodeType.SmartTag)
			{
				this.m0005db();
			}
			if (this.f001e11.NodeType != NodeType.Paragraph)
			{
				throw new InvalidOperationException(string.Intern("End of paragraph is out of sync."));
			}
			Paragraph paragraph = (Paragraph)this.f001e11;
			paragraph.p00017d = p0;
			paragraph.p000642 = p1;
			c00023a.m000770(paragraph);
			this.m000abd();
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000231AC File Offset: 0x000213AC
		void i0001ae.m0005c5(string p0, c0001fe p1)
		{
			this.f001e11.m001367(new Run(this.f0004d9, p0, p1));
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000231C8 File Offset: 0x000213C8
		void i0001ae.m0005c6(char p0, c0001fe p1)
		{
			this.f001e11.m001367(new SpecialChar(this.f0004d9, p0, p1));
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x000231E4 File Offset: 0x000213E4
		void i0001ae.m0005c7(c0004d2 p0, c0001fe p1)
		{
			this.f001e11.m001367(new FormField(this.f0004d9, p0, p1));
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00023200 File Offset: 0x00021400
		void i0001ae.m0005c8(c0001fe p0, FieldType p1)
		{
			FieldStart fieldStart = new FieldStart(this.f0004d9, p0, p1);
			this.f001e11.m001367(fieldStart);
			this.f0013e9.Push(fieldStart);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00023234 File Offset: 0x00021434
		void i0001ae.m0005c9(c0001fe p0, c0001f0 p1)
		{
			FieldSeparator fieldSeparator = new FieldSeparator(this.f0004d9, p0, FieldType.FieldNone, p1);
			this.f001e11.m001367(fieldSeparator);
			this.f0013e9.Push(fieldSeparator);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0002326C File Offset: 0x0002146C
		void i0001ae.m0005ca(c0001fe p0)
		{
			FieldEnd p = new FieldEnd(this.f0004d9, p0, FieldType.FieldNone, false);
			this.f001e11.m001367(p);
			c0004d3 p2 = this.m000aa8(p);
			if (p2.f000cde == null)
			{
				p2.m000ca2();
				return;
			}
			FieldType fieldType = p2.f000cde.FieldType;
			switch (fieldType)
			{
			case FieldType.FieldNone:
			case FieldType.FieldRefNoKeyword:
				fieldType = Field.m000c06(p2.m000ca0());
				break;
			}
			if (p2.f001740 == null && Field.m000c08(fieldType))
			{
				p2.f001740 = new FieldSeparator(this.f0004d9, (c0001fe)p0.Clone(), fieldType, null);
				this.f001e11.InsertBefore(p2.f001740, p2.f000794);
			}
			p2.m000ca1(fieldType);
			p2.f000794.m00140f(p2.f001740 != null);
			this.m00020f(p2);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00023350 File Offset: 0x00021550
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

		// Token: 0x060008FA RID: 2298 RVA: 0x000233B0 File Offset: 0x000215B0
		private bool m000aa9(NodeType p0)
		{
			if (this.f0013e9.Count == 0)
			{
				return false;
			}
			Node node = (Node)this.f0013e9.Peek();
			return node.NodeType == p0;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000233E8 File Offset: 0x000215E8
		private void m00020f(c0004d3 p0)
		{
			FieldType fieldType = p0.f000cde.FieldType;
			if (fieldType <= FieldType.FieldIncludePicture)
			{
				switch (fieldType)
				{
				case FieldType.FieldLink:
					this.m001263(p0);
					break;
				case FieldType.FieldSymbol:
					break;
				case FieldType.FieldEmbed:
					this.m001262(p0, ShapeType.OleObject);
					return;
				default:
					if (fieldType != FieldType.FieldIncludePicture)
					{
						return;
					}
					this.m000211(p0);
					return;
				}
				return;
			}
			switch (fieldType)
			{
			case FieldType.FieldOCX:
				this.m001262(p0, ShapeType.OleControl);
				return;
			case FieldType.FieldHyperlink:
				c00003d.m001260(p0);
				return;
			default:
				if (fieldType != FieldType.FieldShape)
				{
					return;
				}
				c00003d.m001261(p0);
				return;
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00023470 File Offset: 0x00021670
		private static void m001260(c0004d3 p0)
		{
			if (p0.f001740 == null)
			{
				return;
			}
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
				c00003d.m000212(p0);
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00023504 File Offset: 0x00021704
		private static void m001261(c0004d3 p0)
		{
			c00003d.m000212(p0);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0002350C File Offset: 0x0002170C
		private void m000211(c0004d3 p0)
		{
			Shape shape = null;
			Node nextSibling = p0.f001740.NextSibling;
			NodeType nodeType = nextSibling.NodeType;
			switch (nodeType)
			{
			case NodeType.BookmarkStart:
			case NodeType.Run:
				shape = (nextSibling.NextSibling as Shape);
				p0.f000cde.ParentNode.InsertBefore(nextSibling, p0.f000cde);
				break;
			case NodeType.BookmarkEnd:
			case NodeType.Comment:
			case NodeType.Footnote:
				break;
			case NodeType.GroupShape:
				shape = (nextSibling.NextSibling as Shape);
				break;
			case NodeType.Shape:
				shape = (Shape)nextSibling;
				if (!shape.IsImage)
				{
					Shape shape2 = shape.NextSibling as Shape;
					if (shape2 != null && shape2.IsImage)
					{
						shape = shape2;
					}
					else
					{
						shape.m001378(ShapeType.Image);
					}
				}
				break;
			default:
				if (nodeType == NodeType.FieldEnd)
				{
					shape = new Shape(this.f0004d9, ShapeType.Image);
					shape.Width = 1.0;
					shape.Height = 1.0;
					shape.WrapType = WrapType.Inline;
					p0.f001740.ParentNode.InsertAfter(shape, p0.f001740);
				}
				break;
			}
			if (shape != null)
			{
				shape.WrapType = WrapType.Inline;
				if (!shape.ImageData.IsLink)
				{
					c0004de c0004de = c0004de.m000171(p0.m000c9f());
					if (!c0001c4.m000671(c0004de.p000386))
					{
						shape.ImageData.SourceFullName = c0004de.p000386;
					}
				}
			}
			c00003d.m000212(p0);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0002366C File Offset: 0x0002186C
		private void m001262(c0004d3 p0, ShapeType p1)
		{
			Shape shape = this.m000aaf(p0.f001740);
			if (shape == null)
			{
				return;
			}
			if (p0.f001740.p0002e7 != null)
			{
				shape.m001378(p1);
				shape.OleFormat.p0002e7 = p0.f001740.p0002e7;
				c0004df c0004df = c0004df.m000171(p0.m000c9f());
				shape.OleFormat.ProgId = c0004df.p00035d;
			}
			else
			{
				shape.m001378(ShapeType.Image);
			}
			c00003d.m000212(p0);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x000236E8 File Offset: 0x000218E8
		private void m001263(c0004d3 p0)
		{
			Shape shape = this.m000aaf(p0.f001740);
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
			c00003d.m000212(p0);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00023798 File Offset: 0x00021998
		private static void m000212(c0004d3 p0)
		{
			for (;;)
			{
				ShapeBase shapeBase = p0.f001740.NextSibling as ShapeBase;
				if (shapeBase == null)
				{
					break;
				}
				p0.f000cde.ParentNode.InsertBefore(shapeBase, p0.f000cde);
			}
			CompositeNode.m00136b(p0.f000cde, p0.f000cde.ParentNode, p0.f000794.NextSibling, p0.f000794.ParentNode, false);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00023808 File Offset: 0x00021A08
		private Shape m000aaf(FieldSeparator p0)
		{
			if (this.f001e13 != null)
			{
				return this.f001e13;
			}
			return p0.NextSibling as Shape;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00023824 File Offset: 0x00021A24
		void i0001ae.m0005cb(ShapeBase p0)
		{
			if (p0.p000621)
			{
				this.f0004d9.Lists.m000c24((Shape)p0);
				return;
			}
			this.f001e11.m001367(p0);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00023854 File Offset: 0x00021A54
		void i0001ae.m0005cc(Shape p0)
		{
			this.f001e12 = this.f001e11;
			this.f001e11 = p0;
			if (p0.p0001bb)
			{
				this.f001e13 = p0;
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00023878 File Offset: 0x00021A78
		void i0001ae.m0005cd(Shape p0)
		{
			this.m00125e(NodeType.Shape);
			this.f001e11 = this.f001e12;
			this.f001e12 = null;
			if (this.f001e13 != null)
			{
				this.f001e13.RemoveAllChildren();
				if (this.f001e13.p0001bb && !c0001c3.m00064e(this.f001e13.OleFormat.ProgId))
				{
					this.f001e13.m001378(ShapeType.Image);
				}
				this.f001e13 = null;
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x000238EC File Offset: 0x00021AEC
		void i0001ae.m0005d0(FootnoteType p0, bool p1, c0001fe p2)
		{
			this.m000abb(new Footnote(this.f0004d9, p0, p1, p2));
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00023904 File Offset: 0x00021B04
		void i0001ae.m0005d1()
		{
			if (this.f001e11.NodeType != NodeType.Footnote)
			{
				throw new InvalidOperationException(string.Intern("End of footnote is out of sync."));
			}
			this.m000abd();
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00023930 File Offset: 0x00021B30
		void i0001ae.m0005d2(string p0, string p1, DateTime p2, c0001fe p3)
		{
			this.m000abb(new Comment(this.f0004d9, p3)
			{
				Initial = p0,
				Author = p1,
				DateTime = p2
			});
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00023968 File Offset: 0x00021B68
		void i0001ae.m0005d3()
		{
			this.m000abd();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00023970 File Offset: 0x00021B70
		void i0001ae.m0005ce(string p0, int p1)
		{
			if (p0 != "_PictureBullets")
			{
				this.f001e11.m001367(new BookmarkStart(this.f0004d9, p0, p1));
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00023998 File Offset: 0x00021B98
		void i0001ae.m0005cf(string p0)
		{
			if (p0 != "_PictureBullets")
			{
				this.f001e11.m001367(new BookmarkEnd(this.f0004d9, p0));
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000239C0 File Offset: 0x00021BC0
		void i0001ae.m0005d4()
		{
			this.m000abb(new Table(this.f0004d9));
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x000239D4 File Offset: 0x00021BD4
		void i0001ae.m0005d5()
		{
			if (this.f001e11.NodeType != NodeType.Table)
			{
				throw new InvalidOperationException(string.Intern("End of table is out of sync."));
			}
			Table p = (Table)this.f001e11;
			c00003d.m001264(p);
			this.m000abd();
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00023A1C File Offset: 0x00021C1C
		private static void m001264(Table p0)
		{
			Row row = null;
			Row row2 = (Row)p0.FirstChild;
			while (row2 != null)
			{
				if (row != null && !row.p0000ba.m0012fd(row2.p0000ba))
				{
					p0 = c00003d.m001265(row2);
					row = null;
					row2 = (Row)p0.FirstChild;
				}
				else
				{
					row = row2;
					row2 = (Row)row2.NextSibling;
				}
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00023A78 File Offset: 0x00021C78
		private static Table m001265(Row p0)
		{
			Table parentTable = p0.ParentTable;
			Table table = new Table(parentTable.Document);
			parentTable.ParentNode.InsertAfter(table, parentTable);
			Node nextSibling;
			for (Node node = p0; node != null; node = nextSibling)
			{
				nextSibling = node.NextSibling;
				node.Remove();
				table.m001367(node);
			}
			return table;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00023AC8 File Offset: 0x00021CC8
		void i0001ae.m0005d6()
		{
			this.m000abb(new Row(this.f0004d9, null));
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00023ADC File Offset: 0x00021CDC
		void i0001ae.m0005d7(c000066 p0)
		{
			if (this.f001e11.NodeType != NodeType.Row)
			{
				throw new InvalidOperationException(string.Intern("End of row is out of sync."));
			}
			Row row = (Row)this.f001e11;
			if (p0.p0006b1 != null)
			{
				row.p0000ba = p0;
				c00003d.m000ab7(row);
				c00003d.m000ab8(row);
				row.p0000ba.m0013f7();
				c00023a.m000773(row.p0000ba);
				this.m000abd();
				return;
			}
			this.m000abd();
			row.Remove();
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00023B5C File Offset: 0x00021D5C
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

		// Token: 0x06000913 RID: 2323 RVA: 0x00023BB8 File Offset: 0x00021DB8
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

		// Token: 0x06000914 RID: 2324 RVA: 0x00023C7C File Offset: 0x00021E7C
		void i0001ae.m0005d8()
		{
			this.m000abb(new Cell(this.f0004d9, null));
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00023C90 File Offset: 0x00021E90
		void i0001ae.m0005d9()
		{
			if (this.f001e11.NodeType != NodeType.Cell)
			{
				throw new InvalidOperationException(string.Intern("End of cell is out of sync."));
			}
			this.m000abd();
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00023CB8 File Offset: 0x00021EB8
		SmartTag i0001ae.m0005da()
		{
			SmartTag smartTag = new SmartTag(this.f0004d9);
			this.m000abb(smartTag);
			return smartTag;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00023CDC File Offset: 0x00021EDC
		public void m0005db()
		{
			if (this.f001e11.NodeType != NodeType.SmartTag)
			{
				return;
			}
			this.m000abd();
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00023CF4 File Offset: 0x00021EF4
		private void m000abb(CompositeNode p0)
		{
			this.f001e11.m001367(p0);
			this.f001e11 = p0;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00023D0C File Offset: 0x00021F0C
		private void m000abd()
		{
			this.f001e11 = this.f001e11.ParentNode;
		}

		// Token: 0x040007F2 RID: 2034
		private readonly Document f0004d9;

		// Token: 0x040007F3 RID: 2035
		private CompositeNode f001e11;

		// Token: 0x040007F4 RID: 2036
		private CompositeNode f001e12;

		// Token: 0x040007F5 RID: 2037
		private Shape f001e13;

		// Token: 0x040007F6 RID: 2038
		private readonly Stack f0013e9 = new Stack();
	}
}
