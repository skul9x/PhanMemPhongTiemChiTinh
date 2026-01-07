using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Represents the method that will handle the My.Application.StartupNextInstance event.
	///           </summary>
	/// <param name="sender">
	///               The source of the event.
	///           </param>
	/// <param name="e">
	///               A <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupNextInstanceEventArgs" /> object that contains the event data.
	///           </param>
	// Token: 0x0200000F RID: 15
	// (Invoke) Token: 0x0600003F RID: 63
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public delegate void StartupNextInstanceEventHandler(object sender, StartupNextInstanceEventArgs e);
}
