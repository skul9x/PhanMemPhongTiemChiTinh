using System;

namespace NLog
{
	/// <summary>
	/// Global Diagnostics Context - used for log4net compatibility.
	/// </summary>
	// Token: 0x02000046 RID: 70
	[Obsolete("Use GlobalDiagnosticsContext instead")]
	public static class GDC
	{
		/// <summary>
		/// Sets the Global Diagnostics Context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x060001D8 RID: 472 RVA: 0x00007810 File Offset: 0x00005A10
		public static void Set(string item, string value)
		{
			GlobalDiagnosticsContext.Set(item, value);
		}

		/// <summary>
		/// Gets the Global Diagnostics Context named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The item value of string.Empty if the value is not present.</returns>
		// Token: 0x060001D9 RID: 473 RVA: 0x00007819 File Offset: 0x00005A19
		public static string Get(string item)
		{
			return GlobalDiagnosticsContext.Get(item);
		}

		/// <summary>
		/// Checks whether the specified item exists in the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread GDC.</returns>
		// Token: 0x060001DA RID: 474 RVA: 0x00007821 File Offset: 0x00005A21
		public static bool Contains(string item)
		{
			return GlobalDiagnosticsContext.Contains(item);
		}

		/// <summary>
		/// Removes the specified item from the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x060001DB RID: 475 RVA: 0x00007829 File Offset: 0x00005A29
		public static void Remove(string item)
		{
			GlobalDiagnosticsContext.Remove(item);
		}

		/// <summary>
		/// Clears the content of the GDC.
		/// </summary>
		// Token: 0x060001DC RID: 476 RVA: 0x00007831 File Offset: 0x00005A31
		public static void Clear()
		{
			GlobalDiagnosticsContext.Clear();
		}
	}
}
