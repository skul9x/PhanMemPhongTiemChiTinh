using System;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x020000A0 RID: 160
	internal class \u0097\u0001\u0005 : \u0092\u0001\u0005
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x00031C5C File Offset: 0x0002E45C
		public \u0097\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00031C68 File Offset: 0x0002E468
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u001B;
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00031C6C File Offset: 0x0002E46C
		public override string \u008A\u0003\u0005(string[] operands)
		{
			return "(" + operands[0] + ")";
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00031C80 File Offset: 0x0002E480
		public override string ToString()
		{
			return "()";
		}
	}
}
