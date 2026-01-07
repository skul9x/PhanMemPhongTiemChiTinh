using System;
using System.ComponentModel;
using System.Threading;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// A target that buffers log events and sends them in batches to the wrapped target.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/BufferingWrapper_target">Documentation on NLog Wiki</seealso>
	// Token: 0x0200012C RID: 300
	[Target("BufferingWrapper", IsWrapper = true)]
	public class BufferingTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.BufferingTargetWrapper" /> class.
		/// </summary>
		// Token: 0x060009D1 RID: 2513 RVA: 0x0001AD62 File Offset: 0x00018F62
		public BufferingTargetWrapper() : this(null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.BufferingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		// Token: 0x060009D2 RID: 2514 RVA: 0x0001AD6B File Offset: 0x00018F6B
		public BufferingTargetWrapper(Target wrappedTarget) : this(wrappedTarget, 100)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.BufferingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="bufferSize">Size of the buffer.</param>
		// Token: 0x060009D3 RID: 2515 RVA: 0x0001AD76 File Offset: 0x00018F76
		public BufferingTargetWrapper(Target wrappedTarget, int bufferSize) : this(wrappedTarget, bufferSize, -1)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.BufferingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="bufferSize">Size of the buffer.</param>
		/// <param name="flushTimeout">The flush timeout.</param>
		// Token: 0x060009D4 RID: 2516 RVA: 0x0001AD81 File Offset: 0x00018F81
		public BufferingTargetWrapper(Target wrappedTarget, int bufferSize, int flushTimeout)
		{
			base.WrappedTarget = wrappedTarget;
			this.BufferSize = bufferSize;
			this.FlushTimeout = flushTimeout;
			this.SlidingTimeout = true;
		}

		/// <summary>
		/// Gets or sets the number of log events to be buffered.
		/// </summary>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0001ADA5 File Offset: 0x00018FA5
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0001ADAD File Offset: 0x00018FAD
		[DefaultValue(100)]
		public int BufferSize { get; set; }

		/// <summary>
		/// Gets or sets the timeout (in milliseconds) after which the contents of buffer will be flushed 
		/// if there's no write in the specified period of time. Use -1 to disable timed flushes.
		/// </summary>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0001ADB6 File Offset: 0x00018FB6
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0001ADBE File Offset: 0x00018FBE
		[DefaultValue(-1)]
		public int FlushTimeout { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to use sliding timeout.
		/// </summary>
		/// <remarks>
		/// This value determines how the inactivity period is determined. If sliding timeout is enabled,
		/// the inactivity timer is reset after each write, if it is disabled - inactivity timer will 
		/// count from the first event written to the buffer. 
		/// </remarks>
		/// <docgen category="Buffering Options" order="100" />
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0001ADC7 File Offset: 0x00018FC7
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0001ADCF File Offset: 0x00018FCF
		[DefaultValue(true)]
		public bool SlidingTimeout { get; set; }

		/// <summary>
		/// Flushes pending events in the buffer (if any).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060009DB RID: 2523 RVA: 0x0001ADF8 File Offset: 0x00018FF8
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			AsyncLogEventInfo[] eventsAndClear = this.buffer.GetEventsAndClear();
			if (eventsAndClear.Length == 0)
			{
				base.WrappedTarget.Flush(asyncContinuation);
				return;
			}
			base.WrappedTarget.WriteAsyncLogEvents(eventsAndClear, delegate(Exception ex)
			{
				this.WrappedTarget.Flush(asyncContinuation);
			});
		}

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x060009DC RID: 2524 RVA: 0x0001AE5B File Offset: 0x0001905B
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			this.buffer = new LogEventInfoBuffer(this.BufferSize, false, 0);
			this.flushTimer = new Timer(new TimerCallback(this.FlushCallback), null, -1, -1);
		}

		/// <summary>
		/// Closes the target by flushing pending events in the buffer (if any).
		/// </summary>
		// Token: 0x060009DD RID: 2525 RVA: 0x0001AE90 File Offset: 0x00019090
		protected override void CloseTarget()
		{
			base.CloseTarget();
			if (this.flushTimer != null)
			{
				this.flushTimer.Dispose();
				this.flushTimer = null;
			}
		}

		/// <summary>
		/// Adds the specified log event to the buffer and flushes
		/// the buffer in case the buffer gets full.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x060009DE RID: 2526 RVA: 0x0001AEB4 File Offset: 0x000190B4
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			base.WrappedTarget.PrecalculateVolatileLayouts(logEvent.LogEvent);
			int num = this.buffer.Append(logEvent);
			if (num >= this.BufferSize)
			{
				AsyncLogEventInfo[] eventsAndClear = this.buffer.GetEventsAndClear();
				base.WrappedTarget.WriteAsyncLogEvents(eventsAndClear);
				return;
			}
			if (this.FlushTimeout > 0 && (this.SlidingTimeout || num == 1))
			{
				this.flushTimer.Change(this.FlushTimeout, -1);
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0001AF2C File Offset: 0x0001912C
		private void FlushCallback(object state)
		{
			lock (base.SyncRoot)
			{
				if (base.IsInitialized)
				{
					AsyncLogEventInfo[] eventsAndClear = this.buffer.GetEventsAndClear();
					if (eventsAndClear.Length > 0)
					{
						base.WrappedTarget.WriteAsyncLogEvents(eventsAndClear);
					}
				}
			}
		}

		// Token: 0x04000334 RID: 820
		private LogEventInfoBuffer buffer;

		// Token: 0x04000335 RID: 821
		private Timer flushTimer;
	}
}
