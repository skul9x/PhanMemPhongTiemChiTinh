using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x0200005A RID: 90
	public interface IFilter : IOptionHandler
	{
		// Token: 0x06000237 RID: 567
		FilterDecision Decide(LoggingEvent loggingEvent);

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000238 RID: 568
		// (set) Token: 0x06000239 RID: 569
		IFilter Next { get; set; }
	}
}
