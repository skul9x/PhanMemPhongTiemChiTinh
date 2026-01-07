using System;
using log4net.Core;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	// Token: 0x02000017 RID: 23
	[TypeConverter(typeof(RawLayoutConverter))]
	public interface IRawLayout
	{
		// Token: 0x0600009B RID: 155
		object Format(LoggingEvent loggingEvent);
	}
}
