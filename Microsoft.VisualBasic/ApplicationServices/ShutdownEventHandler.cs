using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Represents the method that will handle the My.Application.Shutdown event.
	///           </summary>
	/// <param name="sender">
	///               The source of the event.
	///           </param>
	/// <param name="e">
	///               A <see cref="T:System.EventArgs" /> object that contains the event data. 
	///           </param>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000010 RID: 16
	// (Invoke) Token: 0x06000043 RID: 67
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public delegate void ShutdownEventHandler(object sender, EventArgs e);
}
