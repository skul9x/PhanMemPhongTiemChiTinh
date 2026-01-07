using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000076 RID: 118
	public class LevelRangeFilter : FilterSkeleton
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000A744 File Offset: 0x00009744
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000A74C File Offset: 0x0000974C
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

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000A755 File Offset: 0x00009755
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0000A75D File Offset: 0x0000975D
		public Level LevelMin
		{
			get
			{
				return this.m_levelMin;
			}
			set
			{
				this.m_levelMin = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000A766 File Offset: 0x00009766
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000A76E File Offset: 0x0000976E
		public Level LevelMax
		{
			get
			{
				return this.m_levelMax;
			}
			set
			{
				this.m_levelMax = value;
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000A778 File Offset: 0x00009778
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_levelMin != null && loggingEvent.Level < this.m_levelMin)
			{
				return FilterDecision.Deny;
			}
			if (this.m_levelMax != null && loggingEvent.Level > this.m_levelMax)
			{
				return FilterDecision.Deny;
			}
			if (this.m_acceptOnMatch)
			{
				return FilterDecision.Accept;
			}
			return FilterDecision.Neutral;
		}

		// Token: 0x0400010B RID: 267
		private bool m_acceptOnMatch = true;

		// Token: 0x0400010C RID: 268
		private Level m_levelMin;

		// Token: 0x0400010D RID: 269
		private Level m_levelMax;
	}
}
