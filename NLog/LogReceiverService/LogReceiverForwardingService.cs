using System;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Implementation of <see cref="T:NLog.LogReceiverService.ILogReceiverServer" /> which forwards received logs through <see cref="T:NLog.LogManager" /> or a given <see cref="T:NLog.LogFactory" />.
	/// </summary>
	// Token: 0x020000E9 RID: 233
	public class LogReceiverForwardingService : ILogReceiverServer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.LogReceiverForwardingService" /> class.
		/// </summary>
		// Token: 0x06000702 RID: 1794 RVA: 0x0001398C File Offset: 0x00011B8C
		public LogReceiverForwardingService() : this(null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.LogReceiverForwardingService" /> class.
		/// </summary>
		/// <param name="logFactory">The log factory.</param>
		// Token: 0x06000703 RID: 1795 RVA: 0x00013995 File Offset: 0x00011B95
		public LogReceiverForwardingService(LogFactory logFactory)
		{
			this.logFactory = logFactory;
		}

		/// <summary>
		/// Processes the log messages.
		/// </summary>
		/// <param name="events">The events to process.</param>
		// Token: 0x06000704 RID: 1796 RVA: 0x000139A4 File Offset: 0x00011BA4
		public void ProcessLogMessages(NLogEvents events)
		{
			DateTime dateTime = new DateTime(events.BaseTimeUtc, DateTimeKind.Utc);
			LogEventInfo[] array = new LogEventInfo[events.Events.Length];
			for (int i = 0; i < events.Events.Length; i++)
			{
				NLogEvent nlogEvent = events.Events[i];
				LogLevel level = LogLevel.FromOrdinal(nlogEvent.LevelOrdinal);
				string loggerName = events.Strings[nlogEvent.LoggerOrdinal];
				LogEventInfo logEventInfo = new LogEventInfo();
				logEventInfo.Level = level;
				logEventInfo.LoggerName = loggerName;
				logEventInfo.TimeStamp = dateTime.AddTicks(nlogEvent.TimeDelta);
				logEventInfo.Message = events.Strings[nlogEvent.MessageOrdinal];
				logEventInfo.Properties.Add("ClientName", events.ClientName);
				for (int j = 0; j < events.LayoutNames.Count; j++)
				{
					logEventInfo.Properties.Add(events.LayoutNames[j], nlogEvent.Values[j]);
				}
				array[i] = logEventInfo;
			}
			this.ProcessLogMessages(array);
		}

		/// <summary>
		/// Processes the log messages.
		/// </summary>
		/// <param name="logEvents">The log events.</param>
		// Token: 0x06000705 RID: 1797 RVA: 0x00013ABC File Offset: 0x00011CBC
		protected virtual void ProcessLogMessages(LogEventInfo[] logEvents)
		{
			Logger logger = null;
			string b = string.Empty;
			foreach (LogEventInfo logEventInfo in logEvents)
			{
				if (logEventInfo.LoggerName != b)
				{
					if (this.logFactory != null)
					{
						logger = this.logFactory.GetLogger(logEventInfo.LoggerName);
					}
					else
					{
						logger = LogManager.GetLogger(logEventInfo.LoggerName);
					}
					b = logEventInfo.LoggerName;
				}
				logger.Log(logEventInfo);
			}
		}

		// Token: 0x0400020C RID: 524
		private readonly LogFactory logFactory;
	}
}
