using System;
using System.Text;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200009B RID: 155
	internal abstract class \u0092\u0001\u0005 : \u0091\u009F\u0004
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x00031BA0 File Offset: 0x0002E3A0
		public \u0092\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00031BAC File Offset: 0x0002E3AC
		public override int OperandCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00031BB0 File Offset: 0x0002E3B0
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00031BB4 File Offset: 0x0002E3B4
		public override string \u008A\u0003\u0005(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder(this.ToString());
			for (int i = 0; i < operands.Length; i++)
			{
				stringBuilder.Append(operands[i]);
			}
			return stringBuilder.ToString();
		}
	}
}
