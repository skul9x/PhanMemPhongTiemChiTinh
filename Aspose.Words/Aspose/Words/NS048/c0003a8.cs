using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS048
{
	// Token: 0x02000408 RID: 1032
	internal class c0003a8
	{
		// Token: 0x060024FF RID: 9471 RVA: 0x000CA680 File Offset: 0x000C8880
		internal static int m000ad7(double p0)
		{
			return (int)(p0 * 10000.0);
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x000CA690 File Offset: 0x000C8890
		internal static double m000ad8(int p0)
		{
			return (double)p0 / 10000.0;
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x000CA6A0 File Offset: 0x000C88A0
		internal static double m000ad9(int p0)
		{
			return c00026e.m000806(p0) * 4.0;
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x000CA6B4 File Offset: 0x000C88B4
		internal static int m000ada(double p0)
		{
			return c00026e.m00040b(p0 / 4.0);
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x000CA6C8 File Offset: 0x000C88C8
		internal static int m000019(DateTime p0)
		{
			int num = 0;
			num |= p0.Minute;
			num |= p0.Hour << 6;
			num |= p0.Day << 11;
			num |= p0.Month << 16;
			num |= p0.Year - 1900 << 20;
			return num | c0003a8.m000adb(p0.DayOfWeek) << 29;
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000CA730 File Offset: 0x000C8930
		internal static DateTime m000018(int p0)
		{
			if (p0 == 0)
			{
				return DateTime.MinValue;
			}
			int minute = p0 & 63;
			int hour = p0 >> 6 & 31;
			int day = p0 >> 11 & 31;
			int month = p0 >> 16 & 15;
			int year = (p0 >> 20 & 511) + 1900;
			return new DateTime(year, month, day, hour, minute, 0);
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000CA780 File Offset: 0x000C8980
		private static int m000adb(DayOfWeek p0)
		{
			switch (p0)
			{
			case DayOfWeek.Sunday:
				return 0;
			case DayOfWeek.Monday:
				return 1;
			case DayOfWeek.Tuesday:
				return 2;
			case DayOfWeek.Wednesday:
				return 3;
			case DayOfWeek.Thursday:
				return 4;
			case DayOfWeek.Friday:
				return 5;
			case DayOfWeek.Saturday:
				return 6;
			default:
				throw new InvalidOperationException(string.Intern("Unknown day of week."));
			}
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000CA7D4 File Offset: 0x000C89D4
		internal static int m000adc(char p0)
		{
			p0 = char.ToLower(p0);
			if (p0 >= '0' && p0 <= '9')
			{
				return (int)(p0 - '0');
			}
			if (p0 >= 'a' && p0 <= 'f')
			{
				return (int)(p0 - 'a' + '\n');
			}
			return 0;
		}
	}
}
