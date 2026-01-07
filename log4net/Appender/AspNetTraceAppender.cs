using System;
using System.Web;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x0200008C RID: 140
	public class AspNetTraceAppender : AppenderSkeleton
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0000C3EC File Offset: 0x0000B3EC
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (HttpContext.Current != null && HttpContext.Current.Trace.IsEnabled)
			{
				if (loggingEvent.Level >= Level.Warn)
				{
					HttpContext.Current.Trace.Warn(loggingEvent.LoggerName, base.RenderLoggingEvent(loggingEvent));
					return;
				}
				HttpContext.Current.Trace.Write(loggingEvent.LoggerName, base.RenderLoggingEvent(loggingEvent));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000C45C File Offset: 0x0000B45C
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}
	}
}
