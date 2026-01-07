using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x02000029 RID: 41
	internal interface IChannelAcceptor<TChannel> : ICommunicationObject where TChannel : class, IChannel
	{
		// Token: 0x060001D0 RID: 464
		TChannel AcceptChannel(TimeSpan timeout);

		// Token: 0x060001D1 RID: 465
		IAsyncResult BeginAcceptChannel(TimeSpan timeout, AsyncCallback callback, object state);

		// Token: 0x060001D2 RID: 466
		TChannel EndAcceptChannel(IAsyncResult result);

		// Token: 0x060001D3 RID: 467
		bool WaitForChannel(TimeSpan timeout);

		// Token: 0x060001D4 RID: 468
		IAsyncResult BeginWaitForChannel(TimeSpan timeout, AsyncCallback callback, object state);

		// Token: 0x060001D5 RID: 469
		bool EndWaitForChannel(IAsyncResult result);
	}
}
