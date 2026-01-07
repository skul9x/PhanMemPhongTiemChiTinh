using System;

namespace NLog.Targets
{
	/// <summary>
	/// Specifies the way archive numbering is performed.
	/// </summary>
	// Token: 0x020000F7 RID: 247
	public enum ArchiveNumberingMode
	{
		/// <summary>
		/// Sequence style numbering. The most recent archive has the highest number.
		/// </summary>
		// Token: 0x04000227 RID: 551
		Sequence,
		/// <summary>
		/// Rolling style numbering (the most recent is always #0 then #1, ..., #N.
		/// </summary>
		// Token: 0x04000228 RID: 552
		Rolling
	}
}
