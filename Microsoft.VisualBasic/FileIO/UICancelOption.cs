using System;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Specifies whether an exception is thrown if the user clicks Cancel during an operation.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000035 RID: 53
	public enum UICancelOption
	{
		/// <summary>
		///               Do nothing when the user clicks Cancel.
		///           </summary>
		// Token: 0x04000130 RID: 304
		DoNothing = 2,
		/// <summary>
		///               Throw an exception when the user clicks Cancel.
		///           </summary>
		// Token: 0x04000131 RID: 305
		ThrowException
	}
}
