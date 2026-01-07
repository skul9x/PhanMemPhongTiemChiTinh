using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x02000042 RID: 66
	public interface ILayout
	{
		// Token: 0x060001A7 RID: 423
		void Format(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001A8 RID: 424
		string ContentType { get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001A9 RID: 425
		string Header { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001AA RID: 426
		string Footer { get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001AB RID: 427
		bool IgnoresException { get; }
	}
}
