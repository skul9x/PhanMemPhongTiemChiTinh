using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides User Datagram Protocol (UDP) statistical data.</summary>
	// Token: 0x02000308 RID: 776
	[__DynamicallyInvokable]
	public abstract class UdpStatistics
	{
		/// <summary>Gets the number of User Datagram Protocol (UDP) datagrams that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of datagrams that were delivered to UDP users.</returns>
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001B68 RID: 7016
		[__DynamicallyInvokable]
		public abstract long DatagramsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of User Datagram Protocol (UDP) datagrams that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of datagrams that were sent.</returns>
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001B69 RID: 7017
		[__DynamicallyInvokable]
		public abstract long DatagramsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of User Datagram Protocol (UDP) datagrams that were received and discarded because of port errors.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of received UDP datagrams that were discarded because there was no listening application at the destination port.</returns>
		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001B6A RID: 7018
		[__DynamicallyInvokable]
		public abstract long IncomingDatagramsDiscarded { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of User Datagram Protocol (UDP) datagrams that were received and discarded because of errors other than bad port information.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of received UDP datagrams that could not be delivered for reasons other than the lack of an application at the destination port.</returns>
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001B6B RID: 7019
		[__DynamicallyInvokable]
		public abstract long IncomingDatagramsWithErrors { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of local endpoints that are listening for User Datagram Protocol (UDP) datagrams.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of sockets that are listening for UDP datagrams.</returns>
		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001B6C RID: 7020
		[__DynamicallyInvokable]
		public abstract int UdpListeners { [__DynamicallyInvokable] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.UdpStatistics" /> class.</summary>
		// Token: 0x06001B6D RID: 7021 RVA: 0x00081D80 File Offset: 0x0007FF80
		[__DynamicallyInvokable]
		protected UdpStatistics()
		{
		}
	}
}
