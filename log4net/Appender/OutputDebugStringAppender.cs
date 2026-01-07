using System;
using System.Runtime.InteropServices;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x0200010A RID: 266
	public class OutputDebugStringAppender : AppenderSkeleton
	{
		// Token: 0x06000777 RID: 1911 RVA: 0x000161B3 File Offset: 0x000151B3
		protected override void Append(LoggingEvent loggingEvent)
		{
			OutputDebugStringAppender.OutputDebugString(base.RenderLoggingEvent(loggingEvent));
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x000161C1 File Offset: 0x000151C1
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000779 RID: 1913
		[DllImport("Kernel32.dll")]
		protected static extern void OutputDebugString(string message);
	}
}
