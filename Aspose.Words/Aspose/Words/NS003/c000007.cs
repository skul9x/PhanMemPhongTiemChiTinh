using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x0200008A RID: 138
	internal class c000007
	{
		// Token: 0x06000703 RID: 1795 RVA: 0x000114A4 File Offset: 0x0000F6A4
		internal static DateTime m000018(int p0)
		{
			if (p0 == 0)
			{
				return DateTime.MinValue;
			}
			int minute = p0 & 63;
			int hour = (p0 & 1984) >> 6;
			int day = (p0 & 63488) >> 11;
			int month = (p0 & 983040) >> 16;
			int year = ((p0 & 535822336) >> 20) + 1900;
			return new DateTime(year, month, day, hour, minute, 0);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00011500 File Offset: 0x0000F700
		internal static int m000019(DateTime p0)
		{
			if (p0.Year < 1900)
			{
				return 0;
			}
			int num = 0;
			num |= p0.Minute;
			num |= p0.Hour << 6;
			num |= p0.Day << 11;
			num |= p0.Month << 16;
			num |= p0.Year - 1900 << 20;
			return num | (int)((int)p0.DayOfWeek << 29);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00011570 File Offset: 0x0000F770
		internal static DateTime m00001a(BinaryReader p0)
		{
			return c000007.m000018(p0.ReadInt32());
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00011580 File Offset: 0x0000F780
		internal static void m000006(DateTime p0, BinaryWriter p1)
		{
			p1.Write(c000007.m000019(p0));
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00011590 File Offset: 0x0000F790
		internal static void m00001b(DateTime p0, BinaryWriter p1)
		{
			if (p0 == DateTime.MinValue)
			{
				c000007.m000006(DateTime.MinValue, p1);
				return;
			}
			c000007.m000006(p0.ToLocalTime(), p1);
		}

		// Token: 0x0400042D RID: 1069
		private const int f00000e = 1900;
	}
}
