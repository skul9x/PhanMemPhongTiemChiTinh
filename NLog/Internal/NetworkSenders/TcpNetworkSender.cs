using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using NLog.Common;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// Sends messages over a TCP network connection.
	/// </summary>
	// Token: 0x02000076 RID: 118
	internal class TcpNetworkSender : NetworkSender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.NetworkSenders.TcpNetworkSender" /> class.
		/// </summary>
		/// <param name="url">URL. Must start with tcp://.</param>
		/// <param name="addressFamily">The address family.</param>
		// Token: 0x060002DE RID: 734 RVA: 0x00009146 File Offset: 0x00007346
		public TcpNetworkSender(string url, AddressFamily addressFamily) : base(url)
		{
			this.AddressFamily = addressFamily;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00009161 File Offset: 0x00007361
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x00009169 File Offset: 0x00007369
		internal AddressFamily AddressFamily { get; set; }

		/// <summary>
		/// Creates the socket with given parameters. 
		/// </summary>
		/// <param name="addressFamily">The address family.</param>
		/// <param name="socketType">Type of the socket.</param>
		/// <param name="protocolType">Type of the protocol.</param>
		/// <returns>Instance of <see cref="T:NLog.Internal.NetworkSenders.ISocket" /> which represents the socket.</returns>
		// Token: 0x060002E1 RID: 737 RVA: 0x00009172 File Offset: 0x00007372
		protected internal virtual ISocket CreateSocket(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
		{
			return new SocketProxy(addressFamily, socketType, protocolType);
		}

		/// <summary>
		/// Performs sender-specific initialization.
		/// </summary>
		// Token: 0x060002E2 RID: 738 RVA: 0x0000917C File Offset: 0x0000737C
		protected override void DoInitialize()
		{
			TcpNetworkSender.MySocketAsyncEventArgs mySocketAsyncEventArgs = new TcpNetworkSender.MySocketAsyncEventArgs();
			mySocketAsyncEventArgs.RemoteEndPoint = this.ParseEndpointAddress(new Uri(base.Address), this.AddressFamily);
			mySocketAsyncEventArgs.Completed += this.SocketOperationCompleted;
			mySocketAsyncEventArgs.UserToken = null;
			this.socket = this.CreateSocket(mySocketAsyncEventArgs.RemoteEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			this.asyncOperationInProgress = true;
			if (!this.socket.ConnectAsync(mySocketAsyncEventArgs))
			{
				this.SocketOperationCompleted(this.socket, mySocketAsyncEventArgs);
			}
		}

		/// <summary>
		/// Closes the socket.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002E3 RID: 739 RVA: 0x00009200 File Offset: 0x00007400
		protected override void DoClose(AsyncContinuation continuation)
		{
			lock (this)
			{
				if (this.asyncOperationInProgress)
				{
					this.closeContinuation = continuation;
				}
				else
				{
					this.CloseSocket(continuation);
				}
			}
		}

		/// <summary>
		/// Performs sender-specific flush.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002E4 RID: 740 RVA: 0x00009248 File Offset: 0x00007448
		protected override void DoFlush(AsyncContinuation continuation)
		{
			lock (this)
			{
				if (!this.asyncOperationInProgress && this.pendingRequests.Count == 0)
				{
					continuation(null);
				}
				else
				{
					this.flushContinuation = continuation;
				}
			}
		}

		/// <summary>
		/// Sends the specified text over the connected socket.
		/// </summary>
		/// <param name="bytes">The bytes to be sent.</param>
		/// <param name="offset">Offset in buffer.</param>
		/// <param name="length">Number of bytes to send.</param>
		/// <param name="asyncContinuation">The async continuation to be invoked after the buffer has been sent.</param>
		/// <remarks>To be overridden in inheriting classes.</remarks>
		// Token: 0x060002E5 RID: 741 RVA: 0x0000929C File Offset: 0x0000749C
		protected override void DoSend(byte[] bytes, int offset, int length, AsyncContinuation asyncContinuation)
		{
			TcpNetworkSender.MySocketAsyncEventArgs mySocketAsyncEventArgs = new TcpNetworkSender.MySocketAsyncEventArgs();
			mySocketAsyncEventArgs.SetBuffer(bytes, offset, length);
			mySocketAsyncEventArgs.UserToken = asyncContinuation;
			mySocketAsyncEventArgs.Completed += this.SocketOperationCompleted;
			lock (this)
			{
				this.pendingRequests.Enqueue(mySocketAsyncEventArgs);
			}
			this.ProcessNextQueuedItem();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00009308 File Offset: 0x00007508
		private void CloseSocket(AsyncContinuation continuation)
		{
			try
			{
				ISocket socket = this.socket;
				this.socket = null;
				if (socket != null)
				{
					socket.Close();
				}
				continuation(null);
			}
			catch (Exception exception)
			{
				if (exception.MustBeRethrown())
				{
					throw;
				}
				continuation(exception);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000935C File Offset: 0x0000755C
		private void SocketOperationCompleted(object sender, SocketAsyncEventArgs e)
		{
			lock (this)
			{
				this.asyncOperationInProgress = false;
				AsyncContinuation asyncContinuation = e.UserToken as AsyncContinuation;
				if (e.SocketError != SocketError.Success)
				{
					this.pendingError = new IOException("Error: " + e.SocketError);
				}
				e.Dispose();
				if (asyncContinuation != null)
				{
					asyncContinuation(this.pendingError);
				}
			}
			this.ProcessNextQueuedItem();
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000093E0 File Offset: 0x000075E0
		private void ProcessNextQueuedItem()
		{
			lock (this)
			{
				if (!this.asyncOperationInProgress)
				{
					if (this.pendingError != null)
					{
						while (this.pendingRequests.Count != 0)
						{
							SocketAsyncEventArgs socketAsyncEventArgs = this.pendingRequests.Dequeue();
							AsyncContinuation asyncContinuation = (AsyncContinuation)socketAsyncEventArgs.UserToken;
							asyncContinuation(this.pendingError);
						}
					}
					if (this.pendingRequests.Count == 0)
					{
						AsyncContinuation asyncContinuation2 = this.flushContinuation;
						if (asyncContinuation2 != null)
						{
							this.flushContinuation = null;
							asyncContinuation2(this.pendingError);
						}
						AsyncContinuation asyncContinuation3 = this.closeContinuation;
						if (asyncContinuation3 != null)
						{
							this.closeContinuation = null;
							this.CloseSocket(asyncContinuation3);
						}
					}
					else
					{
						SocketAsyncEventArgs socketAsyncEventArgs = this.pendingRequests.Dequeue();
						this.asyncOperationInProgress = true;
						if (!this.socket.SendAsync(socketAsyncEventArgs))
						{
							this.SocketOperationCompleted(this.socket, socketAsyncEventArgs);
						}
					}
				}
			}
		}

		// Token: 0x040000BD RID: 189
		private readonly Queue<SocketAsyncEventArgs> pendingRequests = new Queue<SocketAsyncEventArgs>();

		// Token: 0x040000BE RID: 190
		private ISocket socket;

		// Token: 0x040000BF RID: 191
		private Exception pendingError;

		// Token: 0x040000C0 RID: 192
		private bool asyncOperationInProgress;

		// Token: 0x040000C1 RID: 193
		private AsyncContinuation closeContinuation;

		// Token: 0x040000C2 RID: 194
		private AsyncContinuation flushContinuation;

		/// <summary>
		/// Facilitates mocking of <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> class.
		/// </summary>
		// Token: 0x02000077 RID: 119
		internal class MySocketAsyncEventArgs : SocketAsyncEventArgs
		{
			/// <summary>
			/// Raises the Completed event.
			/// </summary>
			// Token: 0x060002E9 RID: 745 RVA: 0x000094CC File Offset: 0x000076CC
			public void RaiseCompleted()
			{
				this.OnCompleted(this);
			}
		}
	}
}
