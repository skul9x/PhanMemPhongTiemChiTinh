using System;

namespace NLog.Layouts
{
	/// <summary>
	/// Specifies allowed column delimiters.
	/// </summary>
	// Token: 0x020000D3 RID: 211
	public enum CsvColumnDelimiterMode
	{
		/// <summary>
		/// Automatically detect from regional settings.
		/// </summary>
		// Token: 0x040001B2 RID: 434
		Auto,
		/// <summary>
		/// Comma (ASCII 44).
		/// </summary>
		// Token: 0x040001B3 RID: 435
		Comma,
		/// <summary>
		/// Semicolon (ASCII 59).
		/// </summary>
		// Token: 0x040001B4 RID: 436
		Semicolon,
		/// <summary>
		/// Tab character (ASCII 9).
		/// </summary>
		// Token: 0x040001B5 RID: 437
		Tab,
		/// <summary>
		/// Pipe character (ASCII 124).
		/// </summary>
		// Token: 0x040001B6 RID: 438
		Pipe,
		/// <summary>
		/// Space character (ASCII 32).
		/// </summary>
		// Token: 0x040001B7 RID: 439
		Space,
		/// <summary>
		/// Custom string, specified by the CustomDelimiter.
		/// </summary>
		// Token: 0x040001B8 RID: 440
		Custom
	}
}
