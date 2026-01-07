using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x0200001C RID: 28
	internal class HttpMessageEncodingReplyChannel : LayeredChannel<IReplyChannel>, IReplyChannel, IChannel, ICommunicationObject
	{
		// Token: 0x0600010C RID: 268 RVA: 0x0000556F File Offset: 0x0000376F
		public HttpMessageEncodingReplyChannel(ChannelManagerBase channelManager, IReplyChannel innerChannel) : base(channelManager, innerChannel)
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00005579 File Offset: 0x00003779
		public EndpointAddress LocalAddress
		{
			get
			{
				return base.InnerChannel.LocalAddress;
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005586 File Offset: 0x00003786
		public IAsyncResult BeginReceiveRequest(AsyncCallback callback, object state)
		{
			return base.InnerChannel.BeginReceiveRequest(callback, state);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005595 File Offset: 0x00003795
		public IAsyncResult BeginReceiveRequest(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return base.InnerChannel.BeginReceiveRequest(timeout, callback, state);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000055A5 File Offset: 0x000037A5
		public IAsyncResult BeginTryReceiveRequest(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return base.InnerChannel.BeginTryReceiveRequest(timeout, callback, state);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000055B5 File Offset: 0x000037B5
		public IAsyncResult BeginWaitForRequest(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return base.InnerChannel.BeginWaitForRequest(timeout, callback, state);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000055C8 File Offset: 0x000037C8
		public RequestContext EndReceiveRequest(IAsyncResult result)
		{
			RequestContext innerContext = base.InnerChannel.EndReceiveRequest(result);
			return HttpMessageEncodingReplyChannel.WrapRequestContext(innerContext);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000055E8 File Offset: 0x000037E8
		public bool EndTryReceiveRequest(IAsyncResult result, out RequestContext context)
		{
			context = null;
			RequestContext innerContext;
			if (!base.InnerChannel.EndTryReceiveRequest(result, out innerContext))
			{
				return false;
			}
			context = HttpMessageEncodingReplyChannel.WrapRequestContext(innerContext);
			return true;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005613 File Offset: 0x00003813
		public bool EndWaitForRequest(IAsyncResult result)
		{
			return base.InnerChannel.EndWaitForRequest(result);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005624 File Offset: 0x00003824
		public RequestContext ReceiveRequest()
		{
			RequestContext innerContext = base.InnerChannel.ReceiveRequest();
			return HttpMessageEncodingReplyChannel.WrapRequestContext(innerContext);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005644 File Offset: 0x00003844
		public RequestContext ReceiveRequest(TimeSpan timeout)
		{
			RequestContext innerContext = base.InnerChannel.ReceiveRequest(timeout);
			return HttpMessageEncodingReplyChannel.WrapRequestContext(innerContext);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005664 File Offset: 0x00003864
		public bool TryReceiveRequest(TimeSpan timeout, out RequestContext context)
		{
			RequestContext innerContext;
			if (base.InnerChannel.TryReceiveRequest(timeout, out innerContext))
			{
				context = HttpMessageEncodingReplyChannel.WrapRequestContext(innerContext);
				return true;
			}
			context = null;
			return false;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000568F File Offset: 0x0000388F
		public bool WaitForRequest(TimeSpan timeout)
		{
			return base.InnerChannel.WaitForRequest(timeout);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000569D File Offset: 0x0000389D
		private static RequestContext WrapRequestContext(RequestContext innerContext)
		{
			if (innerContext == null)
			{
				return null;
			}
			return new HttpMessageEncodingRequestContext(innerContext);
		}
	}
}
