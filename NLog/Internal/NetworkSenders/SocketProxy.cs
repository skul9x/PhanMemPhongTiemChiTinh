using System;
using System.Net.Sockets;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// Socket proxy for mocking Socket code.
	/// </summary>
	// Token: 0x02000075 RID: 117
	internal sealed class SocketProxy : ISocket, IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.NetworkSenders.SocketProxy" /> class.
		/// </summary>
		/// <param name="addressFamily">The address family.</param>
		/// <param name="socketType">Type of the socket.</param>
		/// <param name="protocolType">Type of the protocol.</param>
		// Token: 0x060002D8 RID: 728 RVA: 0x000090EC File Offset: 0x000072EC
		internal SocketProxy(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
		{
			this.socket = new Socket(addressFamily, socketType, protocolType);
		}

		/// <summary>
		/// Closes the wrapped socket.
		/// </summary>
		// Token: 0x060002D9 RID: 729 RVA: 0x00009102 File Offset: 0x00007302
		public void Close()
		{
			this.socket.Close();
		}

		/// <summary>
		/// Invokes ConnectAsync method on the wrapped socket.
		/// </summary>
		/// <param name="args">The <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> instance containing the event data.</param>
		/// <returns>Result of original method.</returns>
		// Token: 0x060002DA RID: 730 RVA: 0x0000910F File Offset: 0x0000730F
		public bool ConnectAsync(SocketAsyncEventArgs args)
		{
			return this.socket.ConnectAsync(args);
		}

		/// <summary>
		/// Invokes SendAsync method on the wrapped socket.
		/// </summary>
		/// <param name="args">The <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> instance containing the event data.</param>
		/// <returns>Result of original method.</returns>
		// Token: 0x060002DB RID: 731 RVA: 0x0000911D File Offset: 0x0000731D
		public bool SendAsync(SocketAsyncEventArgs args)
		{
			return this.socket.SendAsync(args);
		}

		/// <summary>
		/// Invokes SendToAsync method on the wrapped socket.
		/// </summary>
		/// <param name="args">The <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> instance containing the event data.</param>
		/// <returns>Result of original method.</returns>
		// Token: 0x060002DC RID: 732 RVA: 0x0000912B File Offset: 0x0000732B
		public bool SendToAsync(SocketAsyncEventArgs args)
		{
			return this.socket.SendToAsync(args);
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x060002DD RID: 733 RVA: 0x00009139 File Offset: 0x00007339
		public void Dispose()
		{
			((IDisposable)this.socket).Dispose();
		}

		// Token: 0x040000BC RID: 188
		private readonly Socket socket;
	}
}
