using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Creates and manages instances of <see cref="T:NLog.Logger" /> objects.
	/// </summary>
	// Token: 0x020000E5 RID: 229
	public sealed class LogManager
	{
		/// <summary>
		/// Initializes static members of the LogManager class.
		/// </summary>
		// Token: 0x060006DE RID: 1758 RVA: 0x00013760 File Offset: 0x00011960
		static LogManager()
		{
			try
			{
				LogManager.SetupTerminationEvents();
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Warn("Error setting up termiation events: {0}", new object[]
				{
					ex
				});
			}
		}

		/// <summary>
		/// Prevents a default instance of the LogManager class from being created.
		/// </summary>
		// Token: 0x060006DF RID: 1759 RVA: 0x000137B4 File Offset: 0x000119B4
		private LogManager()
		{
		}

		/// <summary>
		/// Occurs when logging <see cref="P:NLog.LogManager.Configuration" /> changes.
		/// </summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060006E0 RID: 1760 RVA: 0x000137BC File Offset: 0x000119BC
		// (remove) Token: 0x060006E1 RID: 1761 RVA: 0x000137C9 File Offset: 0x000119C9
		public static event EventHandler<LoggingConfigurationChangedEventArgs> ConfigurationChanged
		{
			add
			{
				LogManager.globalFactory.ConfigurationChanged += value;
			}
			remove
			{
				LogManager.globalFactory.ConfigurationChanged -= value;
			}
		}

		/// <summary>
		/// Occurs when logging <see cref="P:NLog.LogManager.Configuration" /> gets reloaded.
		/// </summary>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060006E2 RID: 1762 RVA: 0x000137D6 File Offset: 0x000119D6
		// (remove) Token: 0x060006E3 RID: 1763 RVA: 0x000137E3 File Offset: 0x000119E3
		public static event EventHandler<LoggingConfigurationReloadedEventArgs> ConfigurationReloaded
		{
			add
			{
				LogManager.globalFactory.ConfigurationReloaded += value;
			}
			remove
			{
				LogManager.globalFactory.ConfigurationReloaded -= value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether NLog should throw exceptions. 
		/// By default exceptions are not thrown under any circumstances.
		/// </summary>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x000137F0 File Offset: 0x000119F0
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x000137FC File Offset: 0x000119FC
		public static bool ThrowExceptions
		{
			get
			{
				return LogManager.globalFactory.ThrowExceptions;
			}
			set
			{
				LogManager.globalFactory.ThrowExceptions = value;
			}
		}

		/// <summary>
		/// Gets or sets the current logging configuration.
		/// </summary>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00013809 File Offset: 0x00011A09
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x00013815 File Offset: 0x00011A15
		public static LoggingConfiguration Configuration
		{
			get
			{
				return LogManager.globalFactory.Configuration;
			}
			set
			{
				LogManager.globalFactory.Configuration = value;
			}
		}

		/// <summary>
		/// Gets or sets the global log threshold. Log events below this threshold are not logged.
		/// </summary>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00013822 File Offset: 0x00011A22
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0001382E File Offset: 0x00011A2E
		public static LogLevel GlobalThreshold
		{
			get
			{
				return LogManager.globalFactory.GlobalThreshold;
			}
			set
			{
				LogManager.globalFactory.GlobalThreshold = value;
			}
		}

		/// <summary>
		/// Gets the logger named after the currently-being-initialized class.
		/// </summary>
		/// <returns>The logger.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x060006EA RID: 1770 RVA: 0x0001383C File Offset: 0x00011A3C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static Logger GetCurrentClassLogger()
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return LogManager.globalFactory.GetLogger(stackFrame.GetMethod().DeclaringType.FullName);
		}

		/// <summary>
		/// Gets the logger named after the currently-being-initialized class.
		/// </summary>
		/// <param name="loggerType">The logger class. The class must inherit from <see cref="T:NLog.Logger" />.</param>
		/// <returns>The logger.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x060006EB RID: 1771 RVA: 0x0001386C File Offset: 0x00011A6C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static Logger GetCurrentClassLogger(Type loggerType)
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return LogManager.globalFactory.GetLogger(stackFrame.GetMethod().DeclaringType.FullName, loggerType);
		}

		/// <summary>
		/// Creates a logger that discards all log messages.
		/// </summary>
		/// <returns>Null logger which discards all log messages.</returns>
		// Token: 0x060006EC RID: 1772 RVA: 0x0001389C File Offset: 0x00011A9C
		public static Logger CreateNullLogger()
		{
			return LogManager.globalFactory.CreateNullLogger();
		}

		/// <summary>
		/// Gets the specified named logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <returns>The logger reference. Multiple calls to <c>GetLogger</c> with the same argument aren't guaranteed to return the same logger reference.</returns>
		// Token: 0x060006ED RID: 1773 RVA: 0x000138A8 File Offset: 0x00011AA8
		public static Logger GetLogger(string name)
		{
			return LogManager.globalFactory.GetLogger(name);
		}

		/// <summary>
		/// Gets the specified named logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <param name="loggerType">The logger class. The class must inherit from <see cref="T:NLog.Logger" />.</param>
		/// <returns>The logger reference. Multiple calls to <c>GetLogger</c> with the same argument aren't guaranteed to return the same logger reference.</returns>
		// Token: 0x060006EE RID: 1774 RVA: 0x000138B5 File Offset: 0x00011AB5
		public static Logger GetLogger(string name, Type loggerType)
		{
			return LogManager.globalFactory.GetLogger(name, loggerType);
		}

		/// <summary>
		/// Loops through all loggers previously returned by GetLogger.
		/// and recalculates their target and filter list. Useful after modifying the configuration programmatically
		/// to ensure that all loggers have been properly configured.
		/// </summary>
		// Token: 0x060006EF RID: 1775 RVA: 0x000138C3 File Offset: 0x00011AC3
		public static void ReconfigExistingLoggers()
		{
			LogManager.globalFactory.ReconfigExistingLoggers();
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		// Token: 0x060006F0 RID: 1776 RVA: 0x000138CF File Offset: 0x00011ACF
		public static void Flush()
		{
			LogManager.globalFactory.Flush();
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="timeout">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x060006F1 RID: 1777 RVA: 0x000138DB File Offset: 0x00011ADB
		public static void Flush(TimeSpan timeout)
		{
			LogManager.globalFactory.Flush(timeout);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="timeoutMilliseconds">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x060006F2 RID: 1778 RVA: 0x000138E8 File Offset: 0x00011AE8
		public static void Flush(int timeoutMilliseconds)
		{
			LogManager.globalFactory.Flush(timeoutMilliseconds);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060006F3 RID: 1779 RVA: 0x000138F5 File Offset: 0x00011AF5
		public static void Flush(AsyncContinuation asyncContinuation)
		{
			LogManager.globalFactory.Flush(asyncContinuation);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeout">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x060006F4 RID: 1780 RVA: 0x00013902 File Offset: 0x00011B02
		public static void Flush(AsyncContinuation asyncContinuation, TimeSpan timeout)
		{
			LogManager.globalFactory.Flush(asyncContinuation, timeout);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeoutMilliseconds">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x060006F5 RID: 1781 RVA: 0x00013910 File Offset: 0x00011B10
		public static void Flush(AsyncContinuation asyncContinuation, int timeoutMilliseconds)
		{
			LogManager.globalFactory.Flush(asyncContinuation, timeoutMilliseconds);
		}

		/// <summary>Decreases the log enable counter and if it reaches -1 
		/// the logs are disabled.</summary>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogManager.EnableLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogManager.DisableLogging" /> calls.</remarks>
		/// <returns>An object that iplements IDisposable whose Dispose() method
		/// reenables logging. To be used with C# <c>using ()</c> statement.</returns>
		// Token: 0x060006F6 RID: 1782 RVA: 0x0001391E File Offset: 0x00011B1E
		public static IDisposable DisableLogging()
		{
			return LogManager.globalFactory.DisableLogging();
		}

		/// <summary>Increases the log enable counter and if it reaches 0 the logs are disabled.</summary>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogManager.EnableLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogManager.DisableLogging" /> calls.</remarks>
		// Token: 0x060006F7 RID: 1783 RVA: 0x0001392A File Offset: 0x00011B2A
		public static void EnableLogging()
		{
			LogManager.globalFactory.EnableLogging();
		}

		/// <summary>
		/// Returns <see langword="true" /> if logging is currently enabled.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is currently enabled, 
		/// <see langword="false" /> otherwise.</returns>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogManager.EnableLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogManager.DisableLogging" /> calls.</remarks>
		// Token: 0x060006F8 RID: 1784 RVA: 0x00013936 File Offset: 0x00011B36
		public static bool IsLoggingEnabled()
		{
			return LogManager.globalFactory.IsLoggingEnabled();
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00013942 File Offset: 0x00011B42
		private static void SetupTerminationEvents()
		{
			AppDomain.CurrentDomain.ProcessExit += LogManager.TurnOffLogging;
			AppDomain.CurrentDomain.DomainUnload += LogManager.TurnOffLogging;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00013970 File Offset: 0x00011B70
		private static void TurnOffLogging(object sender, EventArgs args)
		{
			InternalLogger.Info("Shutting down logging...");
			LogManager.Configuration = null;
			InternalLogger.Info("Logger has been shut down.");
		}

		// Token: 0x0400020B RID: 523
		private static readonly LogFactory globalFactory = new LogFactory();
	}
}
