using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides information about the Transmission Control Protocol (TCP) connections on the local computer.</summary>
	// Token: 0x02000305 RID: 773
	[__DynamicallyInvokable]
	public abstract class TcpConnectionInformation
	{
		/// <summary>Gets the local endpoint of a Transmission Control Protocol (TCP) connection.</summary>
		/// <returns>An <see cref="T:System.Net.IPEndPoint" /> instance that contains the IP address and port on the local computer.</returns>
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001B55 RID: 6997
		[__DynamicallyInvokable]
		public abstract IPEndPoint LocalEndPoint { [__DynamicallyInvokable] get; }

		/// <summary>Gets the remote endpoint of a Transmission Control Protocol (TCP) connection.</summary>
		/// <returns>An <see cref="T:System.Net.IPEndPoint" /> instance that contains the IP address and port on the remote computer.</returns>
		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001B56 RID: 6998
		[__DynamicallyInvokable]
		public abstract IPEndPoint RemoteEndPoint { [__DynamicallyInvokable] get; }

		/// <summary>Gets the state of this Transmission Control Protocol (TCP) connection.</summary>
		/// <returns>One of the <see cref="T:System.Net.NetworkInformation.TcpState" /> enumeration values.</returns>
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001B57 RID: 6999
		[__DynamicallyInvokable]
		public abstract TcpState State { [__DynamicallyInvokable] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.TcpConnectionInformation" /> class.</summary>
		// Token: 0x06001B58 RID: 7000 RVA: 0x00081D70 File Offset: 0x0007FF70
		[__DynamicallyInvokable]
		protected TcpConnectionInformation()
		{
		}
	}
}
