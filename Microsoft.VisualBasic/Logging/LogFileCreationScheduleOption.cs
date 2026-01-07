using System;

namespace Microsoft.VisualBasic.Logging
{
	/// <summary>
	///               Determines which date to include in the names of the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> class log files.
	///           </summary>
	// Token: 0x020000D3 RID: 211
	public enum LogFileCreationScheduleOption
	{
		/// <summary>
		///               Do not include the date in the log file name.
		///           </summary>
		// Token: 0x04000625 RID: 1573
		None,
		/// <summary>
		///               Include the current date in the log file name.
		///           </summary>
		// Token: 0x04000626 RID: 1574
		Daily,
		/// <summary>
		///               Include the first day of the current week in the log file name.
		///           </summary>
		// Token: 0x04000627 RID: 1575
		Weekly
	}
}
