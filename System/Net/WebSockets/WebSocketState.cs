using System;

namespace System.Net.WebSockets
{
	// Token: 0x0200023C RID: 572
	public enum WebSocketState
	{
		// Token: 0x040016BF RID: 5823
		None,
		// Token: 0x040016C0 RID: 5824
		Connecting,
		// Token: 0x040016C1 RID: 5825
		Open,
		// Token: 0x040016C2 RID: 5826
		CloseSent,
		// Token: 0x040016C3 RID: 5827
		CloseReceived,
		// Token: 0x040016C4 RID: 5828
		Closed,
		// Token: 0x040016C5 RID: 5829
		Aborted
	}
}
