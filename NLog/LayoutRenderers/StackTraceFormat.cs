using System;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Format of the ${stacktrace} layout renderer output.
	/// </summary>
	// Token: 0x020000BB RID: 187
	public enum StackTraceFormat
	{
		/// <summary>
		/// Raw format (multiline - as returned by StackFrame.ToString() method).
		/// </summary>
		// Token: 0x0400018C RID: 396
		Raw,
		/// <summary>
		/// Flat format (class and method names displayed in a single line).
		/// </summary>
		// Token: 0x0400018D RID: 397
		Flat,
		/// <summary>
		/// Detailed flat format (method signatures displayed in a single line).
		/// </summary>
		// Token: 0x0400018E RID: 398
		DetailedFlat
	}
}
