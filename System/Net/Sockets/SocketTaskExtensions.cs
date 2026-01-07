using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace System.Net.Sockets
{
	// Token: 0x02000384 RID: 900
	public static class SocketTaskExtensions
	{
		// Token: 0x06002176 RID: 8566 RVA: 0x000A0B3F File Offset: 0x0009ED3F
		public static Task<Socket> AcceptAsync(this Socket socket)
		{
			return socket.AcceptAsync(null);
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000A0B48 File Offset: 0x0009ED48
		public static Task<Socket> AcceptAsync(this Socket socket, Socket acceptSocket)
		{
			return socket.AcceptAsync(acceptSocket);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x000A0B51 File Offset: 0x0009ED51
		public static Task ConnectAsync(this Socket socket, EndPoint remoteEP)
		{
			return socket.ConnectAsync(remoteEP);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x000A0B5A File Offset: 0x0009ED5A
		public static Task ConnectAsync(this Socket socket, IPAddress address, int port)
		{
			return socket.ConnectAsync(address, port);
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x000A0B64 File Offset: 0x0009ED64
		public static Task ConnectAsync(this Socket socket, IPAddress[] addresses, int port)
		{
			return socket.ConnectAsync(addresses, port);
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x000A0B6E File Offset: 0x0009ED6E
		public static Task ConnectAsync(this Socket socket, string host, int port)
		{
			return socket.ConnectAsync(host, port);
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x000A0B78 File Offset: 0x0009ED78
		public static Task<int> ReceiveAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags)
		{
			return socket.ReceiveAsync(buffer, socketFlags, false);
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x000A0B83 File Offset: 0x0009ED83
		public static Task<int> ReceiveAsync(this Socket socket, IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			return socket.ReceiveAsync(buffers, socketFlags);
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x000A0B8D File Offset: 0x0009ED8D
		public static Task<SocketReceiveFromResult> ReceiveFromAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags, EndPoint remoteEndPoint)
		{
			return socket.ReceiveFromAsync(buffer, socketFlags, remoteEndPoint);
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000A0B98 File Offset: 0x0009ED98
		public static Task<SocketReceiveMessageFromResult> ReceiveMessageFromAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags, EndPoint remoteEndPoint)
		{
			return socket.ReceiveMessageFromAsync(buffer, socketFlags, remoteEndPoint);
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000A0BA3 File Offset: 0x0009EDA3
		public static Task<int> SendAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags)
		{
			return socket.SendAsync(buffer, socketFlags, false);
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000A0BAE File Offset: 0x0009EDAE
		public static Task<int> SendAsync(this Socket socket, IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			return socket.SendAsync(buffers, socketFlags);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000A0BB8 File Offset: 0x0009EDB8
		public static Task<int> SendToAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags, EndPoint remoteEP)
		{
			return socket.SendToAsync(buffer, socketFlags, remoteEP);
		}
	}
}
