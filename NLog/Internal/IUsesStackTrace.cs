using System;
using NLog.Config;

namespace NLog.Internal
{
	/// <summary>
	/// Allows components to request stack trace information to be provided in the <see cref="T:NLog.LogEventInfo" />.
	/// </summary>
	// Token: 0x0200006A RID: 106
	internal interface IUsesStackTrace
	{
		/// <summary>
		/// Gets the level of stack trace information required by the implementing class.
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600029A RID: 666
		StackTraceUsage StackTraceUsage { get; }
	}
}
