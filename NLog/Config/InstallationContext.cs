using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace NLog.Config
{
	/// <summary>
	/// Provides context for install/uninstall operations.
	/// </summary>
	// Token: 0x0200002F RID: 47
	public sealed class InstallationContext : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.InstallationContext" /> class.
		/// </summary>
		// Token: 0x06000129 RID: 297 RVA: 0x00004D5E File Offset: 0x00002F5E
		public InstallationContext() : this(TextWriter.Null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.InstallationContext" /> class.
		/// </summary>
		/// <param name="logOutput">The log output.</param>
		// Token: 0x0600012A RID: 298 RVA: 0x00004D6B File Offset: 0x00002F6B
		public InstallationContext(TextWriter logOutput)
		{
			this.LogOutput = logOutput;
			this.Parameters = new Dictionary<string, string>();
			this.LogLevel = LogLevel.Info;
		}

		/// <summary>
		/// Gets or sets the installation log level.
		/// </summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00004D90 File Offset: 0x00002F90
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00004D98 File Offset: 0x00002F98
		public LogLevel LogLevel { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore failures during installation.
		/// </summary>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00004DA1 File Offset: 0x00002FA1
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00004DA9 File Offset: 0x00002FA9
		public bool IgnoreFailures { get; set; }

		/// <summary>
		/// Gets the installation parameters.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00004DB2 File Offset: 0x00002FB2
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00004DBA File Offset: 0x00002FBA
		public IDictionary<string, string> Parameters { get; private set; }

		/// <summary>
		/// Gets or sets the log output.
		/// </summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00004DC3 File Offset: 0x00002FC3
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00004DCB File Offset: 0x00002FCB
		public TextWriter LogOutput { get; set; }

		/// <summary>
		/// Logs the specified trace message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="arguments">The arguments.</param>
		// Token: 0x06000133 RID: 307 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public void Trace([Localizable(false)] string message, params object[] arguments)
		{
			this.Log(LogLevel.Trace, message, arguments);
		}

		/// <summary>
		/// Logs the specified debug message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="arguments">The arguments.</param>
		// Token: 0x06000134 RID: 308 RVA: 0x00004DE3 File Offset: 0x00002FE3
		public void Debug([Localizable(false)] string message, params object[] arguments)
		{
			this.Log(LogLevel.Debug, message, arguments);
		}

		/// <summary>
		/// Logs the specified informational message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="arguments">The arguments.</param>
		// Token: 0x06000135 RID: 309 RVA: 0x00004DF2 File Offset: 0x00002FF2
		public void Info([Localizable(false)] string message, params object[] arguments)
		{
			this.Log(LogLevel.Info, message, arguments);
		}

		/// <summary>
		/// Logs the specified warning message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="arguments">The arguments.</param>
		// Token: 0x06000136 RID: 310 RVA: 0x00004E01 File Offset: 0x00003001
		public void Warning([Localizable(false)] string message, params object[] arguments)
		{
			this.Log(LogLevel.Warn, message, arguments);
		}

		/// <summary>
		/// Logs the specified error message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="arguments">The arguments.</param>
		// Token: 0x06000137 RID: 311 RVA: 0x00004E10 File Offset: 0x00003010
		public void Error([Localizable(false)] string message, params object[] arguments)
		{
			this.Log(LogLevel.Error, message, arguments);
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06000138 RID: 312 RVA: 0x00004E1F File Offset: 0x0000301F
		public void Dispose()
		{
			if (this.LogOutput != null)
			{
				this.LogOutput.Close();
				this.LogOutput = null;
			}
		}

		/// <summary>
		/// Creates the log event which can be used to render layouts during installation/uninstallations.
		/// </summary>
		/// <returns>Log event info object.</returns>
		// Token: 0x06000139 RID: 313 RVA: 0x00004E3C File Offset: 0x0000303C
		public LogEventInfo CreateLogEvent()
		{
			LogEventInfo logEventInfo = LogEventInfo.CreateNullEvent();
			foreach (KeyValuePair<string, string> keyValuePair in this.Parameters)
			{
				logEventInfo.Properties.Add(keyValuePair.Key, keyValuePair.Value);
			}
			return logEventInfo;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00004EA4 File Offset: 0x000030A4
		private void Log(LogLevel logLevel, [Localizable(false)] string message, object[] arguments)
		{
			if (logLevel >= this.LogLevel)
			{
				if (arguments != null && arguments.Length > 0)
				{
					message = string.Format(CultureInfo.InvariantCulture, message, arguments);
				}
				ConsoleColor foregroundColor = Console.ForegroundColor;
				Console.ForegroundColor = InstallationContext.logLevel2ConsoleColor[logLevel];
				try
				{
					this.LogOutput.WriteLine(message);
				}
				finally
				{
					Console.ForegroundColor = foregroundColor;
				}
			}
		}

		/// <summary>
		/// Mapping between log levels and console output colors.
		/// </summary>
		// Token: 0x04000060 RID: 96
		private static readonly Dictionary<LogLevel, ConsoleColor> logLevel2ConsoleColor = new Dictionary<LogLevel, ConsoleColor>
		{
			{
				LogLevel.Trace,
				ConsoleColor.DarkGray
			},
			{
				LogLevel.Debug,
				ConsoleColor.Gray
			},
			{
				LogLevel.Info,
				ConsoleColor.White
			},
			{
				LogLevel.Warn,
				ConsoleColor.Yellow
			},
			{
				LogLevel.Error,
				ConsoleColor.Red
			},
			{
				LogLevel.Fatal,
				ConsoleColor.DarkRed
			}
		};
	}
}
