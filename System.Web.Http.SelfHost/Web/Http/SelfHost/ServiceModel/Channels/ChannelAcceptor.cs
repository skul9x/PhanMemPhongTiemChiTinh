using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200002A RID: 42
	internal abstract class ChannelAcceptor<TChannel> : CommunicationObject, IChannelAcceptor<TChannel>, ICommunicationObject where TChannel : class, IChannel
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00007A84 File Offset: 0x00005C84
		protected ChannelAcceptor(ChannelManagerBase channelManager)
		{
			this._channelManager = channelManager;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00007A93 File Offset: 0x00005C93
		protected ChannelManagerBase ChannelManager
		{
			get
			{
				return this._channelManager;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00007A9B File Offset: 0x00005C9B
		protected override TimeSpan DefaultCloseTimeout
		{
			get
			{
				return ((IDefaultCommunicationTimeouts)this._channelManager).CloseTimeout;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00007AA8 File Offset: 0x00005CA8
		protected override TimeSpan DefaultOpenTimeout
		{
			get
			{
				return ((IDefaultCommunicationTimeouts)this._channelManager).OpenTimeout;
			}
		}

		// Token: 0x060001DA RID: 474
		public abstract TChannel AcceptChannel(TimeSpan timeout);

		// Token: 0x060001DB RID: 475
		public abstract IAsyncResult BeginAcceptChannel(TimeSpan timeout, AsyncCallback callback, object state);

		// Token: 0x060001DC RID: 476
		public abstract TChannel EndAcceptChannel(IAsyncResult result);

		// Token: 0x060001DD RID: 477
		public abstract bool WaitForChannel(TimeSpan timeout);

		// Token: 0x060001DE RID: 478
		public abstract IAsyncResult BeginWaitForChannel(TimeSpan timeout, AsyncCallback callback, object state);

		// Token: 0x060001DF RID: 479
		public abstract bool EndWaitForChannel(IAsyncResult result);

		// Token: 0x060001E0 RID: 480 RVA: 0x00007AB5 File Offset: 0x00005CB5
		protected override void OnAbort()
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00007AB7 File Offset: 0x00005CB7
		protected override IAsyncResult OnBeginClose(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return new CompletedAsyncResult(callback, state);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00007AC0 File Offset: 0x00005CC0
		protected override void OnEndClose(IAsyncResult result)
		{
			CompletedAsyncResult.End(result);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00007AC8 File Offset: 0x00005CC8
		protected override void OnClose(TimeSpan timeout)
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007ACA File Offset: 0x00005CCA
		protected override IAsyncResult OnBeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return new CompletedAsyncResult(callback, state);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00007AD3 File Offset: 0x00005CD3
		protected override void OnEndOpen(IAsyncResult result)
		{
			CompletedAsyncResult.End(result);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007ADB File Offset: 0x00005CDB
		protected override void OnOpen(TimeSpan timeout)
		{
		}

		// Token: 0x0400008C RID: 140
		private ChannelManagerBase _channelManager;
	}
}
