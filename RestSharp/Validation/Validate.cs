using System;

namespace RestSharp.Validation
{
	// Token: 0x0200005F RID: 95
	public class Validate
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x0001016D File Offset: 0x0000E36D
		public static void IsBetween(int value, int min, int max)
		{
			if (value < min || value > max)
			{
				throw new ArgumentException(string.Format("Value ({0}) is not between {1} and {2}.", value, min, max));
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00010199 File Offset: 0x0000E399
		public static void IsValidLength(string value, int maxSize)
		{
			if (value == null)
			{
				return;
			}
			if (value.Length > maxSize)
			{
				throw new ArgumentException(string.Format("String is longer than max allowed size ({0}).", maxSize));
			}
		}
	}
}
