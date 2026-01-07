using System;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200005E RID: 94
	internal abstract class \u0091\u009F\u0004 : \u008F\u009F\u0004
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x0002CF40 File Offset: 0x00029740
		public \u0091\u009F\u0004(C1XLBook book) : base(book)
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004C2 RID: 1218
		public abstract int OperandCount { get; }

		// Token: 0x060004C3 RID: 1219
		public abstract string \u008A\u0003\u0005(string[] operands);
	}
}
