using System;

namespace NLog
{
	/// <summary>
	/// Returns a log message. Used to defer calculation of 
	/// the log message until it's actually needed.
	/// </summary>
	/// <returns>Log message.</returns>
	// Token: 0x020000E6 RID: 230
	// (Invoke) Token: 0x060006FC RID: 1788
	public delegate string LogMessageGenerator();
}
