using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using NLog.Common;
using NLog.Config;
using NLog.Filters;
using NLog.Internal;
using NLog.Targets;

namespace NLog
{
	/// <summary>
	/// Implementation of logging engine.
	/// </summary>
	// Token: 0x020000E3 RID: 227
	internal static class LoggerImpl
	{
		// Token: 0x060006C6 RID: 1734 RVA: 0x000131E8 File Offset: 0x000113E8
		internal static void Write(Type loggerType, TargetWithFilterChain targets, LogEventInfo logEvent, LogFactory factory)
		{
			if (targets == null)
			{
				return;
			}
			StackTraceUsage stackTraceUsage = targets.GetStackTraceUsage();
			if (stackTraceUsage != StackTraceUsage.None && !logEvent.HasStackTrace)
			{
				StackTrace stackTrace = new StackTrace(0, stackTraceUsage == StackTraceUsage.WithSource);
				int userStackFrame = LoggerImpl.FindCallingMethodOnStackTrace(stackTrace, loggerType);
				logEvent.SetStackTrace(stackTrace, userStackFrame);
			}
			int originalThreadId = Thread.CurrentThread.ManagedThreadId;
			AsyncContinuation onException = delegate(Exception ex)
			{
				if (ex != null && factory.ThrowExceptions && Thread.CurrentThread.ManagedThreadId == originalThreadId)
				{
					throw new NLogRuntimeException("Exception occurred in NLog", ex);
				}
			};
			for (TargetWithFilterChain targetWithFilterChain = targets; targetWithFilterChain != null; targetWithFilterChain = targetWithFilterChain.NextInChain)
			{
				if (!LoggerImpl.WriteToTargetWithFilterChain(targetWithFilterChain, logEvent, onException))
				{
					return;
				}
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00013274 File Offset: 0x00011474
		private static int FindCallingMethodOnStackTrace(StackTrace stackTrace, Type loggerType)
		{
			int num = 0;
			for (int i = 0; i < stackTrace.FrameCount; i++)
			{
				StackFrame frame = stackTrace.GetFrame(i);
				MethodBase method = frame.GetMethod();
				Assembly assembly = null;
				if (method.DeclaringType != null)
				{
					assembly = method.DeclaringType.Assembly;
				}
				if (LoggerImpl.SkipAssembly(assembly) || method.DeclaringType == loggerType)
				{
					num = i + 1;
				}
				else if (num != 0)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000132D7 File Offset: 0x000114D7
		private static bool SkipAssembly(Assembly assembly)
		{
			return assembly == LoggerImpl.nlogAssembly || assembly == LoggerImpl.mscorlibAssembly || assembly == LoggerImpl.systemAssembly;
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000132F8 File Offset: 0x000114F8
		private static bool WriteToTargetWithFilterChain(TargetWithFilterChain targetListHead, LogEventInfo logEvent, AsyncContinuation onException)
		{
			Target target = targetListHead.Target;
			FilterResult filterResult = LoggerImpl.GetFilterResult(targetListHead.FilterChain, logEvent);
			if (filterResult == FilterResult.Ignore || filterResult == FilterResult.IgnoreFinal)
			{
				if (InternalLogger.IsDebugEnabled)
				{
					InternalLogger.Debug("{0}.{1} Rejecting message because of a filter.", new object[]
					{
						logEvent.LoggerName,
						logEvent.Level
					});
				}
				return filterResult != FilterResult.IgnoreFinal;
			}
			target.WriteAsyncLogEvent(logEvent.WithContinuation(onException));
			return filterResult != FilterResult.LogFinal;
		}

		/// <summary>
		/// Gets the filter result.
		/// </summary>
		/// <param name="filterChain">The filter chain.</param>
		/// <param name="logEvent">The log event.</param>
		/// <returns>The result of the filter.</returns>
		// Token: 0x060006CA RID: 1738 RVA: 0x00013368 File Offset: 0x00011568
		private static FilterResult GetFilterResult(IEnumerable<Filter> filterChain, LogEventInfo logEvent)
		{
			FilterResult filterResult = FilterResult.Neutral;
			FilterResult result;
			try
			{
				foreach (Filter filter in filterChain)
				{
					filterResult = filter.GetFilterResult(logEvent);
					if (filterResult != FilterResult.Neutral)
					{
						break;
					}
				}
				result = filterResult;
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Warn("Exception during filter evaluation: {0}", new object[]
				{
					ex
				});
				result = FilterResult.Ignore;
			}
			return result;
		}

		// Token: 0x040001FE RID: 510
		private const int StackTraceSkipMethods = 0;

		// Token: 0x040001FF RID: 511
		private static readonly Assembly nlogAssembly = typeof(LoggerImpl).Assembly;

		// Token: 0x04000200 RID: 512
		private static readonly Assembly mscorlibAssembly = typeof(string).Assembly;

		// Token: 0x04000201 RID: 513
		private static readonly Assembly systemAssembly = typeof(Debug).Assembly;
	}
}
