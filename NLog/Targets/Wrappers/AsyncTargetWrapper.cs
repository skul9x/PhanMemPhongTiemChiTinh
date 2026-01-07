using System;
using System.ComponentModel;
using System.Threading;
using NLog.Common;
using NLog.Internal;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Provides asynchronous, buffered execution of target writes.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/AsyncWrapper_target">Documentation on NLog Wiki</seealso>
	/// <remarks>
	/// <p>
	/// Asynchronous target wrapper allows the logger code to execute more quickly, by queueing
	/// messages and processing them in a separate thread. You should wrap targets
	/// that spend a non-trivial amount of time in their Write() method with asynchronous
	/// target to speed up logging.
	/// </p>
	/// <p>
	/// Because asynchronous logging is quite a common scenario, NLog supports a
	/// shorthand notation for wrapping all targets with AsyncWrapper. Just add async="true" to
	/// the &lt;targets/&gt; element in the configuration file.
	/// </p>
	/// <code lang="XML">
	/// <![CDATA[
	/// <targets async="true">
	///    ... your targets go here ...
	/// </targets>
	/// ]]></code>
	/// </remarks>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/AsyncWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/AsyncWrapper/Wrapping File/Example.cs" />
	/// </example>
	// Token: 0x02000129 RID: 297
	[Target("AsyncWrapper", IsWrapper = true)]
	public class AsyncTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.AsyncTargetWrapper" /> class.
		/// </summary>
		// Token: 0x060009BA RID: 2490 RVA: 0x0001AA1E File Offset: 0x00018C1E
		public AsyncTargetWrapper() : this(null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.AsyncTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		// Token: 0x060009BB RID: 2491 RVA: 0x0001AA27 File Offset: 0x00018C27
		public AsyncTargetWrapper(Target wrappedTarget) : this(wrappedTarget, 10000, AsyncTargetWrapperOverflowAction.Discard)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.AsyncTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="queueLimit">Maximum number of requests in the queue.</param>
		/// <param name="overflowAction">The action to be taken when the queue overflows.</param>
		// Token: 0x060009BC RID: 2492 RVA: 0x0001AA38 File Offset: 0x00018C38
		public AsyncTargetWrapper(Target wrappedTarget, int queueLimit, AsyncTargetWrapperOverflowAction overflowAction)
		{
			this.RequestQueue = new AsyncRequestQueue(10000, AsyncTargetWrapperOverflowAction.Discard);
			this.TimeToSleepBetweenBatches = 50;
			this.BatchSize = 100;
			base.WrappedTarget = wrappedTarget;
			this.QueueLimit = queueLimit;
			this.OverflowAction = overflowAction;
		}

		/// <summary>
		/// Gets or sets the number of log events that should be processed in a batch
		/// by the lazy writer thread.
		/// </summary>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0001AA8C File Offset: 0x00018C8C
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x0001AA94 File Offset: 0x00018C94
		[DefaultValue(100)]
		public int BatchSize { get; set; }

		/// <summary>
		/// Gets or sets the time in milliseconds to sleep between batches.
		/// </summary>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0001AA9D File Offset: 0x00018C9D
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x0001AAA5 File Offset: 0x00018CA5
		[DefaultValue(50)]
		public int TimeToSleepBetweenBatches { get; set; }

		/// <summary>
		/// Gets or sets the action to be taken when the lazy writer thread request queue count
		/// exceeds the set limit.
		/// </summary>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0001AAAE File Offset: 0x00018CAE
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x0001AABB File Offset: 0x00018CBB
		[DefaultValue("Discard")]
		public AsyncTargetWrapperOverflowAction OverflowAction
		{
			get
			{
				return this.RequestQueue.OnOverflow;
			}
			set
			{
				this.RequestQueue.OnOverflow = value;
			}
		}

		/// <summary>
		/// Gets or sets the limit on the number of requests in the lazy writer thread request queue.
		/// </summary>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0001AAC9 File Offset: 0x00018CC9
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x0001AAD6 File Offset: 0x00018CD6
		[DefaultValue(10000)]
		public int QueueLimit
		{
			get
			{
				return this.RequestQueue.RequestLimit;
			}
			set
			{
				this.RequestQueue.RequestLimit = value;
			}
		}

		/// <summary>
		/// Gets the queue of lazy writer thread requests.
		/// </summary>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0001AAE4 File Offset: 0x00018CE4
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x0001AAEC File Offset: 0x00018CEC
		internal AsyncRequestQueue RequestQueue { get; private set; }

		/// <summary>
		/// Waits for the lazy writer thread to finish writing messages.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060009C7 RID: 2503 RVA: 0x0001AAF5 File Offset: 0x00018CF5
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			this.flushAllContinuation = asyncContinuation;
		}

		/// <summary>
		/// Initializes the target by starting the lazy writer timer.
		/// </summary>
		// Token: 0x060009C8 RID: 2504 RVA: 0x0001AAFE File Offset: 0x00018CFE
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			this.RequestQueue.Clear();
			this.lazyWriterTimer = new Timer(new TimerCallback(this.ProcessPendingEvents), null, -1, -1);
			this.StartLazyWriterTimer();
		}

		/// <summary>
		/// Shuts down the lazy writer timer.
		/// </summary>
		// Token: 0x060009C9 RID: 2505 RVA: 0x0001AB31 File Offset: 0x00018D31
		protected override void CloseTarget()
		{
			this.StopLazyWriterThread();
			base.CloseTarget();
		}

		/// <summary>
		/// Starts the lazy writer thread which periodically writes
		/// queued log messages.
		/// </summary>
		// Token: 0x060009CA RID: 2506 RVA: 0x0001AB40 File Offset: 0x00018D40
		protected virtual void StartLazyWriterTimer()
		{
			lock (this.lockObject)
			{
				if (this.lazyWriterTimer != null)
				{
					this.lazyWriterTimer.Change(this.TimeToSleepBetweenBatches, -1);
				}
			}
		}

		/// <summary>
		/// Starts the lazy writer thread.
		/// </summary>
		// Token: 0x060009CB RID: 2507 RVA: 0x0001AB90 File Offset: 0x00018D90
		protected virtual void StopLazyWriterThread()
		{
			lock (this.lockObject)
			{
				if (this.lazyWriterTimer != null)
				{
					this.lazyWriterTimer.Change(-1, -1);
					this.lazyWriterTimer = null;
				}
			}
		}

		/// <summary>
		/// Adds the log event to asynchronous queue to be processed by
		/// the lazy writer thread.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <remarks>
		/// The <see cref="M:NLog.Targets.Target.PrecalculateVolatileLayouts(NLog.LogEventInfo)" /> is called
		/// to ensure that the log event can be processed in another thread.
		/// </remarks>
		// Token: 0x060009CC RID: 2508 RVA: 0x0001ABE0 File Offset: 0x00018DE0
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			base.PrecalculateVolatileLayouts(logEvent.LogEvent);
			this.RequestQueue.Enqueue(logEvent);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0001AC1C File Offset: 0x00018E1C
		private void ProcessPendingEvents(object state)
		{
			try
			{
				int num = this.BatchSize;
				AsyncContinuation continuation = Interlocked.Exchange<AsyncContinuation>(ref this.flushAllContinuation, null);
				if (continuation != null)
				{
					num = this.RequestQueue.RequestCount;
					InternalLogger.Trace("Flushing {0} events.", new object[]
					{
						num
					});
				}
				AsyncLogEventInfo[] array = this.RequestQueue.DequeueBatch(num);
				if (continuation != null)
				{
					base.WrappedTarget.WriteAsyncLogEvents(array, delegate(Exception ex)
					{
						this.WrappedTarget.Flush(continuation);
					});
				}
				else
				{
					base.WrappedTarget.WriteAsyncLogEvents(array);
				}
			}
			catch (Exception ex)
			{
				Exception ex2;
				if (ex2.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Error in lazy writer timer procedure: {0}", new object[]
				{
					ex2
				});
			}
			finally
			{
				this.StartLazyWriterTimer();
			}
		}

		// Token: 0x0400032A RID: 810
		private readonly object lockObject = new object();

		// Token: 0x0400032B RID: 811
		private Timer lazyWriterTimer;

		// Token: 0x0400032C RID: 812
		private AsyncContinuation flushAllContinuation;
	}
}
