using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides information about a network interface address.</summary>
	// Token: 0x0200029F RID: 671
	[__DynamicallyInvokable]
	public abstract class IPAddressInformation
	{
		/// <summary>Gets the Internet Protocol (IP) address.</summary>
		/// <returns>An <see cref="T:System.Net.IPAddress" /> instance that contains the IP address of an interface.</returns>
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060018F2 RID: 6386
		[__DynamicallyInvokable]
		public abstract IPAddress Address { [__DynamicallyInvokable] get; }

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the Internet Protocol (IP) address is valid to appear in a Domain Name System (DNS) server database.</summary>
		/// <returns>true if the address can appear in a DNS database; otherwise, false.</returns>
		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060018F3 RID: 6387
		[__DynamicallyInvokable]
		public abstract bool IsDnsEligible { [__DynamicallyInvokable] get; }

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the Internet Protocol (IP) address is transient (a cluster address).</summary>
		/// <returns>true if the address is transient; otherwise, false.</returns>
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060018F4 RID: 6388
		[__DynamicallyInvokable]
		public abstract bool IsTransient { [__DynamicallyInvokable] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.IPAddressInformation" /> class.</summary>
		// Token: 0x060018F5 RID: 6389 RVA: 0x0007D9D5 File Offset: 0x0007BBD5
		[__DynamicallyInvokable]
		protected IPAddressInformation()
		{
		}
	}
}
