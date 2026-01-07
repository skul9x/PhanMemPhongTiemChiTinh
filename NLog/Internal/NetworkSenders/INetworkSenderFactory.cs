using System;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// Creates instances of <see cref="T:NLog.Internal.NetworkSenders.NetworkSender" /> objects for given URLs.
	/// </summary>
	// Token: 0x02000072 RID: 114
	internal interface INetworkSenderFactory
	{
		/// <summary>
		/// Creates a new instance of the network sender based on a network URL.
		/// </summary>
		/// <param name="url">
		/// URL that determines the network sender to be created.
		/// </param>
		/// <returns>
		/// A newly created network sender.
		/// </returns>
		// Token: 0x060002D0 RID: 720
		NetworkSender Create(string url);
	}
}
