using System;

namespace NUnit.Framework
{
	// Token: 0x02000023 RID: 35
	public class NotNullAsserter : ConditionAsserter
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00003660 File Offset: 0x00002660
		public NotNullAsserter(object anObject, string message, params object[] args) : base(anObject != null, message, args)
		{
		}
	}
}
