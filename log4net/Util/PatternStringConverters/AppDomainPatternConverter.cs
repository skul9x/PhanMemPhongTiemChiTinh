using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000CC RID: 204
	internal sealed class AppDomainPatternConverter : PatternConverter
	{
		// Token: 0x0600060C RID: 1548 RVA: 0x00012361 File Offset: 0x00011361
		protected override void Convert(TextWriter writer, object state)
		{
			writer.Write(SystemInfo.ApplicationFriendlyName);
		}
	}
}
