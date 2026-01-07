using System;
using System.IO;
using System.Text;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000091 RID: 145
	internal class \u008A\u0001\u0005 : \u0089\u0001\u0005
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x00031634 File Offset: 0x0002DE34
		public \u008A\u0001\u0005(C1XLBook book) : base(book)
		{
			base.Row = -1;
			base.Column = -1;
			this.SheetIndexLast = -1;
			base.RowRef = XLReferenceType.Relative;
			base.ColumnRef = XLReferenceType.Relative;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00031660 File Offset: 0x0002DE60
		public \u008A\u0001\u0005(C1XLBook book, string sheetName, string areaRef) : base(book)
		{
			string[] array = sheetName.Split(new char[]
			{
				':'
			});
			if (array.Length == 1)
			{
				base.SheetIndex = (this.SheetIndexLast = book.Sheets.IndexOf(array[0]));
			}
			else
			{
				base.SheetIndex = book.Sheets.IndexOf(array[0]);
				this.SheetIndexLast = book.Sheets.IndexOf(array[1]);
			}
			\u0095\u008F\u0004 u0095_u008F_u = new \u0095\u008F\u0004(areaRef);
			base.Row = u0095_u008F_u.CellReferences[0].Row;
			base.Column = u0095_u008F_u.CellReferences[0].Column;
			base.RowRef = u0095_u008F_u.CellReferences[0].RowRef;
			base.ColumnRef = u0095_u008F_u.CellReferences[0].ColumnRef;
			this.RowLast = u0095_u008F_u.CellReferences[1].Row;
			this.ColumnLast = u0095_u008F_u.CellReferences[1].Column;
			this.RowLastRef = u0095_u008F_u.CellReferences[1].RowRef;
			this.ColumnLastRef = u0095_u008F_u.CellReferences[1].ColumnRef;
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00031774 File Offset: 0x0002DF74
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0003177C File Offset: 0x0002DF7C
		public int SheetIndexLast
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00031788 File Offset: 0x0002DF88
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x00031790 File Offset: 0x0002DF90
		public int RowLast
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0003179C File Offset: 0x0002DF9C
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x000317A4 File Offset: 0x0002DFA4
		public int ColumnLast
		{
			get
			{
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x000317B0 File Offset: 0x0002DFB0
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x000317B8 File Offset: 0x0002DFB8
		public XLReferenceType RowLastRef
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x000317C4 File Offset: 0x0002DFC4
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x000317CC File Offset: 0x0002DFCC
		public XLReferenceType ColumnLastRef
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x000317D8 File Offset: 0x0002DFD8
		public override int Length
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x000317DC File Offset: 0x0002DFDC
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0098;
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000317E0 File Offset: 0x0002DFE0
		public override void Read(BinaryReader br)
		{
			br.ReadByte();
			\u0093\u008F\u0004 u0093_u008F_u = \u0093\u008F\u0004.\u0011\u0004\u0010(base.Book, (int)br.ReadUInt16());
			base.SheetIndex = (int)u0093_u008F_u.\u0002;
			this.SheetIndexLast = (int)u0093_u008F_u.\u0003;
			base.Row = (int)br.ReadUInt16();
			this.RowLast = (int)br.ReadUInt16();
			ushort num = br.ReadUInt16();
			ushort num2 = br.ReadUInt16();
			base.Column = (int)(num & 16383);
			this.ColumnLast = (int)(num2 & 16383);
			base.RowRef = (XLReferenceType)((num & 32768) >> 15);
			base.ColumnRef = (XLReferenceType)((num & 16384) >> 14);
			this.RowLastRef = (XLReferenceType)((num2 & 32768) >> 15);
			this.ColumnLastRef = (XLReferenceType)((num2 & 16384) >> 14);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000318A4 File Offset: 0x0002E0A4
		public override void Write(BinaryWriter bw)
		{
			base.\u0005\u0004\u0005();
			bw.Write((byte)this.Identifier);
			bw.Write((ushort)base.ExtSheetIndex);
			ushort num = 0;
			ushort num2 = 0;
			if (base.RowRef == XLReferenceType.Relative)
			{
				num |= 32768;
			}
			if (base.ColumnRef == XLReferenceType.Relative)
			{
				num |= 16384;
			}
			if (this.RowLastRef == XLReferenceType.Relative)
			{
				num2 |= 32768;
			}
			if (this.ColumnLastRef == XLReferenceType.Relative)
			{
				num2 |= 16384;
			}
			bw.Write((ushort)base.Row);
			bw.Write((ushort)this.RowLast);
			num |= (ushort)base.Column;
			num2 |= (ushort)this.ColumnLast;
			bw.Write(num);
			bw.Write(num2);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0003195C File Offset: 0x0002E15C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (base.SheetIndex != -1)
			{
				stringBuilder.Append(XLCellRange.\u0099\u008E(base.Book.Sheets[base.SheetIndex].Name));
				if (this.SheetIndexLast != base.SheetIndex)
				{
					stringBuilder.Append(':');
					stringBuilder.Append(XLCellRange.\u0099\u008E(base.Book.Sheets[this.SheetIndexLast].Name));
				}
				stringBuilder.Append('!');
			}
			\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(base.Row, base.Column, base.RowRef, base.ColumnRef);
			stringBuilder.Append(u0094_u008F_u.ToString());
			stringBuilder.Append(":");
			u0094_u008F_u = new \u0094\u008F\u0004(this.RowLast, this.ColumnLast, this.RowLastRef, this.ColumnLastRef);
			stringBuilder.Append(u0094_u008F_u.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00031A50 File Offset: 0x0002E250
		internal override void \u009A\u0001\u0005(XLSheet sheet, int delta)
		{
			if (sheet == null || delta == 0)
			{
				return;
			}
			int num = base.Book.Sheets.IndexOf(sheet);
			if (num <= this.SheetIndexLast)
			{
				this.SheetIndexLast += delta;
			}
			base.\u009A\u0001\u0005(sheet, delta);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00031A98 File Offset: 0x0002E298
		internal override void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			if (sheet == null || row < 0 || delta == 0)
			{
				return;
			}
			int num = base.Book.Sheets.IndexOf(sheet);
			if (num < base.SheetIndex || num > this.SheetIndexLast)
			{
				return;
			}
			base.\u009B\u0001\u0005(sheet, row, delta);
			if (row <= this.\u0001)
			{
				this.\u0001 += delta;
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00031AF8 File Offset: 0x0002E2F8
		internal override void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			if (sheet == null || col < 0 || delta == 0)
			{
				return;
			}
			int num = base.Book.Sheets.IndexOf(sheet);
			if (num < base.SheetIndex || num > this.SheetIndexLast)
			{
				return;
			}
			base.\u009C\u0001\u0005(sheet, col, delta);
			if (col <= this.\u0002)
			{
				this.\u0002 += delta;
			}
		}

		// Token: 0x04000432 RID: 1074
		private int \u0001;

		// Token: 0x04000433 RID: 1075
		private int \u0002;

		// Token: 0x04000434 RID: 1076
		private int \u0003;

		// Token: 0x04000435 RID: 1077
		private XLReferenceType \u0004;

		// Token: 0x04000436 RID: 1078
		private XLReferenceType \u0005;
	}
}
