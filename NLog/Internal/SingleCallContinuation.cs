using System;
using System.Threading;
using NLog.Common;

namespace NLog.Internal
{
	/// <summary>
	/// Implements a single-call guard around given continuation function.
	/// </summary>
	// Token: 0x02000083 RID: 131
	internal class SingleCallContinuation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.SingleCallContinuation" /> class.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000322 RID: 802 RVA: 0x0000A1FF File Offset: 0x000083FF
		public SingleCallContinuation(AsyncContinuation asyncContinuation)
		{
			this.asyncContinuation = asyncContinuation;
		}

		/// <summary>
		/// Continuation function which implements the single-call guard.
		/// </summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x06000323 RID: 803 RVA: 0x0000A210 File Offset: 0x00008410
		public void Function(Exception exception)
		{
			try
			{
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
				SingleCallContinuation.ReportExceptionInHandler(exception2);
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000A25C File Offset: 0x0000845C
		private static void ReportExceptionInHandler(Exception exception)
		{
			InternalLogger.Error("Exception in asynchronous handler {0}", new object[]
			{
				exception
			});
		}

		// Token: 0x040000D7 RID: 215
		private AsyncContinuation asyncContinuation;
	}
}
