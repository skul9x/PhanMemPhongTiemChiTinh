using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x02000044 RID: 68
	public class SimpleLayout : LayoutSkeleton
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x000051B4 File Offset: 0x000041B4
		public SimpleLayout()
		{
			this.IgnoresException = true;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000051C3 File Offset: 0x000041C3
		public override void ActivateOptions()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000051C5 File Offset: 0x000041C5
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			writer.Write(loggingEvent.Level.DisplayName);
			writer.Write(" - ");
			loggingEvent.WriteRenderedMessage(writer);
			writer.WriteLine();
		}
	}
}
