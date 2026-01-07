using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Represents the method that will handle the My.Application.Startup event. 
	///           </summary>
	/// <param name="sender">
	///               The source of the event.
	///           </param>
	/// <param name="e">
	///               A <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupEventArgs" /> object that contains the event data.
	///           </param>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200000E RID: 14
	// (Invoke) Token: 0x0600003B RID: 59
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public delegate void StartupEventHandler(object sender, StartupEventArgs e);
}
