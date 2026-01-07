using System;

namespace NUnit.Framework
{
	// Token: 0x02000020 RID: 32
	public class TrueAsserter : ConditionAsserter
	{
		// Token: 0x06000080 RID: 128 RVA: 0x00003630 File Offset: 0x00002630
		public TrueAsserter(bool condition, string message, params object[] args) : base(condition, message, args)
		{
		}
	}
}
