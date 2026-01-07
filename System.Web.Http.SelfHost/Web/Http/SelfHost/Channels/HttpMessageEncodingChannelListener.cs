using System;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x0200001A RID: 26
	internal class HttpMessageEncodingChannelListener : LayeredChannelListener<IReplyChannel>
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x00005393 File Offset: 0x00003593
		public HttpMessageEncodingChannelListener(Binding binding, IChannelListener<IReplyChannel> innerListener) : base(binding, innerListener)
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000539D File Offset: 0x0000359D
		protected override void OnOpening()
		{
			this._innerChannelListener = (IChannelListener<IReplyChannel>)this.InnerChannelListener;
			base.OnOpening();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000053B8 File Offset: 0x000035B8
		protected override IReplyChannel OnAcceptChannel(TimeSpan timeout)
		{
			IReplyChannel innerChannel = this._innerChannelListener.AcceptChannel(timeout);
			return this.WrapInnerChannel(innerChannel);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000053D9 File Offset: 0x000035D9
		protected override IAsyncResult OnBeginAcceptChannel(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this._innerChannelListener.BeginAcceptChannel(timeout, callback, state);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000053EC File Offset: 0x000035EC
		protected override IReplyChannel OnEndAcceptChannel(IAsyncResult result)
		{
			IReplyChannel innerChannel = this._innerChannelListener.EndAcceptChannel(result);
			return this.WrapInnerChannel(innerChannel);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000540D File Offset: 0x0000360D
		protected override IAsyncResult OnBeginWaitForChannel(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this._innerChannelListener.BeginWaitForChannel(timeout, callback, state);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000541D File Offset: 0x0000361D
		protected override bool OnEndWaitForChannel(IAsyncResult result)
		{
			return this._innerChannelListener.EndWaitForChannel(result);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000542B File Offset: 0x0000362B
		protected override bool OnWaitForChannel(TimeSpan timeout)
		{
			return this._innerChannelListener.WaitForChannel(timeout);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005439 File Offset: 0x00003639
		private IReplyChannel WrapInnerChannel(IReplyChannel innerChannel)
		{
			if (innerChannel == null)
			{
				return null;
			}
			return new HttpMessageEncodingReplyChannel(this, innerChannel);
		}

		// Token: 0x0400002F RID: 47
		private IChannelListener<IReplyChannel> _innerChannelListener;
	}
}
