using System;
using System.Diagnostics;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000C4 RID: 196
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
	public sealed class PerformanceCountersDefinitionAttribute : Attribute
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000C28F File Offset: 0x0000B28F
		public PerformanceCounterCategoryType CategoryType
		{
			get
			{
				return this.categoryType;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000C297 File Offset: 0x0000B297
		public string CategoryName
		{
			get
			{
				return this.categoryName;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000C29F File Offset: 0x0000B29F
		public string CategoryHelp
		{
			get
			{
				return this.categoryHelp;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0000C2A7 File Offset: 0x0000B2A7
		public PerformanceCountersDefinitionAttribute(string categoryName, string categoryHelp) : this(categoryName, categoryHelp, PerformanceCounterCategoryType.MultiInstance)
		{
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000C2B2 File Offset: 0x0000B2B2
		public PerformanceCountersDefinitionAttribute(string categoryName, string categoryHelp, PerformanceCounterCategoryType categoryType)
		{
			this.categoryName = categoryName;
			this.categoryHelp = categoryHelp;
			this.categoryType = categoryType;
		}

		// Token: 0x04000141 RID: 321
		private PerformanceCounterCategoryType categoryType;

		// Token: 0x04000142 RID: 322
		private string categoryName;

		// Token: 0x04000143 RID: 323
		private string categoryHelp;
	}
}
