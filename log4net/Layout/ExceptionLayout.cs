using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x02000075 RID: 117
	public class ExceptionLayout : LayoutSkeleton
	{
		// Token: 0x06000328 RID: 808 RVA: 0x0000A708 File Offset: 0x00009708
		public ExceptionLayout()
		{
			this.IgnoresException = false;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000A717 File Offset: 0x00009717
		public override void ActivateOptions()
		{
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000A719 File Offset: 0x00009719
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			writer.Write(loggingEvent.GetExceptionString());
		}
	}
}
