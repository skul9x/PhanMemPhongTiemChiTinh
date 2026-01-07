using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using NLog.Common;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// Sends messages over the network as UDP datagrams.
	/// </summary>
	// Token: 0x02000078 RID: 120
	internal class UdpNetworkSender : NetworkSender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.NetworkSenders.UdpNetworkSender" /> class.
		/// </summary>
		/// <param name="url">URL. Must start with udp://.</param>
		/// <param name="addressFamily">The address family.</param>
		// Token: 0x060002EB RID: 747 RVA: 0x000094DD File Offset: 0x000076DD
		public UdpNetworkSender(string url, AddressFamily addressFamily) : base(url)
		{
			this.AddressFamily = addressFamily;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002EC RID: 748 RVA: 0x000094ED File Offset: 0x000076ED
		// (set) Token: 0x060002ED RID: 749 RVA: 0x000094F5 File Offset: 0x000076F5
		internal AddressFamily AddressFamily { get; set; }

		/// <summary>
		/// Creates the socket.
		/// </summary>
		/// <param name="addressFamily">The address family.</param>
		/// <param name="socketType">Type of the socket.</param>
		/// <param name="protocolType">Type of the protocol.</param>
		/// <returns>Implementation of <see cref="T:NLog.Internal.NetworkSenders.ISocket" /> to use.</returns>
		// Token: 0x060002EE RID: 750 RVA: 0x000094FE File Offset: 0x000076FE
		protected internal virtual ISocket CreateSocket(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
		{
			return new SocketProxy(addressFamily, socketType, protocolType);
		}

		/// <summary>
		/// Performs sender-specific initialization.
		/// </summary>
		// Token: 0x060002EF RID: 751 RVA: 0x00009508 File Offset: 0x00007708
		protected override void DoInitialize()
		{
			this.endpoint = this.ParseEndpointAddress(new Uri(base.Address), this.AddressFamily);
			this.socket = this.CreateSocket(this.endpoint.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
		}

		/// <summary>
		/// Closes the socket.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002F0 RID: 752 RVA: 0x00009544 File Offset: 0x00007744
		protected override void DoClose(AsyncContinuation continuation)
		{
			lock (this)
			{
				try
				{
					if (this.socket != null)
					{
						this.socket.Close();
					}
				}
				catch (Exception exception)
				{
					if (exception.MustBeRethrown())
					{
						throw;
					}
				}
				this.socket = null;
			}
		}

		/// <summary>
		/// Sends the specified text as a UDP datagram.
		/// </summary>
		/// <param name="bytes">The bytes to be sent.</param>
		/// <param name="offset">Offset in buffer.</param>
		/// <param name="length">Number of bytes to send.</param>
		/// <param name="asyncContinuation">The async continuation to be invoked after the buffer has been sent.</param>
		/// <remarks>To be overridden in inheriting classes.</remarks>
		// Token: 0x060002F1 RID: 753 RVA: 0x000095A8 File Offset: 0x000077A8
		protected override void DoSend(byte[] bytes, int offset, int length, AsyncContinuation asyncContinuation)
		{
			lock (this)
			{
				SocketAsyncEventArgs socketAsyncEventArgs = new SocketAsyncEventArgs();
				socketAsyncEventArgs.SetBuffer(bytes, offset, length);
				socketAsyncEventArgs.UserToken = asyncContinuation;
				socketAsyncEventArgs.Completed += this.SocketOperationCompleted;
				socketAsyncEventArgs.RemoteEndPoint = this.endpoint;
				if (!this.socket.SendToAsync(socketAsyncEventArgs))
				{
					this.SocketOperationCompleted(this.socket, socketAsyncEventArgs);
				}
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00009628 File Offset: 0x00007828
		private void SocketOperationCompleted(object sender, SocketAsyncEventArgs e)
		{
			AsyncContinuation asyncContinuation = e.UserToken as AsyncContinuation;
			Exception exception = null;
			if (e.SocketError != SocketError.Success)
			{
				exception = new IOException("Error: " + e.SocketError);
			}
			e.Dispose();
			if (asyncContinuation != null)
			{
				asyncContinuation(exception);
			}
		}

		// Token: 0x040000C4 RID: 196
		private ISocket socket;

		// Token: 0x040000C5 RID: 197
		private EndPoint endpoint;
	}
}
