using System;
using System.Collections;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x020000DB RID: 219
	public class MemoryAppender : AppenderSkeleton
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x00012F5A File Offset: 0x00011F5A
		public MemoryAppender()
		{
			this.m_eventsList = new ArrayList();
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00012F78 File Offset: 0x00011F78
		public virtual LoggingEvent[] GetEvents()
		{
			return (LoggingEvent[])this.m_eventsList.ToArray(typeof(LoggingEvent));
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00012F94 File Offset: 0x00011F94
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00012FA3 File Offset: 0x00011FA3
		[Obsolete("Use Fix property")]
		public virtual bool OnlyFixPartialEventData
		{
			get
			{
				return this.Fix == FixFlags.Partial;
			}
			set
			{
				if (value)
				{
					this.Fix = FixFlags.Partial;
					return;
				}
				this.Fix = FixFlags.All;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00012FBF File Offset: 0x00011FBF
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00012FC7 File Offset: 0x00011FC7
		public virtual FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.m_fixFlags = value;
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00012FD0 File Offset: 0x00011FD0
		protected override void Append(LoggingEvent loggingEvent)
		{
			loggingEvent.Fix = this.Fix;
			this.m_eventsList.Add(loggingEvent);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00012FEB File Offset: 0x00011FEB
		public virtual void Clear()
		{
			this.m_eventsList.Clear();
		}

		// Token: 0x0400023C RID: 572
		protected ArrayList m_eventsList;

		// Token: 0x0400023D RID: 573
		protected FixFlags m_fixFlags = FixFlags.All;
	}
}
