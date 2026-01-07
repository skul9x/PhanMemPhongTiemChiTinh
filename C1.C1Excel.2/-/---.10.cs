using System;
using System.Text;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000076 RID: 118
	internal abstract class \u000F\u0001\u0005 : \u0091\u009F\u0004
	{
		// Token: 0x06000528 RID: 1320 RVA: 0x0002D57C File Offset: 0x00029D7C
		public \u000F\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0002D588 File Offset: 0x00029D88
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0002D58C File Offset: 0x00029D8C
		public override int OperandCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0002D590 File Offset: 0x00029D90
		public override string \u008A\u0003\u0005(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder(this.ToString());
			if (operands.Length == 1 && this is \u0013\u0001\u0005 && (byte)(((\u0013\u0001\u0005)this).Options & \u008F\u0001\u0005.\u0004) != 0)
			{
				return string.Format(";{0}", operands[0]);
			}
			if (operands.Length > 0)
			{
				stringBuilder.Append('(');
				for (int i = 0; i < operands.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(operands[i]);
				}
				stringBuilder.Append(')');
			}
			return stringBuilder.ToString();
		}
	}
}
