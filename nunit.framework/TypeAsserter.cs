using System;

namespace NUnit.Framework
{
	// Token: 0x02000012 RID: 18
	public abstract class TypeAsserter : AbstractAsserter
	{
		// Token: 0x0600005A RID: 90 RVA: 0x000031AF File Offset: 0x000021AF
		public TypeAsserter(Type expected, object actual, string message, params object[] args) : base(message, args)
		{
			this.expected = expected;
			this.actual = actual;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000031CC File Offset: 0x000021CC
		public override string Message
		{
			get
			{
				base.FailureMessage.AddExpectedLine(this.Expectation);
				base.FailureMessage.AddActualLine(this.actual.GetType().ToString());
				return base.FailureMessage.ToString();
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003218 File Offset: 0x00002218
		protected virtual string Expectation
		{
			get
			{
				return this.expected.ToString();
			}
		}

		// Token: 0x04000017 RID: 23
		protected Type expected;

		// Token: 0x04000018 RID: 24
		protected object actual;
	}
}
