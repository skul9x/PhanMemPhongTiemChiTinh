using System;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Specifies what should be done when a directory that is to be deleted contains files or directories.
	///           </summary>
	// Token: 0x02000032 RID: 50
	public enum DeleteDirectoryOption
	{
		/// <summary>
		///               Throw an <see cref="T:System.IO.IOException" /> if the directory is not empty. The Data property of the exception lists the file(s) that could not be deleted.
		///           </summary>
		// Token: 0x04000127 RID: 295
		ThrowIfDirectoryNonEmpty = 4,
		/// <summary>
		///               Delete the contents of the directory along with the directory. Default.
		///           </summary>
		// Token: 0x04000128 RID: 296
		DeleteAllContents
	}
}
