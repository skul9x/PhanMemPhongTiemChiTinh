using System;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200008C RID: 140
	internal class \u0084\u0001\u0005 : \u001D\u0001\u0005
	{
		// Token: 0x060005E7 RID: 1511 RVA: 0x00031000 File Offset: 0x0002D800
		public \u0084\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0003100C File Offset: 0x0002D80C
		public \u0084\u0001\u0005(C1XLBook book, string cellRef) : base(book, cellRef)
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00031018 File Offset: 0x0002D818
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0090;
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0003101C File Offset: 0x0002D81C
		public override string ToString()
		{
			return "#REF!";
		}
	}
}
