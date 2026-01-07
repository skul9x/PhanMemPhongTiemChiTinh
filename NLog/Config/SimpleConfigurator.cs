using System;
using NLog.Targets;

namespace NLog.Config
{
	/// <summary>
	/// Provides simple programmatic configuration API used for trivial logging cases.
	/// </summary>
	// Token: 0x02000039 RID: 57
	public static class SimpleConfigurator
	{
		/// <summary>
		/// Configures NLog for console logging so that all messages above and including
		/// the <see cref="F:NLog.LogLevel.Info" /> level are output to the console.
		/// </summary>
		// Token: 0x06000188 RID: 392 RVA: 0x00005F9D File Offset: 0x0000419D
		public static void ConfigureForConsoleLogging()
		{
			SimpleConfigurator.ConfigureForConsoleLogging(LogLevel.Info);
		}

		/// <summary>
		/// Configures NLog for console logging so that all messages above and including
		/// the specified level are output to the console.
		/// </summary>
		/// <param name="minLevel">The minimal logging level.</param>
		// Token: 0x06000189 RID: 393 RVA: 0x00005FAC File Offset: 0x000041AC
		public static void ConfigureForConsoleLogging(LogLevel minLevel)
		{
			ConsoleTarget target = new ConsoleTarget();
			LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
			LoggingRule item = new LoggingRule("*", minLevel, target);
			loggingConfiguration.LoggingRules.Add(item);
			LogManager.Configuration = loggingConfiguration;
		}

		/// <summary>
		/// Configures NLog for to log to the specified target so that all messages 
		/// above and including the <see cref="F:NLog.LogLevel.Info" /> level are output.
		/// </summary>
		/// <param name="target">The target to log all messages to.</param>
		// Token: 0x0600018A RID: 394 RVA: 0x00005FE4 File Offset: 0x000041E4
		public static void ConfigureForTargetLogging(Target target)
		{
			SimpleConfigurator.ConfigureForTargetLogging(target, LogLevel.Info);
		}

		/// <summary>
		/// Configures NLog for to log to the specified target so that all messages 
		/// above and including the specified level are output.
		/// </summary>
		/// <param name="target">The target to log all messages to.</param>
		/// <param name="minLevel">The minimal logging level.</param>
		// Token: 0x0600018B RID: 395 RVA: 0x00005FF4 File Offset: 0x000041F4
		public static void ConfigureForTargetLogging(Target target, LogLevel minLevel)
		{
			LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
			LoggingRule item = new LoggingRule("*", minLevel, target);
			loggingConfiguration.LoggingRules.Add(item);
			LogManager.Configuration = loggingConfiguration;
		}

		/// <summary>
		/// Configures NLog for file logging so that all messages above and including
		/// the <see cref="F:NLog.LogLevel.Info" /> level are written to the specified file.
		/// </summary>
		/// <param name="fileName">Log file name.</param>
		// Token: 0x0600018C RID: 396 RVA: 0x00006026 File Offset: 0x00004226
		public static void ConfigureForFileLogging(string fileName)
		{
			SimpleConfigurator.ConfigureForFileLogging(fileName, LogLevel.Info);
		}

		/// <summary>
		/// Configures NLog for file logging so that all messages above and including
		/// the specified level are written to the specified file.
		/// </summary>
		/// <param name="fileName">Log file name.</param>
		/// <param name="minLevel">The minimal logging level.</param>
		// Token: 0x0600018D RID: 397 RVA: 0x00006034 File Offset: 0x00004234
		public static void ConfigureForFileLogging(string fileName, LogLevel minLevel)
		{
			SimpleConfigurator.ConfigureForTargetLogging(new FileTarget
			{
				FileName = fileName
			}, minLevel);
		}
	}
}
