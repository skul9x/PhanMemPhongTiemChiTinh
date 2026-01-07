using System;
using System.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200002F RID: 47
	internal abstract class LayeredChannelAcceptor<TChannel, TInnerChannel> : ChannelAcceptor<TChannel> where TChannel : class, IChannel where TInnerChannel : class, IChannel
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x00007C16 File Offset: 0x00005E16
		protected LayeredChannelAcceptor(ChannelManagerBase channelManager, IChannelListener<TInnerChannel> innerListener) : base(channelManager)
		{
			this._innerListener = innerListener;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00007C28 File Offset: 0x00005E28
		public override TChannel AcceptChannel(TimeSpan timeout)
		{
			TInnerChannel tinnerChannel = this._innerListener.AcceptChannel(timeout);
			if (tinnerChannel == null)
			{
				return default(TChannel);
			}
			return this.OnAcceptChannel(tinnerChannel);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00007C5B File Offset: 0x00005E5B
		public override IAsyncResult BeginAcceptChannel(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this._innerListener.BeginAcceptChannel(timeout, callback, state);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00007C6C File Offset: 0x00005E6C
		public override TChannel EndAcceptChannel(IAsyncResult result)
		{
			TInnerChannel tinnerChannel = this._innerListener.EndAcceptChannel(result);
			if (tinnerChannel == null)
			{
				return default(TChannel);
			}
			return this.OnAcceptChannel(tinnerChannel);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00007C9F File Offset: 0x00005E9F
		public override bool WaitForChannel(TimeSpan timeout)
		{
			return this._innerListener.WaitForChannel(timeout);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00007CAD File Offset: 0x00005EAD
		public override IAsyncResult BeginWaitForChannel(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this._innerListener.BeginWaitForChannel(timeout, callback, state);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00007CBD File Offset: 0x00005EBD
		public override bool EndWaitForChannel(IAsyncResult result)
		{
			return this._innerListener.EndWaitForChannel(result);
		}

		// Token: 0x060001F8 RID: 504
		protected abstract TChannel OnAcceptChannel(TInnerChannel innerChannel);

		// Token: 0x04000092 RID: 146
		private IChannelListener<TInnerChannel> _innerListener;
	}
}
