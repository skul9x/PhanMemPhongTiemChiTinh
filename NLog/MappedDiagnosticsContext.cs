using System;
using System.Collections.Generic;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Mapped Diagnostics Context - a thread-local structure that keeps a dictionary
	/// of strings and provides methods to output them in layouts. 
	/// Mostly for compatibility with log4net.
	/// </summary>
	// Token: 0x020000EF RID: 239
	public static class MappedDiagnosticsContext
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x000140B3 File Offset: 0x000122B3
		internal static IDictionary<string, string> ThreadDictionary
		{
			get
			{
				return ThreadLocalStorageHelper.GetDataForSlot<Dictionary<string, string>>(MappedDiagnosticsContext.dataSlot);
			}
		}

		/// <summary>
		/// Sets the current thread MDC item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x06000741 RID: 1857 RVA: 0x000140BF File Offset: 0x000122BF
		public static void Set(string item, string value)
		{
			MappedDiagnosticsContext.ThreadDictionary[item] = value;
		}

		/// <summary>
		/// Gets the current thread MDC named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The item value of string.Empty if the value is not present.</returns>
		// Token: 0x06000742 RID: 1858 RVA: 0x000140D0 File Offset: 0x000122D0
		public static string Get(string item)
		{
			string empty;
			if (!MappedDiagnosticsContext.ThreadDictionary.TryGetValue(item, out empty))
			{
				empty = string.Empty;
			}
			return empty;
		}

		/// <summary>
		/// Checks whether the specified item exists in current thread MDC.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread MDC.</returns>
		// Token: 0x06000743 RID: 1859 RVA: 0x000140F3 File Offset: 0x000122F3
		public static bool Contains(string item)
		{
			return MappedDiagnosticsContext.ThreadDictionary.ContainsKey(item);
		}

		/// <summary>
		/// Removes the specified item from current thread MDC.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x06000744 RID: 1860 RVA: 0x00014100 File Offset: 0x00012300
		public static void Remove(string item)
		{
			MappedDiagnosticsContext.ThreadDictionary.Remove(item);
		}

		/// <summary>
		/// Clears the content of current thread MDC.
		/// </summary>
		// Token: 0x06000745 RID: 1861 RVA: 0x0001410E File Offset: 0x0001230E
		public static void Clear()
		{
			MappedDiagnosticsContext.ThreadDictionary.Clear();
		}

		// Token: 0x0400021C RID: 540
		private static readonly object dataSlot = ThreadLocalStorageHelper.AllocateDataSlot();
	}
}
