using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using NLog.Common;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// A base class for all network senders. Supports one-way sending of messages
	/// over various protocols.
	/// </summary>
	// Token: 0x02000070 RID: 112
	internal abstract class NetworkSender : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.NetworkSenders.NetworkSender" /> class.
		/// </summary>
		/// <param name="url">The network URL.</param>
		// Token: 0x060002BC RID: 700 RVA: 0x00008CBE File Offset: 0x00006EBE
		protected NetworkSender(string url)
		{
			this.Address = url;
			this.LastSendTime = Interlocked.Increment(ref NetworkSender.currentSendTime);
		}

		/// <summary>
		/// Finalizes an instance of the NetworkSender class.
		/// </summary>
		// Token: 0x060002BD RID: 701 RVA: 0x00008CE0 File Offset: 0x00006EE0
		~NetworkSender()
		{
			this.Dispose(false);
		}

		/// <summary>
		/// Gets the address of the network endpoint.
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00008D10 File Offset: 0x00006F10
		// (set) Token: 0x060002BF RID: 703 RVA: 0x00008D18 File Offset: 0x00006F18
		public string Address { get; private set; }

		/// <summary>
		/// Gets the last send time.
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00008D21 File Offset: 0x00006F21
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x00008D29 File Offset: 0x00006F29
		public int LastSendTime { get; private set; }

		/// <summary>
		/// Initializes this network sender.
		/// </summary>
		// Token: 0x060002C2 RID: 706 RVA: 0x00008D32 File Offset: 0x00006F32
		public void Initialize()
		{
			this.DoInitialize();
		}

		/// <summary>
		/// Closes the sender and releases any unmanaged resources.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002C3 RID: 707 RVA: 0x00008D3A File Offset: 0x00006F3A
		public void Close(AsyncContinuation continuation)
		{
			this.DoClose(continuation);
		}

		/// <summary>
		/// Flushes any pending messages and invokes a continuation.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002C4 RID: 708 RVA: 0x00008D43 File Offset: 0x00006F43
		public void FlushAsync(AsyncContinuation continuation)
		{
			this.DoFlush(continuation);
		}

		/// <summary>
		/// Send the given text over the specified protocol.
		/// </summary>
		/// <param name="bytes">Bytes to be sent.</param>
		/// <param name="offset">Offset in buffer.</param>
		/// <param name="length">Number of bytes to send.</param>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060002C5 RID: 709 RVA: 0x00008D4C File Offset: 0x00006F4C
		public void Send(byte[] bytes, int offset, int length, AsyncContinuation asyncContinuation)
		{
			this.LastSendTime = Interlocked.Increment(ref NetworkSender.currentSendTime);
			this.DoSend(bytes, offset, length, asyncContinuation);
		}

		/// <summary>
		/// Closes the sender and releases any unmanaged resources.
		/// </summary>
		// Token: 0x060002C6 RID: 710 RVA: 0x00008D69 File Offset: 0x00006F69
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Performs sender-specific initialization.
		/// </summary>
		// Token: 0x060002C7 RID: 711 RVA: 0x00008D78 File Offset: 0x00006F78
		protected virtual void DoInitialize()
		{
		}

		/// <summary>
		/// Performs sender-specific close operation.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002C8 RID: 712 RVA: 0x00008D7A File Offset: 0x00006F7A
		protected virtual void DoClose(AsyncContinuation continuation)
		{
			continuation(null);
		}

		/// <summary>
		/// Performs sender-specific flush.
		/// </summary>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060002C9 RID: 713 RVA: 0x00008D83 File Offset: 0x00006F83
		protected virtual void DoFlush(AsyncContinuation continuation)
		{
			continuation(null);
		}

		/// <summary>
		/// Actually sends the given text over the specified protocol.
		/// </summary>
		/// <param name="bytes">The bytes to be sent.</param>
		/// <param name="offset">Offset in buffer.</param>
		/// <param name="length">Number of bytes to send.</param>
		/// <param name="asyncContinuation">The async continuation to be invoked after the buffer has been sent.</param>
		/// <remarks>To be overridden in inheriting classes.</remarks>
		// Token: 0x060002CA RID: 714
		protected abstract void DoSend(byte[] bytes, int offset, int length, AsyncContinuation asyncContinuation);

		/// <summary>
		/// Parses the URI into an endpoint address.
		/// </summary>
		/// <param name="uri">The URI to parse.</param>
		/// <param name="addressFamily">The address family.</param>
		/// <returns>Parsed endpoint.</returns>
		// Token: 0x060002CB RID: 715 RVA: 0x00008D8C File Offset: 0x00006F8C
		protected virtual EndPoint ParseEndpointAddress(Uri uri, AddressFamily addressFamily)
		{
			switch (uri.HostNameType)
			{
			case UriHostNameType.IPv4:
			case UriHostNameType.IPv6:
				return new IPEndPoint(IPAddress.Parse(uri.Host), uri.Port);
			default:
			{
				IPAddress[] addressList = Dns.GetHostEntry(uri.Host).AddressList;
				foreach (IPAddress ipaddress in addressList)
				{
					if (ipaddress.AddressFamily == addressFamily || addressFamily == AddressFamily.Unspecified)
					{
						return new IPEndPoint(ipaddress, uri.Port);
					}
				}
				throw new IOException(string.Concat(new object[]
				{
					"Cannot resolve '",
					uri.Host,
					"' to an address in '",
					addressFamily,
					"'"
				}));
			}
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00008E58 File Offset: 0x00007058
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close(delegate(Exception ex)
				{
				});
			}
		}

		// Token: 0x040000B7 RID: 183
		private static int currentSendTime;
	}
}
