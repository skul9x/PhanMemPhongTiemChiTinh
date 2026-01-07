using System;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Specifies which dialog boxes to show when copying, deleting, or moving files or directories.
	///           </summary>
	// Token: 0x02000036 RID: 54
	public enum UIOption
	{
		/// <summary>
		///               Only show error dialog boxes and hide progress dialog boxes. Default.
		///           </summary>
		// Token: 0x04000133 RID: 307
		OnlyErrorDialogs = 2,
		/// <summary>
		///               Show progress dialog box and any error dialog boxes.
		///           </summary>
		// Token: 0x04000134 RID: 308
		AllDialogs
	}
}
