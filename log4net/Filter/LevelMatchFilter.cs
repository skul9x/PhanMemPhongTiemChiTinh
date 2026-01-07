using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x020000FE RID: 254
	public class LevelMatchFilter : FilterSkeleton
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00015A3E File Offset: 0x00014A3E
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x00015A46 File Offset: 0x00014A46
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

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00015A4F File Offset: 0x00014A4F
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00015A57 File Offset: 0x00014A57
		public Level LevelToMatch
		{
			get
			{
				return this.m_levelToMatch;
			}
			set
			{
				this.m_levelToMatch = value;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00015A60 File Offset: 0x00014A60
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (!(this.m_levelToMatch != null) || !(this.m_levelToMatch == loggingEvent.Level))
			{
				return FilterDecision.Neutral;
			}
			if (!this.m_acceptOnMatch)
			{
				return FilterDecision.Deny;
			}
			return FilterDecision.Accept;
		}

		// Token: 0x0400028A RID: 650
		private bool m_acceptOnMatch = true;

		// Token: 0x0400028B RID: 651
		private Level m_levelToMatch;
	}
}
