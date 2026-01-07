using System;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000C6 RID: 198
	[InstrumentationClass(InstrumentationType.Event)]
	public abstract class BaseWmiEvent
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000C356 File Offset: 0x0000B356
		public DateTime UtcTimeStamp
		{
			get
			{
				return this.utcTimeStamp;
			}
		}

		// Token: 0x04000144 RID: 324
		private DateTime utcTimeStamp = DateTime.UtcNow;
	}
}
