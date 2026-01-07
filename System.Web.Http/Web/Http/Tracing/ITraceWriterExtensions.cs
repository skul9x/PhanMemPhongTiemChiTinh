using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing
{
	/// <summary>Represents an extension methods for <see cref="T:System.Web.Http.Tracing.ITraceWriter" />. </summary>
	// Token: 0x020000C8 RID: 200
	public static class ITraceWriterExtensions
	{
		/// <summary>Provides a set of methods and properties that help debug your code with the specified writer, request, category, exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x060004FA RID: 1274 RVA: 0x00011366 File Offset: 0x0000F566
		public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Debug, messageFormat, messageArguments);
		}

		/// <summary>Provides a set of methods and properties that help debug your code with the specified writer, request, category and exception.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x060004FB RID: 1275 RVA: 0x00011374 File Offset: 0x0000F574
		public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Debug, exception);
		}

		/// <summary>Provides a set of methods and properties that help debug your code with the specified writer, request, category, exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x060004FC RID: 1276 RVA: 0x00011380 File Offset: 0x0000F580
		public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Debug, exception, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the list with the specified writer, request, category, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The argument in the message.</param>
		// Token: 0x060004FD RID: 1277 RVA: 0x00011390 File Offset: 0x0000F590
		public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Error, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the list with the specified writer, request, category and exception.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x060004FE RID: 1278 RVA: 0x0001139E File Offset: 0x0000F59E
		public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Error, exception);
		}

		/// <summary>Displays an error message in the list with the specified writer, request, category, exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The exception.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The argument in the message.</param>
		// Token: 0x060004FF RID: 1279 RVA: 0x000113AA File Offset: 0x0000F5AA
		public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Error, exception, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the <see cref="T:System.Web.Http.Tracing.ITraceWriterExtensions" /> class with the specified writer, request, category and message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000500 RID: 1280 RVA: 0x000113BA File Offset: 0x0000F5BA
		public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Fatal, messageFormat, messageArguments);
		}

		/// <summary>Displays an error message in the <see cref="T:System.Web.Http.Tracing.ITraceWriterExtensions" /> class with the specified writer, request, category and exception.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The exception that appears during execution.</param>
		// Token: 0x06000501 RID: 1281 RVA: 0x000113C8 File Offset: 0x0000F5C8
		public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Fatal, exception);
		}

		/// <summary>Displays an error message in the <see cref="T:System.Web.Http.Tracing.ITraceWriterExtensions" /> class with the specified writer, request, category and exception, message format and argument.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The exception.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000502 RID: 1282 RVA: 0x000113D4 File Offset: 0x0000F5D4
		public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Fatal, exception, messageFormat, messageArguments);
		}

		/// <summary>Displays the details in the <see cref="System.Web.Http.Tracing.ITraceWriterExtensions" />.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000503 RID: 1283 RVA: 0x000113E4 File Offset: 0x0000F5E4
		public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Info, messageFormat, messageArguments);
		}

		/// <summary>Displays the details in the <see cref="System.Web.Http.Tracing.ITraceWriterExtensions" />.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x06000504 RID: 1284 RVA: 0x000113F2 File Offset: 0x0000F5F2
		public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Info, exception);
		}

		/// <summary>Displays the details in the <see cref="System.Web.Http.Tracing.ITraceWriterExtensions" />.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000505 RID: 1285 RVA: 0x000113FE File Offset: 0x0000F5FE
		public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Info, exception, messageFormat, messageArguments);
		}

		/// <summary>Indicates the trace listeners in the Listeners collection.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The trace level.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x06000506 RID: 1286 RVA: 0x00011424 File Offset: 0x0000F624
		public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, Exception exception)
		{
			if (traceWriter == null)
			{
				throw System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (exception == null)
			{
				throw System.Web.Http.Error.ArgumentNull("exception");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Exception = exception;
			});
		}

		/// <summary>Indicates the trace listeners in the Listeners collection.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The trace level.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000507 RID: 1287 RVA: 0x000114A4 File Offset: 0x0000F6A4
		public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, Exception exception, string messageFormat, params object[] messageArguments)
		{
			if (traceWriter == null)
			{
				throw System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (exception == null)
			{
				throw System.Web.Http.Error.ArgumentNull("exception");
			}
			if (messageFormat == null)
			{
				throw System.Web.Http.Error.ArgumentNull("messageFormat");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Exception = exception;
				traceRecord.Message = System.Web.Http.Error.Format(messageFormat, messageArguments);
			});
		}

		/// <summary>Indicates the trace listeners in the Listeners collection.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x06000508 RID: 1288 RVA: 0x0001153C File Offset: 0x0000F73C
		public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string messageFormat, params object[] messageArguments)
		{
			if (traceWriter == null)
			{
				throw System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (messageFormat == null)
			{
				throw System.Web.Http.Error.ArgumentNull("messageFormat");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Message = System.Web.Http.Error.Format(messageFormat, messageArguments);
			});
		}

		/// <summary>Traces both a begin and an end trace around a specified operation.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace.  It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="operatorName">The name of the object performing the operation. It may be null.</param>
		/// <param name="operationName">The name of the operation being performed.  It may be null.</param>
		/// <param name="beginTrace">The <see cref="T:System.Action" /> to invoke prior to performing the operation,  allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="execute">An &lt;see cref="T:System.Func`1" /&gt; that returns the <see cref="T:System.Threading.Tasks.Task" /> that will perform the operation.</param>
		/// <param name="endTrace">The <see cref="T:System.Action" /> to invoke after successfully performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in.  It may be null.</param>
		/// <param name="errorTrace">The <see cref="T:System.Action" /> to invoke if an error was encountered performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		// Token: 0x06000509 RID: 1289 RVA: 0x00011670 File Offset: 0x0000F870
		public static void TraceBeginEnd(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Action execute, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace)
		{
			if (traceWriter == null)
			{
				throw System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (execute == null)
			{
				throw System.Web.Http.Error.ArgumentNull("execute");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.Begin;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (beginTrace != null)
				{
					beginTrace(traceRecord);
				}
			});
			try
			{
				execute();
				traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					if (endTrace != null)
					{
						endTrace(traceRecord);
					}
				});
			}
			catch (Exception ex)
			{
				Exception ex2;
				Exception ex = ex2;
				traceWriter.Trace(request, category, TraceLevel.Error, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					traceRecord.Exception = ex;
					if (errorTrace != null)
					{
						errorTrace(traceRecord);
					}
				});
				throw;
			}
		}

		/// <summary> Traces both a begin and an end trace around a specified operation. </summary>
		/// <returns>The <see cref="T:System.Threading.Tasks.Task" /> returned by the operation.</returns>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="operatorName">The name of the object performing the operation. It may be null.</param>
		/// <param name="operationName">The name of the operation being performed. It may be null.</param>
		/// <param name="beginTrace">The <see cref="T:System.Action" /> to invoke prior to performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="execute">An &lt;see cref="T:System.Func`1" /&gt; that returns the <see cref="T:System.Threading.Tasks.Task" /> that will perform the operation.</param>
		/// <param name="endTrace">The <see cref="T:System.Action" /> to invoke after successfully performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. The result of the completed task will also be passed to this action. This action may be null.</param>
		/// <param name="errorTrace">The <see cref="T:System.Action" /> to invoke if an error was encountered performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <typeparam name="TResult">The type of result produced by the <see cref="T:System.Threading.Tasks.Task" />.</typeparam>
		// Token: 0x0600050A RID: 1290 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public static Task<TResult> TraceBeginEndAsync<TResult>(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Func<Task<TResult>> execute, Action<TraceRecord, TResult> endTrace, Action<TraceRecord> errorTrace)
		{
			if (traceWriter == null)
			{
				throw System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (execute == null)
			{
				throw System.Web.Http.Error.ArgumentNull("execute");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.Begin;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (beginTrace != null)
				{
					beginTrace(traceRecord);
				}
			});
			Task<TResult> result2;
			try
			{
				Task<TResult> task = execute();
				if (task == null)
				{
					result2 = task;
				}
				else
				{
					result2 = task.Then(delegate(TResult result)
					{
						traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
						{
							traceRecord.Kind = TraceKind.End;
							traceRecord.Operator = operatorName;
							traceRecord.Operation = operationName;
							if (endTrace != null)
							{
								endTrace(traceRecord, result);
							}
						});
						return result;
					}, default(CancellationToken), false).Catch(delegate(CatchInfo<TResult> info)
					{
						traceWriter.Trace(request, category, TraceLevel.Error, delegate(TraceRecord traceRecord)
						{
							traceRecord.Kind = TraceKind.End;
							traceRecord.Exception = info.Exception.GetBaseException();
							traceRecord.Operator = operatorName;
							traceRecord.Operation = operationName;
							if (errorTrace != null)
							{
								errorTrace(traceRecord);
							}
						});
						return info.Throw();
					}, default(CancellationToken)).Finally(delegate()
					{
						if (task.IsCanceled)
						{
							traceWriter.Trace(request, category, TraceLevel.Warn, delegate(TraceRecord traceRecord)
							{
								traceRecord.Kind = TraceKind.End;
								traceRecord.Operator = operatorName;
								traceRecord.Operation = operationName;
								traceRecord.Message = SRResources.TraceCancelledMessage;
								if (errorTrace != null)
								{
									errorTrace(traceRecord);
								}
							});
						}
					}, false);
				}
			}
			catch (Exception ex)
			{
				Exception ex2;
				Exception ex = ex2;
				traceWriter.Trace(request, category, TraceLevel.Error, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					traceRecord.Exception = ex;
					if (errorTrace != null)
					{
						errorTrace(traceRecord);
					}
				});
				throw;
			}
			return result2;
		}

		/// <summary> Traces both a begin and an end trace around a specified operation. </summary>
		/// <returns>The <see cref="T:System.Threading.Tasks.Task" /> returned by the operation.</returns>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace.  It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> of the trace.</param>
		/// <param name="operatorName">The name of the object performing the operation. It may be null.</param>
		/// <param name="operationName">The name of the operation being performed. It may be null.</param>
		/// <param name="beginTrace">The <see cref="T:System.Action" /> to invoke prior to performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="execute">An &lt;see cref="T:System.Func`1" /&gt; that returns the <see cref="T:System.Threading.Tasks.Task" /> that will perform the operation.</param>
		/// <param name="endTrace">The <see cref="T:System.Action" /> to invoke after successfully performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		/// <param name="errorTrace">The <see cref="T:System.Action" /> to invoke if an error was encountered performing the operation, allowing the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> to be filled in. It may be null.</param>
		// Token: 0x0600050B RID: 1291 RVA: 0x00011E4C File Offset: 0x0001004C
		public static Task TraceBeginEndAsync(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Func<Task> execute, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace)
		{
			if (traceWriter == null)
			{
				throw System.Web.Http.Error.ArgumentNull("traceWriter");
			}
			if (execute == null)
			{
				throw System.Web.Http.Error.ArgumentNull("execute");
			}
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.Begin;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (beginTrace != null)
				{
					beginTrace(traceRecord);
				}
			});
			Task result;
			try
			{
				Task task = execute();
				if (task == null)
				{
					result = task;
				}
				else
				{
					result = task.Then(delegate()
					{
						traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
						{
							traceRecord.Kind = TraceKind.End;
							traceRecord.Operator = operatorName;
							traceRecord.Operation = operationName;
							if (endTrace != null)
							{
								endTrace(traceRecord);
							}
						});
					}, default(CancellationToken), false).Catch(delegate(CatchInfo info)
					{
						traceWriter.Trace(request, category, TraceLevel.Error, delegate(TraceRecord traceRecord)
						{
							traceRecord.Kind = TraceKind.End;
							traceRecord.Exception = info.Exception.GetBaseException();
							traceRecord.Operator = operatorName;
							traceRecord.Operation = operationName;
							if (errorTrace != null)
							{
								errorTrace(traceRecord);
							}
						});
						return info.Throw(info.Exception);
					}, default(CancellationToken)).Finally(delegate()
					{
						if (task.IsCanceled)
						{
							traceWriter.Trace(request, category, TraceLevel.Warn, delegate(TraceRecord traceRecord)
							{
								traceRecord.Kind = TraceKind.End;
								traceRecord.Operator = operatorName;
								traceRecord.Operation = operationName;
								traceRecord.Message = SRResources.TraceCancelledMessage;
								if (errorTrace != null)
								{
									errorTrace(traceRecord);
								}
							});
						}
					}, false);
				}
			}
			catch (Exception ex)
			{
				Exception ex2;
				Exception ex = ex2;
				traceWriter.Trace(request, category, TraceLevel.Error, delegate(TraceRecord traceRecord)
				{
					traceRecord.Kind = TraceKind.End;
					traceRecord.Operator = operatorName;
					traceRecord.Operation = operationName;
					traceRecord.Exception = ex;
					if (errorTrace != null)
					{
						errorTrace(traceRecord);
					}
				});
				throw;
			}
			return result;
		}

		/// <summary>Indicates the warning level of execution.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x0600050C RID: 1292 RVA: 0x00011FE8 File Offset: 0x000101E8
		public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, messageFormat, messageArguments);
		}

		/// <summary>Indicates the warning level of execution.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		// Token: 0x0600050D RID: 1293 RVA: 0x00011FF6 File Offset: 0x000101F6
		public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, exception);
		}

		/// <summary>Indicates the warning level of execution.</summary>
		/// <param name="traceWriter">The <see cref="T:System.Web.Http.Tracing.ITraceWriter" />.</param>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> with which to associate the trace. It may be null.</param>
		/// <param name="category">The logical category of the trace.</param>
		/// <param name="exception">The error occurred during execution.</param>
		/// <param name="messageFormat">The format of the message.</param>
		/// <param name="messageArguments">The message argument.</param>
		// Token: 0x0600050E RID: 1294 RVA: 0x00012002 File Offset: 0x00010202
		public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, exception, messageFormat, messageArguments);
		}
	}
}
