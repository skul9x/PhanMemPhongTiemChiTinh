using System;

namespace NLog.Conditions
{
	/// <summary>
	/// A bunch of utility methods (mostly predicates) which can be used in
	/// condition expressions. Parially inspired by XPath 1.0.
	/// </summary>
	// Token: 0x02000018 RID: 24
	[ConditionMethods]
	public static class ConditionMethods
	{
		/// <summary>
		/// Compares two values for equality.
		/// </summary>
		/// <param name="firstValue">The first value.</param>
		/// <param name="secondValue">The second value.</param>
		/// <returns><b>true</b> when two objects are equal, <b>false</b> otherwise.</returns>
		// Token: 0x060000AB RID: 171 RVA: 0x000033A4 File Offset: 0x000015A4
		[ConditionMethod("equals")]
		public static bool Equals2(object firstValue, object secondValue)
		{
			return firstValue.Equals(secondValue);
		}

		/// <summary>
		/// Gets or sets a value indicating whether the second string is a substring of the first one.
		/// </summary>
		/// <param name="haystack">The first string.</param>
		/// <param name="needle">The second string.</param>
		/// <returns><b>true</b> when the second string is a substring of the first string, <b>false</b> otherwise.</returns>
		// Token: 0x060000AC RID: 172 RVA: 0x000033AD File Offset: 0x000015AD
		[ConditionMethod("contains")]
		public static bool Contains(string haystack, string needle)
		{
			return haystack.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		/// <summary>
		/// Gets or sets a value indicating whether the second string is a prefix of the first one.
		/// </summary>
		/// <param name="haystack">The first string.</param>
		/// <param name="needle">The second string.</param>
		/// <returns><b>true</b> when the second string is a prefix of the first string, <b>false</b> otherwise.</returns>
		// Token: 0x060000AD RID: 173 RVA: 0x000033BD File Offset: 0x000015BD
		[ConditionMethod("starts-with")]
		public static bool StartsWith(string haystack, string needle)
		{
			return haystack.StartsWith(needle, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Gets or sets a value indicating whether the second string is a suffix of the first one.
		/// </summary>
		/// <param name="haystack">The first string.</param>
		/// <param name="needle">The second string.</param>
		/// <returns><b>true</b> when the second string is a prefix of the first string, <b>false</b> otherwise.</returns>
		// Token: 0x060000AE RID: 174 RVA: 0x000033C7 File Offset: 0x000015C7
		[ConditionMethod("ends-with")]
		public static bool EndsWith(string haystack, string needle)
		{
			return haystack.EndsWith(needle, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Returns the length of a string.
		/// </summary>
		/// <param name="text">A string whose lengths is to be evaluated.</param>
		/// <returns>The length of the string.</returns>
		// Token: 0x060000AF RID: 175 RVA: 0x000033D1 File Offset: 0x000015D1
		[ConditionMethod("length")]
		public static int Length(string text)
		{
			return text.Length;
		}
	}
}
