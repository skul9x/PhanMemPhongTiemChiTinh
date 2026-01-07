using System;
using Excel.Log.Logger;

namespace Excel.Log
{
	// Token: 0x02000046 RID: 70
	public static class Log
	{
		// Token: 0x060001DD RID: 477 RVA: 0x00007BBA File Offset: 0x00005DBA
		public static void InitializeWith<T>() where T : ILog, new()
		{
			Log._logType = typeof(T);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00007BCB File Offset: 0x00005DCB
		public static void InitializeWith(ILog loggerType)
		{
			Log._logType = loggerType.GetType();
			Log._logger = loggerType;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00007BE0 File Offset: 0x00005DE0
		public static ILog GetLoggerFor(string objectName)
		{
			ILog log = Log._logger;
			if (Log._logger == null)
			{
				log = (Activator.CreateInstance(Log._logType) as ILog);
				if (log != null)
				{
					log.InitializeFor(objectName);
				}
			}
			return log;
		}

		// Token: 0x04000184 RID: 388
		private static Type _logType = typeof(NullLog);

		// Token: 0x04000185 RID: 389
		private static ILog _logger;
	}
}
