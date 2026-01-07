using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000009 RID: 9
	[AttributeUsage(AttributeTargets.Event, Inherited = false, AllowMultiple = false)]
	public sealed class InstrumentationProviderAttribute : InstrumentationBaseAttribute
	{
		// Token: 0x06000019 RID: 25 RVA: 0x000023C4 File Offset: 0x000013C4
		public InstrumentationProviderAttribute(string subjectName) : base(subjectName)
		{
		}
	}
}
