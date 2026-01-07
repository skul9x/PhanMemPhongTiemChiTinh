using System;

namespace NUnit.Framework
{
	// Token: 0x02000018 RID: 24
	public abstract class StringAsserter : AbstractAsserter
	{
		// Token: 0x0600006A RID: 106 RVA: 0x000033AE File Offset: 0x000023AE
		public StringAsserter(string expected, string actual, string message, params object[] args) : base(message, args)
		{
			this.expected = expected;
			this.actual = actual;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000033CC File Offset: 0x000023CC
		public override string Message
		{
			get
			{
				base.FailureMessage.AddExpectedLine(this.Expectation);
				base.FailureMessage.DisplayActualValue(this.actual);
				return base.FailureMessage.ToString();
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003410 File Offset: 0x00002410
		protected virtual string Expectation
		{
			get
			{
				return string.Format("<\"{0}\">", this.expected);
			}
		}

		// Token: 0x04000019 RID: 25
		protected string expected;

		// Token: 0x0400001A RID: 26
		protected string actual;
	}
}
