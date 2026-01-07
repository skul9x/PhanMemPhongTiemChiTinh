using System;

namespace NUnit.Framework
{
	// Token: 0x0200001C RID: 28
	public class EqualIgnoringCaseAsserter : StringAsserter
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00003542 File Offset: 0x00002542
		public EqualIgnoringCaseAsserter(string expected, string actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003554 File Offset: 0x00002554
		public override bool Test()
		{
			return string.Compare(this.expected, this.actual, true) == 0;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000357C File Offset: 0x0000257C
		public override string Message
		{
			get
			{
				base.FailureMessage.DisplayDifferences(this.expected, this.actual, true);
				return base.FailureMessage.ToString();
			}
		}
	}
}
