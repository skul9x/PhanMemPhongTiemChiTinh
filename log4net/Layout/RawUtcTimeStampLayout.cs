using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000FA RID: 250
	public class RawUtcTimeStampLayout : IRawLayout
	{
		// Token: 0x06000723 RID: 1827 RVA: 0x000159C8 File Offset: 0x000149C8
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp.ToUniversalTime();
		}
	}
}
