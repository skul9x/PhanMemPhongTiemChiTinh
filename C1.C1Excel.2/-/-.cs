using System;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200005F RID: 95
	internal abstract class \u0092\u009F\u0004 : \u0091\u009F\u0004
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x0002CF4C File Offset: 0x0002974C
		public \u0092\u009F\u0004(C1XLBook book) : base(book)
		{
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0002CF58 File Offset: 0x00029758
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0002CF5C File Offset: 0x0002975C
		public override int OperandCount
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0002CF60 File Offset: 0x00029760
		public override string \u008A\u0003\u0005(string[] operands)
		{
			if (operands != null && operands.Length >= 2)
			{
				return operands[0] + this.ToString() + operands[1];
			}
			if (operands != null || operands.Length == 1)
			{
				return this.ToString() + operands[0];
			}
			return this.ToString();
		}
	}
}
