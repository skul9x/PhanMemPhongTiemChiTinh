using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using NLog.Internal;

namespace NLog.Common
{
	/// <summary>
	/// Helpers for asynchronous operations.
	/// </summary>
	// Token: 0x02000007 RID: 7
	public static class AsyncHelpers
	{
		/// <summary>
		/// Iterates over all items in the given collection and runs the specified action
		/// in sequence (each action executes only after the preceding one has completed without an error).
		/// </summary>
		/// <typeparam name="T">Type of each item.</typeparam>
		/// <param name="items">The items to iterate.</param>
		/// <param name="asyncContinuation">The asynchronous continuation to invoke once all items
		/// have been iterated.</param>
		/// <param name="action">The action to invoke for each item.</param>
		// Token: 0x06000038 RID: 56 RVA: 0x000022AC File Offset: 0x000004AC
		public static void ForEachItemSequentially<T>(IEnumerable<T> items, AsyncContinuation asyncContinuation, AsynchronousAction<T> action)
		{
			action = AsyncHelpers.ExceptionGuard<T>(action);
			AsyncContinuation invokeNext = null;
			IEnumerator<T> enumerator = items.GetEnumerator();
			invokeNext = delegate(Exception ex)
			{
				if (ex != null)
				{
					asyncContinuation(ex);
					return;
				}
				if (!enumerator.MoveNext())
				{
					asyncContinuation(null);
					return;
				}
				action(enumerator.Current, AsyncHelpers.PreventMultipleCalls(invokeNext));
			};
			invokeNext(null);
		}

		/// <summary>
		/// Repeats the specified asynchronous action multiple times and invokes asynchronous continuation at the end.
		/// </summary>
		/// <param name="repeatCount">The repeat count.</param>
		/// <param name="asyncContinuation">The asynchronous continuation to invoke at the end.</param>
		/// <param name="action">The action to invoke.</param>
		// Token: 0x06000039 RID: 57 RVA: 0x0000236C File Offset: 0x0000056C
		public static void Repeat(int repeatCount, AsyncContinuation asyncContinuation, AsynchronousAction action)
		{
			action = AsyncHelpers.ExceptionGuard(action);
			AsyncContinuation invokeNext = null;
			int remaining = repeatCount;
			invokeNext = delegate(Exception ex)
			{
				if (ex != null)
				{
					asyncContinuation(ex);
					return;
				}
				if (remaining-- <= 0)
				{
					asyncContinuation(null);
					return;
				}
				action(AsyncHelpers.PreventMultipleCalls(invokeNext));
			};
			invokeNext(null);
		}

		/// <summary>
		/// Modifies the continuation by pre-pending given action to execute just before it.
		/// </summary>
		/// <param name="asyncContinuation">The async continuation.</param>
		/// <param name="action">The action to pre-pend.</param>
		/// <returns>Continuation which will execute the given action before forwarding to the actual continuation.</returns>
		// Token: 0x0600003A RID: 58 RVA: 0x000023FC File Offset: 0x000005FC
		public static AsyncContinuation PrecededBy(AsyncContinuation asyncContinuation, AsynchronousAction action)
		{
			action = AsyncHelpers.ExceptionGuard(action);
			return delegate(Exception ex)
			{
				if (ex != null)
				{
					asyncContinuation(ex);
					return;
				}
				action(AsyncHelpers.PreventMultipleCalls(asyncContinuation));
			};
		}

		/// <summary>
		/// Attaches a timeout to a continuation which will invoke the continuation when the specified
		/// timeout has elapsed.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeout">The timeout.</param>
		/// <returns>Wrapped continuation.</returns>
		// Token: 0x0600003B RID: 59 RVA: 0x0000243C File Offset: 0x0000063C
		public static AsyncContinuation WithTimeout(AsyncContinuation asyncContinuation, TimeSpan timeout)
		{
			return new AsyncContinuation(new TimeoutContinuation(asyncContinuation, timeout).Function);
		}

