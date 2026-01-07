using System;
using System.ComponentModel;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Provides logging interface and utility functions.
	/// </summary>
	/// <content>
	/// Auto-generated Logger members for binary compatibility with NLog 1.0.
	/// </content>
	// Token: 0x020000E2 RID: 226
	[CLSCompliant(true)]
	public class Logger
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Logger" /> class.
		/// </summary>
		// Token: 0x06000580 RID: 1408 RVA: 0x0000F63B File Offset: 0x0000D83B
		protected internal Logger()
		{
		}

		/// <summary>
		/// Occurs when logger configuration changes.
		/// </summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000581 RID: 1409 RVA: 0x0000F653 File Offset: 0x0000D853
		// (remove) Token: 0x06000582 RID: 1410 RVA: 0x0000F66C File Offset: 0x0000D86C
		public event EventHandler<EventArgs> LoggerReconfigured;

		/// <summary>
		/// Gets the name of the logger.
		/// </summary>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000F685 File Offset: 0x0000D885
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0000F68D File Offset: 0x0000D88D
		public string Name { get; private set; }

		/// <summary>
		/// Gets the factory that created this logger.
		/// </summary>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0000F696 File Offset: 0x0000D896
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0000F69E File Offset: 0x0000D89E
		public LogFactory Factory { get; private set; }

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the <c>Trace</c> level.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the <c>Trace</c> level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000F6A7 File Offset: 0x0000D8A7
		public bool IsTraceEnabled
		{
			get
			{
				return this.isTraceEnabled;
			}
		}

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the <c>Debug</c> level.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the <c>Debug</c> level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000F6B1 File Offset: 0x0000D8B1
		public bool IsDebugEnabled
		{
			get
			{
				return this.isDebugEnabled;
			}
		}

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the <c>Info</c> level.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the <c>Info</c> level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000F6BB File Offset: 0x0000D8BB
		public bool IsInfoEnabled
		{
			get
			{
				return this.isInfoEnabled;
			}
		}

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the <c>Warn</c> level.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the <c>Warn</c> level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0000F6C5 File Offset: 0x0000D8C5
		public bool IsWarnEnabled
		{
			get
			{
				return this.isWarnEnabled;
			}
		}

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the <c>Error</c> level.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the <c>Error</c> level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0000F6CF File Offset: 0x0000D8CF
		public bool IsErrorEnabled
		{
			get
			{
				return this.isErrorEnabled;
			}
		}

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the <c>Fatal</c> level.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the <c>Fatal</c> level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0000F6D9 File Offset: 0x0000D8D9
		public bool IsFatalEnabled
		{
			get
			{
				return this.isFatalEnabled;
			}
		}

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the specified level.
		/// </summary>
		/// <param name="level">Log level to be checked.</param>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the specified level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x0600058D RID: 1421 RVA: 0x0000F6E3 File Offset: 0x0000D8E3
		public bool IsEnabled(LogLevel level)
		{
			return this.GetTargetsForLevel(level) != null;
		}

		/// <summary>
		/// Writes the specified diagnostic message.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x0600058E RID: 1422 RVA: 0x0000F6F2 File Offset: 0x0000D8F2
		public void Log(LogEventInfo logEvent)
		{
			if (this.IsEnabled(logEvent.Level))
			{
				this.WriteToTargets(logEvent);
			}
		}

		/// <summary>
		/// Writes the specified diagnostic message.
		/// </summary>
		/// <param name="wrapperType">The name of the type that wraps Logger.</param>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x0600058F RID: 1423 RVA: 0x0000F709 File Offset: 0x0000D909
		public void Log(Type wrapperType, LogEventInfo logEvent)
		{
			if (this.IsEnabled(logEvent.Level))
			{
				this.WriteToTargets(wrapperType, logEvent);
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the specified level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x06000590 RID: 1424 RVA: 0x0000F721 File Offset: 0x0000D921
		public void Log<T>(LogLevel level, T value)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets<T>(level, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x06000591 RID: 1425 RVA: 0x0000F735 File Offset: 0x0000D935
		public void Log<T>(LogLevel level, IFormatProvider formatProvider, T value)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets<T>(level, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x06000592 RID: 1426 RVA: 0x0000F749 File Offset: 0x0000D949
		public void Log(LogLevel level, LogMessageGenerator messageFunc)
		{
			if (this.IsEnabled(level))
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(level, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x06000593 RID: 1427 RVA: 0x0000F770 File Offset: 0x0000D970
		public void LogException(LogLevel level, [Localizable(false)] string message, Exception exception)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x06000594 RID: 1428 RVA: 0x0000F784 File Offset: 0x0000D984
		public void Log(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">Log message.</param>
		// Token: 0x06000595 RID: 1429 RVA: 0x0000F79A File Offset: 0x0000D99A
		public void Log(LogLevel level, [Localizable(false)] string message)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets<string>(level, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x06000596 RID: 1430 RVA: 0x0000F7AE File Offset: 0x0000D9AE
		public void Log(LogLevel level, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000597 RID: 1431 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
		public void Log<TArgument>(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000598 RID: 1432 RVA: 0x0000F7F8 File Offset: 0x0000D9F8
		public void Log<TArgument>(LogLevel level, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x06000599 RID: 1433 RVA: 0x0000F828 File Offset: 0x0000DA28
		public void Log<TArgument1, TArgument2>(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x0600059A RID: 1434 RVA: 0x0000F864 File Offset: 0x0000DA64
		public void Log<TArgument1, TArgument2>(LogLevel level, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x0600059B RID: 1435 RVA: 0x0000F8A0 File Offset: 0x0000DAA0
		public void Log<TArgument1, TArgument2, TArgument3>(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x0600059C RID: 1436 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
		public void Log<TArgument1, TArgument2, TArgument3>(LogLevel level, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="value">The value to be written.</param>
		// Token: 0x0600059D RID: 1437 RVA: 0x0000F92B File Offset: 0x0000DB2B
		public void Trace<T>(T value)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Trace, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x0600059E RID: 1438 RVA: 0x0000F942 File Offset: 0x0000DB42
		public void Trace<T>(IFormatProvider formatProvider, T value)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Trace, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level.
		/// </summary>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x0600059F RID: 1439 RVA: 0x0000F959 File Offset: 0x0000DB59
		public void Trace(LogMessageGenerator messageFunc)
		{
			if (this.IsTraceEnabled)
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(LogLevel.Trace, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the <c>Trace</c> level.
		/// </summary>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x060005A0 RID: 1440 RVA: 0x0000F983 File Offset: 0x0000DB83
		public void TraceException([Localizable(false)] string message, Exception exception)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005A1 RID: 1441 RVA: 0x0000F99A File Offset: 0x0000DB9A
		public void Trace(IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level.
		/// </summary>
		/// <param name="message">Log message.</param>
		// Token: 0x060005A2 RID: 1442 RVA: 0x0000F9B2 File Offset: 0x0000DBB2
		public void Trace([Localizable(false)] string message)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets<string>(LogLevel.Trace, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005A3 RID: 1443 RVA: 0x0000F9C9 File Offset: 0x0000DBC9
		public void Trace([Localizable(false)] string message, params object[] args)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005A4 RID: 1444 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
		public void Trace<TArgument>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005A5 RID: 1445 RVA: 0x0000FA14 File Offset: 0x0000DC14
		public void Trace<TArgument>([Localizable(false)] string message, TArgument argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005A6 RID: 1446 RVA: 0x0000FA48 File Offset: 0x0000DC48
		public void Trace<TArgument1, TArgument2>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005A7 RID: 1447 RVA: 0x0000FA88 File Offset: 0x0000DC88
		public void Trace<TArgument1, TArgument2>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005A8 RID: 1448 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
		public void Trace<TArgument1, TArgument2, TArgument3>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005A9 RID: 1449 RVA: 0x0000FB0C File Offset: 0x0000DD0C
		public void Trace<TArgument1, TArgument2, TArgument3>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005AA RID: 1450 RVA: 0x0000FB51 File Offset: 0x0000DD51
		public void Debug<T>(T value)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Debug, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005AB RID: 1451 RVA: 0x0000FB68 File Offset: 0x0000DD68
		public void Debug<T>(IFormatProvider formatProvider, T value)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Debug, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level.
		/// </summary>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x060005AC RID: 1452 RVA: 0x0000FB7F File Offset: 0x0000DD7F
		public void Debug(LogMessageGenerator messageFunc)
		{
			if (this.IsDebugEnabled)
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(LogLevel.Debug, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the <c>Debug</c> level.
		/// </summary>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x060005AD RID: 1453 RVA: 0x0000FBA9 File Offset: 0x0000DDA9
		public void DebugException([Localizable(false)] string message, Exception exception)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005AE RID: 1454 RVA: 0x0000FBC0 File Offset: 0x0000DDC0
		public void Debug(IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level.
		/// </summary>
		/// <param name="message">Log message.</param>
		// Token: 0x060005AF RID: 1455 RVA: 0x0000FBD8 File Offset: 0x0000DDD8
		public void Debug([Localizable(false)] string message)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets<string>(LogLevel.Debug, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005B0 RID: 1456 RVA: 0x0000FBEF File Offset: 0x0000DDEF
		public void Debug([Localizable(false)] string message, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005B1 RID: 1457 RVA: 0x0000FC08 File Offset: 0x0000DE08
		public void Debug<TArgument>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005B2 RID: 1458 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		public void Debug<TArgument>([Localizable(false)] string message, TArgument argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005B3 RID: 1459 RVA: 0x0000FC70 File Offset: 0x0000DE70
		public void Debug<TArgument1, TArgument2>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005B4 RID: 1460 RVA: 0x0000FCB0 File Offset: 0x0000DEB0
		public void Debug<TArgument1, TArgument2>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005B5 RID: 1461 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		public void Debug<TArgument1, TArgument2, TArgument3>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005B6 RID: 1462 RVA: 0x0000FD34 File Offset: 0x0000DF34
		public void Debug<TArgument1, TArgument2, TArgument3>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005B7 RID: 1463 RVA: 0x0000FD79 File Offset: 0x0000DF79
		public void Info<T>(T value)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Info, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005B8 RID: 1464 RVA: 0x0000FD90 File Offset: 0x0000DF90
		public void Info<T>(IFormatProvider formatProvider, T value)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Info, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level.
		/// </summary>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x060005B9 RID: 1465 RVA: 0x0000FDA7 File Offset: 0x0000DFA7
		public void Info(LogMessageGenerator messageFunc)
		{
			if (this.IsInfoEnabled)
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(LogLevel.Info, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the <c>Info</c> level.
		/// </summary>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x060005BA RID: 1466 RVA: 0x0000FDD1 File Offset: 0x0000DFD1
		public void InfoException([Localizable(false)] string message, Exception exception)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005BB RID: 1467 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		public void Info(IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level.
		/// </summary>
		/// <param name="message">Log message.</param>
		// Token: 0x060005BC RID: 1468 RVA: 0x0000FE00 File Offset: 0x0000E000
		public void Info([Localizable(false)] string message)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets<string>(LogLevel.Info, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005BD RID: 1469 RVA: 0x0000FE17 File Offset: 0x0000E017
		public void Info([Localizable(false)] string message, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005BE RID: 1470 RVA: 0x0000FE30 File Offset: 0x0000E030
		public void Info<TArgument>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005BF RID: 1471 RVA: 0x0000FE64 File Offset: 0x0000E064
		public void Info<TArgument>([Localizable(false)] string message, TArgument argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005C0 RID: 1472 RVA: 0x0000FE98 File Offset: 0x0000E098
		public void Info<TArgument1, TArgument2>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005C1 RID: 1473 RVA: 0x0000FED8 File Offset: 0x0000E0D8
		public void Info<TArgument1, TArgument2>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005C2 RID: 1474 RVA: 0x0000FF14 File Offset: 0x0000E114
		public void Info<TArgument1, TArgument2, TArgument3>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005C3 RID: 1475 RVA: 0x0000FF5C File Offset: 0x0000E15C
		public void Info<TArgument1, TArgument2, TArgument3>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005C4 RID: 1476 RVA: 0x0000FFA1 File Offset: 0x0000E1A1
		public void Warn<T>(T value)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Warn, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005C5 RID: 1477 RVA: 0x0000FFB8 File Offset: 0x0000E1B8
		public void Warn<T>(IFormatProvider formatProvider, T value)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Warn, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level.
		/// </summary>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x060005C6 RID: 1478 RVA: 0x0000FFCF File Offset: 0x0000E1CF
		public void Warn(LogMessageGenerator messageFunc)
		{
			if (this.IsWarnEnabled)
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(LogLevel.Warn, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the <c>Warn</c> level.
		/// </summary>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x060005C7 RID: 1479 RVA: 0x0000FFF9 File Offset: 0x0000E1F9
		public void WarnException([Localizable(false)] string message, Exception exception)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005C8 RID: 1480 RVA: 0x00010010 File Offset: 0x0000E210
		public void Warn(IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level.
		/// </summary>
		/// <param name="message">Log message.</param>
		// Token: 0x060005C9 RID: 1481 RVA: 0x00010028 File Offset: 0x0000E228
		public void Warn([Localizable(false)] string message)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets<string>(LogLevel.Warn, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005CA RID: 1482 RVA: 0x0001003F File Offset: 0x0000E23F
		public void Warn([Localizable(false)] string message, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005CB RID: 1483 RVA: 0x00010058 File Offset: 0x0000E258
		public void Warn<TArgument>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005CC RID: 1484 RVA: 0x0001008C File Offset: 0x0000E28C
		public void Warn<TArgument>([Localizable(false)] string message, TArgument argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005CD RID: 1485 RVA: 0x000100C0 File Offset: 0x0000E2C0
		public void Warn<TArgument1, TArgument2>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005CE RID: 1486 RVA: 0x00010100 File Offset: 0x0000E300
		public void Warn<TArgument1, TArgument2>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005CF RID: 1487 RVA: 0x0001013C File Offset: 0x0000E33C
		public void Warn<TArgument1, TArgument2, TArgument3>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005D0 RID: 1488 RVA: 0x00010184 File Offset: 0x0000E384
		public void Warn<TArgument1, TArgument2, TArgument3>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005D1 RID: 1489 RVA: 0x000101C9 File Offset: 0x0000E3C9
		public void Error<T>(T value)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Error, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005D2 RID: 1490 RVA: 0x000101E0 File Offset: 0x0000E3E0
		public void Error<T>(IFormatProvider formatProvider, T value)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Error, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level.
		/// </summary>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x060005D3 RID: 1491 RVA: 0x000101F7 File Offset: 0x0000E3F7
		public void Error(LogMessageGenerator messageFunc)
		{
			if (this.IsErrorEnabled)
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(LogLevel.Error, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the <c>Error</c> level.
		/// </summary>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x060005D4 RID: 1492 RVA: 0x00010221 File Offset: 0x0000E421
		public void ErrorException([Localizable(false)] string message, Exception exception)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005D5 RID: 1493 RVA: 0x00010238 File Offset: 0x0000E438
		public void Error(IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level.
		/// </summary>
		/// <param name="message">Log message.</param>
		// Token: 0x060005D6 RID: 1494 RVA: 0x00010250 File Offset: 0x0000E450
		public void Error([Localizable(false)] string message)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets<string>(LogLevel.Error, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005D7 RID: 1495 RVA: 0x00010267 File Offset: 0x0000E467
		public void Error([Localizable(false)] string message, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005D8 RID: 1496 RVA: 0x00010280 File Offset: 0x0000E480
		public void Error<TArgument>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005D9 RID: 1497 RVA: 0x000102B4 File Offset: 0x0000E4B4
		public void Error<TArgument>([Localizable(false)] string message, TArgument argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005DA RID: 1498 RVA: 0x000102E8 File Offset: 0x0000E4E8
		public void Error<TArgument1, TArgument2>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005DB RID: 1499 RVA: 0x00010328 File Offset: 0x0000E528
		public void Error<TArgument1, TArgument2>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005DC RID: 1500 RVA: 0x00010364 File Offset: 0x0000E564
		public void Error<TArgument1, TArgument2, TArgument3>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005DD RID: 1501 RVA: 0x000103AC File Offset: 0x0000E5AC
		public void Error<TArgument1, TArgument2, TArgument3>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <overloads>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005DE RID: 1502 RVA: 0x000103F1 File Offset: 0x0000E5F1
		public void Fatal<T>(T value)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Fatal, null, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x060005DF RID: 1503 RVA: 0x00010408 File Offset: 0x0000E608
		public void Fatal<T>(IFormatProvider formatProvider, T value)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets<T>(LogLevel.Fatal, formatProvider, value);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level.
		/// </summary>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001041F File Offset: 0x0000E61F
		public void Fatal(LogMessageGenerator messageFunc)
		{
			if (this.IsFatalEnabled)
			{
				if (messageFunc == null)
				{
					throw new ArgumentNullException("messageFunc");
				}
				this.WriteToTargets<string>(LogLevel.Fatal, null, messageFunc());
			}
		}

		/// <summary>
		/// Writes the diagnostic message and exception at the <c>Fatal</c> level.
		/// </summary>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x060005E1 RID: 1505 RVA: 0x00010449 File Offset: 0x0000E649
		public void FatalException([Localizable(false)] string message, Exception exception)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, exception);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005E2 RID: 1506 RVA: 0x00010460 File Offset: 0x0000E660
		public void Fatal(IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level.
		/// </summary>
		/// <param name="message">Log message.</param>
		// Token: 0x060005E3 RID: 1507 RVA: 0x00010478 File Offset: 0x0000E678
		public void Fatal([Localizable(false)] string message)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets<string>(LogLevel.Fatal, null, message);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x060005E4 RID: 1508 RVA: 0x0001048F File Offset: 0x0000E68F
		public void Fatal([Localizable(false)] string message, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, args);
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005E5 RID: 1509 RVA: 0x000104A8 File Offset: 0x0000E6A8
		public void Fatal<TArgument>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005E6 RID: 1510 RVA: 0x000104DC File Offset: 0x0000E6DC
		public void Fatal<TArgument>([Localizable(false)] string message, TArgument argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005E7 RID: 1511 RVA: 0x00010510 File Offset: 0x0000E710
		public void Fatal<TArgument1, TArgument2>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x060005E8 RID: 1512 RVA: 0x00010550 File Offset: 0x0000E750
		public void Fatal<TArgument1, TArgument2>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument1,
					argument2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005E9 RID: 1513 RVA: 0x0001058C File Offset: 0x0000E78C
		public void Fatal<TArgument1, TArgument2, TArgument3>(IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x060005EA RID: 1514 RVA: 0x000105D4 File Offset: 0x0000E7D4
		public void Fatal<TArgument1, TArgument2, TArgument3>([Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument1,
					argument2,
					argument3
				});
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00010619 File Offset: 0x0000E819
		internal void Initialize(string name, LoggerConfiguration loggerConfiguration, LogFactory factory)
		{
			this.Name = name;
			this.Factory = factory;
			this.SetConfiguration(loggerConfiguration);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00010630 File Offset: 0x0000E830
		internal void WriteToTargets(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, object[] args)
		{
			LoggerImpl.Write(this.loggerType, this.GetTargetsForLevel(level), LogEventInfo.Create(level, this.Name, formatProvider, message, args), this.Factory);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001065A File Offset: 0x0000E85A
		internal void WriteToTargets<T>(LogLevel level, IFormatProvider formatProvider, T value)
		{
			LoggerImpl.Write(this.loggerType, this.GetTargetsForLevel(level), LogEventInfo.Create(level, this.Name, formatProvider, value), this.Factory);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00010687 File Offset: 0x0000E887
		internal void WriteToTargets(LogLevel level, [Localizable(false)] string message, Exception ex)
		{
			LoggerImpl.Write(this.loggerType, this.GetTargetsForLevel(level), LogEventInfo.Create(level, this.Name, message, ex), this.Factory);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000106AF File Offset: 0x0000E8AF
		internal void WriteToTargets(LogLevel level, [Localizable(false)] string message, object[] args)
		{
			this.WriteToTargets(level, null, message, args);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000106BB File Offset: 0x0000E8BB
		internal void WriteToTargets(LogEventInfo logEvent)
		{
			LoggerImpl.Write(this.loggerType, this.GetTargetsForLevel(logEvent.Level), logEvent, this.Factory);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000106DB File Offset: 0x0000E8DB
		internal void WriteToTargets(Type wrapperType, LogEventInfo logEvent)
		{
			LoggerImpl.Write(wrapperType, this.GetTargetsForLevel(logEvent.Level), logEvent, this.Factory);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000106F8 File Offset: 0x0000E8F8
		internal void SetConfiguration(LoggerConfiguration newConfiguration)
		{
			this.configuration = newConfiguration;
			this.isTraceEnabled = newConfiguration.IsEnabled(LogLevel.Trace);
			this.isDebugEnabled = newConfiguration.IsEnabled(LogLevel.Debug);
			this.isInfoEnabled = newConfiguration.IsEnabled(LogLevel.Info);
			this.isWarnEnabled = newConfiguration.IsEnabled(LogLevel.Warn);
			this.isErrorEnabled = newConfiguration.IsEnabled(LogLevel.Error);
			this.isFatalEnabled = newConfiguration.IsEnabled(LogLevel.Fatal);
			EventHandler<EventArgs> loggerReconfigured = this.LoggerReconfigured;
			if (loggerReconfigured != null)
			{
				loggerReconfigured(this, new EventArgs());
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00010796 File Offset: 0x0000E996
		private TargetWithFilterChain GetTargetsForLevel(LogLevel level)
		{
			return this.configuration.GetTargetsForLevel(level);
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x060005F4 RID: 1524 RVA: 0x000107A8 File Offset: 0x0000E9A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, object value)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x060005F5 RID: 1525 RVA: 0x000107D8 File Offset: 0x0000E9D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, object value)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x060005F6 RID: 1526 RVA: 0x00010808 File Offset: 0x0000EA08
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, object arg1, object arg2)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x060005F7 RID: 1527 RVA: 0x00010838 File Offset: 0x0000EA38
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, object arg1, object arg2, object arg3)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005F8 RID: 1528 RVA: 0x0001086C File Offset: 0x0000EA6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005F9 RID: 1529 RVA: 0x000108A0 File Offset: 0x0000EAA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, bool argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005FA RID: 1530 RVA: 0x000108D0 File Offset: 0x0000EAD0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005FB RID: 1531 RVA: 0x00010904 File Offset: 0x0000EB04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, char argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005FC RID: 1532 RVA: 0x00010934 File Offset: 0x0000EB34
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005FD RID: 1533 RVA: 0x00010968 File Offset: 0x0000EB68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, byte argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005FE RID: 1534 RVA: 0x00010998 File Offset: 0x0000EB98
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060005FF RID: 1535 RVA: 0x000109C4 File Offset: 0x0000EBC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, string argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000600 RID: 1536 RVA: 0x000109F0 File Offset: 0x0000EBF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000601 RID: 1537 RVA: 0x00010A24 File Offset: 0x0000EC24
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, int argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000602 RID: 1538 RVA: 0x00010A54 File Offset: 0x0000EC54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000603 RID: 1539 RVA: 0x00010A88 File Offset: 0x0000EC88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, long argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000604 RID: 1540 RVA: 0x00010AB8 File Offset: 0x0000ECB8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000605 RID: 1541 RVA: 0x00010AEC File Offset: 0x0000ECEC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, float argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000606 RID: 1542 RVA: 0x00010B1C File Offset: 0x0000ED1C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000607 RID: 1543 RVA: 0x00010B50 File Offset: 0x0000ED50
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, double argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000608 RID: 1544 RVA: 0x00010B80 File Offset: 0x0000ED80
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000609 RID: 1545 RVA: 0x00010BB4 File Offset: 0x0000EDB4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, decimal argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600060A RID: 1546 RVA: 0x00010BE4 File Offset: 0x0000EDE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600060B RID: 1547 RVA: 0x00010C10 File Offset: 0x0000EE10
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, object argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600060C RID: 1548 RVA: 0x00010C3C File Offset: 0x0000EE3C
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600060D RID: 1549 RVA: 0x00010C70 File Offset: 0x0000EE70
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Log(LogLevel level, string message, sbyte argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600060E RID: 1550 RVA: 0x00010CA0 File Offset: 0x0000EEA0
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600060F RID: 1551 RVA: 0x00010CD4 File Offset: 0x0000EED4
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Log(LogLevel level, string message, uint argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000610 RID: 1552 RVA: 0x00010D04 File Offset: 0x0000EF04
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Log(LogLevel level, IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000611 RID: 1553 RVA: 0x00010D38 File Offset: 0x0000EF38
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Log(LogLevel level, string message, ulong argument)
		{
			if (this.IsEnabled(level))
			{
				this.WriteToTargets(level, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level.
		/// </summary>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x06000612 RID: 1554 RVA: 0x00010D68 File Offset: 0x0000EF68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(object value)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x06000613 RID: 1555 RVA: 0x00010D9C File Offset: 0x0000EF9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, object value)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x06000614 RID: 1556 RVA: 0x00010DD0 File Offset: 0x0000EFD0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, object arg1, object arg2)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x06000615 RID: 1557 RVA: 0x00010E04 File Offset: 0x0000F004
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, object arg1, object arg2, object arg3)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000616 RID: 1558 RVA: 0x00010E3C File Offset: 0x0000F03C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000617 RID: 1559 RVA: 0x00010E70 File Offset: 0x0000F070
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, bool argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000618 RID: 1560 RVA: 0x00010EA4 File Offset: 0x0000F0A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000619 RID: 1561 RVA: 0x00010ED8 File Offset: 0x0000F0D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, char argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600061A RID: 1562 RVA: 0x00010F0C File Offset: 0x0000F10C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600061B RID: 1563 RVA: 0x00010F40 File Offset: 0x0000F140
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, byte argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600061C RID: 1564 RVA: 0x00010F74 File Offset: 0x0000F174
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600061D RID: 1565 RVA: 0x00010FA4 File Offset: 0x0000F1A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, string argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600061E RID: 1566 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600061F RID: 1567 RVA: 0x00011008 File Offset: 0x0000F208
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, int argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000620 RID: 1568 RVA: 0x0001103C File Offset: 0x0000F23C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000621 RID: 1569 RVA: 0x00011070 File Offset: 0x0000F270
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, long argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000622 RID: 1570 RVA: 0x000110A4 File Offset: 0x0000F2A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000623 RID: 1571 RVA: 0x000110D8 File Offset: 0x0000F2D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, float argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000624 RID: 1572 RVA: 0x0001110C File Offset: 0x0000F30C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000625 RID: 1573 RVA: 0x00011140 File Offset: 0x0000F340
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, double argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000626 RID: 1574 RVA: 0x00011174 File Offset: 0x0000F374
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000627 RID: 1575 RVA: 0x000111A8 File Offset: 0x0000F3A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, decimal argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000628 RID: 1576 RVA: 0x000111DC File Offset: 0x0000F3DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000629 RID: 1577 RVA: 0x0001120C File Offset: 0x0000F40C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, object argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600062A RID: 1578 RVA: 0x0001123C File Offset: 0x0000F43C
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600062B RID: 1579 RVA: 0x00011270 File Offset: 0x0000F470
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Trace(string message, sbyte argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600062C RID: 1580 RVA: 0x000112A4 File Offset: 0x0000F4A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Trace(IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600062D RID: 1581 RVA: 0x000112D8 File Offset: 0x0000F4D8
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Trace(string message, uint argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600062E RID: 1582 RVA: 0x0001130C File Offset: 0x0000F50C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Trace(IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Trace</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600062F RID: 1583 RVA: 0x00011340 File Offset: 0x0000F540
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Trace(string message, ulong argument)
		{
			if (this.IsTraceEnabled)
			{
				this.WriteToTargets(LogLevel.Trace, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level.
		/// </summary>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x06000630 RID: 1584 RVA: 0x00011374 File Offset: 0x0000F574
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(object value)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x06000631 RID: 1585 RVA: 0x000113A8 File Offset: 0x0000F5A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, object value)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x06000632 RID: 1586 RVA: 0x000113DC File Offset: 0x0000F5DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, object arg1, object arg2)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x06000633 RID: 1587 RVA: 0x00011410 File Offset: 0x0000F610
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, object arg1, object arg2, object arg3)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000634 RID: 1588 RVA: 0x00011448 File Offset: 0x0000F648
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000635 RID: 1589 RVA: 0x0001147C File Offset: 0x0000F67C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, bool argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000636 RID: 1590 RVA: 0x000114B0 File Offset: 0x0000F6B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000637 RID: 1591 RVA: 0x000114E4 File Offset: 0x0000F6E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, char argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000638 RID: 1592 RVA: 0x00011518 File Offset: 0x0000F718
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000639 RID: 1593 RVA: 0x0001154C File Offset: 0x0000F74C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, byte argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600063A RID: 1594 RVA: 0x00011580 File Offset: 0x0000F780
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600063B RID: 1595 RVA: 0x000115B0 File Offset: 0x0000F7B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, string argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600063C RID: 1596 RVA: 0x000115E0 File Offset: 0x0000F7E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600063D RID: 1597 RVA: 0x00011614 File Offset: 0x0000F814
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, int argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600063E RID: 1598 RVA: 0x00011648 File Offset: 0x0000F848
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600063F RID: 1599 RVA: 0x0001167C File Offset: 0x0000F87C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, long argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000640 RID: 1600 RVA: 0x000116B0 File Offset: 0x0000F8B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000641 RID: 1601 RVA: 0x000116E4 File Offset: 0x0000F8E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, float argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000642 RID: 1602 RVA: 0x00011718 File Offset: 0x0000F918
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000643 RID: 1603 RVA: 0x0001174C File Offset: 0x0000F94C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, double argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000644 RID: 1604 RVA: 0x00011780 File Offset: 0x0000F980
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000645 RID: 1605 RVA: 0x000117B4 File Offset: 0x0000F9B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, decimal argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000646 RID: 1606 RVA: 0x000117E8 File Offset: 0x0000F9E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000647 RID: 1607 RVA: 0x00011818 File Offset: 0x0000FA18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, object argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000648 RID: 1608 RVA: 0x00011848 File Offset: 0x0000FA48
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Debug(IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000649 RID: 1609 RVA: 0x0001187C File Offset: 0x0000FA7C
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, sbyte argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600064A RID: 1610 RVA: 0x000118B0 File Offset: 0x0000FAB0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Debug(IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600064B RID: 1611 RVA: 0x000118E4 File Offset: 0x0000FAE4
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Debug(string message, uint argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600064C RID: 1612 RVA: 0x00011918 File Offset: 0x0000FB18
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Debug(IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Debug</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600064D RID: 1613 RVA: 0x0001194C File Offset: 0x0000FB4C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Debug(string message, ulong argument)
		{
			if (this.IsDebugEnabled)
			{
				this.WriteToTargets(LogLevel.Debug, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level.
		/// </summary>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600064E RID: 1614 RVA: 0x00011980 File Offset: 0x0000FB80
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(object value)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600064F RID: 1615 RVA: 0x000119B4 File Offset: 0x0000FBB4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, object value)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x06000650 RID: 1616 RVA: 0x000119E8 File Offset: 0x0000FBE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, object arg1, object arg2)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x06000651 RID: 1617 RVA: 0x00011A1C File Offset: 0x0000FC1C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, object arg1, object arg2, object arg3)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000652 RID: 1618 RVA: 0x00011A54 File Offset: 0x0000FC54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000653 RID: 1619 RVA: 0x00011A88 File Offset: 0x0000FC88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, bool argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000654 RID: 1620 RVA: 0x00011ABC File Offset: 0x0000FCBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000655 RID: 1621 RVA: 0x00011AF0 File Offset: 0x0000FCF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, char argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000656 RID: 1622 RVA: 0x00011B24 File Offset: 0x0000FD24
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000657 RID: 1623 RVA: 0x00011B58 File Offset: 0x0000FD58
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, byte argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000658 RID: 1624 RVA: 0x00011B8C File Offset: 0x0000FD8C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000659 RID: 1625 RVA: 0x00011BBC File Offset: 0x0000FDBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, string argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600065A RID: 1626 RVA: 0x00011BEC File Offset: 0x0000FDEC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600065B RID: 1627 RVA: 0x00011C20 File Offset: 0x0000FE20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, int argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600065C RID: 1628 RVA: 0x00011C54 File Offset: 0x0000FE54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600065D RID: 1629 RVA: 0x00011C88 File Offset: 0x0000FE88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, long argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600065E RID: 1630 RVA: 0x00011CBC File Offset: 0x0000FEBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600065F RID: 1631 RVA: 0x00011CF0 File Offset: 0x0000FEF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, float argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000660 RID: 1632 RVA: 0x00011D24 File Offset: 0x0000FF24
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000661 RID: 1633 RVA: 0x00011D58 File Offset: 0x0000FF58
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, double argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000662 RID: 1634 RVA: 0x00011D8C File Offset: 0x0000FF8C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000663 RID: 1635 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, decimal argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000664 RID: 1636 RVA: 0x00011DF4 File Offset: 0x0000FFF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000665 RID: 1637 RVA: 0x00011E24 File Offset: 0x00010024
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(string message, object argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000666 RID: 1638 RVA: 0x00011E54 File Offset: 0x00010054
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Info(IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000667 RID: 1639 RVA: 0x00011E88 File Offset: 0x00010088
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Info(string message, sbyte argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000668 RID: 1640 RVA: 0x00011EBC File Offset: 0x000100BC
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000669 RID: 1641 RVA: 0x00011EF0 File Offset: 0x000100F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Info(string message, uint argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600066A RID: 1642 RVA: 0x00011F24 File Offset: 0x00010124
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Info(IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Info</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600066B RID: 1643 RVA: 0x00011F58 File Offset: 0x00010158
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Info(string message, ulong argument)
		{
			if (this.IsInfoEnabled)
			{
				this.WriteToTargets(LogLevel.Info, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level.
		/// </summary>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600066C RID: 1644 RVA: 0x00011F8C File Offset: 0x0001018C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(object value)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600066D RID: 1645 RVA: 0x00011FC0 File Offset: 0x000101C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, object value)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x0600066E RID: 1646 RVA: 0x00011FF4 File Offset: 0x000101F4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, object arg1, object arg2)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x0600066F RID: 1647 RVA: 0x00012028 File Offset: 0x00010228
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, object arg1, object arg2, object arg3)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000670 RID: 1648 RVA: 0x00012060 File Offset: 0x00010260
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000671 RID: 1649 RVA: 0x00012094 File Offset: 0x00010294
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, bool argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000672 RID: 1650 RVA: 0x000120C8 File Offset: 0x000102C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000673 RID: 1651 RVA: 0x000120FC File Offset: 0x000102FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, char argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000674 RID: 1652 RVA: 0x00012130 File Offset: 0x00010330
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000675 RID: 1653 RVA: 0x00012164 File Offset: 0x00010364
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, byte argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000676 RID: 1654 RVA: 0x00012198 File Offset: 0x00010398
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000677 RID: 1655 RVA: 0x000121C8 File Offset: 0x000103C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, string argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000678 RID: 1656 RVA: 0x000121F8 File Offset: 0x000103F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000679 RID: 1657 RVA: 0x0001222C File Offset: 0x0001042C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, int argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600067A RID: 1658 RVA: 0x00012260 File Offset: 0x00010460
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600067B RID: 1659 RVA: 0x00012294 File Offset: 0x00010494
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, long argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600067C RID: 1660 RVA: 0x000122C8 File Offset: 0x000104C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600067D RID: 1661 RVA: 0x000122FC File Offset: 0x000104FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, float argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600067E RID: 1662 RVA: 0x00012330 File Offset: 0x00010530
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600067F RID: 1663 RVA: 0x00012364 File Offset: 0x00010564
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, double argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000680 RID: 1664 RVA: 0x00012398 File Offset: 0x00010598
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000681 RID: 1665 RVA: 0x000123CC File Offset: 0x000105CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, decimal argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000682 RID: 1666 RVA: 0x00012400 File Offset: 0x00010600
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000683 RID: 1667 RVA: 0x00012430 File Offset: 0x00010630
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(string message, object argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000684 RID: 1668 RVA: 0x00012460 File Offset: 0x00010660
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Warn(IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000685 RID: 1669 RVA: 0x00012494 File Offset: 0x00010694
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Warn(string message, sbyte argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000686 RID: 1670 RVA: 0x000124C8 File Offset: 0x000106C8
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000687 RID: 1671 RVA: 0x000124FC File Offset: 0x000106FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Warn(string message, uint argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000688 RID: 1672 RVA: 0x00012530 File Offset: 0x00010730
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Warn(IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Warn</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000689 RID: 1673 RVA: 0x00012564 File Offset: 0x00010764
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Warn(string message, ulong argument)
		{
			if (this.IsWarnEnabled)
			{
				this.WriteToTargets(LogLevel.Warn, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level.
		/// </summary>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600068A RID: 1674 RVA: 0x00012598 File Offset: 0x00010798
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(object value)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600068B RID: 1675 RVA: 0x000125CC File Offset: 0x000107CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, object value)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x0600068C RID: 1676 RVA: 0x00012600 File Offset: 0x00010800
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, object arg1, object arg2)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x0600068D RID: 1677 RVA: 0x00012634 File Offset: 0x00010834
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, object arg1, object arg2, object arg3)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600068E RID: 1678 RVA: 0x0001266C File Offset: 0x0001086C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600068F RID: 1679 RVA: 0x000126A0 File Offset: 0x000108A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, bool argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000690 RID: 1680 RVA: 0x000126D4 File Offset: 0x000108D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000691 RID: 1681 RVA: 0x00012708 File Offset: 0x00010908
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, char argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000692 RID: 1682 RVA: 0x0001273C File Offset: 0x0001093C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000693 RID: 1683 RVA: 0x00012770 File Offset: 0x00010970
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, byte argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000694 RID: 1684 RVA: 0x000127A4 File Offset: 0x000109A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000695 RID: 1685 RVA: 0x000127D4 File Offset: 0x000109D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, string argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000696 RID: 1686 RVA: 0x00012804 File Offset: 0x00010A04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000697 RID: 1687 RVA: 0x00012838 File Offset: 0x00010A38
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, int argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000698 RID: 1688 RVA: 0x0001286C File Offset: 0x00010A6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000699 RID: 1689 RVA: 0x000128A0 File Offset: 0x00010AA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, long argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600069A RID: 1690 RVA: 0x000128D4 File Offset: 0x00010AD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600069B RID: 1691 RVA: 0x00012908 File Offset: 0x00010B08
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, float argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600069C RID: 1692 RVA: 0x0001293C File Offset: 0x00010B3C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600069D RID: 1693 RVA: 0x00012970 File Offset: 0x00010B70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, double argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600069E RID: 1694 RVA: 0x000129A4 File Offset: 0x00010BA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600069F RID: 1695 RVA: 0x000129D8 File Offset: 0x00010BD8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, decimal argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A0 RID: 1696 RVA: 0x00012A0C File Offset: 0x00010C0C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A1 RID: 1697 RVA: 0x00012A3C File Offset: 0x00010C3C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, object argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A2 RID: 1698 RVA: 0x00012A6C File Offset: 0x00010C6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Error(IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A3 RID: 1699 RVA: 0x00012AA0 File Offset: 0x00010CA0
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, sbyte argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A4 RID: 1700 RVA: 0x00012AD4 File Offset: 0x00010CD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Error(IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A5 RID: 1701 RVA: 0x00012B08 File Offset: 0x00010D08
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, uint argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A6 RID: 1702 RVA: 0x00012B3C File Offset: 0x00010D3C
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Error</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006A7 RID: 1703 RVA: 0x00012B70 File Offset: 0x00010D70
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Error(string message, ulong argument)
		{
			if (this.IsErrorEnabled)
			{
				this.WriteToTargets(LogLevel.Error, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level.
		/// </summary>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x060006A8 RID: 1704 RVA: 0x00012BA4 File Offset: 0x00010DA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(object value)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x060006A9 RID: 1705 RVA: 0x00012BD8 File Offset: 0x00010DD8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, object value)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, "{0}", new object[]
				{
					value
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x060006AA RID: 1706 RVA: 0x00012C0C File Offset: 0x00010E0C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, object arg1, object arg2)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified parameters.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x060006AB RID: 1707 RVA: 0x00012C40 File Offset: 0x00010E40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, object arg1, object arg2, object arg3)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006AC RID: 1708 RVA: 0x00012C78 File Offset: 0x00010E78
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, bool argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006AD RID: 1709 RVA: 0x00012CAC File Offset: 0x00010EAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, bool argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006AE RID: 1710 RVA: 0x00012CE0 File Offset: 0x00010EE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, char argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006AF RID: 1711 RVA: 0x00012D14 File Offset: 0x00010F14
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, char argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B0 RID: 1712 RVA: 0x00012D48 File Offset: 0x00010F48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, byte argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B1 RID: 1713 RVA: 0x00012D7C File Offset: 0x00010F7C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, byte argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B2 RID: 1714 RVA: 0x00012DB0 File Offset: 0x00010FB0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, string argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00012DE0 File Offset: 0x00010FE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, string argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B4 RID: 1716 RVA: 0x00012E10 File Offset: 0x00011010
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, int argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B5 RID: 1717 RVA: 0x00012E44 File Offset: 0x00011044
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, int argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00012E78 File Offset: 0x00011078
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, long argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00012EAC File Offset: 0x000110AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, long argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B8 RID: 1720 RVA: 0x00012EE0 File Offset: 0x000110E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, float argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006B9 RID: 1721 RVA: 0x00012F14 File Offset: 0x00011114
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, float argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006BA RID: 1722 RVA: 0x00012F48 File Offset: 0x00011148
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, double argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006BB RID: 1723 RVA: 0x00012F7C File Offset: 0x0001117C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, double argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006BC RID: 1724 RVA: 0x00012FB0 File Offset: 0x000111B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, decimal argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006BD RID: 1725 RVA: 0x00012FE4 File Offset: 0x000111E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, decimal argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006BE RID: 1726 RVA: 0x00013018 File Offset: 0x00011218
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, object argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006BF RID: 1727 RVA: 0x00013048 File Offset: 0x00011248
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, object argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006C0 RID: 1728 RVA: 0x00013078 File Offset: 0x00011278
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(IFormatProvider formatProvider, string message, sbyte argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006C1 RID: 1729 RVA: 0x000130AC File Offset: 0x000112AC
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, sbyte argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006C2 RID: 1730 RVA: 0x000130E0 File Offset: 0x000112E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Fatal(IFormatProvider formatProvider, string message, uint argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006C3 RID: 1731 RVA: 0x00013114 File Offset: 0x00011314
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fatal(string message, uint argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006C4 RID: 1732 RVA: 0x00013148 File Offset: 0x00011348
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Fatal(IFormatProvider formatProvider, string message, ulong argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, formatProvider, message, new object[]
				{
					argument
				});
			}
		}

		/// <summary>
		/// Writes the diagnostic message at the <c>Fatal</c> level using the specified value as a parameter.
		/// </summary>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060006C5 RID: 1733 RVA: 0x0001317C File Offset: 0x0001137C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public void Fatal(string message, ulong argument)
		{
			if (this.IsFatalEnabled)
			{
				this.WriteToTargets(LogLevel.Fatal, message, new object[]
				{
					argument
				});
			}
		}

		// Token: 0x040001F3 RID: 499
		private readonly Type loggerType = typeof(Logger);

		// Token: 0x040001F4 RID: 500
		private volatile LoggerConfiguration configuration;

		// Token: 0x040001F5 RID: 501
		private volatile bool isTraceEnabled;

		// Token: 0x040001F6 RID: 502
		private volatile bool isDebugEnabled;

		// Token: 0x040001F7 RID: 503
		private volatile bool isInfoEnabled;

		// Token: 0x040001F8 RID: 504
		private volatile bool isWarnEnabled;

		// Token: 0x040001F9 RID: 505
		private volatile bool isErrorEnabled;

		// Token: 0x040001FA RID: 506
		private volatile bool isFatalEnabled;
	}
}
