using System;
using System.IO;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000085 RID: 133
	internal class \u001E\u0001\u0005 : \u001D\u0001\u0005
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x00030548 File Offset: 0x0002CD48
		public \u001E\u0001\u0005(C1XLBook book) : base(book)
		{
			this.RowLast = -1;
			this.ColumnLast = -1;
			this.RowLastRef = XLReferenceType.Relative;
			this.ColumnLastRef = XLReferenceType.Relative;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00030570 File Offset: 0x0002CD70
		public \u001E\u0001\u0005(C1XLBook book, string areaRef) : base(book)
		{
			\u0095\u008F\u0004 u0095_u008F_u = new \u0095\u008F\u0004(areaRef);
			base.Row = u0095_u008F_u.CellReferences[0].Row;
			base.Column = u0095_u008F_u.CellReferences[0].Column;
			base.RowRef = u0095_u008F_u.CellReferences[0].RowRef;
			base.ColumnRef = u0095_u008F_u.CellReferences[0].ColumnRef;
			this.RowLast = u0095_u008F_u.CellReferences[1].Row;
			this.ColumnLast = u0095_u008F_u.CellReferences[1].Column;
			this.RowLastRef = u0095_u008F_u.CellReferences[1].RowRef;
			this.ColumnLastRef = u0095_u008F_u.CellReferences[1].ColumnRef;
			if (this.CellCount > 1 && base.RowRef == XLReferenceType.Relative && base.ColumnRef == XLReferenceType.Relative)
			{
				base.ParamClass = \u008E\u0001\u0005.\u0002;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00030648 File Offset: 0x0002CE48
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00030650 File Offset: 0x0002CE50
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0003065C File Offset: 0x0002CE5C
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00030664 File Offset: 0x0002CE64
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00030670 File Offset: 0x0002CE70
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00030678 File Offset: 0x0002CE78
		public XLReferenceType RowLastRef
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00030684 File Offset: 0x0002CE84
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0003068C File Offset: 0x0002CE8C
		public XLReferenceType ColumnLastRef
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00030698 File Offset: 0x0002CE98
		public int CellCount
		{
			get
			{
				return (this.RowLast - base.Row + 1) * (this.ColumnLast - base.Column + 1);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x000306BC File Offset: 0x0002CEBC
		public override int Length
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000306C0 File Offset: 0x0002CEC0
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u008B;
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000306C4 File Offset: 0x0002CEC4
		public override void Read(BinaryReader br)
		{
			br.ReadByte();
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

		// Token: 0x060005BF RID: 1471 RVA: 0x0003075C File Offset: 0x0002CF5C
		public override void Write(BinaryWriter bw)
		{
			bw.Write(base.RealIdentifier);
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

		// Token: 0x060005C0 RID: 1472 RVA: 0x00030800 File Offset: 0x0002D000
		public override string ToString()
		{
			\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(base.Row, base.Column, base.RowRef, base.ColumnRef);
			\u0094\u008F\u0004 u0094_u008F_u2 = new \u0094\u008F\u0004(this.RowLast, this.ColumnLast, this.RowLastRef, this.ColumnLastRef);
			return u0094_u008F_u.ToString() + ":" + u0094_u008F_u2.ToString();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00030860 File Offset: 0x0002D060
		internal override void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			if (sheet == null || row < 0 || delta == 0)
			{
				return;
			}
			base.\u009B\u0001\u0005(sheet, row, delta);
			if (row <= this.\u0001)
			{
				this.\u0001 += delta;
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00030890 File Offset: 0x0002D090
		internal override void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			if (sheet == null || col < 0 || delta == 0)
			{
				return;
			}
			base.\u009C\u0001\u0005(sheet, col, delta);
			if (col <= this.\u0002)
			{
				this.\u0002 += delta;
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000308C0 File Offset: 0x0002D0C0
		public \u001E\u0001\u0005 \u009B\u0003\u0005(int row, int col)
		{
			\u0080\u0001\u0005 u0080_u0001_u = new \u0080\u0001\u0005(base.Book);
			u0080_u0001_u.Row = base.Row;
			u0080_u0001_u.Column = base.Column;
			u0080_u0001_u.RowLast = this.RowLast;
			u0080_u0001_u.ColumnLast = this.ColumnLast;
			u0080_u0001_u.RowRef = base.RowRef;
			u0080_u0001_u.ColumnRef = base.ColumnRef;
			u0080_u0001_u.RowLastRef = this.RowLastRef;
			u0080_u0001_u.ColumnLastRef = this.ColumnLastRef;
			if (u0080_u0001_u.RowRef == XLReferenceType.Relative)
			{
				int num = base.Book.MaxRows;
				u0080_u0001_u.Row = ((base.Row == row) ? 0 : ((row < num / 2) ? (num + base.Row - row) : (base.Row - row)));
			}
			if (u0080_u0001_u.ColumnRef == XLReferenceType.Relative)
			{
				int num2 = base.Book.MaxColumns;
				u0080_u0001_u.Column = ((base.Column == col) ? 0 : ((col < num2 / 2) ? (num2 + base.Column - col) : (base.Column - col)));
			}
			if (u0080_u0001_u.RowLastRef == XLReferenceType.Relative)
			{
				int num3 = base.Book.MaxRows;
				u0080_u0001_u.RowLast = ((this.RowLast == row) ? 0 : ((row < num3 / 2) ? (num3 + this.RowLast - row) : (this.RowLast - row)));
			}
			if (u0080_u0001_u.ColumnLastRef == XLReferenceType.Relative)
			{
				int num4 = base.Book.MaxColumns;
				u0080_u0001_u.ColumnLast = ((this.ColumnLast == col) ? 0 : ((col < num4 / 2) ? (num4 + this.ColumnLast - col) : (this.ColumnLast - col)));
			}
			u0080_u0001_u.ParamClass = base.ParamClass;
			return u0080_u0001_u;
		}

		// Token: 0x04000422 RID: 1058
		private int \u0001;

		// Token: 0x04000423 RID: 1059
		private int \u0002;

		// Token: 0x04000424 RID: 1060
		private XLReferenceType \u0003;

		// Token: 0x04000425 RID: 1061
		private XLReferenceType \u0004;
	}
}
