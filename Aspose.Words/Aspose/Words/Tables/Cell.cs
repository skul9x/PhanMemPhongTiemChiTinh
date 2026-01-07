using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;

namespace Aspose.Words.Tables
{
	// Token: 0x02000665 RID: 1637
	public class Cell : CompositeNode, i0001ab
	{
		// Token: 0x06003F3F RID: 16191 RVA: 0x00146958 File Offset: 0x00144B58
		public Cell(DocumentBase doc) : this(doc, new c000068())
		{
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x00146968 File Offset: 0x00144B68
		internal Cell(DocumentBase doc, c000068 cellPr) : base(doc)
		{
			this.f000add = cellPr;
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06003F41 RID: 16193 RVA: 0x00146978 File Offset: 0x00144B78
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Cell;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06003F42 RID: 16194 RVA: 0x0014697C File Offset: 0x00144B7C
		internal Table p00063e
		{
			get
			{
				return (Table)base.ParentNode.ParentNode;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06003F43 RID: 16195 RVA: 0x00146990 File Offset: 0x00144B90
		public Row ParentRow
		{
			get
			{
				return (Row)base.ParentNode;
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06003F44 RID: 16196 RVA: 0x001469A0 File Offset: 0x00144BA0
		public Paragraph FirstParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, 0, false);
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06003F45 RID: 16197 RVA: 0x001469B0 File Offset: 0x00144BB0
		public Paragraph LastParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, -1, false);
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x001469C0 File Offset: 0x00144BC0
		public bool IsFirstCell
		{
			get
			{
				return this.ParentRow != null && this == this.ParentRow.FirstCell;
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06003F47 RID: 16199 RVA: 0x001469DC File Offset: 0x00144BDC
		public bool IsLastCell
		{
			get
			{
				return this.ParentRow != null && this == this.ParentRow.LastCell;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x001469F8 File Offset: 0x00144BF8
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

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06003F49 RID: 16201 RVA: 0x00146A14 File Offset: 0x00144C14
		public ParagraphCollection Paragraphs
		{
			get
			{
				if (this.f001f07 == null)
				{
					this.f001f07 = new ParagraphCollection(this);
				}
				return this.f001f07;
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x00146A30 File Offset: 0x00144C30
		public TableCollection Tables
		{
			get
			{
				if (this.f001f08 == null)
				{
					this.f001f08 = new TableCollection(this);
				}
				return this.f001f08;
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06003F4B RID: 16203 RVA: 0x00146A4C File Offset: 0x00144C4C
		// (set) Token: 0x06003F4C RID: 16204 RVA: 0x00146A54 File Offset: 0x00144C54
		internal c000068 p000180
		{
			get
			{
				return this.f000add;
			}
			set
			{
				this.f000add = value;
			}
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x00146A60 File Offset: 0x00144C60
		public override Node Clone(bool isCloneChildren)
		{
			Cell cell = (Cell)base.Clone(isCloneChildren);
			cell.f000add = (c000068)this.f000add.Clone();
			cell.f0015a8 = null;
			cell.f001f07 = null;
			cell.f001f08 = null;
			return cell;
		}

		// Token: 0x06003F4E RID: 16206 RVA: 0x00146AA8 File Offset: 0x00144CA8
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitCellStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitCellEnd(this));
		}

		// Token: 0x06003F4F RID: 16207 RVA: 0x00146AEC File Offset: 0x00144CEC
		public void EnsureMinimum()
		{
			c00007f.m000136(this);
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x00146AF4 File Offset: 0x00144CF4
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			NodeType nodeType = newChild.NodeType;
			return nodeType == NodeType.Table || nodeType == NodeType.Paragraph;
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x00146B14 File Offset: 0x00144D14
		object i0001ab.m0005b5(int p0)
		{
			return this.m0005b5(p0);
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x00146B20 File Offset: 0x00144D20
		object i0001ab.m0005b6(int p0)
		{
			return this.m0005b6(p0);
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x00146B2C File Offset: 0x00144D2C
		void i0001ab.m0005b7(int p0, object p1)
		{
			this.f000add.SetAttr(p0, p1);
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x00146B3C File Offset: 0x00144D3C
		void i0001ab.m0005b8()
		{
			this.f000add.ClearAttrs();
		}

		// Token: 0x06003F55 RID: 16213 RVA: 0x00146B4C File Offset: 0x00144D4C
		internal object m0005b5(int p0)
		{
			return this.f000add.m0006ed(p0);
		}

		// Token: 0x06003F56 RID: 16214 RVA: 0x00146B5C File Offset: 0x00144D5C
		private object m0005b6(int p0)
		{
			if (this.ParentRow != null)
			{
				c000066 p0000ba = this.ParentRow.p0000ba;
				if (p0 <= 3100)
				{
					if (p0 <= 3080)
					{
						if (p0 == 3070)
						{
							return p0000ba.m0006a1(4300);
						}
						if (p0 == 3080)
						{
							return p0000ba.m0006a1(4310);
						}
					}
					else
					{
						if (p0 == 3090)
						{
							return p0000ba.m0006a1(4020);
						}
						if (p0 == 3100)
						{
							return p0000ba.m0006a1(4320);
						}
					}
				}
				else if (p0 <= 3120)
				{
					if (p0 == 3110)
					{
						return p0000ba.m0006a1(this.ParentRow.IsFirstRow ? 4050 : 4090);
					}
					if (p0 == 3120)
					{
						return p0000ba.m0006a1(this.IsFirstCell ? 4060 : 4100);
					}
				}
				else
				{
					if (p0 == 3130)
					{
						return p0000ba.m0006a1(this.ParentRow.IsLastRow ? 4070 : 4090);
					}
					if (p0 == 3140)
					{
						return p0000ba.m0006a1(this.IsLastCell ? 4080 : 4100);
					}
				}
			}
			return this.f000add.m0006ee(p0);
		}

		// Token: 0x06003F57 RID: 16215 RVA: 0x00146CA8 File Offset: 0x00144EA8
		internal object m00139d(int p0)
		{
			object obj = this.f000add.m0006ed(p0);
			if (obj == null)
			{
				return ((i0001ab)this).m0005b6(p0);
			}
			i00026f i00026f = obj as i00026f;
			if (i00026f != null && i00026f.m000813())
			{
				return ((i0001ab)this).m0005b6(p0);
			}
			return obj;
		}

		// Token: 0x06003F58 RID: 16216 RVA: 0x00146CE8 File Offset: 0x00144EE8
		internal c000068 m0012e6()
		{
			c000068 c = new c000068();
			this.m00139e(3120, c);
			this.m00139e(3140, c);
			this.m00139e(3110, c);
			this.m00139e(3130, c);
			this.m00139e(3090, c);
			this.m00139e(3100, c);
			this.m00139e(3070, c);
			this.m00139e(3080, c);
			this.f000add.m0006ef(c);
			return c;
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x00146D68 File Offset: 0x00144F68
		private void m00139e(int p0, c000068 p1)
		{
			p1.SetAttr(p0, this.m0005b6(p0));
		}

		// Token: 0x04002E34 RID: 11828
		private c000068 f000add;

		// Token: 0x04002E35 RID: 11829
		private CellFormat f0015a8;

		// Token: 0x04002E36 RID: 11830
		private ParagraphCollection f001f07;

		// Token: 0x04002E37 RID: 11831
		private TableCollection f001f08;
	}
}
