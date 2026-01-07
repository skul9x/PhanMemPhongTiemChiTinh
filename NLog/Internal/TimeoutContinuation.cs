using System;
using System.Threading;
using NLog.Common;

namespace NLog.Internal
{
	/// <summary>
	/// Wraps <see cref="T:NLog.Common.AsyncContinuation" /> with a timeout.
	/// </summary>
	// Token: 0x02000089 RID: 137
	internal class TimeoutContinuation : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.TimeoutContinuation" /> class.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeout">The timeout.</param>
		// Token: 0x06000337 RID: 823 RVA: 0x0000A402 File Offset: 0x00008602
		public TimeoutContinuation(AsyncContinuation asyncContinuation, TimeSpan timeout)
		{
			this.asyncContinuation = asyncContinuation;
			this.timeoutTimer = new Timer(new TimerCallback(this.TimerElapsed), null, timeout, TimeSpan.FromMilliseconds(-1.0));
		}

		/// <summary>
		/// Continuation function which implements the timeout logic.
		/// </summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x06000338 RID: 824 RVA: 0x0000A438 File Offset: 0x00008638
		public void Function(Exception exception)
		{
			try
			{
				this.StopTimer();
				AsyncContinuation asyncContinuation = Interlocked.Exchange<AsyncContinuation>(ref this.asyncContinuation, null);
				if (asyncContinuation != null)
				{
					asyncContinuation(exception);
				}
			}
			catch (Exception exception2)
			{
				if (exception2.MustBeRethrown())
				{
					throw;
				}
				TimeoutContinuation.ReportExceptionInHandler(exception2);
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06000339 RID: 825 RVA: 0x0000A488 File Offset: 0x00008688
		public void Dispose()
		{
			this.StopTimer();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000A498 File Offset: 0x00008698
		private static void ReportExceptionInHandler(Exception exception)
		{
			InternalLogger.Error("Exception in asynchronous handler {0}", new object[]
			{
				exception
			});
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000A4BC File Offset: 0x000086BC
		private void StopTimer()
		{
			lock (this)
			{
				if (this.timeoutTimer != null)
				{
					this.timeoutTimer.Dispose();
					this.timeoutTimer = null;
				}
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000A504 File Offset: 0x00008704
		private void TimerElapsed(object state)
		{
			this.Function(new TimeoutException("Timeout."));
		}

		// Token: 0x040000DC RID: 220
		private AsyncContinuation asyncContinuation;

		// Token: 0x040000DD RID: 221
		private Timer timeoutTimer;
	}
}
