using System;

namespace Microsoft.VisualBasic.Logging
{
	/// <summary>
	///               Determines what to do when the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> object attempts to write to a log and there is less free disk space available than specified by the <see cref="P:Microsoft.VisualBasic.Logging.FileLogTraceListener.ReserveDiskSpace" /> property.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000D4 RID: 212
	public enum DiskSpaceExhaustedOption
	{
		/// <summary>
		///               Throw an exception.
		///           </summary>
		// Token: 0x04000629 RID: 1577
		ThrowException,
		/// <summary>
		///               Discard log messages.
		///           </summary>
		// Token: 0x0400062A RID: 1578
		DiscardMessages
	}
}
