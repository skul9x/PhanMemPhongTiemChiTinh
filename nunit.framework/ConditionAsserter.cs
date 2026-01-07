using System;

namespace NUnit.Framework
{
	// Token: 0x0200001F RID: 31
	public class ConditionAsserter : AbstractAsserter
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00003604 File Offset: 0x00002604
		public ConditionAsserter(bool condition, string message, params object[] args) : base(message, args)
		{
			this.condition = condition;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003618 File Offset: 0x00002618
		public override bool Test()
		{
			return this.condition;
		}

		// Token: 0x0400001C RID: 28
		protected bool condition;

		// Token: 0x0400001D RID: 29
		protected string expectation;
	}
}
