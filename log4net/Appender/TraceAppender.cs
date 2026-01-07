using System;
using System.Diagnostics;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x020000C7 RID: 199
	public class TraceAppender : AppenderSkeleton
	{
		// Token: 0x060005D3 RID: 1491 RVA: 0x00011975 File Offset: 0x00010975
		public TraceAppender()
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00011984 File Offset: 0x00010984
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public TraceAppender(ILayout layout)
		{
			this.Layout = layout;
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001199A File Offset: 0x0001099A
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x000119A2 File Offset: 0x000109A2
		public bool ImmediateFlush
		{
			get
			{
				return this.m_immediateFlush;
			}
			set
			{
				this.m_immediateFlush = value;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000119AB File Offset: 0x000109AB
		protected override void Append(LoggingEvent loggingEvent)
		{
			Trace.Write(base.RenderLoggingEvent(loggingEvent), loggingEvent.LoggerName);
			if (this.m_immediateFlush)
			{
				Trace.Flush();
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x000119CC File Offset: 0x000109CC
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400020F RID: 527
		private bool m_immediateFlush = true;
	}
}
