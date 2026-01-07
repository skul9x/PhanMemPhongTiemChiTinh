using System;

namespace NLog.Internal
{
	/// <summary>
	/// Supported operating systems.
	/// </summary>
	/// <remarks>
	/// If you add anything here, make sure to add the appropriate detection
	/// code to <see cref="T:NLog.Internal.PlatformDetector" />
	/// </remarks>
	// Token: 0x02000081 RID: 129
	internal enum RuntimeOS
	{
		/// <summary>
		/// Any operating system.
		/// </summary>
		// Token: 0x040000CF RID: 207
		Any,
		/// <summary>
		/// Unix/Linux operating systems.
		/// </summary>
		// Token: 0x040000D0 RID: 208
		Unix,
		/// <summary>
		/// Windows CE.
		/// </summary>
		// Token: 0x040000D1 RID: 209
		WindowsCE,
		/// <summary>
		/// Desktop versions of Windows (95,98,ME).
		/// </summary>
		// Token: 0x040000D2 RID: 210
		Windows,
		/// <summary>
		/// Windows NT, 2000, 2003 and future versions based on NT technology.
		/// </summary>
		// Token: 0x040000D3 RID: 211
		WindowsNT,
		/// <summary>
		/// Unknown operating system.
		/// </summary>
		// Token: 0x040000D4 RID: 212
		Unknown
	}
}
