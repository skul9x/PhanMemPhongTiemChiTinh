using System;
using System.IO;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000084 RID: 132
	internal class \u001D\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x00030270 File Offset: 0x0002CA70
		public \u001D\u0001\u0005(C1XLBook book) : base(book)
		{
			this.Row = -1;
			this.Column = -1;
			this.RowRef = XLReferenceType.Relative;
			this.ColumnRef = XLReferenceType.Relative;
			base.ParamClass = \u008E\u0001\u0005.\u0003;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0003029C File Offset: 0x0002CA9C
		public \u001D\u0001\u0005(C1XLBook book, string cellRef) : base(book)
		{
			\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(cellRef);
			this.Row = u0094_u008F_u.Row;
			this.Column = u0094_u008F_u.Column;
			this.RowRef = u0094_u008F_u.RowRef;
			this.ColumnRef = u0094_u008F_u.ColumnRef;
			base.ParamClass = \u008E\u0001\u0005.\u0003;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x000302F0 File Offset: 0x0002CAF0
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x000302F8 File Offset: 0x0002CAF8
		public int Row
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00030304 File Offset: 0x0002CB04
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0003030C File Offset: 0x0002CB0C
		public int Column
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

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00030318 File Offset: 0x0002CB18
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00030320 File Offset: 0x0002CB20
		public XLReferenceType RowRef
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

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0003032C File Offset: 0x0002CB2C
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00030334 File Offset: 0x0002CB34
		public XLReferenceType ColumnRef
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00030340 File Offset: 0x0002CB40
		public override int Length
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00030344 File Offset: 0x0002CB44
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u008A;
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00030348 File Offset: 0x0002CB48
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.Row = (int)br.ReadUInt16();
			ushort num = br.ReadUInt16();
			this.Column = (int)(num & 16383);
			this.RowRef = (XLReferenceType)((num & 32768) >> 15);
			this.ColumnRef = (XLReferenceType)((num & 16384) >> 14);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000303A0 File Offset: 0x0002CBA0
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((ushort)this.Row);
			ushort num = (ushort)this.Column;
			if (this.RowRef == XLReferenceType.Relative)
			{
				num |= 32768;
			}
			if (this.ColumnRef == XLReferenceType.Relative)
			{
				num |= 16384;
			}
			bw.Write(num);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x000303F4 File Offset: 0x0002CBF4
		public override string ToString()
		{
			\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(this.Row, this.Column, this.RowRef, this.ColumnRef);
			return u0094_u008F_u.ToString();
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00030428 File Offset: 0x0002CC28
		internal override void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			if (sheet == null || row < 0 || delta == 0)
			{
				return;
			}
			if (row <= this.\u0001)
			{
				this.\u0001 += delta;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0003044C File Offset: 0x0002CC4C
		internal override void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			if (sheet == null || col < 0 || delta == 0)
			{
				return;
			}
			if (col <= this.\u0002)
			{
				this.\u0002 += delta;
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00030470 File Offset: 0x0002CC70
		public \u001D\u0001\u0005 \u0091\u0003\u0005(int row, int col)
		{
			\u007F\u0001\u0005 u007F_u0001_u = new \u007F\u0001\u0005(base.Book);
			u007F_u0001_u.Row = this.Row;
			u007F_u0001_u.Column = this.Column;
			u007F_u0001_u.RowRef = this.RowRef;
			u007F_u0001_u.ColumnRef = this.ColumnRef;
			if (u007F_u0001_u.RowRef == XLReferenceType.Relative)
			{
				int num = base.Book.MaxRows;
				u007F_u0001_u.Row = ((this.Row == row) ? 0 : ((row < num / 2) ? (num + this.Row - row) : (this.Row - row)));
			}
			if (u007F_u0001_u.ColumnRef == XLReferenceType.Relative)
			{
				int num2 = base.Book.MaxColumns;
				u007F_u0001_u.Column = ((this.Column == col) ? 0 : ((col < num2 / 2) ? (num2 + this.Column - col) : (this.Column - col)));
			}
			u007F_u0001_u.ParamClass = base.ParamClass;
			return u007F_u0001_u;
		}

		// Token: 0x0400041E RID: 1054
		private int \u0001;

		// Token: 0x0400041F RID: 1055
		private int \u0002;

		// Token: 0x04000420 RID: 1056
		private XLReferenceType \u0003;

		// Token: 0x04000421 RID: 1057
		private XLReferenceType \u0004;
	}
}
