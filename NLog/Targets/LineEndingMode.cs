using System;

namespace NLog.Targets
{
	/// <summary>
	/// Line ending mode.
	/// </summary>
	// Token: 0x0200010F RID: 271
	public enum LineEndingMode
	{
		/// <summary>
		/// Insert platform-dependent end-of-line sequence after each line.
		/// </summary>
		// Token: 0x040002B0 RID: 688
		Default,
		/// <summary>
		/// Insert CR LF sequence (ASCII 13, ASCII 10) after each line.
		/// </summary>
		// Token: 0x040002B1 RID: 689
		CRLF,
		/// <summary>
		/// Insert CR character (ASCII 13) after each line.
		/// </summary>
		// Token: 0x040002B2 RID: 690
		CR,
		/// <summary>
		/// Insert LF character (ASCII 10) after each line.
		/// </summary>
		// Token: 0x040002B3 RID: 691
		LF,
		/// <summary>
		/// Don't insert any line ending.
		/// </summary>
		// Token: 0x040002B4 RID: 692
		None
	}
}
