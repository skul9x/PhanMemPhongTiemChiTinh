using System;

namespace Microsoft.VisualBasic.Logging
{
	/// <summary>
	///               Determines which predefined path the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> class uses to write its log files.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000D2 RID: 210
	public enum LogFileLocation
	{
		/// <summary>
		///               Use the path of the current system's temporary folder.
		///           </summary>
		// Token: 0x0400061F RID: 1567
		TempDirectory,
		/// <summary>
		///               Use the path for a user's application data.
		///           </summary>
		// Token: 0x04000620 RID: 1568
		LocalUserApplicationDirectory,
		/// <summary>
		///               Use the path for the application data that is shared among all users.
		///           </summary>
		// Token: 0x04000621 RID: 1569
		CommonApplicationDirectory,
		/// <summary>
		///               Use the path for the executable file that started the application.
		///           </summary>
		// Token: 0x04000622 RID: 1570
		ExecutableDirectory,
		/// <summary>
		///               If the string specified by <see cref="P:Microsoft.VisualBasic.Logging.FileLogTraceListener.CustomLocation" /> is not empty, then use it as the path. Otherwise, use the path for a user's application data.
		///           </summary>
		// Token: 0x04000623 RID: 1571
		Custom
	}
}
