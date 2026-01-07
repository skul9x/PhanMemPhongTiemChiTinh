using System;

namespace NUnit.Framework
{
	// Token: 0x02000013 RID: 19
	public class AssignableFromAsserter : TypeAsserter
	{
		// Token: 0x0600005D RID: 93 RVA: 0x00003235 File Offset: 0x00002235
		public AssignableFromAsserter(Type expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003248 File Offset: 0x00002248
		public override bool Test()
		{
			return this.actual.GetType().IsAssignableFrom(this.expected);
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003270 File Offset: 0x00002270
		protected override string Expectation
		{
			get
			{
				return string.Format("Type assignable from {0}", this.expected);
			}
		}
	}
}
