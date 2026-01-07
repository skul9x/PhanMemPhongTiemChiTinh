using System;
using System.Collections.Generic;

namespace NLog
{
	/// <summary>
	/// Global Diagnostics Context - a dictionary structure to hold per-application-instance values.
	/// </summary>
	// Token: 0x02000047 RID: 71
	public static class GlobalDiagnosticsContext
	{
		/// <summary>
		/// Sets the Global Diagnostics Context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x060001DD RID: 477 RVA: 0x00007838 File Offset: 0x00005A38
		public static void Set(string item, string value)
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict[item] = value;
			}
		}

		/// <summary>
		/// Gets the Global Diagnostics Context named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The item value of string.Empty if the value is not present.</returns>
		// Token: 0x060001DE RID: 478 RVA: 0x00007878 File Offset: 0x00005A78
		public static string Get(string item)
		{
			string result;
			lock (GlobalDiagnosticsContext.dict)
			{
				string empty;
				if (!GlobalDiagnosticsContext.dict.TryGetValue(item, out empty))
				{
					empty = string.Empty;
				}
				result = empty;
			}
			return result;
		}

		/// <summary>
		/// Checks whether the specified item exists in the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread GDC.</returns>
		// Token: 0x060001DF RID: 479 RVA: 0x000078C4 File Offset: 0x00005AC4
		public static bool Contains(string item)
		{
			bool result;
			lock (GlobalDiagnosticsContext.dict)
			{
				result = GlobalDiagnosticsContext.dict.ContainsKey(item);
			}
			return result;
		}

		/// <summary>
		/// Removes the specified item from the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x060001E0 RID: 480 RVA: 0x00007904 File Offset: 0x00005B04
		public static void Remove(string item)
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict.Remove(item);
			}
		}

		/// <summary>
		/// Clears the content of the GDC.
		/// </summary>
		// Token: 0x060001E1 RID: 481 RVA: 0x00007944 File Offset: 0x00005B44
		public static void Clear()
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict.Clear();
			}
		}

		// Token: 0x0400009D RID: 157
		private static Dictionary<string, string> dict = new Dictionary<string, string>();
	}
}
