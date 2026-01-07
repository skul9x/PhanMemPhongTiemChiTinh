using System;

namespace NUnit.Framework
{
	// Token: 0x02000021 RID: 33
	public class FalseAsserter : ConditionAsserter
	{
		// Token: 0x06000081 RID: 129 RVA: 0x0000363E File Offset: 0x0000263E
		public FalseAsserter(bool condition, string message, params object[] args) : base(!condition, message, args)
		{
		}
	}
}
