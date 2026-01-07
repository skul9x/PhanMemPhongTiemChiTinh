using System;
using NLog.Config;

namespace NLog.Internal
{
	/// <summary>
	/// Utilities for dealing with <see cref="T:NLog.Config.StackTraceUsage" /> values.
	/// </summary>
	// Token: 0x02000086 RID: 134
	internal class StackTraceUsageUtils
	{
		// Token: 0x0600032A RID: 810 RVA: 0x0000A2F8 File Offset: 0x000084F8
		internal static StackTraceUsage Max(StackTraceUsage u1, StackTraceUsage u2)
		{
			return (StackTraceUsage)Math.Max((int)u1, (int)u2);
		}
	}
}
