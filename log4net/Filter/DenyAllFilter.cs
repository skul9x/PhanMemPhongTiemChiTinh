using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x020000D8 RID: 216
	public sealed class DenyAllFilter : FilterSkeleton
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00012ED5 File Offset: 0x00011ED5
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			return FilterDecision.Deny;
		}
	}
}
