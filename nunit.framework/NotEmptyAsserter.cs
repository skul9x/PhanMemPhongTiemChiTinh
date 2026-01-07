using System;
using System.Collections;

namespace NUnit.Framework
{
	// Token: 0x02000026 RID: 38
	public class NotEmptyAsserter : ConditionAsserter
	{
		// Token: 0x06000087 RID: 135 RVA: 0x000036B5 File Offset: 0x000026B5
		public NotEmptyAsserter(string aString, string message, params object[] args) : base(aString != string.Empty, message, args)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000036CD File Offset: 0x000026CD
		public NotEmptyAsserter(ICollection collection, string message, params object[] args) : base(collection.Count != 0, message, args)
		{
		}
	}
}
