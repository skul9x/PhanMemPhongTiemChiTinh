using System;

namespace System.Net.Sockets
{
	// Token: 0x02000383 RID: 899
	public struct SocketReceiveMessageFromResult
	{
		// Token: 0x04001F1C RID: 7964
		public int ReceivedBytes;

		// Token: 0x04001F1D RID: 7965
		public SocketFlags SocketFlags;

		// Token: 0x04001F1E RID: 7966
		public EndPoint RemoteEndPoint;

		// Token: 0x04001F1F RID: 7967
		public IPPacketInformation PacketInformation;
	}
}
