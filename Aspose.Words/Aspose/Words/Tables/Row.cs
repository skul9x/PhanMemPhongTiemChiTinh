using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;

namespace Aspose.Words.Tables
{
	// Token: 0x0200066A RID: 1642
	public class Row : CompositeNode, i00019f, i0001a1
	{
		// Token: 0x06003F81 RID: 16257 RVA: 0x0014721C File Offset: 0x0014541C
		public Row(DocumentBase doc) : this(doc, new c000066())
		{
		}

		// Token: 0x06003F82 RID: 16258 RVA: 0x0014722C File Offset: 0x0014542C
		internal Row(DocumentBase doc, c000066 rowPr) : base(doc)
		{
			this.f0006c2 = rowPr;
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06003F83 RID: 16259 RVA: 0x0014723C File Offset: 0x0014543C
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Row;
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06003F84 RID: 16260 RVA: 0x00147240 File Offset: 0x00145440
		public Table ParentTable
		{
			get
			{
				return (Table)base.ParentNode;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06003F85 RID: 16261 RVA: 0x00147250 File Offset: 0x00145450
		public bool IsFirstRow
		{
			get
			{
				return this == this.ParentTable.FirstRow;
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x00147260 File Offset: 0x00145460
		public bool IsLastRow
		{
			get
			{
				return this == this.ParentTable.LastRow;
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x00147270 File Offset: 0x00145470
		public Cell FirstCell
		{
			get
			{
				return (Cell)base.FirstChild;
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x00147280 File Offset: 0x00145480
		public Cell LastCell
		{
			get
			{
				return (Cell)base.LastChild;
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06003F89 RID: 16265 RVA: 0x00147290 File Offset: 0x00145490
		public CellCollection Cells
		{
			get
			{
				if (this.f00138c == null)
				{
					this.f00138c = new CellCollection(this, true);
				}
				return this.f00138c;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x001472B0 File Offset: 0x001454B0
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

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06003F8B RID: 16267 RVA: 0x001472CC File Offset: 0x001454CC
		// (set) Token: 0x06003F8C RID: 16268 RVA: 0x001472D4 File Offset: 0x001454D4
		internal c000066 p0000ba
		{
			get
			{
				return this.f0006c2;
			}
			set
			{
				this.f0006c2 = value;
			}
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x001472E0 File Offset: 0x001454E0
		public override Node Clone(bool isCloneChildren)
		{
			Row row = (Row)base.Clone(isCloneChildren);
			row.f0006c2 = (c000066)this.f0006c2.Clone();
			row.f0015a7 = null;
			row.f00138c = null;
			return row;
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x00147320 File Offset: 0x00145520
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitRowStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitRowEnd(this));
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x00147364 File Offset: 0x00145564
		public override string GetText()
		{
			return base.GetText();
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x0014736C File Offset: 0x0014556C
		public void EnsureMinimum()
		{
			Cell cell = this.FirstCell;
			if (cell == null)
			{
				cell = (Cell)base.AppendChild(new Cell(base.Document));
			}
			cell.EnsureMinimum();
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x001473A0 File Offset: 0x001455A0
		internal override string m00136e()
		{
			return ControlChar.Cell;
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x001473A8 File Offset: 0x001455A8
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			NodeType nodeType = newChild.NodeType;
			return nodeType == NodeType.Cell;
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x001473C4 File Offset: 0x001455C4
		object i00019f.m0005a7(int p0)
		{
			return this.f0006c2.m0006ed(p0);
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x001473D4 File Offset: 0x001455D4
		object i00019f.m0005a8(int p0)
		{
			return this.f0006c2.m0006ee(p0);
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x001473E4 File Offset: 0x001455E4
		void i00019f.m0005a9(int p0, object p1)
		{
			this.f0006c2.SetAttr(p0, p1);
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x001473F4 File Offset: 0x001455F4
		void i00019f.m0005aa()
		{
			this.f0006c2.ClearAttrs();
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x00147404 File Offset: 0x00145604
		c000066 i0001a1.m0005ac()
		{
			return this.f0006c2;
		}

		// Token: 0x04002E43 RID: 11843
		private c000066 f0006c2;

		// Token: 0x04002E44 RID: 11844
		private RowFormat f0015a7;

		// Token: 0x04002E45 RID: 11845
		private CellCollection f00138c;
	}
}
