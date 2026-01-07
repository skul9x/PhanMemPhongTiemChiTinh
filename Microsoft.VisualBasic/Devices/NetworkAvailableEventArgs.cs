using System;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides data for the My.Application.NetworkAvailabilityChanged and My.Computer.Network.NetworkAvailabilityChanged events. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200002A RID: 42
	public class NetworkAvailableEventArgs : EventArgs
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupNextInstanceEventArgs" /> class.
		///           </summary>
		/// <param name="networkAvailable">
		///               A <see cref="T:System.Boolean" /> that indicates whether a network is available to the application.
		///           </param>
		// Token: 0x0600015A RID: 346 RVA: 0x000074BC File Offset: 0x000064BC
		public NetworkAvailableEventArgs(bool networkAvailable)
		{
			this.m_NetworkAvailable = networkAvailable;
		}

		/// <summary>
		///               Gets a value indicating whether a network is available to the application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> that indicates whether a network is available to the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000074CC File Offset: 0x000064CC
		public bool IsNetworkAvailable
		{
			get
			{
				return this.m_NetworkAvailable;
			}
		}

		// Token: 0x04000102 RID: 258
		private bool m_NetworkAvailable;
	}
}
