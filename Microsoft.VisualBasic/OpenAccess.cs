using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates how to open a file when calling file-access functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000053 RID: 83
	public enum OpenAccess
	{
		/// <summary>
		///               Read and write access permitted. This is the default.
		///           </summary>
		// Token: 0x040001FE RID: 510
		Default = -1,
		/// <summary>
		///               Read access permitted.
		///           </summary>
		// Token: 0x040001FF RID: 511
		Read = 1,
		/// <summary>
		///               Read and write access permitted.
		///           </summary>
		// Token: 0x04000200 RID: 512
		ReadWrite = 3,
		/// <summary>
		///               Write access permitted.
		///           </summary>
		// Token: 0x04000201 RID: 513
		Write = 2
	}
}
