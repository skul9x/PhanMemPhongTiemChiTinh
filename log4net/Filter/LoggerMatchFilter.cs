using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x0200005C RID: 92
	public class LoggerMatchFilter : FilterSkeleton
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000240 RID: 576 RVA: 0x000068FD File Offset: 0x000058FD
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00006905 File Offset: 0x00005905
		public bool AcceptOnMatch
		{
			get
			{
				return this.m_acceptOnMatch;
			}
			set
			{
				this.m_acceptOnMatch = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000690E File Offset: 0x0000590E
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00006916 File Offset: 0x00005916
		public string LoggerToMatch
		{
			get
			{
				return this.m_loggerToMatch;
			}
			set
			{
				this.m_loggerToMatch = value;
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00006920 File Offset: 0x00005920
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_loggerToMatch == null || this.m_loggerToMatch.Length == 0 || !loggingEvent.LoggerName.StartsWith(this.m_loggerToMatch))
			{
				return FilterDecision.Neutral;
			}
			if (this.m_acceptOnMatch)
			{
				return FilterDecision.Accept;
			}
			return FilterDecision.Deny;
		}

		// Token: 0x04000097 RID: 151
		private bool m_acceptOnMatch = true;

		// Token: 0x04000098 RID: 152
		private string m_loggerToMatch;
	}
}
