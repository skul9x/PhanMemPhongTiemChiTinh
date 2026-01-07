using System;
using System.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200001B RID: 27
	internal abstract class LayeredChannel<TInnerChannel> : ChannelBase where TInnerChannel : class, IChannel
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00005447 File Offset: 0x00003647
		protected LayeredChannel(ChannelManagerBase channelManager, TInnerChannel innerChannel) : base(channelManager)
		{
			this._innerChannel = innerChannel;
			this._onInnerChannelFaulted = new EventHandler(this.OnInnerChannelFaulted);
			this._innerChannel.Faulted += this._onInnerChannelFaulted;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000547F File Offset: 0x0000367F
		protected TInnerChannel InnerChannel
		{
			get
			{
				return this._innerChannel;
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005488 File Offset: 0x00003688
		public override T GetProperty<T>()
		{
			T property = base.GetProperty<T>();
			if (property != null)
			{
				return property;
			}
			TInnerChannel innerChannel = this.InnerChannel;
			return innerChannel.GetProperty<T>();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000054BA File Offset: 0x000036BA
		protected override void OnClosing()
		{
			this._innerChannel.Faulted -= this._onInnerChannelFaulted;
			base.OnClosing();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000054D8 File Offset: 0x000036D8
		protected override void OnAbort()
		{
			this._innerChannel.Abort();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000054EB File Offset: 0x000036EB
		protected override void OnClose(TimeSpan timeout)
		{
			this._innerChannel.Close(timeout);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000054FF File Offset: 0x000036FF
		protected override IAsyncResult OnBeginClose(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this._innerChannel.BeginClose(timeout, callback, state);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005515 File Offset: 0x00003715
		protected override void OnEndClose(IAsyncResult result)
		{
			this._innerChannel.EndClose(result);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00005529 File Offset: 0x00003729
		protected override void OnOpen(TimeSpan timeout)
		{
			this._innerChannel.Open(timeout);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000553D File Offset: 0x0000373D
		protected override IAsyncResult OnBeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this._innerChannel.BeginOpen(timeout, callback, state);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005553 File Offset: 0x00003753
		protected override void OnEndOpen(IAsyncResult result)
		{
			this._innerChannel.EndOpen(result);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005567 File Offset: 0x00003767
		private void OnInnerChannelFaulted(object sender, EventArgs e)
		{
			base.Fault();
		}

		// Token: 0x04000030 RID: 48
		private TInnerChannel _innerChannel;

		// Token: 0x04000031 RID: 49
		private EventHandler _onInnerChannelFaulted;
	}
}
