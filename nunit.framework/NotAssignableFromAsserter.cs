using System;

namespace NUnit.Framework
{
	// Token: 0x02000014 RID: 20
	public class NotAssignableFromAsserter : TypeAsserter
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00003292 File Offset: 0x00002292
		public NotAssignableFromAsserter(Type expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000032A4 File Offset: 0x000022A4
		public override bool Test()
		{
			return !this.actual.GetType().IsAssignableFrom(this.expected);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000032D0 File Offset: 0x000022D0
		protected override string Expectation
		{
			get
			{
				return string.Format("Type not assignable from {0}", this.expected);
			}
		}
	}
}
