using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x0200000E RID: 14
	public class NoPrefixNameFormatter : IPerformanceCounterNameFormatter
	{
		// Token: 0x06000033 RID: 51 RVA: 0x0000265E File Offset: 0x0000165E
		public string CreateName(string nameSuffix)
		{
			return new PerformanceCounterInstanceName("", nameSuffix).ToString();
		}
	}
}
