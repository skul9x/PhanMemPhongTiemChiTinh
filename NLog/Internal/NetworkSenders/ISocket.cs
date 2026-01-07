using System;
using System.Net.Sockets;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// Interface for mocking socket calls.
	/// </summary>
	// Token: 0x02000073 RID: 115
	internal interface ISocket
	{
		// Token: 0x060002D1 RID: 721
		bool ConnectAsync(SocketAsyncEventArgs args);

		// Token: 0x060002D2 RID: 722
		void Close();

		// Token: 0x060002D3 RID: 723
		bool SendAsync(SocketAsyncEventArgs args);

		// Token: 0x060002D4 RID: 724
		bool SendToAsync(SocketAsyncEventArgs args);
	}
}
