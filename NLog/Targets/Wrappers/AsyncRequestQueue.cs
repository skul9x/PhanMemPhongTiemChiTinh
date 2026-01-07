using System;
using System.Collections.Generic;
using System.Threading;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Asynchronous request queue.
	/// </summary>
	// Token: 0x02000127 RID: 295
	internal class AsyncRequestQueue
	{
		/// <summary>
		/// Initializes a new instance of the AsyncRequestQueue class.
		/// </summary>
		/// <param name="requestLimit">Request limit.</param>
		/// <param name="overflowAction">The overflow action.</param>
		// Token: 0x060009AB RID: 2475 RVA: 0x0001A7FC File Offset: 0x000189FC
		public AsyncRequestQueue(int requestLimit, AsyncTargetWrapperOverflowAction overflowAction)
		{
			this.RequestLimit = requestLimit;
			this.OnOverflow = overflowAction;
		}

		/// <summary>
		/// Gets or sets the request limit.
		/// </summary>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0001A81D File Offset: 0x00018A1D
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x0001A825 File Offset: 0x00018A25
		public int RequestLimit { get; set; }

		/// <summary>
		/// Gets or sets the action to be taken when there's no more room in
		/// the queue and another request is enqueued.
		/// </summary>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0001A82E File Offset: 0x00018A2E
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0001A836 File Offset: 0x00018A36
		public AsyncTargetWrapperOverflowAction OnOverflow { get; set; }

		/// <summary>
		/// Gets the number of requests currently in the queue.
		/// </summary>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0001A83F File Offset: 0x00018A3F
		public int RequestCount
		{
			get
			{
				return this.logEventInfoQueue.Count;
			}
		}

		/// <summary>
		/// Enqueues another item. If the queue is overflown the appropriate
		/// action is taken as specified by <see cref="P:NLog.Targets.Wrappers.AsyncRequestQueue.OnOverflow" />.
		/// </summary>
		/// <param name="logEventInfo">The log event info.</param>
		// Token: 0x060009B1 RID: 2481 RVA: 0x0001A84C File Offset: 0x00018A4C
		public void Enqueue(AsyncLogEventInfo logEventInfo)
		{
			lock (this)
			{
				if (this.logEventInfoQueue.Count >= this.RequestLimit)
				{
					switch (this.OnOverflow)
					{
					case AsyncTargetWrapperOverflowAction.Discard:
						this.logEventInfoQueue.Dequeue();
						break;
					case AsyncTargetWrapperOverflowAction.Block:
						while (this.logEventInfoQueue.Count >= this.RequestLimit)
						{
							InternalLogger.Trace("Blocking...");
							Monitor.Wait(this);
							InternalLogger.Trace("Entered critical section.");
						}
						InternalLogger.Trace("Limit ok.");
						break;
					}
				}
				this.logEventInfoQueue.Enqueue(logEventInfo);
			}
		}

		/// <summary>
		/// Dequeues a maximum of <c>count</c> items from the queue
		/// and adds returns the list containing them.
		/// </summary>
		/// <param name="count">Maximum number of items to be dequeued.</param>
		/// <returns>The array of log events.</returns>
		// Token: 0x060009B2 RID: 2482 RVA: 0x0001A8FC File Offset: 0x00018AFC
		public AsyncLogEventInfo[] DequeueBatch(int count)
		{
			List<AsyncLogEventInfo> list = new List<AsyncLogEventInfo>();
			lock (this)
			{
				int num = 0;
				while (num < count && this.logEventInfoQueue.Count > 0)
				{
					list.Add(this.logEventInfoQueue.Dequeue());
					num++;
				}
				if (this.OnOverflow == AsyncTargetWrapperOverflowAction.Block)
				{
					Monitor.PulseAll(this);
				}
			}
			return list.ToArray();
		}

		/// <summary>
		/// Clears the queue.
		/// </summary>
		// Token: 0x060009B3 RID: 2483 RVA: 0x0001A970 File Offset: 0x00018B70
		public void Clear()
		{
			lock (this)
			{
				this.logEventInfoQueue.Clear();
			}
		}

		// Token: 0x04000326 RID: 806
		private readonly Queue<AsyncLogEventInfo> logEventInfoQueue = new Queue<AsyncLogEventInfo>();
	}
}
