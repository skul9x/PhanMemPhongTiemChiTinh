using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides Internet Control Message Protocol for IPv4 (ICMPv4) statistical data for the local computer.</summary>
	// Token: 0x0200029C RID: 668
	[__DynamicallyInvokable]
	public abstract class IcmpV4Statistics
	{
		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Address Mask Reply messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Address Mask Reply messages that were received.</returns>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060018B6 RID: 6326
		[__DynamicallyInvokable]
		public abstract long AddressMaskRepliesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Address Mask Reply messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Address Mask Reply messages that were sent.</returns>
		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060018B7 RID: 6327
		[__DynamicallyInvokable]
		public abstract long AddressMaskRepliesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Address Mask Request messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Address Mask Request messages that were received.</returns>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060018B8 RID: 6328
		[__DynamicallyInvokable]
		public abstract long AddressMaskRequestsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Address Mask Request messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Address Mask Request messages that were sent.</returns>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060018B9 RID: 6329
		[__DynamicallyInvokable]
		public abstract long AddressMaskRequestsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) messages that were received because of a packet having an unreachable address in its destination.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Destination Unreachable messages that were received.</returns>
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060018BA RID: 6330
		[__DynamicallyInvokable]
		public abstract long DestinationUnreachableMessagesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) messages that were sent because of a packet having an unreachable address in its destination.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Destination Unreachable messages sent.</returns>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060018BB RID: 6331
		[__DynamicallyInvokable]
		public abstract long DestinationUnreachableMessagesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Echo Reply messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of number of ICMP Echo Reply messages that were received.</returns>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060018BC RID: 6332
		[__DynamicallyInvokable]
		public abstract long EchoRepliesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Echo Reply messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of number of ICMP Echo Reply messages that were sent.</returns>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060018BD RID: 6333
		[__DynamicallyInvokable]
		public abstract long EchoRepliesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Echo Request messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of number of ICMP Echo Request messages that were received.</returns>
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060018BE RID: 6334
		[__DynamicallyInvokable]
		public abstract long EchoRequestsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Echo Request messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of number of ICMP Echo Request messages that were sent.</returns>
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060018BF RID: 6335
		[__DynamicallyInvokable]
		public abstract long EchoRequestsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) error messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP error messages that were received.</returns>
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060018C0 RID: 6336
		[__DynamicallyInvokable]
		public abstract long ErrorsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) error messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of number of ICMP error messages that were sent.</returns>
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060018C1 RID: 6337
		[__DynamicallyInvokable]
		public abstract long ErrorsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMPv4 messages that were received.</returns>
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060018C2 RID: 6338
		[__DynamicallyInvokable]
		public abstract long MessagesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMPv4 messages that were sent.</returns>
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060018C3 RID: 6339
		[__DynamicallyInvokable]
		public abstract long MessagesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Parameter Problem messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP Parameter Problem messages that were received.</returns>
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060018C4 RID: 6340
		[__DynamicallyInvokable]
		public abstract long ParameterProblemsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Parameter Problem messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP Parameter Problem messages that were sent.</returns>
		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060018C5 RID: 6341
		[__DynamicallyInvokable]
		public abstract long ParameterProblemsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Redirect messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP Redirect messages that were received.</returns>
		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060018C6 RID: 6342
		[__DynamicallyInvokable]
		public abstract long RedirectsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Redirect messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP Redirect messages that were sent.</returns>
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060018C7 RID: 6343
		[__DynamicallyInvokable]
		public abstract long RedirectsSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Source Quench messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Source Quench messages that were received.</returns>
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060018C8 RID: 6344
		[__DynamicallyInvokable]
		public abstract long SourceQuenchesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Source Quench messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Source Quench messages that were sent.</returns>
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060018C9 RID: 6345
		[__DynamicallyInvokable]
		public abstract long SourceQuenchesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Time Exceeded messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP Time Exceeded messages that were received.</returns>
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060018CA RID: 6346
		[__DynamicallyInvokable]
		public abstract long TimeExceededMessagesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Time Exceeded messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of ICMP Time Exceeded messages that were sent.</returns>
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060018CB RID: 6347
		[__DynamicallyInvokable]
		public abstract long TimeExceededMessagesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Timestamp Reply messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Timestamp Reply messages that were received.</returns>
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060018CC RID: 6348
		[__DynamicallyInvokable]
		public abstract long TimestampRepliesReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Timestamp Reply messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Timestamp Reply messages that were sent.</returns>
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060018CD RID: 6349
		[__DynamicallyInvokable]
		public abstract long TimestampRepliesSent { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Timestamp Request messages that were received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Timestamp Request messages that were received.</returns>
		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060018CE RID: 6350
		[__DynamicallyInvokable]
		public abstract long TimestampRequestsReceived { [__DynamicallyInvokable] get; }

		/// <summary>Gets the number of Internet Control Message Protocol version 4 (ICMPv4) Timestamp Request messages that were sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that specifies the total number of Timestamp Request messages that were sent.</returns>
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060018CF RID: 6351
		[__DynamicallyInvokable]
		public abstract long TimestampRequestsSent { [__DynamicallyInvokable] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.IcmpV4Statistics" /> class.</summary>
		// Token: 0x060018D0 RID: 6352 RVA: 0x0007D9C5 File Offset: 0x0007BBC5
		[__DynamicallyInvokable]
		protected IcmpV4Statistics()
		{
		}
	}
}
