using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000090 RID: 144
	internal class \u0089\u0001\u0005 : \u0087\u0001\u0005
	{
		// Token: 0x060005FD RID: 1533 RVA: 0x00031208 File Offset: 0x0002DA08
		public \u0089\u0001\u0005(C1XLBook book) : base(book)
		{
			this.SheetIndex = -1;
			this.Row = -1;
			this.Column = -1;
			this.RowRef = XLReferenceType.Relative;
			this.ColumnRef = XLReferenceType.Relative;
			base.ParamClass = \u008E\u0001\u0005.\u0002;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0003123C File Offset: 0x0002DA3C
		public \u0089\u0001\u0005(C1XLBook book, string sheetName, string cellRef) : base(book)
		{
			this.SheetIndex = book.Sheets.IndexOf(sheetName);
			\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(cellRef);
			this.Row = u0094_u008F_u.Row;
			this.Column = u0094_u008F_u.Column;
			this.RowRef = u0094_u008F_u.RowRef;
			this.ColumnRef = u0094_u008F_u.ColumnRef;
			this.\u0005\u0004\u0005();
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x000312A0 File Offset: 0x0002DAA0
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x000312A8 File Offset: 0x0002DAA8
		public int SheetIndex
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

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x000312B4 File Offset: 0x0002DAB4
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x000312BC File Offset: 0x0002DABC
		public int Row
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

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x000312C8 File Offset: 0x0002DAC8
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x000312D0 File Offset: 0x0002DAD0
		public int Column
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

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x000312DC File Offset: 0x0002DADC
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x000312E4 File Offset: 0x0002DAE4
		public XLReferenceType RowRef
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

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x000312F0 File Offset: 0x0002DAF0
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x000312F8 File Offset: 0x0002DAF8
		public XLReferenceType ColumnRef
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00031304 File Offset: 0x0002DB04
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x0003130C File Offset: 0x0002DB0C
		internal short ExtSheetIndex { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00031318 File Offset: 0x0002DB18
		public override int Length
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0003131C File Offset: 0x0002DB1C
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0097;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00031320 File Offset: 0x0002DB20
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.SheetIndex = (int)\u0093\u008F\u0004.\u0011\u0004\u0010(base.Book, (int)br.ReadUInt16()).\u0002;
			this.Row = (int)br.ReadUInt16();
			ushort num = br.ReadUInt16();
			this.Column = (int)(num & 16383);
			this.RowRef = (XLReferenceType)((num & 32768) >> 15);
			this.ColumnRef = (XLReferenceType)((num & 16384) >> 14);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00031394 File Offset: 0x0002DB94
		public override void Write(BinaryWriter bw)
		{
			this.\u0005\u0004\u0005();
			base.Write(bw);
			bw.Write(this.ExtSheetIndex);
			ushort num = 0;
			if (this.RowRef == XLReferenceType.Relative)
			{
				num |= 32768;
			}
			if (this.ColumnRef == XLReferenceType.Relative)
			{
				num |= 16384;
			}
			bw.Write((ushort)this.Row);
			num |= (ushort)this.Column;
			bw.Write(num);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00031400 File Offset: 0x0002DC00
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.SheetIndex >= 0)
			{
				XLSheet xlsheet = base.Book.Sheets[this.SheetIndex];
				stringBuilder.Append(XLCellRange.\u0099\u008E(xlsheet.Name));
				stringBuilder.Append('!');
			}
			\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(this.Row, this.Column, this.RowRef, this.ColumnRef);
			stringBuilder.Append(u0094_u008F_u.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00031480 File Offset: 0x0002DC80
		internal override void \u009A\u0001\u0005(XLSheet sheet, int delta)
		{
			if (sheet == null || delta == 0)
			{
				return;
			}
			int num = base.Book.Sheets.IndexOf(sheet);
			if (num <= this.SheetIndex)
			{
				this.SheetIndex += delta;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x000314C0 File Offset: 0x0002DCC0
		internal override void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			if (sheet == null || row < 0 || delta == 0)
			{
				return;
			}
			int num = base.Book.Sheets.IndexOf(sheet);
			if (num != this.SheetIndex)
			{
				return;
			}
			if (row <= this.\u0002)
			{
				this.\u0002 += delta;
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0003150C File Offset: 0x0002DD0C
		internal override void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			if (sheet == null || col < 0 || delta == 0)
			{
				return;
			}
			int num = base.Book.Sheets.IndexOf(sheet);
			if (num != this.SheetIndex)
			{
				return;
			}
			if (col <= this.\u0003)
			{
				this.\u0003 += delta;
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00031558 File Offset: 0x0002DD58
		protected void \u0005\u0004\u0005()
		{
			if (base.ParamClass != \u008E\u0001\u0005.\u0001)
			{
				return;
			}
			base.ParamClass = \u008E\u0001\u0005.\u0002;
			XLSheet xlsheet = base.Book.Sheets[this.SheetIndex];
			XLCell cell = xlsheet.GetCell(this.Row, this.Column);
			if (cell != null && cell.\u0005 != null)
			{
				\u008E\u0001\u0005 u008E_u0001_u = \u008E\u0001\u0005.\u0001;
				\u008F\u009F\u0004[] array = cell.\u0005.Tokens;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].ParamClass == u008E_u0001_u)
					{
						if (array[i] is \u0010\u0001\u0005)
						{
							u008E_u0001_u = \u008E\u0001\u0005.\u0003;
						}
					}
					else
					{
						if (u008E_u0001_u != \u008E\u0001\u0005.\u0001)
						{
							u008E_u0001_u = \u008E\u0001\u0005.\u0002;
							break;
						}
						u008E_u0001_u = array[i].ParamClass;
						i += array[i].NumTokens;
					}
				}
				base.ParamClass = ((u008E_u0001_u != \u008E\u0001\u0005.\u0001) ? u008E_u0001_u : \u008E\u0001\u0005.\u0002);
				return;
			}
			if (cell != null && cell.\u0001 != null)
			{
				base.ParamClass = \u008E\u0001\u0005.\u0003;
				return;
			}
			if (xlsheet != null && cell == null)
			{
				base.ParamClass = \u008E\u0001\u0005.\u0003;
			}
		}

		// Token: 0x0400042C RID: 1068
		private int \u0001;

		// Token: 0x0400042D RID: 1069
		private int \u0002;

		// Token: 0x0400042E RID: 1070
		private int \u0003;

		// Token: 0x0400042F RID: 1071
		private XLReferenceType \u0004;

		// Token: 0x04000430 RID: 1072
		private XLReferenceType \u0005;

		// Token: 0x04000431 RID: 1073
		[CompilerGenerated]
		private short \u0006;
	}
}
