using System;
using System.Collections;

namespace NUnit.Framework
{
	// Token: 0x02000025 RID: 37
	public class EmptyAsserter : ConditionAsserter
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00003687 File Offset: 0x00002687
		public EmptyAsserter(string aString, string message, params object[] args) : base(aString == string.Empty, message, args)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000369F File Offset: 0x0000269F
		public EmptyAsserter(ICollection collection, string message, params object[] args) : base(collection.Count == 0, message, args)
		{
		}
	}
}
