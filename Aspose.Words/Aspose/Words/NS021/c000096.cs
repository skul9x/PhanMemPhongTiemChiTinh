using System;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Markup;
using Aspose.Words.NS001;
using Aspose.Words.NS003;
using Aspose.Words.NS004;
using Aspose.Words.NS008;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS019;
using Aspose.Words.NS041;
using Aspose.Words.Tables;

namespace Aspose.Words.NS021
{
	// Token: 0x02000292 RID: 658
	internal class c000096 : DocumentVisitor, i000218
	{
		// Token: 0x06001676 RID: 5750 RVA: 0x00061990 File Offset: 0x0005FB90
		void i000218.m0006fa(c000216 p0)
		{
			this.f001788 = p0;
			this.f0004d9 = p0.f000ade;
			this.m0001af();
			this.m001296();
			c0001f5 c0001f = this.m001295();
			c0001f.m00024e(p0.f000a71);
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x000619D0 File Offset: 0x0005FBD0
		internal void m00024e(Document p0, string p1)
		{
			using (Stream stream = File.OpenWrite(p1))
			{
				c000216 p2 = new c000216(p0, stream, p1, SaveFormat.Doc);
				((i000218)this).m0006fa(p2);
			}
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x00061A14 File Offset: 0x0005FC14
		private void m0001af()
		{
			this.f001e34 = new MemoryStream();
			this.f0004df = new BinaryWriter(this.f001e34, Encoding.Unicode);
			this.f001e35 = new MemoryStream();
			this.f001962 = new BinaryWriter(this.f001e35, Encoding.Unicode);
			this.f001e36 = new MemoryStream();
			this.f001e37 = new BinaryWriter(this.f001e36, Encoding.Unicode);
			this.f0000c3 = new c000051();
			this.f0004db = new c000050(this.f0000c3);
			this.f000b86 = new c000059(null, this.f0000c3);
			this.f001e22 = new c000056(null, this.f0000c3, false);
			this.f0004dc = new c00005a(this.f0004d9.FontInfos, this.f0000c3);
			c00007f.m000146(this.f0004d9);
			this.f001e38 = new c0000bb();
			this.f0004bd = new c0000a1();
			this.f0004c1 = new c000020();
			this.f0004c5 = new c000027(FootnoteType.Footnote);
			this.f0004c6 = new c000027(FootnoteType.Endnote);
			this.f0004c7 = new c00000a();
			this.f0004c2 = new c00001f(enum0000b5.f000044);
			this.f0004c3 = new c00001f(enum0000b5.f000045);
			this.f001794 = new c0000b7(this);
			this.f001794.p000077.p00001e = this.f0004d9.p00001e;
			this.f0004bb = new c0000b1();
			this.f0004bb.f000378 = true;
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x00061B88 File Offset: 0x0005FD88
		private c0001f5 m001295()
		{
			c0001d1 p = this.f0004d9.p000619;
			this.f0004bb.f000372 = p.f000a02;
			this.f0004bb.f000379 = p.f0009bf.ReadOnlyRecommended;
			this.f0004bb.f00037a = c0001c3.m00064e(p.f0009bf.m000c7c());
			this.f0004bb.f000375 = true;
			this.f0004bb.m000006(this.f001e34);
			this.m0007c3();
			c0001c3.m000642(this.f001e34, 512);
			this.m0012a3();
			this.m0012a2();
			this.f0004bd.m0012b2(this.f0004df);
			this.m00129f();
			this.f0004bb.f000390 = Convert.ToInt32(this.f001e34.Length);
			this.f001e34.Seek(0L, SeekOrigin.Begin);
			this.f0004bb.m000006(this.f001e34);
			c0001f5 c0001f = new c0001f5(c000096.f001e3c);
			c0001f.p00016e.Add("WordDocument", this.f001e34);
			c0001f.p00016e.Add(this.f0004bb.p000061, this.f001e35);
			if (this.f001e36.Length > 0L)
			{
				c0001f.p00016e.Add("Data", this.f001e36);
			}
			if (this.f0004d9.p000166 != null)
			{
				c0001f.p00016e.m000063("\u0001CompObj", this.f0004d9.p000166);
			}
			if (this.f0004d9.HasMacros)
			{
				c0001f.p00016e.m000063("Macros", this.f0004d9.p0006c1);
			}
			if (this.f001788.f000ae1.Count > 0)
			{
				c0001f.p00016e.m000063("ObjectPool", this.f001788.f000ae1);
			}
			c000242 c = new c000242();
			c.m000006(this.f0004d9.BuiltInDocumentProperties, this.f0004d9.CustomDocumentProperties, c0001f.p00016e);
			return c0001f;
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x00061D80 File Offset: 0x0005FF80
		private void m001296()
		{
			this.m0008b5(this.f0004d9.p00061c.get_p000013(enum0000ad.f000360));
			this.m0008b5(this.f0004d9.p00061c.get_p000013(enum0000ad.f000361));
			this.m0008b5(this.f0004d9.p00061c.get_p000013(enum0000ad.f000362));
			this.m0008b5(this.f0004d9.p00061c.get_p000013(enum0000ad.f000363));
			this.m0008b5(this.f0004d9.p00061c.get_p000013(enum0000ad.f000364));
			this.m0008b5(this.f0004d9.p00061c.get_p000013(enum0000ad.f000365));
			this.f001e38.m0001d3(enum0000b5.f000044);
			for (Node node = this.f0004d9.FirstChild; node != null; node = node.NextSibling)
			{
				this.m000daf((Section)node);
			}
			this.f001e38.m0001d4();
			bool flag = false;
			flag |= this.m0012a6(FootnoteType.Footnote);
			flag |= this.m0012a4();
			flag |= this.m0012a7();
			flag |= this.m0012a6(FootnoteType.Endnote);
			flag |= this.m0012a5(enum0000b5.f0004d7);
			flag |= this.m0012a5(enum0000b5.f0004d8);
			if (flag)
			{
				this.m001297();
			}
			this.f001e38.m000011(2048);
			int p = this.f001e38.p000087;
			this.f0004bd.m000063(p);
			this.f0004c5.m00004a(p);
			this.f0004c7.m00001f(p);
			this.f0004c6.m00004a(p);
			this.f0004c2.p000007.m000063(p);
			this.f0004c2.p000008.m000063(p);
			this.f0004c3.p000007.m000063(this.f0004c1.p000058);
			this.f0004c3.p000008.m000063(p);
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00061F34 File Offset: 0x00060134
		private void m001297()
		{
			this.f001e38.m0001d3(enum0000b5.f0004d8);
			Paragraph lastParagraph = this.f0004d9.LastSection.Body.LastParagraph;
			Paragraph paragraph = new Paragraph(this.f0004d9, lastParagraph.p00017d, lastParagraph.p000642);
			paragraph.Accept(this);
			this.f001e38.m0001d4();
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x00061F90 File Offset: 0x00060190
		private void m000daf(Section p0)
		{
			c0000a0 c0000a = new c0000a0();
			c0000a.f001e4d = this.f0004db.m000006(p0.p0000ae);
			this.f0004bd.m000063(this.f001e38.p000086, c0000a);
			p0.Body.Accept(this);
			this.m0008b5(p0.HeadersFooters[HeaderFooterType.HeaderEven]);
			this.m0008b5(p0.HeadersFooters[HeaderFooterType.HeaderPrimary]);
			this.m0008b5(p0.HeadersFooters[HeaderFooterType.FooterEven]);
			this.m0008b5(p0.HeadersFooters[HeaderFooterType.FooterPrimary]);
			this.m0008b5(p0.HeadersFooters[HeaderFooterType.HeaderFirst]);
			this.m0008b5(p0.HeadersFooters[HeaderFooterType.FooterFirst]);
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x0006204C File Offset: 0x0006024C
		private void m0008b5(CompositeNode p0)
		{
			this.f001e38.m0001d3(enum0000b5.f000045);
			this.f0004c1.m000063(this.f001e38.p000086, null);
			if (p0 != null)
			{
				for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
				{
					node.Accept(this);
				}
				if (p0.HasChildNodes)
				{
					Paragraph paragraph = new Paragraph(this.f0004d9);
					paragraph.Accept(this);
				}
			}
			this.f001e38.m0001d4();
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x000620C4 File Offset: 0x000602C4
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			c000055 c = c000096.f001e3f;
			if (this.f001e38.p00007d > 0)
			{
				c = new c000055();
				c.f0000cc = this.f001e38.p00007d;
				if (para.IsEndOfCell && this.f001e38.p00007d > 1)
				{
					c.f0000cb = true;
				}
			}
			para.p00017d.p000590 = para.ParagraphFormat.Bidi;
			c0000a3 p = this.f000b86.m000006(para.p00017d, c);
			this.f001e38.m0001df(p);
			return VisitorAction.Continue;
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x00062150 File Offset: 0x00060350
		public override VisitorAction VisitParagraphEnd(Paragraph para)
		{
			if (para.IsEndOfDocument && this.f0004d9.Lists.p0002f6 > 0)
			{
				this.m0008c4();
			}
			this.m0001d9(this.m001298(para), para.p000642, c000096.f001e3d);
			return VisitorAction.Continue;
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x0006218C File Offset: 0x0006038C
		private void m0008c4()
		{
			this.VisitBookmarkStart(new BookmarkStart(this.f0004d9, "_PictureBullets"));
			for (int i = 0; i < this.f0004d9.Lists.p0002f6; i++)
			{
				Shape shape = this.f0004d9.Lists.m000c25(i);
				shape.p000142.Hidden = true;
				shape.Accept(this);
			}
			this.VisitBookmarkEnd(new BookmarkEnd(this.f0004d9, "_PictureBullets"));
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00062208 File Offset: 0x00060408
		private string m001298(Paragraph p0)
		{
			if (p0.IsEndOfCell)
			{
				if (this.f001e38.p00007d <= 1)
				{
					return ControlChar.Cell;
				}
				return ControlChar.ParagraphBreak;
			}
			else
			{
				if (!p0.IsEndOfSection)
				{
					return ControlChar.ParagraphBreak;
				}
				if (!p0.ParentSection.p0002fd)
				{
					return ControlChar.SectionBreak;
				}
				return ControlChar.ParagraphBreak;
			}
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x00062260 File Offset: 0x00060460
		public override VisitorAction VisitRowStart(Row row)
		{
			this.f001e38.m0001cf();
			return VisitorAction.Continue;
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x00062270 File Offset: 0x00060470
		public override VisitorAction VisitRowEnd(Row row)
		{
			c0000a3 c0000a = this.m001299();
			c0000a.m0001d8(this.m00129a(row));
			this.m00129d(c0000a);
			this.f001e38.m0001d0();
			return VisitorAction.Continue;
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x000622A4 File Offset: 0x000604A4
		private c0000a3 m001299()
		{
			c000055 c = new c000055();
			c.f0000cc = this.f001e38.p00007d;
			if (this.f001e38.p00007d > 1)
			{
				c.f0000ca = true;
			}
			else
			{
				c.f0000c9 = true;
			}
			return this.f000b86.m000006(c000096.f001e40, c);
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x000622F8 File Offset: 0x000604F8
		private c000094 m00129a(Row p0)
		{
			CellCollection cells = p0.Cells;
			c000096.m00129b(cells, p0.p0000ba);
			c000096.m00129c(cells, p0.p0000ba);
			c000094 result = this.f001e22.m000006(p0.p0000ba);
			p0.p0000ba.m0013f7();
			return result;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x00062344 File Offset: 0x00060544
		private static void m00129b(CellCollection p0, c000066 p1)
		{
			c000069 c = new c000069();
			p1.SetAttr(4122, c);
			for (int i = 0; i < p0.Count; i++)
			{
				c.Add(p0[i].p000180);
			}
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00062388 File Offset: 0x00060588
		private static void m00129c(CellCollection p0, c000066 p1)
		{
			if (!p1.p000576)
			{
				return;
			}
			c00026c p2 = p1.p000577;
			c000066 c = (c000066)p2.p0005ca;
			c000069 c2 = new c000069();
			c.SetAttr(4122, c2);
			for (int i = 0; i < p0.Count; i++)
			{
				c00026c p3 = p0[i].p000180.p000577;
				c2.Add(p3.p0005ca);
			}
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x000623F8 File Offset: 0x000605F8
		private void m00129d(c0000a3 p0)
		{
			this.f001e38.m0001df(p0);
			string p = (this.f001e38.p00007d == 1) ? ControlChar.Cell : ControlChar.ParagraphBreak;
			this.m0001d9(p, null, c000096.f001e3d);
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x0006243C File Offset: 0x0006063C
		public override VisitorAction VisitRun(Run run)
		{
			c00005c p = c000096.f001e3d;
			if (run.Text == FormField.f001fc4)
			{
				p = c000096.f001e3e;
			}
			this.m0001d9(run.Text, run.p00017e, p);
			return VisitorAction.Continue;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x0006247C File Offset: 0x0006067C
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			this.m0001d9(specialChar.GetText(), specialChar.p00017e, c000096.f001e3e);
			return VisitorAction.Continue;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00062498 File Offset: 0x00060698
		public override VisitorAction VisitFormField(FormField formField)
		{
			if (!Field.m000c05(formField.Type))
			{
				return VisitorAction.SkipThisNode;
			}
			c00005c c00005c = new c00005c();
			c00005c.f0000dc = true;
			c00005c.f0000dd = true;
			c00005c.f0000e0 = Convert.ToInt32(this.f001e36.Position);
			this.m0001d9(formField.GetText(), formField.p00017e, c00005c);
			c000231.m00075a(formField, this.f001e37);
			return VisitorAction.Continue;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x00062500 File Offset: 0x00060700
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			return this.f001794.m0001c1(shape);
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x00062510 File Offset: 0x00060710
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			return this.f001794.m0001c2(shape);
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x00062520 File Offset: 0x00060720
		public override VisitorAction VisitGroupShapeStart(GroupShape groupShape)
		{
			return this.f001794.m0001bf(groupShape);
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00062530 File Offset: 0x00060730
		public override VisitorAction VisitGroupShapeEnd(GroupShape groupShape)
		{
			return this.f001794.m0001c0(groupShape);
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00062540 File Offset: 0x00060740
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			c000027 c = this.m0012b0(footnote.FootnoteType);
			c.m000049(this.f001e38.p000086, footnote.p0004a0);
			this.m0001d9(ControlChar.f00159c, footnote.p00017e, c000096.f001e3e);
			this.f001e38.m0001d3(c000027.m00004d(footnote.FootnoteType));
			c.m00004b(this.f001e38.p000086);
			return VisitorAction.Continue;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x000625B0 File Offset: 0x000607B0
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			this.f001e38.m0001d4();
			return VisitorAction.Continue;
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x000625C0 File Offset: 0x000607C0
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			this.f0004c7.m00001e(this.f001e38.p000086, comment.Initial, comment.Author, comment.DateTime);
			this.m0001d9(ControlChar.f00159d, comment.p00017e, c000096.f001e3e);
			this.f001e38.m0001d3(enum0000b5.f00008f);
			this.f0004c7.m000020(this.f001e38.p000086);
			return VisitorAction.Continue;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00062630 File Offset: 0x00060830
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			this.f001e38.m0001d4();
			return VisitorAction.Continue;
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x00062640 File Offset: 0x00060840
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			this.m0012a8(fieldStart.FieldType, fieldStart.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00062658 File Offset: 0x00060858
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			if (fieldSeparator.p0002e7 != null)
			{
				this.m0012aa(fieldSeparator.p00017e, fieldSeparator.p0002e7.p0000a6);
			}
			else
			{
				this.m0012a9(fieldSeparator.p00017e);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00062688 File Offset: 0x00060888
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			this.m0012ac(fieldEnd.FieldType, fieldEnd.p00017e, fieldEnd.HasSeparator);
			return VisitorAction.Continue;
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x000626A4 File Offset: 0x000608A4
		public override VisitorAction VisitBookmarkStart(BookmarkStart node)
		{
			this.f001e38.m0001db(node.Name, node.p00010c);
			return VisitorAction.Continue;
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x000626C0 File Offset: 0x000608C0
		public override VisitorAction VisitBookmarkEnd(BookmarkEnd node)
		{
			this.f001e38.m0001dc(node.Name);
			return VisitorAction.Continue;
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x000626D4 File Offset: 0x000608D4
		public override VisitorAction VisitSmartTagStart(SmartTag smartTag)
		{
			if (this.m00129e())
			{
				return VisitorAction.Continue;
			}
			this.f001e38.m0001dd(smartTag);
			return VisitorAction.Continue;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x000626F0 File Offset: 0x000608F0
		public override VisitorAction VisitSmartTagEnd(SmartTag smartTag)
		{
			if (this.m00129e())
			{
				return VisitorAction.Continue;
			}
			this.f001e38.m0001de(smartTag);
			return VisitorAction.Continue;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0006270C File Offset: 0x0006090C
		private bool m00129e()
		{
			return this.p000078 == enum0000b5.f000045 && this.f001788.f000ae5;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00062724 File Offset: 0x00060924
		private void m0007c3()
		{
			this.f0004bb.f000387 = 2048;
			this.f001e34.Seek(2048L, SeekOrigin.Begin);
			this.f0004bb.f000393 = this.f001e38.get_p000013(enum0000b5.f000044).m000006(this.f0004df);
			this.f0004bb.f000394 = this.f001e38.get_p000013(enum0000b5.f0004d5).m000006(this.f0004df);
			this.f0004bb.f000395 = this.f001e38.get_p000013(enum0000b5.f000045).m000006(this.f0004df);
			this.f0004bb.f000397 = this.f001e38.get_p000013(enum0000b5.f00008f).m000006(this.f0004df);
			this.f0004bb.f000398 = this.f001e38.get_p000013(enum0000b5.f0004d6).m000006(this.f0004df);
			this.f0004bb.f000399 = this.f001e38.get_p000013(enum0000b5.f0004d7).m000006(this.f0004df);
			this.f0004bb.f00039a = this.f001e38.get_p000013(enum0000b5.f0004d8).m000006(this.f0004df);
			if (this.f0004bb.f000394 > 0 || this.f0004bb.f000395 > 0 || this.f0004bb.f000397 > 0 || this.f0004bb.f000398 > 0 || this.f0004bb.f000399 > 0 || this.f0004bb.f00039a > 0)
			{
				this.f0004bb.f00039a--;
			}
			this.f0004bb.f000388 = Convert.ToInt32(this.f001e34.Position);
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000628C4 File Offset: 0x00060AC4
		private void m00129f()
		{
			this.f0004bb.f0003a9 = (this.f0004bb.f0003a7 = (int)this.f001e35.Position);
			c000246 c = new c000246(this.f0004d9.FontInfos, this.f0000c3, this.f0004d9.Styles);
			this.f0004bb.f0003aa = (this.f0004bb.f0003a8 = c.m000006(this.f001962));
			this.f0004bb.f0003b3 = (int)this.f001e35.Position;
			this.f0004bb.f0003b4 = this.f0004bd.m000006(this.f001962);
			this.f0004bb.f0003b7 = (int)this.f001e35.Position;
			this.f0004bb.f0003c3 = (int)this.f001e35.Position;
			this.f0004bb.f0003b9 = (int)this.f001e35.Position;
			this.f0004bb.f0003bb = (int)this.f001e35.Position;
			this.f0004bb.f0003bd = (int)this.f001e35.Position;
			this.f0004bb.f0003be = this.f0004c1.m000006(this.f001962);
			this.f0004bb.f0003bf = (int)this.f001e35.Position;
			this.f0004bb.f0003c0 = this.f001e39.m000006(this.f001962);
			this.f0004bb.f0003c1 = (int)this.f001e35.Position;
			this.f0004bb.f0003c2 = this.f001e3a.m000006(this.f001962);
			this.f0004c5.m000006(this.f0004bb, this.f001962);
			this.f0004c6.m000006(this.f0004bb, this.f001962);
			this.f0004c7.m000006(this.f0004bb, this.f001962);
			this.f0004bb.f0003c7 = (int)this.f001e35.Position;
			this.f0004bb.f0003c8 = this.f001e38.get_p000013(enum0000b5.f000044).p000079.m000006(this.f001962);
			this.f0004bb.f0003c9 = (int)this.f001e35.Position;
			this.f0004bb.f0003ca = this.f001e38.get_p000013(enum0000b5.f000045).p000079.m000006(this.f001962);
			this.f0004bb.f0003cb = (int)this.f001e35.Position;
			this.f0004bb.f0003cc = this.f001e38.get_p000013(enum0000b5.f0004d5).p000079.m000006(this.f001962);
			this.f0004bb.f0003cd = (int)this.f001e35.Position;
			this.f0004bb.f0003ce = this.f001e38.get_p000013(enum0000b5.f00008f).p000079.m000006(this.f001962);
			this.f0004bb.f000407 = (int)this.f001e35.Position;
			this.f0004bb.f000408 = this.f001e38.get_p000013(enum0000b5.f0004d6).p000079.m000006(this.f001962);
			this.f0004bb.f000419 = (int)this.f001e35.Position;
			this.f0004bb.f00041a = this.f001e38.get_p000013(enum0000b5.f0004d7).p000079.m000006(this.f001962);
			this.f0004bb.f00041d = (int)this.f001e35.Position;
			this.f0004bb.f00041e = this.f001e38.get_p000013(enum0000b5.f0004d8).p000079.m000006(this.f001962);
			this.f0004bb.f00040b = (int)this.f001e35.Position;
			bool p = this.f0004bb.f000395 > 0;
			this.f0004bb.f00040c = this.f001794.p000077.m000006(this.f001962, this.f0004df, p);
			this.f0004c2.m000006(this.f0004bb, this.f001962);
			this.f0004c3.m000006(this.f0004bb, this.f001962);
			this.f001e38.p00007a.m000006(this.f0004bb, this.f001962, this.f001e38.p000087);
			this.f001e38.p00007b.m000006(this.f0004bb, this.f001962);
			if (this.f0004d9.p0006bf != null)
			{
				this.f0004bb.f000401 = (int)this.f001e35.Position;
				this.f001962.Write(this.f0004d9.p0006bf);
				this.f0004bb.f000402 = this.f0004d9.p0006bf.Length;
			}
			c000245 c2 = new c000245(this.f0004d9.FontInfos, this.f0000c3, this.f0004d9.Lists);
			c2.m000006(this.f0004bb, this.f001962);
			if (this.f0004d9.p0006c0 != null)
			{
				this.f0004bb.f0003d7 = (int)this.f001e35.Position;
				this.f001962.Write(this.f0004d9.p0006c0);
				this.f0004bb.f0003d8 = this.f0004d9.p0006c0.Length;
			}
			this.f0004bb.f00041f = (int)this.f001e35.Position;
			this.f0004bb.f000420 = c000229.m000006(this.f0004d9, this.f001962);
			int f = (int)this.f001e35.Position;
			this.f0004bb.f000461 = f;
			c0000b4 c0000b = new c0000b4();
			c000098 value = new c000098(0, this.f001e38.p000087, 2048, true);
			c0000b.p000074.Add(value);
			this.f0004bb.f0003e9 = (int)this.f001e35.Position;
			c0000b.m000006(this.f001962);
			this.f0004bb.f0003ea = (int)this.f001e35.Position - this.f0004bb.f0003e9;
			this.f0004bb.f000374 = false;
			this.f0004bb.f000376 = 15;
			c000226.m000006(this.f0004d9.FontInfos, this.f0004bb, this.f001962, this.f0004df);
			this.f0004bb.f0003e5 = (int)this.f001e35.Position;
			this.f0004bb.f0003e6 = c000227.m000006(this.f0004d9, this.f001962);
			this.f0004bb.f0003e7 = (int)this.f001e35.Position;
			this.f0004bb.f0003e8 = this.m0012a0();
			this.f0004bb.f00040d = (int)this.f001e35.Position;
			this.f0004bb.f00040e = this.f0000c3.m000006(this.f001962);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00062F84 File Offset: 0x00061184
		private int m0012a0()
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.Add("");
			stringCollection.Add(c000096.m0012a1(this.f0004d9.p000619.f0009ae));
			stringCollection.Add(c000096.m0012a1(this.f0004d9.BuiltInDocumentProperties.Title));
			stringCollection.Add(c000096.m0012a1(this.f0004d9.BuiltInDocumentProperties.Subject));
			stringCollection.Add(c000096.m0012a1(this.f0004d9.BuiltInDocumentProperties.Keywords));
			stringCollection.Add("");
			stringCollection.Add(c000096.m0012a1(this.f0004d9.BuiltInDocumentProperties.Author));
			stringCollection.Add(c000096.m0012a1(this.f0004d9.BuiltInDocumentProperties.LastSavedBy));
			stringCollection.Add(c000096.m0012a1(this.f0004d9.p000619.f0009b7.f000a97));
			stringCollection.Add(c000096.m0012a1(this.f0004d9.p000619.f0009b7.f000a98));
			for (int i = 0; i < 7; i++)
			{
				stringCollection.Add("");
			}
			stringCollection.Add(c000096.m0012a1(this.f0004d9.p000619.f0009bf.m000c7c()));
			return c00001c.m000006(this.f001962, stringCollection);
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000630E4 File Offset: 0x000612E4
		private static string m0012a1(string p0)
		{
			if (p0.Length <= 255)
			{
				return p0;
			}
			return "";
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000630FC File Offset: 0x000612FC
		private void m0012a2()
		{
			c00006e c00006e = new c00006e();
			foreach (object obj in this.f001e38)
			{
				c0000b9 c0000b = (c0000b9)obj;
				c0000a4 p = c0000b.p000071;
				for (int i = 0; i < p.p00005a; i++)
				{
					c0000a3 c0000a = p.get_p000013(i);
					if (c0000a3.m0012b4(c0000a))
					{
						c0000a = c0000a3.m0012b5(this.f001e36, c0000a);
					}
					c00006e.m000063(p.m00018e(i), p.m00018e(i + 1), c0000a);
				}
			}
			this.f001e3a = c00006e.m00019c(this.f001e34);
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x000631C4 File Offset: 0x000613C4
		private void m0012a3()
		{
			c0000b0 c0000b = new c0000b0();
			int p = 0;
			int num = 0;
			c00009c c00009c = null;
			foreach (object obj in this.f001e38)
			{
				c0000b9 c0000b2 = (c0000b9)obj;
				c00009a p2 = c0000b2.p000072;
				for (int i = 0; i < p2.p00005a; i++)
				{
					int num2 = p2.m00018e(i);
					int num3 = p2.m00018e(i + 1);
					c00009c c00009c2 = p2.get_p000013(i);
					if (c00009c == null)
					{
						p = num2;
						num = num3;
						c00009c = c00009c2;
					}
					else if (c00009c.Equals(c00009c2))
					{
						if (num != num2)
						{
							throw new InvalidOperationException(string.Intern("Found a gap between file runs."));
						}
						num = num3;
					}
					else
					{
						c0000b.m000063(p, num, c00009c);
						p = num2;
						num = num3;
						c00009c = c00009c2;
					}
				}
			}
			if (c00009c != null)
			{
				c0000b.m000063(p, num, c00009c);
			}
			this.f001e39 = c0000b.m00019c(this.f001e34);
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x000632DC File Offset: 0x000614DC
		private bool m0012a4()
		{
			if (this.f001e38.get_p000013(enum0000b5.f000045).p00001b > 0)
			{
				this.f001e38.m0001d3(enum0000b5.f000045);
				this.f0004c1.m000063(this.f001e38.p000086, null);
				Paragraph paragraph = new Paragraph(this.f0004d9);
				paragraph.Accept(this);
				this.f0004c1.m000063(this.f001e38.p000086 + 2);
				this.f001e38.m0001d4();
				return true;
			}
			this.f0004c1.m000064();
			return false;
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x00063368 File Offset: 0x00061568
		private bool m0012a5(enum0000b5 p0)
		{
			if (this.f001e38.get_p000013(p0).p00001b > 0)
			{
				this.f001e38.m0001d3(p0);
				c00001f c00001f = this.m0001ae(p0);
				int p = this.f001e38.p000086;
				c00001e c00001e = new c00001e();
				c00001e.f001df9 = -1;
				c00001f.p000008.m000063(p, c00001e);
				c000019 c = new c000019();
				c.f001df6 = 65535;
				c00001f.p000009.m000063(p, c);
				Paragraph paragraph = new Paragraph(this.f0004d9);
				paragraph.Accept(this);
				c00001f.p000009.m000063(p + 3);
				this.f001e38.m0001d4();
				return true;
			}
			return false;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x00063418 File Offset: 0x00061618
		private bool m0012a6(FootnoteType p0)
		{
			enum0000b5 p = c000027.m00004d(p0);
			if (this.f001e38.get_p000013(p).p00001b > 0)
			{
				this.f001e38.m0001d3(p);
				c000027 c = this.m0012b0(p0);
				c.m00004b(this.f001e38.p000086);
				Paragraph paragraph = new Paragraph(this.f0004d9);
				paragraph.Accept(this);
				c.m00004c(this.f001e38.p000086 + 2);
				this.f001e38.m0001d4();
				return true;
			}
			return false;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0006349C File Offset: 0x0006169C
		private bool m0012a7()
		{
			if (this.f001e38.get_p000013(enum0000b5.f00008f).p00001b > 0)
			{
				this.f001e38.m0001d3(enum0000b5.f00008f);
				this.f0004c7.m000020(this.f001e38.p000086);
				Paragraph paragraph = new Paragraph(this.f0004d9);
				paragraph.Accept(this);
				this.f0004c7.m000021(this.f001e38.p000086 + 2);
				this.f001e38.m0001d4();
				return true;
			}
			return false;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0006351C File Offset: 0x0006171C
		internal void m0001d9(string p0, c0001fe p1)
		{
			this.m0001d9(p0, p1, c000096.f001e3d);
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0006352C File Offset: 0x0006172C
		internal void m0001d9(string p0, c0001fe p1, c00005c p2)
		{
			if (p0 == string.Empty)
			{
				return;
			}
			int p3 = this.f001e38.p000086;
			this.f001e38.m0001d8(p0);
			int p4 = this.f001e38.p000086;
			if (p1 == null)
			{
				p1 = this.f001e3b;
			}
			c00009c p5 = this.f0004dc.m000006(p1, p2);
			this.f001e38.m0001d9(p3, p4, p5);
			this.f001e3b = p1;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0006359C File Offset: 0x0006179C
		internal void m0012a8(FieldType p0, c0001fe p1)
		{
			if (!Field.m000c04(p0))
			{
				byte b = 19;
				if (p0 == FieldType.FieldShape)
				{
					b |= 128;
				}
				c00009d p2 = new c00009d(b, (byte)p0);
				this.f001e38.m0001da(p2);
			}
			this.m0001d9(ControlChar.f00159e, p1, c000096.f001e3e);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000635E8 File Offset: 0x000617E8
		internal void m0012a9(c0001fe p0)
		{
			this.m0012ab(p0, c000096.f001e3e);
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x000635F8 File Offset: 0x000617F8
		internal void m0012aa(c0001fe p0, int p1)
		{
			c00005c c00005c = c00005c.m0000d4();
			c00005c.f0000df = true;
			c00005c.f0000de = true;
			c00005c.f0000e0 = p1;
			this.m0012ab(p0, c00005c);
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00063628 File Offset: 0x00061828
		private void m0012ab(c0001fe p0, c00005c p1)
		{
			this.f001e38.m0001da(new c00009d(20, byte.MaxValue));
			this.m0001d9(ControlChar.f00159f, p0, p1);
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00063650 File Offset: 0x00061850
		internal void m0012ac(FieldType p0, c0001fe p1, bool p2)
		{
			if (!Field.m000c04(p0))
			{
				c00009d c00009d = new c00009d(21, 0);
				c00009d.p000571 = p2;
				if (p0 == FieldType.FieldShape)
				{
					c00009d.p0002da = true;
					c00009d.p000575 = true;
					c00009d.p000574 = true;
				}
				this.f001e38.m0001da(c00009d);
			}
			this.m0001d9(ControlChar.f0015a0, p1, c000096.f001e3e);
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x000636AC File Offset: 0x000618AC
		internal void m0012ad(c000023 p0)
		{
			c00001f c00001f = this.m0001ae(this.f001e38.p000078);
			c00001f.p000007.m000063(this.f001e38.p000086, p0);
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000636E4 File Offset: 0x000618E4
		internal int m0012ae(c00001e p0)
		{
			c00001f c00001f = this.m0001ae(this.f001e38.p000078);
			return c00001f.p000008.m000063(this.f001e38.p000086, p0);
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x0006371C File Offset: 0x0006191C
		internal void m0012af(c000019 p0)
		{
			c00001f c00001f = this.m0001ae(this.f001e38.p000078);
			c00001f.p000009.m000063(this.f001e38.p000086, p0);
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00063754 File Offset: 0x00061954
		internal void m0001d3(enum0000b5 p0)
		{
			this.f001e38.m0001d3(p0);
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00063764 File Offset: 0x00061964
		internal void m0001d4()
		{
			this.f001e38.m0001d4();
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00063774 File Offset: 0x00061974
		private c00001f m0001ae(enum0000b5 p0)
		{
			switch (p0)
			{
			case enum0000b5.f000044:
			case enum0000b5.f0004d7:
				return this.f0004c2;
			case enum0000b5.f000045:
			case enum0000b5.f0004d8:
				return this.f0004c3;
			}
			throw new InvalidOperationException(string.Intern("Unexpected subdocument type."));
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x000637C8 File Offset: 0x000619C8
		private c000027 m0012b0(FootnoteType p0)
		{
			switch (p0)
			{
			case FootnoteType.Footnote:
				return this.f0004c5;
			case FootnoteType.Endnote:
				return this.f0004c6;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x00063808 File Offset: 0x00061A08
		internal c000020 p00006b
		{
			get
			{
				return this.f0004c1;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x00063810 File Offset: 0x00061A10
		internal BinaryWriter p00056d
		{
			get
			{
				return this.f001e37;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x00063818 File Offset: 0x00061A18
		internal enum0000b5 p000078
		{
			get
			{
				return this.f001e38.p000078;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060016B7 RID: 5815 RVA: 0x00063828 File Offset: 0x00061A28
		internal Document p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x040015E0 RID: 5600
		private const int f001e32 = 2048;

		// Token: 0x040015E1 RID: 5601
		private const int f001e33 = 512;

		// Token: 0x040015E2 RID: 5602
		private Document f0004d9;

		// Token: 0x040015E3 RID: 5603
		private c000216 f001788;

		// Token: 0x040015E4 RID: 5604
		private Stream f001e34;

		// Token: 0x040015E5 RID: 5605
		private BinaryWriter f0004df;

		// Token: 0x040015E6 RID: 5606
		private Stream f001e35;

		// Token: 0x040015E7 RID: 5607
		private BinaryWriter f001962;

		// Token: 0x040015E8 RID: 5608
		private Stream f001e36;

		// Token: 0x040015E9 RID: 5609
		private BinaryWriter f001e37;

		// Token: 0x040015EA RID: 5610
		private c000051 f0000c3;

		// Token: 0x040015EB RID: 5611
		private c000050 f0004db;

		// Token: 0x040015EC RID: 5612
		private c000059 f000b86;

		// Token: 0x040015ED RID: 5613
		private c000056 f001e22;

		// Token: 0x040015EE RID: 5614
		private c00005a f0004dc;

		// Token: 0x040015EF RID: 5615
		private c0000bb f001e38;

		// Token: 0x040015F0 RID: 5616
		private c0000a1 f0004bd;

		// Token: 0x040015F1 RID: 5617
		private c000020 f0004c1;

		// Token: 0x040015F2 RID: 5618
		private c000027 f0004c5;

		// Token: 0x040015F3 RID: 5619
		private c000027 f0004c6;

		// Token: 0x040015F4 RID: 5620
		private c00000a f0004c7;

		// Token: 0x040015F5 RID: 5621
		private c00001f f0004c2;

		// Token: 0x040015F6 RID: 5622
		private c00001f f0004c3;

		// Token: 0x040015F7 RID: 5623
		private c0000b1 f0004bb;

		// Token: 0x040015F8 RID: 5624
		private c000090 f001e39;

		// Token: 0x040015F9 RID: 5625
		private c000090 f001e3a;

		// Token: 0x040015FA RID: 5626
		private c0001fe f001e3b;

		// Token: 0x040015FB RID: 5627
		private c0000b7 f001794;

		// Token: 0x040015FC RID: 5628
		private static readonly Guid f001e3c = new Guid("00020906-0000-0000-C000-000000000046");

		// Token: 0x040015FD RID: 5629
		private static readonly c00005c f001e3d = new c00005c();

		// Token: 0x040015FE RID: 5630
		internal static readonly c00005c f001e3e = c00005c.m0000d4();

		// Token: 0x040015FF RID: 5631
		private static readonly c000055 f001e3f = new c000055();

		// Token: 0x04001600 RID: 5632
		private static readonly c00028a f001e40 = new c00028a();
	}
}
