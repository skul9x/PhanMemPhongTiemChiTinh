using System;

namespace NLog.Internal
{
	/// <summary>
	/// Parameter validation utilities.
	/// </summary>
	// Token: 0x0200007A RID: 122
	internal static class ParameterUtils
	{
		/// <summary>
		/// Asserts that the value is not null and throws <see cref="T:System.ArgumentNullException" /> otherwise.
		/// </summary>
		/// <param name="value">The value to check.</param>
		/// <param name="parameterName">Name of the parameter.</param>
		// Token: 0x060002F6 RID: 758 RVA: 0x00009860 File Offset: 0x00007A60
		public static void AssertNotNull(object value, string parameterName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}
	}
}
