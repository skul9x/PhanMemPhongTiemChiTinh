using System;

namespace NUnit.Framework
{
	// Token: 0x0200002E RID: 46
	public class NotSameAsserter : ComparisonAsserter
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00004293 File Offset: 0x00003293
		public NotSameAsserter(object expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000042A4 File Offset: 0x000032A4
		public override bool Test()
		{
			return !object.ReferenceEquals(this.expected, this.actual);
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000042CC File Offset: 0x000032CC
		public override string Message
		{
			get
			{
				base.FailureMessage.AddLine("Objects should be different");
				base.FailureMessage.AddLine("\tboth are: {0}", new object[]
				{
					AssertionFailureMessage.FormatObjectForDisplay(this.actual)
				});
				return base.FailureMessage.ToString();
			}
		}
	}
}
