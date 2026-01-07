using System;

namespace NUnit.Framework
{
	// Token: 0x0200000A RID: 10
	public class SameAsserter : ComparisonAsserter
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002390 File Offset: 0x00001390
		public SameAsserter(object expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000023A0 File Offset: 0x000013A0
		public override bool Test()
		{
			return object.ReferenceEquals(this.expected, this.actual);
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000023C4 File Offset: 0x000013C4
		public override string Message
		{
			get
			{
				base.FailureMessage.AddLine("Object instances should be the same, but are not");
				base.FailureMessage.DisplayExpectedAndActual(this.expected, this.actual);
				return base.FailureMessage.ToString();
			}
		}
	}
}
