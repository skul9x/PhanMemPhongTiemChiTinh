using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SubSonic.Sugar
{
	/// <summary>
	/// Summary for the Numbers class
	/// </summary>
	// Token: 0x02000007 RID: 7
	public static class Numbers
	{
		/// <summary>
		/// Determines whether [is natural number] [the specified s item].
		/// </summary>
		/// <param name="sItem">The s item.</param>
		/// <returns>
		/// 	<c>true</c> if [is natural number] [the specified s item]; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E6 RID: 230 RVA: 0x00005EE4 File Offset: 0x000040E4
		public static bool IsNaturalNumber(string sItem)
		{
			Regex regex = new Regex("[^0-9]");
			Regex regex2 = new Regex("0*[1-9][0-9]*");
			return !regex.IsMatch(sItem) && regex2.IsMatch(sItem);
		}

		/// <summary>
		/// Determines whether [is whole number] [the specified s item].
		/// </summary>
		/// <param name="sItem">The s item.</param>
		/// <returns>
		/// 	<c>true</c> if [is whole number] [the specified s item]; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E7 RID: 231 RVA: 0x00005F1C File Offset: 0x0000411C
		public static bool IsWholeNumber(string sItem)
		{
			Regex regex = new Regex("[^0-9]");
			return !regex.IsMatch(sItem);
		}

		/// <summary>
		/// Determines whether the specified s item is integer.
		/// </summary>
		/// <param name="sItem">The s item.</param>
		/// <returns>
		/// 	<c>true</c> if the specified s item is integer; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E8 RID: 232 RVA: 0x00005F40 File Offset: 0x00004140
		public static bool IsInteger(string sItem)
		{
			Regex regex = new Regex("[^0-9-]");
			Regex regex2 = new Regex("^-[0-9]+$|^[0-9]+$");
			return !regex.IsMatch(sItem) && regex2.IsMatch(sItem);
		}

		/// <summary>
		/// Determines whether the specified s item is number.
		/// </summary>
		/// <param name="sItem">The s item.</param>
		/// <returns>
		/// 	<c>true</c> if the specified s item is number; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E9 RID: 233 RVA: 0x00005F78 File Offset: 0x00004178
		public static bool IsNumber(string sItem)
		{
			double num;
			return double.TryParse(sItem, NumberStyles.Float, NumberFormatInfo.CurrentInfo, out num);
		}

		/// <summary>
		/// Determines whether the specified value is an even number.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <returns>
		/// 	<c>true</c> if the specified value is even; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000EA RID: 234 RVA: 0x00005F97 File Offset: 0x00004197
		public static bool IsEven(int value)
		{
			return (value & 1) == 0;
		}

		/// <summary>
		/// Determines whether the specified value is an odd number.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <returns>
		/// 	<c>true</c> if the specified value is odd; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000EB RID: 235 RVA: 0x00005F9F File Offset: 0x0000419F
		public static bool IsOdd(int value)
		{
			return (value & 1) == 1;
		}

		/// <summary>
		/// Generates a random number
		/// </summary>
		/// <param name="noZeros"></param>
		/// <returns></returns>
		// Token: 0x060000EC RID: 236 RVA: 0x00005FA8 File Offset: 0x000041A8
		public static int Random(bool noZeros)
		{
			byte[] array = new byte[1];
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			if (noZeros)
			{
				rngcryptoServiceProvider.GetNonZeroBytes(array);
			}
			else
			{
				rngcryptoServiceProvider.GetBytes(array);
			}
			return (int)array[0];
		}

		/// <summary>
		/// Generates a random number with an upper bound
		/// </summary>
		/// <param name="high">The high.</param>
		/// <returns></returns>
		// Token: 0x060000ED RID: 237 RVA: 0x00005FD8 File Offset: 0x000041D8
		public static int Random(int high)
		{
			byte[] array = new byte[4];
			new RNGCryptoServiceProvider().GetBytes(array);
			int num = BitConverter.ToInt32(array, 0);
			return Math.Abs(num % high);
		}

		/// <summary>
		/// Generates a random number between the specified bounds
		/// </summary>
		/// <param name="low">The low.</param>
		/// <param name="high">The high.</param>
		/// <returns></returns>
		// Token: 0x060000EE RID: 238 RVA: 0x00006007 File Offset: 0x00004207
		public static int Random(int low, int high)
		{
			return new Random().Next(low, high);
		}

		/// <summary>
		/// Generates a random double
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000EF RID: 239 RVA: 0x00006015 File Offset: 0x00004215
		public static double Random()
		{
			return new Random().NextDouble();
		}
	}
}
