using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000007 RID: 7
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
	public sealed class InstrumentationConsumerAttribute : InstrumentationBaseAttribute
	{
		// Token: 0x06000014 RID: 20 RVA: 0x0000237F File Offset: 0x0000137F
		public InstrumentationConsumerAttribute(string subjectName) : base(subjectName)
		{
		}
	}
}
