using System;

namespace System.Net.Sockets
{
	// Token: 0x0200038A RID: 906
	public struct UdpReceiveResult : IEquatable<UdpReceiveResult>
	{
		// Token: 0x060021F9 RID: 8697 RVA: 0x000A2B98 File Offset: 0x000A0D98
		public UdpReceiveResult(byte[] buffer, IPEndPoint remoteEndPoint)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (remoteEndPoint == null)
			{
				throw new ArgumentNullException("remoteEndPoint");
			}
			this.m_buffer = buffer;
			this.m_remoteEndPoint = remoteEndPoint;
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x000A2BC4 File Offset: 0x000A0DC4
		public byte[] Buffer
		{
			get
			{
				return this.m_buffer;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x000A2BCC File Offset: 0x000A0DCC
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.m_remoteEndPoint;
			}
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000A2BD4 File Offset: 0x000A0DD4
		public override int GetHashCode()
		{
			if (this.m_buffer == null)
			{
				return 0;
			}
			return this.m_buffer.GetHashCode() ^ this.m_remoteEndPoint.GetHashCode();
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000A2BF7 File Offset: 0x000A0DF7
		public override bool Equals(object obj)
		{
			return obj is UdpReceiveResult && this.Equals((UdpReceiveResult)obj);
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000A2C0F File Offset: 0x000A0E0F
		public bool Equals(UdpReceiveResult other)
		{
			return object.Equals(this.m_buffer, other.m_buffer) && object.Equals(this.m_remoteEndPoint, other.m_remoteEndPoint);
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000A2C37 File Offset: 0x000A0E37
		public static bool operator ==(UdpReceiveResult left, UdpReceiveResult right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x000A2C41 File Offset: 0x000A0E41
		public static bool operator !=(UdpReceiveResult left, UdpReceiveResult right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001F3E RID: 7998
		private byte[] m_buffer;

		// Token: 0x04001F3F RID: 7999
		private IPEndPoint m_remoteEndPoint;
	}
}
