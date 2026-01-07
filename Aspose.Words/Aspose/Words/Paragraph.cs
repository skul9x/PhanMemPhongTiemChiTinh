using System;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words
{
	// Token: 0x02000634 RID: 1588
	public class Paragraph : CompositeNode, i0001dc, i0001f8, i0001ff, i000200
	{
		// Token: 0x06003C53 RID: 15443 RVA: 0x00140B60 File Offset: 0x0013ED60
		public Paragraph(DocumentBase doc) : this(doc, new c00028a(), new c0001fe())
		{
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x00140B74 File Offset: 0x0013ED74
		internal Paragraph(DocumentBase doc, c00028a paraPr, c0001fe runPr) : base(doc)
		{
			this.f000ada = paraPr;
			this.f001f0a = runPr;
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06003C56 RID: 15446 RVA: 0x00140BB0 File Offset: 0x0013EDB0
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Paragraph;
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06003C57 RID: 15447 RVA: 0x00140BB4 File Offset: 0x0013EDB4
		public Story ParentStory
		{
			get
			{
				return (Story)base.GetAncestor(typeof(Story));
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06003C58 RID: 15448 RVA: 0x00140BCC File Offset: 0x0013EDCC
		public Section ParentSection
		{
			get
			{
				return (Section)base.GetAncestor(typeof(Section));
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06003C59 RID: 15449 RVA: 0x00140BE4 File Offset: 0x0013EDE4
		public bool IsInCell
		{
			get
			{
				return base.ParentNode is Cell;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06003C5A RID: 15450 RVA: 0x00140BF4 File Offset: 0x0013EDF4
		internal bool p000637
		{
			get
			{
				return this.IsInCell && this == base.ParentNode.FirstChild;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06003C5B RID: 15451 RVA: 0x00140C10 File Offset: 0x0013EE10
		public bool IsEndOfCell
		{
			get
			{
				return this.IsInCell && this == base.ParentNode.LastChild;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06003C5C RID: 15452 RVA: 0x00140C2C File Offset: 0x0013EE2C
		internal bool p000638
		{
			get
			{
				return this.p000637 && this.p00063c.IsFirstCell;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06003C5D RID: 15453 RVA: 0x00140C44 File Offset: 0x0013EE44
		internal bool p000639
		{
			get
			{
				return this.IsEndOfCell && this.p00063c.IsLastCell;
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06003C5E RID: 15454 RVA: 0x00140C5C File Offset: 0x0013EE5C
		internal bool p00063a
		{
			get
			{
				return this.p000638 && this.p00063d.IsFirstRow;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06003C5F RID: 15455 RVA: 0x00140C74 File Offset: 0x0013EE74
		internal bool p00063b
		{
			get
			{
				return this.p000639 && this.p00063d.IsLastRow;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06003C60 RID: 15456 RVA: 0x00140C8C File Offset: 0x0013EE8C
		internal Cell p00063c
		{
			get
			{
				return (Cell)base.ParentNode;
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06003C61 RID: 15457 RVA: 0x00140C9C File Offset: 0x0013EE9C
		internal Row p00063d
		{
			get
			{
				return this.p00063c.ParentRow;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06003C62 RID: 15458 RVA: 0x00140CAC File Offset: 0x0013EEAC
		internal Table p00063e
		{
			get
			{
				return this.p00063d.ParentTable;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06003C63 RID: 15459 RVA: 0x00140CBC File Offset: 0x0013EEBC
		internal bool p00063f
		{
			get
			{
				return base.ParentNode is Shape;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06003C64 RID: 15460 RVA: 0x00140CCC File Offset: 0x0013EECC
		public bool IsEndOfSection
		{
			get
			{
				Story parentStory = this.ParentStory;
				return parentStory != null && parentStory.StoryType == StoryType.MainText && this == parentStory.LastChild;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06003C65 RID: 15461 RVA: 0x00140CF8 File Offset: 0x0013EEF8
		public bool IsEndOfHeaderFooter
		{
			get
			{
				return base.ParentNode != null && base.ParentNode.NodeType == NodeType.HeaderFooter && this == base.ParentNode.LastChild;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06003C66 RID: 15462 RVA: 0x00140D24 File Offset: 0x0013EF24
		public bool IsEndOfDocument
		{
			get
			{
				return this.IsEndOfSection && this.ParentSection.p0002fd;
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06003C67 RID: 15463 RVA: 0x00140D3C File Offset: 0x0013EF3C
		public ParagraphFormat ParagraphFormat
		{
			get
			{
				if (this.f001f0b == null)
				{
					this.f001f0b = new ParagraphFormat(this, base.Document.Styles);
				}
				return this.f001f0b;
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06003C68 RID: 15464 RVA: 0x00140D64 File Offset: 0x0013EF64
		public ListFormat ListFormat
		{
			get
			{
				if (this.f001f0c == null)
				{
					this.f001f0c = new ListFormat(this, base.Document.Lists);
				}
				return this.f001f0c;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06003C69 RID: 15465 RVA: 0x00140D8C File Offset: 0x0013EF8C
		public RunCollection Runs
		{
			get
			{
				if (this.f0000be == null)
				{
					this.f0000be = new RunCollection(this);
				}
				return this.f0000be;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x00140DA8 File Offset: 0x0013EFA8
		public Font ParagraphBreakFont
		{
			get
			{
				return new Font(this, base.Document.Styles);
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06003C6B RID: 15467 RVA: 0x00140DBC File Offset: 0x0013EFBC
		public bool IsInsertRevision
		{
			get
			{
				return this.f001f0a.p000596;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06003C6C RID: 15468 RVA: 0x00140DCC File Offset: 0x0013EFCC
		public bool IsDeleteRevision
		{
			get
			{
				return this.f001f0a.p000595;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06003C6D RID: 15469 RVA: 0x00140DDC File Offset: 0x0013EFDC
		internal Style p000640
		{
			get
			{
				return base.Document.Styles.m000c6f(this.f000ada.p0002ee, 0);
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x00140DFC File Offset: 0x0013EFFC
		internal Style p000641
		{
			get
			{
				return base.Document.Styles.m000c6f(this.f001f0a.p0002ee, 10);
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003C6F RID: 15471 RVA: 0x00140E1C File Offset: 0x0013F01C
		// (set) Token: 0x06003C70 RID: 15472 RVA: 0x00140E24 File Offset: 0x0013F024
		internal c00028a p00017d
		{
			get
			{
				return this.f000ada;
			}
			set
			{
				this.f000ada = value;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003C71 RID: 15473 RVA: 0x00140E30 File Offset: 0x0013F030
		// (set) Token: 0x06003C72 RID: 15474 RVA: 0x00140E38 File Offset: 0x0013F038
		internal c0001fe p000642
		{
			get
			{
				return this.f001f0a;
			}
			set
			{
				this.f001f0a = value;
			}
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x00140E44 File Offset: 0x0013F044
		public override Node Clone(bool isCloneChildren)
		{
			Paragraph paragraph = (Paragraph)base.Clone(isCloneChildren);
			paragraph.f000ada = (c00028a)this.f000ada.Clone();
			paragraph.f001f0b = null;
			paragraph.f001f0c = null;
			paragraph.f0000be = null;
			return paragraph;
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x00140E8C File Offset: 0x0013F08C
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitParagraphStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitParagraphEnd(this));
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x00140ED0 File Offset: 0x0013F0D0
		public override string GetText()
		{
			return base.GetText();
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x00140ED8 File Offset: 0x0013F0D8
		internal c00028a m000c26(bool p0)
		{
			c00028a c00028a = new c00028a();
			this.m000c62(c00028a, p0);
			return c00028a;
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x00140EF4 File Offset: 0x0013F0F4
		internal void m000c62(c00028a p0, bool p1)
		{
			if (p1)
			{
				base.Document.Styles.p000348.m0006ef(p0);
			}
			this.p000640.m000c62(p0);
			ListLevel listLevel = this.m001387();
			if (listLevel != null)
			{
				listLevel.p00017d.m0006ef(p0);
			}
			this.f000ada.m0006ef(p0);
			if (this.f000ada.p0005d1)
			{
				p0.p0005d4 = 0;
				p0.p0005d3 = 0;
			}
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x00140F64 File Offset: 0x0013F164
		private ListLevel m001387()
		{
			if (!this.f000ada.p0005d0)
			{
				return null;
			}
			List list = base.Document.Lists.m000c15(this.f000ada.p0002f2);
			return list.ListLevels.m000c1e(this.f000ada.p000093);
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x00140FB4 File Offset: 0x0013F1B4
		internal c0001fe m001388(bool p0)
		{
			c0001fe c0001fe = new c0001fe();
			c000292.m000876(base.Document, this.p000640, this.p000641, this.f001f0a, c0001fe, p0);
			return c0001fe;
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x00140FE8 File Offset: 0x0013F1E8
		internal string p000643
		{
			get
			{
				return (string)this.m001389(230);
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003C7B RID: 15483 RVA: 0x00140FFC File Offset: 0x0013F1FC
		internal double p000644
		{
			get
			{
				return c00026e.m000803((int)this.m001389(190));
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003C7C RID: 15484 RVA: 0x00141014 File Offset: 0x0013F214
		internal Color p000645
		{
			get
			{
				return (Color)this.m001389(160);
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003C7D RID: 15485 RVA: 0x00141028 File Offset: 0x0013F228
		internal bool p000646
		{
			get
			{
				return this.m00138b(60);
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003C7E RID: 15486 RVA: 0x00141034 File Offset: 0x0013F234
		internal bool p000647
		{
			get
			{
				return this.m00138b(170);
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003C7F RID: 15487 RVA: 0x00141044 File Offset: 0x0013F244
		internal bool p000648
		{
			get
			{
				return this.m00138b(180);
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003C80 RID: 15488 RVA: 0x00141054 File Offset: 0x0013F254
		internal bool p000649
		{
			get
			{
				return this.m00138b(70);
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06003C81 RID: 15489 RVA: 0x00141060 File Offset: 0x0013F260
		internal Underline p00064a
		{
			get
			{
				return (Underline)this.m001389(140);
			}
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x00141074 File Offset: 0x0013F274
		private object m001389(int p0)
		{
			ListFormat listFormat = this.ListFormat;
			if (listFormat.IsListItem)
			{
				ListLevel listLevel = listFormat.ListLevel;
				object obj = listLevel.p00017e.m0006cd(p0);
				if (obj != null)
				{
					return this.m00138a(obj, p0);
				}
			}
			if (p0 != 140)
			{
				object obj = this.m0006cd(p0);
				if (obj != null)
				{
					return this.m00138a(obj, p0);
				}
			}
			return this.p000640.Font.m0006a1(p0);
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x001410E0 File Offset: 0x0013F2E0
		private object m00138a(object p0, int p1)
		{
			if (p0 is enum000165)
			{
				enum000165 @enum = (enum000165)p0;
				switch (@enum)
				{
				case enum000165.f000723:
				case enum000165.f000724:
					break;
				default:
					switch (@enum)
					{
					case enum000165.f000725:
						p0 = this.p000640.Font.m0006a1(p1);
						break;
					case enum000165.f000726:
						p0 = c000272.m000815((enum000165)this.p000640.Font.m0006a1(p1));
						break;
					default:
						throw new InvalidOperationException(string.Intern("Unknown BoolEx value."));
					}
					break;
				}
			}
			return p0;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x00141170 File Offset: 0x0013F370
		private bool m00138b(int p0)
		{
			return c000272.m000817((enum000165)this.m001389(p0));
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06003C85 RID: 15493 RVA: 0x00141184 File Offset: 0x0013F384
		internal bool p00064b
		{
			get
			{
				return base.ParentNode is Comment && this == base.ParentNode.LastChild;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003C86 RID: 15494 RVA: 0x001411A4 File Offset: 0x0013F3A4
		internal bool p00064c
		{
			get
			{
				return base.ParentNode is Footnote && this == base.ParentNode.LastChild;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003C87 RID: 15495 RVA: 0x001411C4 File Offset: 0x0013F3C4
		internal bool p00064d
		{
			get
			{
				return base.ParentNode is Shape && this == base.ParentNode.LastChild;
			}
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x001411E4 File Offset: 0x0013F3E4
		internal void m00138c(out double p0, out double p1, out bool p2)
		{
			p0 = 2147483647.0;
			p1 = 0.0;
			p2 = false;
			for (Node node = base.FirstChild; node != null; node = node.NextSibling)
			{
				Inline inline = node as Inline;
				if (inline != null)
				{
					Paragraph.m00138d(inline, ref p0, ref p1, ref p2);
				}
			}
			if (p1 == 0.0)
			{
				Paragraph.m00138d(this, ref p0, ref p1, ref p2);
			}
		}

		// Token: 0x06003C89 RID: 15497 RVA: 0x00141248 File Offset: 0x0013F448
		private static void m00138d(i0001ff p0, ref double p1, ref double p2, ref bool p3)
		{
			object obj = p0.m0006cd(190);
			double val = c00026e.m000803((int)((obj != null) ? obj : p0.m0006cf(190)));
			p1 = Math.Min(val, p1);
			p2 = Math.Max(val, p2);
			if (!p3)
			{
				p3 = (obj != null);
				if (!p3)
				{
					object obj2 = p0.m0006cd(50);
					p3 = (obj2 != null && (int)obj2 != 10);
				}
			}
		}

		// Token: 0x06003C8A RID: 15498 RVA: 0x001412C0 File Offset: 0x0013F4C0
		internal override string m00136e()
		{
			if (this.IsEndOfCell)
			{
				return ControlChar.Cell;
			}
			if (this.IsEndOfSection)
			{
				return ControlChar.SectionBreak;
			}
			return ControlChar.ParagraphBreak;
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x001412E4 File Offset: 0x0013F4E4
		internal char m00138e()
		{
			string text = this.m00136e();
			return text[0];
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x00141300 File Offset: 0x0013F500
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			return c000292.m00087b(newChild.NodeType);
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x00141310 File Offset: 0x0013F510
		object i0001dc.m0006a3(int p0)
		{
			return this.m0006a3(p0);
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003C8E RID: 15502 RVA: 0x0014131C File Offset: 0x0013F51C
		int i0001dc.p000346
		{
			get
			{
				return this.f000ada.p000006;
			}
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x0014132C File Offset: 0x0013F52C
		void i0001dc.m0006a4(int p0, out int p1, out object p2)
		{
			p1 = this.f000ada.m00006c(p0);
			p2 = this.f000ada.m00006b(p0);
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x0014134C File Offset: 0x0013F54C
		object i0001dc.m0006a5(int p0)
		{
			return this.m0006a5(p0);
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x00141358 File Offset: 0x0013F558
		object i0001dc.m0006a6(int p0)
		{
			object obj = this.m0006a3(p0);
			if (obj == null)
			{
				return this.m0006a5(p0);
			}
			return obj;
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x0014137C File Offset: 0x0013F57C
		void i0001dc.m0006a7(int p0, object p1)
		{
			this.f000ada.SetAttr(p0, p1);
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x0014138C File Offset: 0x0013F58C
		void i0001dc.m0006a8(int p0)
		{
			this.f000ada.m000071(p0);
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x0014139C File Offset: 0x0013F59C
		void i0001dc.m0006a9()
		{
			this.f000ada.ClearAttrs();
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x001413AC File Offset: 0x0013F5AC
		internal object m0006a3(int p0)
		{
			return this.f000ada.m0006ed(p0);
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x001413BC File Offset: 0x0013F5BC
		internal object m0006a5(int p0)
		{
			ListLevel listLevel = this.m001387();
			if (listLevel != null)
			{
				object obj = listLevel.p00017d.m0006ed(p0);
				if (obj != null)
				{
					return obj;
				}
			}
			return this.p000640.m0006a6(p0);
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x001413F4 File Offset: 0x0013F5F4
		object i0001ff.m0006cd(int p0)
		{
			return this.m0006cd(p0);
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003C98 RID: 15512 RVA: 0x00141400 File Offset: 0x0013F600
		int i0001ff.p0002d9
		{
			get
			{
				return this.f001f0a.p000006;
			}
		}

		// Token: 0x06003C99 RID: 15513 RVA: 0x00141410 File Offset: 0x0013F610
		void i0001ff.m0006ce(int p0, out int p1, out object p2)
		{
			p1 = this.f001f0a.m00006c(p0);
			p2 = this.f001f0a.m00006b(p0);
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x00141430 File Offset: 0x0013F630
		object i0001ff.m0006cf(int p0)
		{
			object obj = this.p000641.m000c63(p0, false);
			if (obj != null)
			{
				return obj;
			}
			return this.p000640.m000c63(p0, true);
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x00141460 File Offset: 0x0013F660
		void i0001ff.m0006d0(int p0, object p1)
		{
			this.f001f0a.SetAttr(p0, p1);
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x00141470 File Offset: 0x0013F670
		void i0001ff.m0006d1()
		{
			this.f001f0a.ClearAttrs();
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x00141480 File Offset: 0x0013F680
		internal object m0006cd(int p0)
		{
			return this.f001f0a.m0006ed(p0);
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x00141490 File Offset: 0x0013F690
		c00028a i0001f8.m0006c6()
		{
			return this.f000ada;
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x00141498 File Offset: 0x0013F698
		c0001fe i000200.m0006d2()
		{
			return this.f001f0a;
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x001414A0 File Offset: 0x0013F6A0
		internal bool m00138f()
		{
			Paragraph paragraph = base.NextSibling as Paragraph;
			if (paragraph == null)
			{
				return false;
			}
			ParagraphFormat paragraphFormat = this.ParagraphFormat;
			ParagraphFormat paragraphFormat2 = paragraph.ParagraphFormat;
			if (paragraphFormat2.PageBreakBefore)
			{
				return false;
			}
			double num = paragraphFormat.LeftIndent + Math.Min(paragraphFormat.FirstLineIndent, 0.0);
			double num2 = paragraphFormat2.LeftIndent + Math.Min(paragraphFormat2.FirstLineIndent, 0.0);
			return num == num2 && paragraphFormat.RightIndent == paragraphFormat2.RightIndent && paragraphFormat.Borders[BorderType.Left].Equals(paragraphFormat2.Borders[BorderType.Left]) && paragraphFormat.Borders[BorderType.Right].Equals(paragraphFormat2.Borders[BorderType.Right]) && paragraphFormat.Borders[BorderType.Top].Equals(paragraphFormat2.Borders[BorderType.Top]) && paragraphFormat.Borders[BorderType.Bottom].Equals(paragraphFormat2.Borders[BorderType.Bottom]) && this.m0012fd(paragraph);
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x001415B8 File Offset: 0x0013F7B8
		internal bool m001390()
		{
			Paragraph paragraph = base.PreviousSibling as Paragraph;
			return paragraph != null && paragraph.m00138f();
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x001415DC File Offset: 0x0013F7DC
		internal bool p0005e7
		{
			get
			{
				return this.f000ada.p0005e7;
			}
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x001415EC File Offset: 0x0013F7EC
		internal bool m0012fd(Paragraph p0)
		{
			return this.f000ada.m0012fd(p0.p00017d);
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x00141600 File Offset: 0x0013F800
		internal bool m001391()
		{
			Paragraph paragraph = base.NextSibling as Paragraph;
			return paragraph != null && this.m0012fd(paragraph);
		}

		// Token: 0x06003CA5 RID: 15525 RVA: 0x00141628 File Offset: 0x0013F828
		internal bool m001392()
		{
			Paragraph paragraph = base.PreviousSibling as Paragraph;
			return paragraph != null && paragraph.m001391();
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x0014164C File Offset: 0x0013F84C
		internal bool m001393()
		{
			return this.m001395() && !this.m001392();
		}

		// Token: 0x06003CA7 RID: 15527 RVA: 0x00141664 File Offset: 0x0013F864
		internal bool m001394()
		{
			return this.m001395() && !this.m001391();
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x0014167C File Offset: 0x0013F87C
		internal bool m001395()
		{
			return this.p0005e7 && !this.IsInCell && !this.p00063f;
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x0014169C File Offset: 0x0013F89C
		internal Run p00064e
		{
			get
			{
				return (Run)base.GetChild(NodeType.Run, 0, false);
			}
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x001416B0 File Offset: 0x0013F8B0
		internal Run m001396()
		{
			Run result = null;
			for (Node node = base.FirstChild; node != null; node = node.NextSibling)
			{
				if (node.NodeType == NodeType.Run)
				{
					result = (Run)node;
				}
			}
			return result;
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x001416E4 File Offset: 0x0013F8E4
		internal bool p00064f
		{
			get
			{
				Story parentStory = this.ParentStory;
				return parentStory != null && parentStory.StoryType == StoryType.MainText;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003CAC RID: 15532 RVA: 0x00141708 File Offset: 0x0013F908
		public bool IsListItem
		{
			get
			{
				return this.ListFormat.IsListItem;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003CAD RID: 15533 RVA: 0x00141718 File Offset: 0x0013F918
		internal bool p000594
		{
			get
			{
				return this.p000642.p000594 || this.p00017d.p000576 || this.p000650;
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003CAE RID: 15534 RVA: 0x0014173C File Offset: 0x0013F93C
		private bool p000650
		{
			get
			{
				if (this.p00017d.p0005d2 != null)
				{
					if (this.p00017d.p0005d2.p0005c0)
					{
						return true;
					}
					if (!this.IsListItem)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06003CAF RID: 15535 RVA: 0x0014176C File Offset: 0x0013F96C
		internal bool p000651
		{
			get
			{
				for (Node node = base.FirstChild; node != null; node = node.NextSibling)
				{
					if (node is i000289)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x00141798 File Offset: 0x0013F998
		internal bool p000652
		{
			get
			{
				for (Node node = base.FirstChild; node != null; node = node.NextSibling)
				{
					ShapeBase shapeBase = node as ShapeBase;
					if (shapeBase != null && !shapeBase.IsInline)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x001417D0 File Offset: 0x0013F9D0
		internal int m001397()
		{
			return this.m001397(new StringBuilder(1024));
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x001417E4 File Offset: 0x0013F9E4
		internal int m001397(StringBuilder p0)
		{
			int num = 0;
			Node node = null;
			Run run = null;
			Node nextSibling;
			for (Node node2 = base.FirstChild; node2 != null; node2 = nextSibling)
			{
				nextSibling = node2.NextSibling;
				if (node2.NodeType == NodeType.Run)
				{
					if (node == null)
					{
						node = node2;
					}
					else
					{
						if (run == null)
						{
							run = (Run)node;
						}
						Run run2 = (Run)node2;
						if (run.p00017e.Equals(run2.p00017e, Paragraph.f001f0d))
						{
							if (p0.Length == 0)
							{
								p0.Append(run.Text);
							}
							p0.Append(run2.Text);
							num++;
							base.RemoveChild(run2);
						}
						else
						{
							Paragraph.m001398(run, p0);
							node = run2;
							run = run2;
						}
					}
				}
				else
				{
					Paragraph.m001398(run, p0);
					node = null;
					run = null;
				}
			}
			Paragraph.m001398(run, p0);
			return num;
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x001418AC File Offset: 0x0013FAAC
		private static void m001398(Run p0, StringBuilder p1)
		{
			if (p0 != null && p1.Length != 0)
			{
				p0.Text = p1.ToString();
				p1.Length = 0;
			}
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x001418CC File Offset: 0x0013FACC
		[Conditional("ASPOSE_EDITOR")]
		private void m000c65(int p0)
		{
		}

		// Token: 0x04002C15 RID: 11285
		private c00028a f000ada;

		// Token: 0x04002C16 RID: 11286
		private c0001fe f001f0a;

		// Token: 0x04002C17 RID: 11287
		private ParagraphFormat f001f0b;

		// Token: 0x04002C18 RID: 11288
		private ListFormat f001f0c;

		// Token: 0x04002C19 RID: 11289
		private RunCollection f0000be;

		// Token: 0x04002C1A RID: 11290
		private static readonly int[] f001f0d = new int[]
		{
			30,
			40
		};
	}
}
