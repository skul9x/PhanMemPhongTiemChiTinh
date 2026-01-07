using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using NLog.Common;
using NLog.Internal;
using NLog.Layouts;

namespace NLog
{
	/// <summary>
	/// Represents the logging event.
	/// </summary>
	// Token: 0x020000DD RID: 221
	public class LogEventInfo
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogEventInfo" /> class.
		/// </summary>
		// Token: 0x06000521 RID: 1313 RVA: 0x0000E418 File Offset: 0x0000C618
		public LogEventInfo()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogEventInfo" /> class.
		/// </summary>
		/// <param name="level">Log level.</param>
		/// <param name="loggerName">Logger name.</param>
		/// <param name="message">Log message including parameter placeholders.</param>
		// Token: 0x06000522 RID: 1314 RVA: 0x0000E420 File Offset: 0x0000C620
		public LogEventInfo(LogLevel level, string loggerName, [Localizable(false)] string message) : this(level, loggerName, null, message, null, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogEventInfo" /> class.
		/// </summary>
		/// <param name="level">Log level.</param>
		/// <param name="loggerName">Logger name.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">Log message including parameter placeholders.</param>
		/// <param name="parameters">Parameter array.</param>
		// Token: 0x06000523 RID: 1315 RVA: 0x0000E42E File Offset: 0x0000C62E
		public LogEventInfo(LogLevel level, string loggerName, IFormatProvider formatProvider, [Localizable(false)] string message, object[] parameters) : this(level, loggerName, formatProvider, message, parameters, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogEventInfo" /> class.
		/// </summary>
		/// <param name="level">Log level.</param>
		/// <param name="loggerName">Logger name.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">Log message including parameter placeholders.</param>
		/// <param name="parameters">Parameter array.</param>
		/// <param name="exception">Exception information.</param>
		// Token: 0x06000524 RID: 1316 RVA: 0x0000E440 File Offset: 0x0000C640
		public LogEventInfo(LogLevel level, string loggerName, IFormatProvider formatProvider, [Localizable(false)] string message, object[] parameters, Exception exception)
		{
			this.TimeStamp = CurrentTimeGetter.Now;
			this.Level = level;
			this.LoggerName = loggerName;
			this.Message = message;
			this.Parameters = parameters;
			this.FormatProvider = formatProvider;
			this.Exception = exception;
			this.SequenceID = Interlocked.Increment(ref LogEventInfo.globalSequenceId);
			if (LogEventInfo.NeedToPreformatMessage(parameters))
			{
				this.CalcFormattedMessage();
			}
		}

		/// <summary>
		/// Gets the unique identifier of log event which is automatically generated
		/// and monotonously increasing.
		/// </summary>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0000E4AA File Offset: 0x0000C6AA
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0000E4B2 File Offset: 0x0000C6B2
		public int SequenceID { get; private set; }

		/// <summary>
		/// Gets or sets the timestamp of the logging event.
		/// </summary>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0000E4BB File Offset: 0x0000C6BB
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0000E4C3 File Offset: 0x0000C6C3
		public DateTime TimeStamp { get; set; }

		/// <summary>
		/// Gets or sets the level of the logging event.
		/// </summary>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0000E4D4 File Offset: 0x0000C6D4
		public LogLevel Level { get; set; }

		/// <summary>
		/// Gets a value indicating whether stack trace has been set for this event.
		/// </summary>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0000E4DD File Offset: 0x0000C6DD
		public bool HasStackTrace
		{
			get
			{
				return this.StackTrace != null;
			}
		}

		/// <summary>
		/// Gets the stack frame of the method that did the logging.
		/// </summary>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0000E4EB File Offset: 0x0000C6EB
		public StackFrame UserStackFrame
		{
			get
			{
				if (this.StackTrace == null)
				{
					return null;
				}
				return this.StackTrace.GetFrame(this.UserStackFrameNumber);
			}
		}

		/// <summary>
		/// Gets the number index of the stack frame that represents the user
		/// code (not the NLog code).
		/// </summary>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0000E508 File Offset: 0x0000C708
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0000E510 File Offset: 0x0000C710
		public int UserStackFrameNumber { get; private set; }

		/// <summary>
		/// Gets the entire stack trace.
		/// </summary>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0000E519 File Offset: 0x0000C719
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x0000E521 File Offset: 0x0000C721
		public StackTrace StackTrace { get; private set; }

		/// <summary>
		/// Gets or sets the exception information.
		/// </summary>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000E52A File Offset: 0x0000C72A
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x0000E532 File Offset: 0x0000C732
		public Exception Exception { get; set; }

		/// <summary>
		/// Gets or sets the logger name.
		/// </summary>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000E53B File Offset: 0x0000C73B
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0000E543 File Offset: 0x0000C743
		public string LoggerName { get; set; }

		/// <summary>
		/// Gets the logger short name.
		/// </summary>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0000E54C File Offset: 0x0000C74C
		[Obsolete("This property should not be used.")]
		public string LoggerShortName
		{
			get
			{
				int num = this.LoggerName.LastIndexOf('.');
				if (num >= 0)
				{
					return this.LoggerName.Substring(num + 1);
				}
				return this.LoggerName;
			}
		}

		/// <summary>
		/// Gets or sets the log message including any parameter placeholders.
		/// </summary>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000E580 File Offset: 0x0000C780
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0000E588 File Offset: 0x0000C788
		public string Message { get; set; }

		/// <summary>
		/// Gets or sets the parameter values or null if no parameters have been specified.
		/// </summary>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0000E591 File Offset: 0x0000C791
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0000E599 File Offset: 0x0000C799
		public object[] Parameters { get; set; }

		/// <summary>
		/// Gets or sets the format provider that was provided while logging or <see langword="null" />
		/// when no formatProvider was specified.
		/// </summary>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0000E5A2 File Offset: 0x0000C7A2
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0000E5AA File Offset: 0x0000C7AA
		public IFormatProvider FormatProvider { get; set; }

		/// <summary>
		/// Gets the formatted message.
		/// </summary>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0000E5B3 File Offset: 0x0000C7B3
		public string FormattedMessage
		{
			get
			{
				if (this.formattedMessage == null)
				{
					this.CalcFormattedMessage();
				}
				return this.formattedMessage;
			}
		}

		/// <summary>
		/// Gets the dictionary of per-event context properties.
		/// </summary>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0000E5C9 File Offset: 0x0000C7C9
		public IDictionary<object, object> Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.InitEventContext();
				}
				return this.properties;
			}
		}

		/// <summary>
		/// Gets the dictionary of per-event context properties.
		/// </summary>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000E5DF File Offset: 0x0000C7DF
		[Obsolete("Use LogEventInfo.Properties instead.", true)]
		public IDictionary Context
		{
			get
			{
				if (this.eventContextAdapter == null)
				{
					this.InitEventContext();
				}
				return this.eventContextAdapter;
			}
		}

		/// <summary>
		/// Creates the null event.
		/// </summary>
		/// <returns>Null log event.</returns>
		// Token: 0x0600053F RID: 1343 RVA: 0x0000E5F5 File Offset: 0x0000C7F5
		public static LogEventInfo CreateNullEvent()
		{
			return new LogEventInfo(LogLevel.Off, string.Empty, string.Empty);
		}

		/// <summary>
		/// Creates the log event.
		/// </summary>
		/// <param name="logLevel">The log level.</param>
		/// <param name="loggerName">Name of the logger.</param>
		/// <param name="message">The message.</param>
		/// <returns>Instance of <see cref="T:NLog.LogEventInfo" />.</returns>
		// Token: 0x06000540 RID: 1344 RVA: 0x0000E60B File Offset: 0x0000C80B
		public static LogEventInfo Create(LogLevel logLevel, string loggerName, [Localizable(false)] string message)
		{
			return new LogEventInfo(logLevel, loggerName, null, message, null);
		}

		/// <summary>
		/// Creates the log event.
		/// </summary>
		/// <param name="logLevel">The log level.</param>
		/// <param name="loggerName">Name of the logger.</param>
		/// <param name="formatProvider">The format provider.</param>
		/// <param name="message">The message.</param>
		/// <param name="parameters">The parameters.</param>
		/// <returns>Instance of <see cref="T:NLog.LogEventInfo" />.</returns>
		// Token: 0x06000541 RID: 1345 RVA: 0x0000E617 File Offset: 0x0000C817
		public static LogEventInfo Create(LogLevel logLevel, string loggerName, IFormatProvider formatProvider, [Localizable(false)] string message, object[] parameters)
		{
			return new LogEventInfo(logLevel, loggerName, formatProvider, message, parameters);
		}

		/// <summary>
		/// Creates the log event.
		/// </summary>
		/// <param name="logLevel">The log level.</param>
		/// <param name="loggerName">Name of the logger.</param>
		/// <param name="formatProvider">The format provider.</param>
		/// <param name="message">The message.</param>
		/// <returns>Instance of <see cref="T:NLog.LogEventInfo" />.</returns>
		// Token: 0x06000542 RID: 1346 RVA: 0x0000E624 File Offset: 0x0000C824
		public static LogEventInfo Create(LogLevel logLevel, string loggerName, IFormatProvider formatProvider, object message)
		{
			return new LogEventInfo(logLevel, loggerName, formatProvider, "{0}", new object[]
			{
				message
			});
		}

		/// <summary>
		/// Creates the log event.
		/// </summary>
		/// <param name="logLevel">The log level.</param>
		/// <param name="loggerName">Name of the logger.</param>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		/// <returns>Instance of <see cref="T:NLog.LogEventInfo" />.</returns>
		// Token: 0x06000543 RID: 1347 RVA: 0x0000E64A File Offset: 0x0000C84A
		public static LogEventInfo Create(LogLevel logLevel, string loggerName, [Localizable(false)] string message, Exception exception)
		{
			return new LogEventInfo(logLevel, loggerName, null, message, null, exception);
		}

		/// <summary>
		/// Creates <see cref="T:NLog.Common.AsyncLogEventInfo" /> from this <see cref="T:NLog.LogEventInfo" /> by attaching the specified asynchronous continuation.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <returns>Instance of <see cref="T:NLog.Common.AsyncLogEventInfo" /> with attached continuation.</returns>
		// Token: 0x06000544 RID: 1348 RVA: 0x0000E657 File Offset: 0x0000C857
		public AsyncLogEventInfo WithContinuation(AsyncContinuation asyncContinuation)
		{
			return new AsyncLogEventInfo(this, asyncContinuation);
		}

		/// <summary>
		/// Returns a string representation of this log event.
		/// </summary>
		/// <returns>String representation of the log event.</returns>
		// Token: 0x06000545 RID: 1349 RVA: 0x0000E660 File Offset: 0x0000C860
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"Log Event: Logger='",
				this.LoggerName,
				"' Level=",
				this.Level,
				" Message='",
				this.FormattedMessage,
				"' SequenceID=",
				this.SequenceID
			});
		}

		/// <summary>
		/// Sets the stack trace for the event info.
		/// </summary>
		/// <param name="stackTrace">The stack trace.</param>
		/// <param name="userStackFrame">Index of the first user stack frame within the stack trace.</param>
		// Token: 0x06000546 RID: 1350 RVA: 0x0000E6C3 File Offset: 0x0000C8C3
		public void SetStackTrace(StackTrace stackTrace, int userStackFrame)
		{
			this.StackTrace = stackTrace;
			this.UserStackFrameNumber = userStackFrame;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0000E6D3 File Offset: 0x0000C8D3
		internal string AddCachedLayoutValue(Layout layout, string value)
		{
			if (this.layoutCache == null)
			{
				this.layoutCache = new Dictionary<Layout, string>();
			}
			this.layoutCache[layout] = value;
			return value;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0000E6F6 File Offset: 0x0000C8F6
		internal bool TryGetCachedLayoutValue(Layout layout, out string value)
		{
			if (this.layoutCache == null)
			{
				value = null;
				return false;
			}
			return this.layoutCache.TryGetValue(layout, out value);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0000E714 File Offset: 0x0000C914
		private static bool NeedToPreformatMessage(object[] parameters)
		{
			return parameters != null && parameters.Length != 0 && (parameters.Length > 3 || !LogEventInfo.IsSafeToDeferFormatting(parameters[0]) || (parameters.Length >= 2 && !LogEventInfo.IsSafeToDeferFormatting(parameters[1])) || (parameters.Length >= 3 && !LogEventInfo.IsSafeToDeferFormatting(parameters[2])));
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000E764 File Offset: 0x0000C964
		private static bool IsSafeToDeferFormatting(object value)
		{
			return value == null || value.GetType().IsPrimitive || value is string;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000E784 File Offset: 0x0000C984
		private void CalcFormattedMessage()
		{
			if (this.Parameters == null || this.Parameters.Length == 0)
			{
				this.formattedMessage = this.Message;
				return;
			}
			try
			{
				this.formattedMessage = string.Format(this.FormatProvider ?? CultureInfo.CurrentCulture, this.Message, this.Parameters);
			}
			catch (Exception ex)
			{
				this.formattedMessage = this.Message;
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Warn("Error when formatting a message: {0}", new object[]
				{
					ex
				});
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000E818 File Offset: 0x0000CA18
		private void InitEventContext()
		{
			this.properties = new Dictionary<object, object>();
			this.eventContextAdapter = new DictionaryAdapter<object, object>(this.properties);
		}

		/// <summary>
		/// Gets the date of the first log event created.
		/// </summary>
		// Token: 0x040001D4 RID: 468
		public static readonly DateTime ZeroDate = DateTime.UtcNow;

		// Token: 0x040001D5 RID: 469
		private static int globalSequenceId;

		// Token: 0x040001D6 RID: 470
		private string formattedMessage;

		// Token: 0x040001D7 RID: 471
		private IDictionary<Layout, string> layoutCache;

		// Token: 0x040001D8 RID: 472
		private IDictionary<object, object> properties;

		// Token: 0x040001D9 RID: 473
		private IDictionary eventContextAdapter;
	}
}
