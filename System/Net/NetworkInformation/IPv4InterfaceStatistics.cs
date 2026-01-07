using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides statistical data for a network interface on the local computer.</summary>
	// Token: 0x020002A6 RID: 678
	[__DynamicallyInvokable]
	public abstract class IPv4InterfaceStatistics
	{
		/// <summary>Gets the number of bytes that were received on the interface.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of bytes that were received on the interface.</returns>
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600194A RID: 6474
		[__DynamicallyInvokable]
		public abstract long BytesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of bytes that were sent on the interface.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of bytes that were transmitted on the interface.</returns>
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600194B RID: 6475
		[__DynamicallyInvokable]
		public abstract long BytesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of incoming packets that were discarded.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of discarded incoming packets.</returns>
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x0600194C RID: 6476
		[__DynamicallyInvokable]
		public abstract long IncomingPacketsDiscarded { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of incoming packets with errors.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of incoming packets with errors.</returns>
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600194D RID: 6477
		[__DynamicallyInvokable]
		public abstract long IncomingPacketsWithErrors { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of incoming packets with an unknown protocol.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of incoming packets with an unknown protocol.</returns>
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600194E RID: 6478
		[__DynamicallyInvokable]
		public abstract long IncomingUnknownProtocolPackets { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of non-unicast packets that were received on the interface.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of non-unicast packets that were received on the interface.</returns>
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600194F RID: 6479
		[__DynamicallyInvokable]
		public abstract long NonUnicastPacketsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of non-unicast packets that were sent on the interface.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of non-unicast packets that were sent on the interface.</returns>
		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001950 RID: 6480
		[__DynamicallyInvokable]
		public abstract long NonUnicastPacketsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of outgoing packets that were discarded.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of discarded outgoing packets.</returns>
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001951 RID: 6481
		[__DynamicallyInvokable]
		public abstract long OutgoingPacketsDiscarded { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of outgoing packets with errors.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of outgoing packets with errors.</returns>
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001952 RID: 6482
		[__DynamicallyInvokable]
		public abstract long OutgoingPacketsWithErrors { [__DynamicallyInvokable] get; }

		/// <summary>Gets the length of the output queue.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of packets in the output queue.</returns>
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001953 RID: 6483
		[__DynamicallyInvokable]
		public abstract long OutputQueueLength { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of unicast packets that were received on the interface.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of unicast packets that were received on the interface.</returns>
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001954 RID: 6484
		[__DynamicallyInvokable]
		public abstract long UnicastPacketsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of unicast packets that were sent on the interface.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of unicast packets that were sent on the interface.</returns>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001955 RID: 6485
		[__DynamicallyInvokable]
		public abstract long UnicastPacketsSent { [__DynamicallyInvokable] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.IPv4InterfaceStatistics" /> class.</summary>
		// Token: 0x06001956 RID: 6486 RVA: 0x0007DAF6 File Offset: 0x0007BCF6
		[__DynamicallyInvokable]
		protected IPv4InterfaceStatistics()
		{
		}
	}
}
