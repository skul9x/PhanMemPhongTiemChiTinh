using System;

namespace NLog.Layouts
{
	/// <summary>
	/// Specifies allowes CSV quoting modes.
	/// </summary>
	// Token: 0x020000D8 RID: 216
	public enum CsvQuotingMode
	{
		/// <summary>
		/// Quote all column.
		/// </summary>
		// Token: 0x040001CA RID: 458
		All,
		/// <summary>
		/// Quote nothing.
		/// </summary>
		// Token: 0x040001CB RID: 459
		Nothing,
		/// <summary>
		/// Quote only whose values contain the quote symbol or
		/// the separator.
		/// </summary>
		// Token: 0x040001CC RID: 460
		Auto
	}
}
