using System;

namespace System.Net.WebSockets
{
	// Token: 0x02000235 RID: 565
	public enum WebSocketError
	{
		// Token: 0x04001687 RID: 5767
		Success,
		// Token: 0x04001688 RID: 5768
		InvalidMessageType,
		// Token: 0x04001689 RID: 5769
		Faulted,
		// Token: 0x0400168A RID: 5770
		NativeError,
		// Token: 0x0400168B RID: 5771
		NotAWebSocket,
		// Token: 0x0400168C RID: 5772
		UnsupportedVersion,
		// Token: 0x0400168D RID: 5773
		UnsupportedProtocol,
		// Token: 0x0400168E RID: 5774
		HeaderError,
		// Token: 0x0400168F RID: 5775
		ConnectionClosedPrematurely,
		// Token: 0x04001690 RID: 5776
		InvalidState
	}
}
