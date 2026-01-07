using System;
using System.Globalization;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000BF RID: 191
	internal sealed class NewLinePatternConverter : LiteralPatternConverter, IOptionHandler
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x00010FE4 File Offset: 0x0000FFE4
		public void ActivateOptions()
		{
			if (string.Compare(this.Option, "DOS", true, CultureInfo.InvariantCulture) == 0)
			{
				this.Option = "\r\n";
				return;
			}
			if (string.Compare(this.Option, "UNIX", true, CultureInfo.InvariantCulture) == 0)
			{
				this.Option = "\n";
				return;
			}
			this.Option = SystemInfo.NewLine;
		}
	}
}
