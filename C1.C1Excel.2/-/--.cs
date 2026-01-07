using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000088 RID: 136
	internal class \u0080\u0001\u0005 : \u001E\u0001\u0005
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x00030C54 File Offset: 0x0002D454
		public \u0080\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00030C60 File Offset: 0x0002D460
		public \u0080\u0001\u0005(C1XLBook book, string areaRef) : base(book, areaRef)
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00030C6C File Offset: 0x0002D46C
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0093;
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00030C70 File Offset: 0x0002D470
		public override void Write(BinaryWriter bw)
		{
			int row = base.Row;
			int column = base.Column;
			int value = base.RowLast;
			int column2 = base.Column;
			if (base.BiffVersion == FileFormat.Biff8)
			{
				if (base.Row > C1XLBook.\u0017\u0090\u0003(CompatibilityMode.Excel2003))
				{
					base.Row -= C1XLBook.\u0017\u0090\u0003(CompatibilityMode.Excel2007) - C1XLBook.\u0017\u0090\u0003(CompatibilityMode.Excel2003);
				}
				if (base.Column > C1XLBook.\u001D\u0098\u0004(CompatibilityMode.Excel2003))
				{
					base.Column -= C1XLBook.\u001D\u0098\u0004(CompatibilityMode.Excel2007) - C1XLBook.\u001D\u0098\u0004(CompatibilityMode.Excel2003);
				}
				if (base.RowLast > C1XLBook.\u0017\u0090\u0003(CompatibilityMode.Excel2003))
				{
					base.RowLast -= C1XLBook.\u0017\u0090\u0003(CompatibilityMode.Excel2007) - C1XLBook.\u0017\u0090\u0003(CompatibilityMode.Excel2003);
				}
				if (base.ColumnLast > C1XLBook.\u001D\u0098\u0004(CompatibilityMode.Excel2003))
				{
					base.ColumnLast -= C1XLBook.\u001D\u0098\u0004(CompatibilityMode.Excel2007) - C1XLBook.\u001D\u0098\u0004(CompatibilityMode.Excel2003);
				}
			}
			base.Write(bw);
			base.Row = row;
			base.Column = column;
			base.RowLast = value;
			base.ColumnLast = column2;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00030D68 File Offset: 0x0002D568
		public \u001E\u0001\u0005 \u009F\u0003\u0005(int row, int col)
		{
			\u001E\u0001\u0005 u001E_u0001_u = new \u001E\u0001\u0005(base.Book);
			u001E_u0001_u.Row = base.Row;
			u001E_u0001_u.Column = base.Column;
			u001E_u0001_u.RowLast = base.RowLast;
			u001E_u0001_u.ColumnLast = base.ColumnLast;
			u001E_u0001_u.RowRef = base.RowRef;
			u001E_u0001_u.ColumnRef = base.ColumnRef;
			u001E_u0001_u.RowLastRef = base.RowLastRef;
			u001E_u0001_u.ColumnLastRef = base.ColumnLastRef;
			if (u001E_u0001_u.RowRef == XLReferenceType.Relative)
			{
				int num = base.Book.MaxRows;
				u001E_u0001_u.Row = ((base.Row == 0) ? row : ((base.Row < num / 2) ? (row + base.Row) : (row + base.Row - num)));
			}
			if (u001E_u0001_u.ColumnRef == XLReferenceType.Relative)
			{
				int num2 = base.Book.MaxColumns;
				u001E_u0001_u.Column = ((base.Column == 0) ? col : ((base.Column < num2 / 2) ? (col + base.Column) : (col + base.Column - num2)));
			}
			if (u001E_u0001_u.RowLastRef == XLReferenceType.Relative)
			{
				int num3 = base.Book.MaxRows;
				u001E_u0001_u.RowLast = ((base.RowLast == 0) ? row : ((base.RowLast < num3 / 2) ? (row + base.RowLast) : (row + base.RowLast - num3)));
			}
			if (u001E_u0001_u.ColumnLastRef == XLReferenceType.Relative)
			{
				int num4 = base.Book.MaxColumns;
				u001E_u0001_u.ColumnLast = ((base.ColumnLast == 0) ? col : ((base.ColumnLast < num4 / 2) ? (col + base.ColumnLast) : (col + base.ColumnLast - num4)));
			}
			u001E_u0001_u.ParamClass = base.ParamClass;
			return u001E_u0001_u;
		}
	}
}
