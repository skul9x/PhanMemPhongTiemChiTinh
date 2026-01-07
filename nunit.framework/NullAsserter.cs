using System;

namespace NUnit.Framework
{
	// Token: 0x02000022 RID: 34
	public class NullAsserter : ConditionAsserter
	{
		// Token: 0x06000082 RID: 130 RVA: 0x0000364F File Offset: 0x0000264F
		public NullAsserter(object anObject, string message, params object[] args) : base(anObject == null, message, args)
		{
		}
	}
}
