using System;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000089 RID: 137
	public struct LoggingEventData
	{
		// Token: 0x04000131 RID: 305
		public string LoggerName;

		// Token: 0x04000132 RID: 306
		public Level Level;

		// Token: 0x04000133 RID: 307
		public string Message;

		// Token: 0x04000134 RID: 308
		public string ThreadName;

		// Token: 0x04000135 RID: 309
		public DateTime TimeStamp;

		// Token: 0x04000136 RID: 310
		public LocationInfo LocationInfo;

		// Token: 0x04000137 RID: 311
		public string UserName;

		// Token: 0x04000138 RID: 312
		public string Identity;

		// Token: 0x04000139 RID: 313
		public string ExceptionString;

		// Token: 0x0400013A RID: 314
		public string Domain;

		// Token: 0x0400013B RID: 315
		public PropertiesDictionary Properties;
	}
}
