using System;
using Aspose.Words.NS019;
using Aspose.Words.NS020;

namespace Aspose.Words.Tables
{
	// Token: 0x0200066E RID: 1646
	public class Table : CompositeNode
	{
		// Token: 0x06003FBF RID: 16319 RVA: 0x00147874 File Offset: 0x00145A74
		public Table(DocumentBase doc) : base(doc)
		{
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x00147880 File Offset: 0x00145A80
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Table;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06003FC1 RID: 16321 RVA: 0x00147884 File Offset: 0x00145A84
		public Row FirstRow
		{
			get
			{
				return (Row)base.FirstChild;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x00147894 File Offset: 0x00145A94
		public Row LastRow
		{
			get
			{
				return (Row)base.LastChild;
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06003FC3 RID: 16323 RVA: 0x001478A4 File Offset: 0x00145AA4
		public RowCollection Rows
		{
			get
			{
				if (this.f001385 == null)
				{
					this.f001385 = new RowCollection(this, true);
				}
				return this.f001385;
			}
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x001478C4 File Offset: 0x00145AC4
		public override Node Clone(bool isCloneChildren)
		{
			Table table = (Table)base.Clone(isCloneChildren);
			table.f001385 = null;
			return table;
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x001478E8 File Offset: 0x00145AE8
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitTableStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitTableEnd(this));
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x0014792C File Offset: 0x00145B2C
		public void EnsureMinimum()
		{
			Row row = this.FirstRow;
			if (row == null)
			{
				row = (Row)base.AppendChild(new Row(base.Document));
			}
			row.EnsureMinimum();
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x00147960 File Offset: 0x00145B60
		internal Cell m000fe3(int p0, int p1)
		{
			if (p1 < 0 || p1 >= this.Rows.Count)
			{
				return null;
			}
			CellCollection cells = this.Rows[p1].Cells;
			if (p0 < 0 || p0 >= cells.Count)
			{
				return null;
			}
			return cells[p0];
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x001479AC File Offset: 0x00145BAC
		internal int m00139f()
		{
			int num = 0;
			for (int i = 0; i < this.Rows.Count; i++)
			{
				num = Math.Max(num, this.Rows[i].Cells.Count);
			}
			return num;
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x001479F0 File Offset: 0x00145BF0
		internal c00006a m0013a0()
		{
			c000072 c = new c000072(this);
			return c.m0000f6();
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x00147A0C File Offset: 0x00145C0C
		internal void m0013a1()
		{
			for (Row row = this.FirstRow; row != null; row = (Row)row.NextSibling)
			{
				double num = 0.0;
				CellCollection cells = row.Cells;
				for (int i = cells.Count - 1; i >= 0; i--)
				{
					Cell cell = cells[i];
					switch (cell.CellFormat.HorizontalMerge)
					{
					case CellMerge.None:
						break;
					case CellMerge.First:
						cell.CellFormat.HorizontalMerge = CellMerge.None;
						cell.CellFormat.p00034b += num;
						num = 0.0;
						break;
					case CellMerge.Previous:
						num += cell.CellFormat.Width;
						cell.Remove();
						break;
					default:
						throw new InvalidOperationException(string.Intern("Unknown cell merge type."));
					}
				}
			}
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x00147AE4 File Offset: 0x00145CE4
		internal int m0013a2()
		{
			int num = 0;
			Row row = this.FirstRow;
			while (row != null && row.p0000ba.p0006aa)
			{
				num++;
				row = (Row)row.NextSibling;
			}
			return num;
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x00147B20 File Offset: 0x00145D20
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			NodeType nodeType = newChild.NodeType;
			return nodeType == NodeType.Row;
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06003FCD RID: 16333 RVA: 0x00147B3C File Offset: 0x00145D3C
		// (set) Token: 0x06003FCE RID: 16334 RVA: 0x00147B50 File Offset: 0x00145D50
		internal c0001b8 p000030
		{
			get
			{
				return this.FirstRow.RowFormat.p000030;
			}
			set
			{
				for (int i = 0; i < this.Rows.Count; i++)
				{
					this.Rows[i].RowFormat.p000030 = value;
				}
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06003FCF RID: 16335 RVA: 0x00147B8C File Offset: 0x00145D8C
		internal bool p000572
		{
			get
			{
				return base.ParentNode.NodeType == NodeType.Cell;
			}
		}

		// Token: 0x04002E4D RID: 11853
		internal const int f0016c6 = 63;

		// Token: 0x04002E4E RID: 11854
		private RowCollection f001385;
	}
}
