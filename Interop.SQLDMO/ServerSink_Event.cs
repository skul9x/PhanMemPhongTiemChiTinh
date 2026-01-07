using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200007A RID: 122
	[ComVisible(false)]
	[ComEventInterface(typeof(ServerSink\u0000), typeof(ServerSink_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface ServerSink_Event
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000176 RID: 374
		// (remove) Token: 0x06000177 RID: 375
		event ServerSink_QueryTimeoutEventHandler QueryTimeout;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000178 RID: 376
		// (remove) Token: 0x06000179 RID: 377
		event ServerSink_ServerMessageEventHandler ServerMessage;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600017A RID: 378
		// (remove) Token: 0x0600017B RID: 379
		event ServerSink_ConnectionBrokenEventHandler ConnectionBroken;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600017C RID: 380
		// (remove) Token: 0x0600017D RID: 381
		event ServerSink_RemoteLoginFailedEventHandler RemoteLoginFailed;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600017E RID: 382
		// (remove) Token: 0x0600017F RID: 383
		event ServerSink_CommandSentEventHandler CommandSent;
	}
}
