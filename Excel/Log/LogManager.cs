using System;
using System.Collections.Generic;

namespace Excel.Log
{
	// Token: 0x02000047 RID: 71
	public static class LogManager
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x00007C28 File Offset: 0x00005E28
		public static ILog Log<T>(T type)
		{
			string fullName = typeof(T).FullName;
			return LogManager.Log(fullName);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00007C4C File Offset: 0x00005E4C
		public static ILog Log(string objectName)
		{
			ILog log = null;
			if (LogManager._dictionary.ContainsKey(objectName))
			{
				log = LogManager._dictionary[objectName];
			}
			if (log == null)
			{
				lock (LogManager._sync)
				{
					log = Excel.Log.Log.GetLoggerFor(objectName);
					LogManager._dictionary.Add(objectName, log);
				}
			}
			return log;
		}

		// Token: 0x04000186 RID: 390
		private static readonly Dictionary<string, ILog> _dictionary = new Dictionary<string, ILog>();

		// Token: 0x04000187 RID: 391
		private static object _sync = new object();
	}
}
