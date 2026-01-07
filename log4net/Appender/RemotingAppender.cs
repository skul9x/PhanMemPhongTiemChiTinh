using System;
using System.Collections;
using System.Threading;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x020000CF RID: 207
	public class RemotingAppender : BufferingAppenderSkeleton
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001260B File Offset: 0x0001160B
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00012613 File Offset: 0x00011613
		public string Sink
		{
			get
			{
				return this.m_sinkUrl;
			}
			set
			{
				this.m_sinkUrl = value;
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001261C File Offset: 0x0001161C
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			IDictionary dictionary = new Hashtable();
			dictionary["typeFilterLevel"] = "Full";
			this.m_sinkObj = (RemotingAppender.IRemoteLoggingSink)Activator.GetObject(typeof(RemotingAppender.IRemoteLoggingSink), this.m_sinkUrl, dictionary);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00012668 File Offset: 0x00011668
		protected override void SendBuffer(LoggingEvent[] events)
		{
			this.BeginAsyncSend();
			if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this.SendBufferCallback), events))
			{
				this.EndAsyncSend();
				this.ErrorHandler.Error("RemotingAppender [" + base.Name + "] failed to ThreadPool.QueueUserWorkItem logging events in SendBuffer.");
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000126B5 File Offset: 0x000116B5
		protected override void OnClose()
		{
			base.OnClose();
			if (!this.m_workQueueEmptyEvent.WaitOne(30000, false))
			{
				this.ErrorHandler.Error("RemotingAppender [" + base.Name + "] failed to send all queued events before close, in OnClose.");
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000126F0 File Offset: 0x000116F0
		private void BeginAsyncSend()
		{
			this.m_workQueueEmptyEvent.Reset();
			Interlocked.Increment(ref this.m_queuedCallbackCount);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001270A File Offset: 0x0001170A
		private void EndAsyncSend()
		{
			if (Interlocked.Decrement(ref this.m_queuedCallbackCount) <= 0)
			{
				this.m_workQueueEmptyEvent.Set();
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00012728 File Offset: 0x00011728
		private void SendBufferCallback(object state)
		{
			try
			{
				LoggingEvent[] events = (LoggingEvent[])state;
				this.m_sinkObj.LogEvents(events);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Failed in SendBufferCallback", e);
			}
			finally
			{
				this.EndAsyncSend();
			}
		}

		// Token: 0x0400022C RID: 556
		private string m_sinkUrl;

		// Token: 0x0400022D RID: 557
		private RemotingAppender.IRemoteLoggingSink m_sinkObj;

		// Token: 0x0400022E RID: 558
		private int m_queuedCallbackCount;

		// Token: 0x0400022F RID: 559
		private ManualResetEvent m_workQueueEmptyEvent = new ManualResetEvent(true);

		// Token: 0x020000D0 RID: 208
		public interface IRemoteLoggingSink
		{
			// Token: 0x0600062E RID: 1582
			void LogEvents(LoggingEvent[] events);
		}
	}
}
