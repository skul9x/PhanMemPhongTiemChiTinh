using System;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200009F RID: 159
	internal class \u0096\u0001\u0005 : \u0092\u0001\u0005
	{
		// Token: 0x0600063D RID: 1597 RVA: 0x00031C34 File Offset: 0x0002E434
		public \u0096\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00031C40 File Offset: 0x0002E440
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u001A;
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00031C44 File Offset: 0x0002E444
		public override string \u008A\u0003\u0005(string[] operands)
		{
			return operands[0] + "%";
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00031C54 File Offset: 0x0002E454
		public override string ToString()
		{
			return "%";
		}
	}
}
