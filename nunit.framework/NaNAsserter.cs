using System;

namespace NUnit.Framework
{
	// Token: 0x02000024 RID: 36
	public class NaNAsserter : ConditionAsserter
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00003674 File Offset: 0x00002674
		public NaNAsserter(double aDouble, string message, params object[] args) : base(double.IsNaN(aDouble), message, args)
		{
		}
	}
}
