using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000087 RID: 135
	internal class \u007F\u0001\u0005 : \u001D\u0001\u0005
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x00030AD0 File Offset: 0x0002D2D0
		public \u007F\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00030ADC File Offset: 0x0002D2DC
		public \u007F\u0001\u0005(C1XLBook book, string cellRef) : base(book, cellRef)
		{
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00030AE8 File Offset: 0x0002D2E8
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0092;
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00030AEC File Offset: 0x0002D2EC
		public override void Write(BinaryWriter bw)
		{
			int row = base.Row;
			int column = base.Column;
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
			}
			base.Write(bw);
			base.Row = row;
			base.Column = column;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00030B74 File Offset: 0x0002D374
		public \u001D\u0001\u0005 \u009E\u0003\u0005(int row, int col)
		{
			\u001D\u0001\u0005 u001D_u0001_u = new \u001D\u0001\u0005(base.Book);
			u001D_u0001_u.Row = base.Row;
			u001D_u0001_u.Column = base.Column;
			u001D_u0001_u.RowRef = base.RowRef;
			u001D_u0001_u.ColumnRef = base.ColumnRef;
			if (u001D_u0001_u.RowRef == XLReferenceType.Relative)
			{
				int num = base.Book.MaxRows;
				u001D_u0001_u.Row = ((base.Row == 0) ? row : ((base.Row < num / 2) ? (row + base.Row) : (row + base.Row - num)));
			}
			if (u001D_u0001_u.ColumnRef == XLReferenceType.Relative)
			{
				int num2 = base.Book.MaxColumns;
				u001D_u0001_u.Column = ((base.Column == 0) ? col : ((base.Column < num2 / 2) ? (col + base.Column) : (col + base.Column - num2)));
			}
			u001D_u0001_u.ParamClass = base.ParamClass;
			return u001D_u0001_u;
		}
	}
}
