using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Xml;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// TraceListener which routes all messages through NLog.
	/// </summary>
	// Token: 0x020000F6 RID: 246
	public class NLogTraceListener : TraceListener
	{
		/// <summary>
		/// Gets or sets the log factory to use when outputting messages (null - use LogManager).
		/// </summary>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x000142B2 File Offset: 0x000124B2
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x000142C0 File Offset: 0x000124C0
		public LogFactory LogFactory
		{
			get
			{
				this.InitAttributes();
				return this.logFactory;
			}
			set
			{
				this.attributesLoaded = true;
				this.logFactory = value;
			}
		}

		/// <summary>
		/// Gets or sets the default log level.
		/// </summary>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x000142D0 File Offset: 0x000124D0
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x000142DE File Offset: 0x000124DE
		public LogLevel DefaultLogLevel
		{
			get
			{
				this.InitAttributes();
				return this.defaultLogLevel;
			}
			set
			{
				this.attributesLoaded = true;
				this.defaultLogLevel = value;
			}
		}

		/// <summary>
		/// Gets or sets the log which should be always used regardless of source level.
		/// </summary>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x000142EE File Offset: 0x000124EE
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x000142FC File Offset: 0x000124FC
		public LogLevel ForceLogLevel
		{
			get
			{
				this.InitAttributes();
				return this.forceLogLevel;
			}
			set
			{
				this.attributesLoaded = true;
				this.forceLogLevel = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the trace listener is thread safe.
		/// </summary>
		/// <value></value>
		/// <returns>true if the trace listener is thread safe; otherwise, false. The default is false.</returns>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0001430C File Offset: 0x0001250C
		public override bool IsThreadSafe
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to use auto logger name detected from the stack trace.
		/// </summary>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0001430F File Offset: 0x0001250F
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x0001431D File Offset: 0x0001251D
		public bool AutoLoggerName
		{
			get
			{
				this.InitAttributes();
				return this.autoLoggerName;
			}
			set
			{
				this.attributesLoaded = true;
				this.autoLoggerName = value;
			}
		}

		/// <summary>
		/// When overridden in a derived class, writes the specified message to the listener you create in the derived class.
		/// </summary>
		/// <param name="message">A message to write.</param>
		// Token: 0x0600076C RID: 1900 RVA: 0x00014330 File Offset: 0x00012530
		public override void Write(string message)
		{
			this.ProcessLogEventInfo(this.DefaultLogLevel, null, message, null, null);
		}

		/// <summary>
		/// When overridden in a derived class, writes a message to the listener you create in the derived class, followed by a line terminator.
		/// </summary>
		/// <param name="message">A message to write.</param>
		// Token: 0x0600076D RID: 1901 RVA: 0x00014358 File Offset: 0x00012558
		public override void WriteLine(string message)
		{
			this.ProcessLogEventInfo(this.DefaultLogLevel, null, message, null, null);
		}

		/// <summary>
		/// When overridden in a derived class, closes the output stream so it no longer receives tracing or debugging output.
		/// </summary>
		// Token: 0x0600076E RID: 1902 RVA: 0x0001437D File Offset: 0x0001257D
		public override void Close()
		{
		}

		/// <summary>
		/// Emits an error message.
		/// </summary>
		/// <param name="message">A message to emit.</param>
		// Token: 0x0600076F RID: 1903 RVA: 0x00014380 File Offset: 0x00012580
		public override void Fail(string message)
		{
			this.ProcessLogEventInfo(LogLevel.Error, null, message, null, null);
		}

		/// <summary>
		/// Emits an error message and a detailed error message.
		/// </summary>
		/// <param name="message">A message to emit.</param>
		/// <param name="detailMessage">A detailed message to emit.</param>
		// Token: 0x06000770 RID: 1904 RVA: 0x000143A4 File Offset: 0x000125A4
		public override void Fail(string message, string detailMessage)
		{
			this.ProcessLogEventInfo(LogLevel.Error, null, message + " " + detailMessage, null, null);
		}

		/// <summary>
		/// Flushes the output buffer.
		/// </summary>
		// Token: 0x06000771 RID: 1905 RVA: 0x000143D3 File Offset: 0x000125D3
		public override void Flush()
		{
			if (this.LogFactory != null)
			{
				this.LogFactory.Flush();
				return;
			}
			LogManager.Flush();
		}

		/// <summary>
		/// Writes trace information, a data object and event information to the listener specific output.
		/// </summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name used to identify the output, typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values specifying the type of event that has caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="data">The trace data to emit.</param>
		// Token: 0x06000772 RID: 1906 RVA: 0x000143F0 File Offset: 0x000125F0
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
		{
			this.TraceData(eventCache, source, eventType, id, new object[]
			{
				data
			});
		}

		/// <summary>
		/// Writes trace information, an array of data objects and event information to the listener specific output.
		/// </summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name used to identify the output, typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values specifying the type of event that has caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="data">An array of objects to emit as data.</param>
		// Token: 0x06000773 RID: 1907 RVA: 0x00014418 File Offset: 0x00012618
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < data.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append("{");
				stringBuilder.Append(i);
				stringBuilder.Append("}");
			}
			this.ProcessLogEventInfo(NLogTraceListener.TranslateLogLevel(eventType), source, stringBuilder.ToString(), data, new int?(id));
		}

		/// <summary>
		/// Writes trace and event information to the listener specific output.
		/// </summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name used to identify the output, typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values specifying the type of event that has caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		// Token: 0x06000774 RID: 1908 RVA: 0x00014486 File Offset: 0x00012686
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id)
		{
			this.ProcessLogEventInfo(NLogTraceListener.TranslateLogLevel(eventType), source, string.Empty, null, new int?(id));
		}

		/// <summary>
		/// Writes trace information, a formatted array of objects and event information to the listener specific output.
		/// </summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name used to identify the output, typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values specifying the type of event that has caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="format">A format string that contains zero or more format items, which correspond to objects in the <paramref name="args" /> array.</param>
		/// <param name="args">An object array containing zero or more objects to format.</param>
		// Token: 0x06000775 RID: 1909 RVA: 0x000144A2 File Offset: 0x000126A2
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
		{
			this.ProcessLogEventInfo(NLogTraceListener.TranslateLogLevel(eventType), source, format, args, new int?(id));
		}

		/// <summary>
		/// Writes trace information, a message, and event information to the listener specific output.
		/// </summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name used to identify the output, typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values specifying the type of event that has caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="message">A message to write.</param>
		// Token: 0x06000776 RID: 1910 RVA: 0x000144BC File Offset: 0x000126BC
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
		{
			this.ProcessLogEventInfo(NLogTraceListener.TranslateLogLevel(eventType), source, message, null, new int?(id));
		}

		/// <summary>
		/// Writes trace information, a message, a related activity identity and event information to the listener specific output.
		/// </summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name used to identify the output, typically the name of the application that generated the trace event.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="message">A message to write.</param>
		/// <param name="relatedActivityId">A <see cref="T:System.Guid" />  object identifying a related activity.</param>
		// Token: 0x06000777 RID: 1911 RVA: 0x000144D5 File Offset: 0x000126D5
		public override void TraceTransfer(TraceEventCache eventCache, string source, int id, string message, Guid relatedActivityId)
		{
			this.ProcessLogEventInfo(LogLevel.Debug, source, message, null, new int?(id));
		}

		/// <summary>
		/// Gets the custom attributes supported by the trace listener.
		/// </summary>
		/// <returns>
		/// A string array naming the custom attributes supported by the trace listener, or null if there are no custom attributes.
		/// </returns>
		// Token: 0x06000778 RID: 1912 RVA: 0x000144EC File Offset: 0x000126EC
		protected override string[] GetSupportedAttributes()
		{
			return new string[]
			{
				"defaultLogLevel",
				"autoLoggerName",
				"forceLogLevel"
			};
		}

		/// <summary>
		/// Translates the event type to level from <see cref="T:System.Diagnostics.TraceEventType" />.
		/// </summary>
		/// <param name="eventType">Type of the event.</param>
		/// <returns>Translated log level.</returns>
		// Token: 0x06000779 RID: 1913 RVA: 0x0001451C File Offset: 0x0001271C
		private static LogLevel TranslateLogLevel(TraceEventType eventType)
		{
			switch (eventType)
			{
			case TraceEventType.Critical:
				return LogLevel.Fatal;
			case TraceEventType.Error:
				return LogLevel.Error;
			case (TraceEventType)3:
				break;
			case TraceEventType.Warning:
				return LogLevel.Warn;
			default:
				if (eventType == TraceEventType.Information)
				{
					return LogLevel.Info;
				}
				if (eventType == TraceEventType.Verbose)
				{
					return LogLevel.Trace;
				}
				break;
			}
			return LogLevel.Debug;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00014570 File Offset: 0x00012770
		private void ProcessLogEventInfo(LogLevel logLevel, string loggerName, [Localizable(false)] string message, object[] arguments, int? eventId)
		{
			LogEventInfo logEventInfo = new LogEventInfo();
			logEventInfo.LoggerName = ((loggerName ?? this.Name) ?? string.Empty);
			if (this.AutoLoggerName)
			{
				StackTrace stackTrace = new StackTrace();
				int num = -1;
				MethodBase methodBase = null;
				for (int i = 0; i < stackTrace.FrameCount; i++)
				{
					StackFrame frame = stackTrace.GetFrame(i);
					MethodBase method = frame.GetMethod();
					if (method.DeclaringType != base.GetType() && method.DeclaringType.Assembly != NLogTraceListener.systemAssembly)
					{
						num = i;
						methodBase = method;
						break;
					}
				}
				if (num >= 0)
				{
					logEventInfo.SetStackTrace(stackTrace, num);
					if (methodBase.DeclaringType != null)
					{
						logEventInfo.LoggerName = methodBase.DeclaringType.FullName;
					}
				}
			}
			logEventInfo.TimeStamp = CurrentTimeGetter.Now;
			logEventInfo.Message = message;
			logEventInfo.Parameters = arguments;
			logEventInfo.Level = (this.forceLogLevel ?? logLevel);
			if (eventId != null)
			{
				logEventInfo.Properties.Add("EventID", eventId.Value);
			}
			Logger logger = LogManager.GetLogger(logEventInfo.LoggerName);
			logger.Log(logEventInfo);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00014690 File Offset: 0x00012890
		private void InitAttributes()
		{
			if (!this.attributesLoaded)
			{
				this.attributesLoaded = true;
				foreach (object obj in base.Attributes)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					string text2 = (string)dictionaryEntry.Value;
					string a;
					if ((a = text.ToUpperInvariant()) != null)
					{
						if (!(a == "DEFAULTLOGLEVEL"))
						{
							if (!(a == "FORCELOGLEVEL"))
							{
								if (a == "AUTOLOGGERNAME")
								{
									this.AutoLoggerName = XmlConvert.ToBoolean(text2);
								}
							}
							else
							{
								this.forceLogLevel = LogLevel.FromString(text2);
							}
						}
						else
						{
							this.defaultLogLevel = LogLevel.FromString(text2);
						}
					}
				}
			}
		}

		// Token: 0x04000220 RID: 544
		private static readonly Assembly systemAssembly = typeof(Trace).Assembly;

		// Token: 0x04000221 RID: 545
		private LogFactory logFactory;

		// Token: 0x04000222 RID: 546
		private LogLevel defaultLogLevel = LogLevel.Debug;

		// Token: 0x04000223 RID: 547
		private bool attributesLoaded;

		// Token: 0x04000224 RID: 548
		private bool autoLoggerName;

		// Token: 0x04000225 RID: 549
		private LogLevel forceLogLevel;
	}
}
