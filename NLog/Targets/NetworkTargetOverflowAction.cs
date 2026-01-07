using System;

namespace NLog.Targets
{
	/// <summary>
	/// Action that should be taken if the message overflows.
	/// </summary>
	// Token: 0x02000117 RID: 279
	public enum NetworkTargetOverflowAction
	{
		/// <summary>
		/// Report an error.
		/// </summary>
		// Token: 0x040002D5 RID: 725
		Error,
		/// <summary>
		/// Split the message into smaller pieces.
		/// </summary>
		// Token: 0x040002D6 RID: 726
		Split,
		/// <summary>
		/// Discard the entire message.
		/// </summary>
		// Token: 0x040002D7 RID: 727
		Discard
	}
}
