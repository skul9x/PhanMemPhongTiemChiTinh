using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000E2 RID: 226
	public class RawTimeStampLayout : IRawLayout
	{
		// Token: 0x0600067D RID: 1661 RVA: 0x0001380C File Offset: 0x0001280C
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp;
		}
	}
}
