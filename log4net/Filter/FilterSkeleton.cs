using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x0200005B RID: 91
	public abstract class FilterSkeleton : IFilter, IOptionHandler
	{
		// Token: 0x0600023A RID: 570 RVA: 0x000068D3 File Offset: 0x000058D3
		public virtual void ActivateOptions()
		{
		}

		// Token: 0x0600023B RID: 571
		public abstract FilterDecision Decide(LoggingEvent loggingEvent);

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600023C RID: 572 RVA: 0x000068D5 File Offset: 0x000058D5
		// (set) Token: 0x0600023D RID: 573 RVA: 0x000068DD File Offset: 0x000058DD
		public IFilter Next
		{
			get
			{
				return this.m_next;
			}
			set
			{
				this.m_next = value;
			}
		}

		// Token: 0x04000096 RID: 150
		private IFilter m_next;
	}
}
