using System;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Specifies whether to search all or only top-level directories.
	///           </summary>
	// Token: 0x02000034 RID: 52
	public enum SearchOption
	{
		/// <summary>
		///               Search only the specified directory and exclude subdirectories.
		///           </summary>
		// Token: 0x0400012D RID: 301
		SearchTopLevelOnly = 2,
		/// <summary>
		///               Search the specified directory and all subdirectories within it. Default.
		///           </summary>
		// Token: 0x0400012E RID: 302
		SearchAllSubDirectories
	}
}
