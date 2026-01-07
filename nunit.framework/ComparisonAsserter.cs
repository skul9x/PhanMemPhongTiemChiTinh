using System;

namespace NUnit.Framework
{
	// Token: 0x02000008 RID: 8
	public abstract class ComparisonAsserter : AbstractAsserter
	{
		// Token: 0x06000024 RID: 36 RVA: 0x000022ED File Offset: 0x000012ED
		public ComparisonAsserter(object expected, object actual, string message, params object[] args) : base(message, args)
		{
			this.expected = expected;
			this.actual = actual;
		}

		// Token: 0x04000007 RID: 7
		protected object expected;

		// Token: 0x04000008 RID: 8
		protected object actual;
	}
}
