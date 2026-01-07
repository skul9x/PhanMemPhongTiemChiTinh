using System;
using System.ComponentModel;
using System.Threading;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Retries in case of write error.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/RetryingWrapper_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes each write attempt to be repeated 3 times, 
	/// sleeping 1 second between attempts if first one fails.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/RetryingWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/RetryingWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000137 RID: 311
	[Target("RetryingWrapper", IsWrapper = true)]
	public class RetryingTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RetryingTargetWrapper" /> class.
		/// </summary>
		// Token: 0x06000A20 RID: 2592 RVA: 0x0001BA1F File Offset: 0x00019C1F
		public RetryingTargetWrapper() : this(null, 3, 100)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RetryingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="retryCount">The retry count.</param>
		/// <param name="retryDelayMilliseconds">The retry delay milliseconds.</param>
		// Token: 0x06000A21 RID: 2593 RVA: 0x0001BA2B File Offset: 0x00019C2B
		public RetryingTargetWrapper(Target wrappedTarget, int retryCount, int retryDelayMilliseconds)
		{
			base.WrappedTarget = wrappedTarget;
			this.RetryCount = retryCount;
			this.RetryDelayMilliseconds = retryDelayMilliseconds;
		}

		/// <summary>
		/// Gets or sets the number of retries that should be attempted on the wrapped target in case of a failure.
		/// </summary>
		/// <docgen category="Retrying Options" order="10" />
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0001BA48 File Offset: 0x00019C48
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x0001BA50 File Offset: 0x00019C50
		[DefaultValue(3)]
		public int RetryCount { get; set; }

		/// <summary>
		/// Gets or sets the time to wait between retries in milliseconds.
		/// </summary>
		/// <docgen category="Retrying Options" order="10" />
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0001BA59 File Offset: 0x00019C59
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x0001BA61 File Offset: 0x00019C61
		[DefaultValue(100)]
		public int RetryDelayMilliseconds { get; set; }

		/// <summary>
		/// Writes the specified log event to the wrapped target, retrying and pausing in case of an error.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x06000A26 RID: 2598 RVA: 0x0001BB44 File Offset: 0x00019D44
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			AsyncContinuation continuation = null;
			int counter = 0;
			continuation = delegate(Exception ex)
			{
				if (ex == null)
				{
					logEvent.Continuation(null);
					return;
				}
				int num = Interlocked.Increment(ref counter);
				InternalLogger.Warn("Error while writing to '{0}': {1}. Try {2}/{3}", new object[]
				{
					this.WrappedTarget,
					ex,
					num,
					this.RetryCount
				});
				if (num >= this.RetryCount)
				{
					InternalLogger.Warn("Too many retries. Aborting.");
					logEvent.Continuation(ex);
					return;
				}
				Thread.Sleep(this.RetryDelayMilliseconds);
				this.WrappedTarget.WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(continuation));
			};
			base.WrappedTarget.WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(continuation));
		}
	}
}
