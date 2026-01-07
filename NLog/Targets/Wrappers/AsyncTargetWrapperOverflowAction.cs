using System;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// The action to be taken when the queue overflows.
	/// </summary>
	// Token: 0x0200012A RID: 298
	public enum AsyncTargetWrapperOverflowAction
	{
		/// <summary>
		/// Grow the queue.
		/// </summary>
		// Token: 0x04000331 RID: 817
		Grow,
		/// <summary>
		/// Discard the overflowing item.
		/// </summary>
		// Token: 0x04000332 RID: 818
		Discard,
		/// <summary>
		/// Block until there's more room in the queue.
		/// </summary>
		// Token: 0x04000333 RID: 819
		Block
	}
}
