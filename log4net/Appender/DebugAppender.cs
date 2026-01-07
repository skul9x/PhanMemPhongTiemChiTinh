using System;
using System.Diagnostics;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x0200004F RID: 79
	public class DebugAppender : AppenderSkeleton
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x00005CDC File Offset: 0x00004CDC
		public DebugAppender()
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00005CEB File Offset: 0x00004CEB
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public DebugAppender(ILayout layout)
		{
			this.Layout = layout;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00005D01 File Offset: 0x00004D01
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00005D09 File Offset: 0x00004D09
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

		// Token: 0x060001F5 RID: 501 RVA: 0x00005D12 File Offset: 0x00004D12
		protected override void Append(LoggingEvent loggingEvent)
		{
			Debug.Write(base.RenderLoggingEvent(loggingEvent), loggingEvent.LoggerName);
			if (this.m_immediateFlush)
			{
				Debug.Flush();
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00005D33 File Offset: 0x00004D33
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000089 RID: 137
		private bool m_immediateFlush = true;
	}
}
