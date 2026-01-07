using System;
using System.Diagnostics;

namespace log4net.Util
{
	// Token: 0x020000CD RID: 205
	public sealed class LogLog
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x00012376 File Offset: 0x00011376
		private LogLog()
		{
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00012380 File Offset: 0x00011380
		static LogLog()
		{
			try
			{
				LogLog.InternalDebugging = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Debug"), false);
				LogLog.QuietMode = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Quiet"), false);
			}
			catch (Exception exception)
			{
				LogLog.Error("LogLog: Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", exception);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x000123D8 File Offset: 0x000113D8
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x000123DF File Offset: 0x000113DF
		public static bool InternalDebugging
		{
			get
			{
				return LogLog.s_debugEnabled;
			}
			set
			{
				LogLog.s_debugEnabled = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x000123E7 File Offset: 0x000113E7
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x000123EE File Offset: 0x000113EE
		public static bool QuietMode
		{
			get
			{
				return LogLog.s_quietMode;
			}
			set
			{
				LogLog.s_quietMode = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x000123F6 File Offset: 0x000113F6
		public static bool IsDebugEnabled
		{
			get
			{
				return LogLog.s_debugEnabled && !LogLog.s_quietMode;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00012409 File Offset: 0x00011409
		public static void Debug(string message)
		{
			if (LogLog.IsDebugEnabled)
			{
				LogLog.EmitOutLine("log4net: " + message);
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00012422 File Offset: 0x00011422
		public static void Debug(string message, Exception exception)
		{
			if (LogLog.IsDebugEnabled)
			{
				LogLog.EmitOutLine("log4net: " + message);
				if (exception != null)
				{
					LogLog.EmitOutLine(exception.ToString());
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00012449 File Offset: 0x00011449
		public static bool IsWarnEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00012453 File Offset: 0x00011453
		public static void Warn(string message)
		{
			if (LogLog.IsWarnEnabled)
			{
				LogLog.EmitErrorLine("log4net:WARN " + message);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001246C File Offset: 0x0001146C
		public static void Warn(string message, Exception exception)
		{
			if (LogLog.IsWarnEnabled)
			{
				LogLog.EmitErrorLine("log4net:WARN " + message);
				if (exception != null)
				{
					LogLog.EmitErrorLine(exception.ToString());
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00012493 File Offset: 0x00011493
		public static bool IsErrorEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001249D File Offset: 0x0001149D
		public static void Error(string message)
		{
			if (LogLog.IsErrorEnabled)
			{
				LogLog.EmitErrorLine("log4net:ERROR " + message);
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x000124B6 File Offset: 0x000114B6
		public static void Error(string message, Exception exception)
		{
			if (LogLog.IsErrorEnabled)
			{
				LogLog.EmitErrorLine("log4net:ERROR " + message);
				if (exception != null)
				{
					LogLog.EmitErrorLine(exception.ToString());
				}
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000124E0 File Offset: 0x000114E0
		private static void EmitOutLine(string message)
		{
			try
			{
				Console.Out.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00012514 File Offset: 0x00011514
		private static void EmitErrorLine(string message)
		{
			try
			{
				Console.Error.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x04000225 RID: 549
		private const string PREFIX = "log4net: ";

		// Token: 0x04000226 RID: 550
		private const string ERR_PREFIX = "log4net:ERROR ";

		// Token: 0x04000227 RID: 551
		private const string WARN_PREFIX = "log4net:WARN ";

		// Token: 0x04000228 RID: 552
		private static bool s_debugEnabled;

		// Token: 0x04000229 RID: 553
		private static bool s_quietMode;
	}
}
