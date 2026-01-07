using System;

namespace RestSharp.Authenticators.OAuth.Extensions
{
	// Token: 0x0200000D RID: 13
	internal static class TimeExtensions
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00003204 File Offset: 0x00001404
		public static DateTime FromNow(this TimeSpan value)
		{
			return new DateTime((DateTime.Now + value).Ticks);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000322C File Offset: 0x0000142C
		public static DateTime FromUnixTime(this long seconds)
		{
			DateTime dateTime = new DateTime(1970, 1, 1);
			dateTime = dateTime.AddSeconds((double)seconds);
			return dateTime.ToLocalTime();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003258 File Offset: 0x00001458
		public static long ToUnixTime(this DateTime dateTime)
		{
			return (long)(dateTime - new DateTime(1970, 1, 1)).TotalSeconds;
		}
	}
}
