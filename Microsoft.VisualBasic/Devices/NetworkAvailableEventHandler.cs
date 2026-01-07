using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Represents the method that will handle the My.Application.NetworkAvailabilityChanged or My.Computer.Network.NetworkAvailabilityChanged event.
	///           </summary>
	/// <param name="sender">
	///               The source of the event.
	///           </param>
	/// <param name="e">
	///               A <see cref="T:Microsoft.VisualBasic.Devices.NetworkAvailableEventArgs" /> object that contains the event data.
	///           </param>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200002B RID: 43
	// (Invoke) Token: 0x0600015F RID: 351
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public delegate void NetworkAvailableEventHandler(object sender, NetworkAvailableEventArgs e);
}
