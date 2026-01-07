using System;

namespace log4net.Core
{
	// Token: 0x02000036 RID: 54
	public class LevelEvaluator : ITriggeringEventEvaluator
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00004C6F File Offset: 0x00003C6F
		public LevelEvaluator() : this(Level.Off)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00004C7C File Offset: 0x00003C7C
		public LevelEvaluator(Level threshold)
		{
			if (threshold == null)
			{
				throw new ArgumentNullException("threshold");
			}
			this.m_threshold = threshold;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00004C9F File Offset: 0x00003C9F
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00004CA7 File Offset: 0x00003CA7
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00004CB0 File Offset: 0x00003CB0
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			return loggingEvent.Level >= this.m_threshold;
		}

		// Token: 0x0400006B RID: 107
		private Level m_threshold;
	}
}