		/// <summary>
		/// Iterates over all items in the given collection and runs the specified action
		/// in parallel (each action executes on a thread from thread pool).
		/// </summary>
		/// <typeparam name="T">Type of each item.</typeparam>
		/// <param name="values">The items to iterate.</param>
		/// <param name="asyncContinuation">The asynchronous continuation to invoke once all items
		/// have been iterated.</param>
		/// <param name="action">The action to invoke for each item.</param>
		// Token: 0x0600003C RID: 60 RVA: 0x00002520 File Offset: 0x00000720
		public static void ForEachItemInParallel<T>(IEnumerable<T> values, AsyncContinuation asyncContinuation, AsynchronousAction<T> action)
		{
			action = AsyncHelpers.ExceptionGuard<T>(action);
			List<T> list = new List<T>(values);
			int remaining = list.Count;
			List<Exception> exceptions = new List<Exception>();
			InternalLogger.Trace("ForEachItemInParallel() {0} items", new object[]
			{
				list.Count
			});
			if (remaining == 0)
			{
				asyncContinuation(null);
				return;
			}
			AsyncContinuation continuation = delegate(Exception ex)
			{
				InternalLogger.Trace("Continuation invoked: {0}", new object[]
				{
					ex
				});
				List<Exception> exceptions;
				if (ex != null)
				{
					lock (exceptions)
					{
						exceptions.Add(ex);
					}
				}
				int num = Interlocked.Decrement(ref remaining);
				InternalLogger.Trace("Parallel task completed. {0} items remaining", new object[]
				{
					num
				});
				if (num == 0)
				{
					asyncContinuation(AsyncHelpers.GetCombinedException(exceptions));
				}
			};
			foreach (T itemCopy2 in list)
			{
				T itemCopy = itemCopy2;
				ThreadPool.QueueUserWorkItem(delegate(object s)
				{
					action(itemCopy, AsyncHelpers.PreventMultipleCalls(continuation));
				});
			}
		}

		/// <summary>
		/// Runs the specified asynchronous action synchronously (blocks until the continuation has
		/// been invoked).
		/// </summary>
		/// <param name="action">The action.</param>
		/// <remarks>
		/// Using this method is not recommended because it will block the calling thread.
		/// </remarks>
		// Token: 0x0600003D RID: 61 RVA: 0x0000263C File Offset: 0x0000083C
		public static void RunSynchronously(AsynchronousAction action)
		{
			ManualResetEvent ev = new ManualResetEvent(false);
			Exception lastException = null;
			action(AsyncHelpers.PreventMultipleCalls(delegate(Exception ex)
			{
				lastException = ex;
				ev.Set();
			}));
			ev.WaitOne();
			if (lastException != null)
			{
				throw new NLogRuntimeException("Asynchronous exception has occurred.", lastException);
			}
		}

		/// <summary>
		/// Wraps the continuation with a guard which will only make sure that the continuation function
		/// is invoked only once.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <returns>Wrapped asynchronous continuation.</returns>
		// Token: 0x0600003E RID: 62 RVA: 0x0000269E File Offset: 0x0000089E
		public static AsyncContinuation PreventMultipleCalls(AsyncContinuation asyncContinuation)
		{
			if (asyncContinuation.Target is SingleCallContinuation)
			{
				return asyncContinuation;
			}
			return new AsyncContinuation(new SingleCallContinuation(asyncContinuation).Function);
		}

		/// <summary>
		/// Gets the combined exception from all exceptions in the list.
		/// </summary>
		/// <param name="exceptions">The exceptions.</param>
		/// <returns>Combined exception or null if no exception was thrown.</returns>
		// Token: 0x0600003F RID: 63 RVA: 0x000026C0 File Offset: 0x000008C0
		public static Exception GetCombinedException(IList<Exception> exceptions)
		{
			if (exceptions.Count == 0)
			{
				return null;
			}
			if (exceptions.Count == 1)
			{
				return exceptions[0];
			}
			StringBuilder stringBuilder = new StringBuilder();
			string value = string.Empty;
			string newLine = EnvironmentHelper.NewLine;
			foreach (Exception ex in exceptions)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(ex.ToString());
				stringBuilder.Append(newLine);
				value = newLine;
			}
			return new NLogRuntimeException("Got multiple exceptions:\r\n" + stringBuilder);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000027AC File Offset: 0x000009AC
		private static AsynchronousAction ExceptionGuard(AsynchronousAction action)
		{
			return delegate(AsyncContinuation cont)
			{
				try
				{
					action(cont);
				}
				catch (Exception exception)
				{
					if (exception.MustBeRethrown())
					{
						throw;
					}
					cont(exception);
				}
			};
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000281C File Offset: 0x00000A1C
		private static AsynchronousAction<T> ExceptionGuard<T>(AsynchronousAction<T> action)
		{
			return delegate(T argument, AsyncContinuation cont)
			{
				try
				{
					action(argument, cont);
				}
				catch (Exception exception)
				{
					if (exception.MustBeRethrown())
					{
						throw;
					}
					cont(exception);
				}
			};
		}
	}
}
