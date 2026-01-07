using System;
using System.IO;

namespace log4net.DateFormatter
{
	// Token: 0x02000033 RID: 51
	public interface IDateFormatter
	{
		// Token: 0x06000168 RID: 360
		void FormatDate(DateTime dateToFormat, TextWriter writer);
	}
}
