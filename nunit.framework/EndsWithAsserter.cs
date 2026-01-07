using System;

namespace NUnit.Framework
{
	// Token: 0x0200001B RID: 27
	public class EndsWithAsserter : StringAsserter
	{
		// Token: 0x06000073 RID: 115 RVA: 0x000034EA File Offset: 0x000024EA
		public EndsWithAsserter(string expected, string actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000034FC File Offset: 0x000024FC
		public override bool Test()
		{
			return this.actual.EndsWith(this.expected);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003520 File Offset: 0x00002520
		protected override string Expectation
		{
			get
			{
				return string.Format("String ending with \"{0}\"", this.expected);
			}
		}
	}
}
