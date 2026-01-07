using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates how to open a file when calling file-access functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000054 RID: 84
	public enum OpenShare
	{
		/// <summary>LockReadWrite. This is the default.
		///           </summary>
		// Token: 0x04000203 RID: 515
		Default = -1,
		/// <summary>
		///               Any process can read or write to the file.
		///           </summary>
		// Token: 0x04000204 RID: 516
		Shared = 3,
		/// <summary>
		///               Other processes cannot read the file.
		///           </summary>
		// Token: 0x04000205 RID: 517
		LockRead = 2,
		/// <summary>
		///               Other processes cannot read or write to the file.
		///           </summary>
		// Token: 0x04000206 RID: 518
		LockReadWrite = 0,
		/// <summary>
		///               Other processes cannot write to the file.
		///           </summary>
		// Token: 0x04000207 RID: 519
		LockWrite
	}
}
