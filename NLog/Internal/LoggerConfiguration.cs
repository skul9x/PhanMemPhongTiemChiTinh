using System;

namespace NLog.Internal
{
	/// <summary>
	/// Logger configuration.
	/// </summary>
	// Token: 0x0200006B RID: 107
	internal class LoggerConfiguration
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.LoggerConfiguration" /> class.
		/// </summary>
		/// <param name="targetsByLevel">The targets by level.</param>
		// Token: 0x0600029B RID: 667 RVA: 0x000089CC File Offset: 0x00006BCC
		public LoggerConfiguration(TargetWithFilterChain[] targetsByLevel)
		{
			this.targetsByLevel = targetsByLevel;
		}

		/// <summary>
		/// Gets targets for the specified level.
		/// </summary>
		/// <param name="level">The level.</param>
		/// <returns>Chain of targets with attached filters.</returns>
		// Token: 0x0600029C RID: 668 RVA: 0x000089DB File Offset: 0x00006BDB
		public TargetWithFilterChain GetTargetsForLevel(LogLevel level)
		{
			return this.targetsByLevel[level.Ordinal];
		}

		/// <summary>
		/// Determines whether the specified level is enabled.
		/// </summary>
		/// <param name="level">The level.</param>
		/// <returns>
		/// A value of <c>true</c> if the specified level is enabled; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600029D RID: 669 RVA: 0x000089EA File Offset: 0x00006BEA
		public bool IsEnabled(LogLevel level)
		{
			return this.targetsByLevel[level.Ordinal] != null;
		}

		// Token: 0x040000B4 RID: 180
		private readonly TargetWithFilterChain[] targetsByLevel;
	}
}
