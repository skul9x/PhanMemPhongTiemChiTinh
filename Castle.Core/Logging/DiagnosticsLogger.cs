using System;
using System.Diagnostics;

namespace Castle.Core.Logging
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class DiagnosticsLogger : LevelFilteredLogger, IDisposable
	{
		// Token: 0x06000108 RID: 264 RVA: 0x00003217 File Offset: 0x00002217
		public DiagnosticsLogger(string logName) : this(logName, "default")
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00003225 File Offset: 0x00002225
		public DiagnosticsLogger(string logName, string source) : base(LoggerLevel.Debug)
		{
			if (!EventLog.SourceExists(source))
			{
				EventLog.CreateEventSource(source, logName);
			}
			this.eventLog = new EventLog(logName);
			this.eventLog.Source = source;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00003258 File Offset: 0x00002258
		public DiagnosticsLogger(string logName, string machineName, string source)
		{
			if (!EventLog.SourceExists(source, machineName))
			{
				EventLog.CreateEventSource(new EventSourceCreationData(source, logName)
				{
					MachineName = machineName
				});
			}
			this.eventLog = new EventLog(logName, machineName, source);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00003298 File Offset: 0x00002298
		~DiagnosticsLogger()
		{
			this.Close(false);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000032C8 File Offset: 0x000022C8
		public void Dispose()
		{
			this.Close(true);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000032D1 File Offset: 0x000022D1
		public void Close()
		{
			this.Close(true);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000032DA File Offset: 0x000022DA
		protected void Close(bool supressFinalize)
		{
			if (supressFinalize)
			{
				GC.SuppressFinalize(this);
			}
			if (this.eventLog != null)
			{
				this.eventLog.Close();
				this.eventLog = null;
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000032FF File Offset: 0x000022FF
		public override ILogger CreateChildLogger(string newName)
		{
			return new DiagnosticsLogger(this.eventLog.Log, this.eventLog.MachineName, this.eventLog.Source);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00003328 File Offset: 0x00002328
		protected override void Log(LoggerLevel level, string name, string message, Exception exception)
		{
			if (this.eventLog == null)
			{
				return;
			}
			EventLogEntryType type = this.TranslateLevel(level);
			string message2;
			if (exception == null)
			{
				message2 = string.Format("[{0}] '{1}' message: {2}", level.ToString(), name, message);
			}
			else
			{
				message2 = string.Format("[{0}] '{1}' message: {2} exception: {3} {4} {5}", new object[]
				{
					level.ToString(),
					name,
					message,
					exception.GetType(),
					exception.Message,
					exception.StackTrace
				});
			}
			this.eventLog.WriteEntry(message2, type);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000033B8 File Offset: 0x000023B8
		private EventLogEntryType TranslateLevel(LoggerLevel level)
		{
			switch (level)
			{
			case LoggerLevel.Fatal:
			case LoggerLevel.Error:
				return EventLogEntryType.Error;
			case LoggerLevel.Warn:
				return EventLogEntryType.Warning;
			default:
				return EventLogEntryType.Information;
			}
		}

		// Token: 0x04000023 RID: 35
		private EventLog eventLog;
	}
}
