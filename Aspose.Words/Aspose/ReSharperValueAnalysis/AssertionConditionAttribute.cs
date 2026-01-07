using System;
using Aspose.Words.NS076;

namespace Aspose.ReSharperValueAnalysis
{
	// Token: 0x02000002 RID: 2
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
	internal sealed class AssertionConditionAttribute : Attribute
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public AssertionConditionAttribute(enum000694 conditionType)
		{
			this.myConditionType = conditionType;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
		public enum000694 ConditionType
		{
			get
			{
				return this.myConditionType;
			}
		}

		// Token: 0x04000001 RID: 1
		private readonly enum000694 myConditionType;
	}
}
