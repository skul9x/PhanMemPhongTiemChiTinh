using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Represents the method that will handle the My.Application.UnhandledException event. 
	///           </summary>
	/// <param name="sender">
	///               The source of the event.
	///           </param>
	/// <param name="e">
	///               A <see cref="T:Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs" /> object that contains the event data.
	///           </param>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000011 RID: 17
	// (Invoke) Token: 0x06000047 RID: 71
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public delegate void UnhandledExceptionEventHandler(object sender, UnhandledExceptionEventArgs e);
}
