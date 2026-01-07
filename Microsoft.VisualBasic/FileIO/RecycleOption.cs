using System;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Specifies whether a file should be deleted permanently or placed in the Recycle Bin.
	///           </summary>
	// Token: 0x02000033 RID: 51
	public enum RecycleOption
	{
		/// <summary>
		///               Delete the file or directory permanently. Default.
		///           </summary>
		// Token: 0x0400012A RID: 298
		DeletePermanently = 2,
		/// <summary>
		///               Send the file or directory to the Recycle Bin.
		///           </summary>
		// Token: 0x0400012B RID: 299
		SendToRecycleBin
	}
}
