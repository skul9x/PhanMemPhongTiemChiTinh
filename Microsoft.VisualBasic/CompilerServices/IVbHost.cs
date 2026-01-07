using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Represents a host window for Visual Basic. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200007B RID: 123
	[EditorBrowsable(EditorBrowsableState.Never)]
	public interface IVbHost
	{
		/// <summary>
		///               Gets the host Window for the current Visual Basic environment.
		///           </summary>
		/// <returns>
		///               The host window for the current Visual Basic environment.
		///           </returns>
		// Token: 0x060003CD RID: 973
		IWin32Window GetParentWindow();

		/// <summary>
		///               Gets the title of the host window for the current Visual Basic environment.
		///           </summary>
		/// <returns>
		///               The title of the host window for the current Visual Basic environment.
		///           </returns>
		// Token: 0x060003CE RID: 974
		string GetWindowTitle();
	}
}
