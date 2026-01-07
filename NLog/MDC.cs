using System;

namespace NLog
{
	/// <summary>
	/// Mapped Diagnostics Context - used for log4net compatibility.
	/// </summary>
	// Token: 0x020000F0 RID: 240
	[Obsolete("Use MappedDiagnosticsContext instead")]
	public static class MDC
	{
		/// <summary>
		/// Sets the current thread MDC item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x06000747 RID: 1863 RVA: 0x00014126 File Offset: 0x00012326
		public static void Set(string item, string value)
		{
			MappedDiagnosticsContext.Set(item, value);
		}

		/// <summary>
		/// Gets the current thread MDC named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The item value of string.Empty if the value is not present.</returns>
		// Token: 0x06000748 RID: 1864 RVA: 0x0001412F File Offset: 0x0001232F
		public static string Get(string item)
		{
			return MappedDiagnosticsContext.Get(item);
		}

		/// <summary>
		/// Checks whether the specified item exists in current thread MDC.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread MDC.</returns>
		// Token: 0x06000749 RID: 1865 RVA: 0x00014137 File Offset: 0x00012337
		public static bool Contains(string item)
		{
			return MappedDiagnosticsContext.Contains(item);
		}

		/// <summary>
		/// Removes the specified item from current thread MDC.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x0600074A RID: 1866 RVA: 0x0001413F File Offset: 0x0001233F
		public static void Remove(string item)
		{
			MappedDiagnosticsContext.Remove(item);
		}

		/// <summary>
		/// Clears the content of current thread MDC.
		/// </summary>
		// Token: 0x0600074B RID: 1867 RVA: 0x00014147 File Offset: 0x00012347
		public static void Clear()
		{
			MappedDiagnosticsContext.Clear();
		}
	}
}
