using System;
using System.Collections;
using System.Collections.Generic;

namespace NLog.Internal
{
	/// <summary>
	/// LINQ-like helpers (cannot use LINQ because we must work with .NET 2.0 profile).
	/// </summary>
	// Token: 0x02000056 RID: 86
	internal static class EnumerableHelpers
	{
		/// <summary>
		/// Filters the given enumerable to return only items of the specified type.
		/// </summary>
		/// <typeparam name="T">
		/// Type of the item.
		/// </typeparam>
		/// <param name="enumerable">
		/// The enumerable.
		/// </param>
		/// <returns>
		/// Items of specified type.
		/// </returns>
		// Token: 0x0600023C RID: 572 RVA: 0x00007EE0 File Offset: 0x000060E0
		public static IEnumerable<T> OfType<T>(this IEnumerable enumerable) where T : class
		{
			foreach (object o in enumerable)
			{
				T t = o as T;
				if (t != null)
				{
					yield return t;
				}
			}
			yield break;
		}

		/// <summary>
		/// Reverses the specified enumerable.
		/// </summary>
		/// <typeparam name="T">
		/// Type of enumerable item.
		/// </typeparam>
		/// <param name="enumerable">
		/// The enumerable.
		/// </param>
		/// <returns>
		/// Reversed enumerable.
		/// </returns>
		// Token: 0x0600023D RID: 573 RVA: 0x00007F00 File Offset: 0x00006100
		public static IEnumerable<T> Reverse<T>(this IEnumerable<T> enumerable) where T : class
		{
			List<T> list = new List<T>(enumerable);
			list.Reverse();
			return list;
		}

		/// <summary>
		/// Determines is the given predicate is met by any element of the enumerable.
		/// </summary>
		/// <typeparam name="T">Element type.</typeparam>
		/// <param name="enumerable">The enumerable.</param>
		/// <param name="predicate">The predicate.</param>
		/// <returns>True if predicate returns true for any element of the collection, false otherwise.</returns>
		// Token: 0x0600023E RID: 574 RVA: 0x00007F1C File Offset: 0x0000611C
		public static bool Any<T>(this IEnumerable<T> enumerable, Predicate<T> predicate)
		{
			foreach (T obj in enumerable)
			{
				if (predicate(obj))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Converts the enumerable to list.
		/// </summary>
		/// <typeparam name="T">Type of the list element.</typeparam>
		/// <param name="enumerable">The enumerable.</param>
		/// <returns>List of elements.</returns>
		// Token: 0x0600023F RID: 575 RVA: 0x00007F70 File Offset: 0x00006170
		public static List<T> ToList<T>(this IEnumerable<T> enumerable)
		{
			return new List<T>(enumerable);
		}
	}
}
