using System;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace AppLogger
{
	// Token: 0x02000007 RID: 7
	public class NLogAction
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002198 File Offset: 0x00000398
		private static Logger GetLogger()
		{
			Logger currentClassLogger;
			if (LogManager.Configuration == null)
			{
				NLogAction.LogConfig();
				currentClassLogger = LogManager.GetCurrentClassLogger();
			}
			else
			{
				currentClassLogger = LogManager.GetCurrentClassLogger();
			}
			return currentClassLogger;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000021D8 File Offset: 0x000003D8
		private static void LogConfig()
		{
			try
			{
				LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
				FileTarget target = new FileTarget
				{
					FileName = "${basedir}/AppLogs/${date:format=yy}${date:format=MM}${date:format=dd}/${logger}.log",
					Layout = "${date:format=dd/MM/yyy HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}",
					ArchiveAboveSize = 5242880L
				};
				loggingConfiguration.AddTarget("file", target);
				loggingConfiguration.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, target));
				LogManager.Configuration = loggingConfiguration;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000005 RID: 5
		public static Logger Log = NLogAction.GetLogger();
	}
}
