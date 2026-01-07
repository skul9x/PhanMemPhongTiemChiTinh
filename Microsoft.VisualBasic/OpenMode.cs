using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates how to open a file when calling file-access functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000051 RID: 81
	public enum OpenMode
	{
		/// <summary>
		///               File opened for read access.
		///           </summary>
		// Token: 0x040001F1 RID: 497
		Input = 1,
		/// <summary>
		///               File opened for write access.
		///           </summary>
		// Token: 0x040001F2 RID: 498
		Output,
		/// <summary>
		///               File opened for random access.
		///           </summary>
		// Token: 0x040001F3 RID: 499
		Random = 4,
		/// <summary>
		///               File opened to append to it. Default.
		///           </summary>
		// Token: 0x040001F4 RID: 500
		Append = 8,
		/// <summary>
		///               File opened for binary access.
		///           </summary>
		// Token: 0x040001F5 RID: 501
		Binary = 32
	}
}
