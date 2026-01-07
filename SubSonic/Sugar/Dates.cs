using System;

namespace SubSonic.Sugar
{
	/// <summary>
	/// Summary for the Dates class
	/// </summary>
	// Token: 0x02000061 RID: 97
	public static class Dates
	{
		/// <summary>
		/// Dayses the ago.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns></returns>
		// Token: 0x06000512 RID: 1298 RVA: 0x000192A4 File Offset: 0x000174A4
		public static DateTime DaysAgo(int days)
		{
			TimeSpan value = new TimeSpan(days, 0, 0, 0);
			return DateTime.Now.Subtract(value);
		}

		/// <summary>
		/// Dayses from now.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns></returns>
		// Token: 0x06000513 RID: 1299 RVA: 0x000192CC File Offset: 0x000174CC
		public static DateTime DaysFromNow(int days)
		{
			TimeSpan value = new TimeSpan(days, 0, 0, 0);
			return DateTime.Now.Add(value);
		}

		/// <summary>
		/// Hourses the ago.
		/// </summary>
		/// <param name="hours">The hours.</param>
		/// <returns></returns>
		// Token: 0x06000514 RID: 1300 RVA: 0x000192F4 File Offset: 0x000174F4
		public static DateTime HoursAgo(int hours)
		{
			TimeSpan value = new TimeSpan(hours, 0, 0);
			return DateTime.Now.Subtract(value);
		}

		/// <summary>
		/// Hourses from now.
		/// </summary>
		/// <param name="hours">The hours.</param>
		/// <returns></returns>
		// Token: 0x06000515 RID: 1301 RVA: 0x0001931C File Offset: 0x0001751C
		public static DateTime HoursFromNow(int hours)
		{
			TimeSpan value = new TimeSpan(hours, 0, 0);
			return DateTime.Now.Add(value);
		}

		/// <summary>
		/// Minuteses the ago.
		/// </summary>
		/// <param name="minutes">The minutes.</param>
		/// <returns></returns>
		// Token: 0x06000516 RID: 1302 RVA: 0x00019344 File Offset: 0x00017544
		public static DateTime MinutesAgo(int minutes)
		{
			TimeSpan value = new TimeSpan(0, minutes, 0);
			return DateTime.Now.Subtract(value);
		}

		/// <summary>
		/// Minuteses from now.
		/// </summary>
		/// <param name="minutes">The minutes.</param>
		/// <returns></returns>
		// Token: 0x06000517 RID: 1303 RVA: 0x0001936C File Offset: 0x0001756C
		public static DateTime MinutesFromNow(int minutes)
		{
			TimeSpan value = new TimeSpan(0, minutes, 0);
			return DateTime.Now.Add(value);
		}

		/// <summary>
		/// Secondses the ago.
		/// </summary>
		/// <param name="seconds">The seconds.</param>
		/// <returns></returns>
		// Token: 0x06000518 RID: 1304 RVA: 0x00019394 File Offset: 0x00017594
		public static DateTime SecondsAgo(int seconds)
		{
			TimeSpan value = new TimeSpan(0, 0, seconds);
			return DateTime.Now.Subtract(value);
		}

		/// <summary>
		/// Seconds from now.
		/// </summary>
		/// <param name="seconds">The seconds.</param>
		/// <returns></returns>
		// Token: 0x06000519 RID: 1305 RVA: 0x000193BC File Offset: 0x000175BC
		public static DateTime SecondsFromNow(int seconds)
		{
			TimeSpan value = new TimeSpan(0, 0, seconds);
			return DateTime.Now.Add(value);
		}

		/// <summary>
		/// Diffs the specified date one.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x0600051A RID: 1306 RVA: 0x000193E4 File Offset: 0x000175E4
		public static TimeSpan Diff(DateTime dateOne, DateTime dateTwo)
		{
			return dateOne.Subtract(dateTwo);
		}

		/// <summary>
		/// Diffs the days.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x0600051B RID: 1307 RVA: 0x000193FC File Offset: 0x000175FC
		public static double DiffDays(string dateOne, string dateTwo)
		{
			DateTime dateOne2;
			DateTime dateTwo2;
			if (DateTime.TryParse(dateOne, out dateOne2) && DateTime.TryParse(dateTwo, out dateTwo2))
			{
				return Dates.Diff(dateOne2, dateTwo2).TotalDays;
			}
			return 0.0;
		}

		/// <summary>
		/// Diffs the days.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x0600051C RID: 1308 RVA: 0x00019438 File Offset: 0x00017638
		public static double DiffDays(DateTime dateOne, DateTime dateTwo)
		{
			return Dates.Diff(dateOne, dateTwo).TotalDays;
		}

		/// <summary>
		/// Diffs the hours.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x0600051D RID: 1309 RVA: 0x00019454 File Offset: 0x00017654
		public static double DiffHours(string dateOne, string dateTwo)
		{
			DateTime dateOne2;
			DateTime dateTwo2;
			if (DateTime.TryParse(dateOne, out dateOne2) && DateTime.TryParse(dateTwo, out dateTwo2))
			{
				return Dates.Diff(dateOne2, dateTwo2).TotalHours;
			}
			return 0.0;
		}

		/// <summary>
		/// Diffs the hours.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x0600051E RID: 1310 RVA: 0x00019490 File Offset: 0x00017690
		public static double DiffHours(DateTime dateOne, DateTime dateTwo)
		{
			return Dates.Diff(dateOne, dateTwo).TotalHours;
		}

		/// <summary>
		/// Diffs the minutes.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x0600051F RID: 1311 RVA: 0x000194AC File Offset: 0x000176AC
		public static double DiffMinutes(string dateOne, string dateTwo)
		{
			DateTime dateOne2;
			DateTime dateTwo2;
			if (DateTime.TryParse(dateOne, out dateOne2) && DateTime.TryParse(dateTwo, out dateTwo2))
			{
				return Dates.Diff(dateOne2, dateTwo2).TotalMinutes;
			}
			return 0.0;
		}

		/// <summary>
		/// Diffs the minutes.
		/// </summary>
		/// <param name="dateOne">The date one.</param>
		/// <param name="dateTwo">The date two.</param>
		/// <returns></returns>
		// Token: 0x06000520 RID: 1312 RVA: 0x000194E8 File Offset: 0x000176E8
		public static double DiffMinutes(DateTime dateOne, DateTime dateTwo)
		{
			return Dates.Diff(dateOne, dateTwo).TotalMinutes;
		}

		/// <summary>
		/// Displays the difference in time between the two dates. Return example is "12 years 4 months 24 days 8 hours 33 minutes 5 seconds"
		/// </summary>
		/// <param name="startTime">The start time.</param>
		/// <param name="endTime">The end time.</param>
		/// <returns></returns>
		// Token: 0x06000521 RID: 1313 RVA: 0x00019504 File Offset: 0x00017704
		public static string ReadableDiff(DateTime startTime, DateTime endTime)
		{
			int num = endTime.Second - startTime.Second;
			int num2 = endTime.Minute - startTime.Minute;
			int num3 = endTime.Hour - startTime.Hour;
			int num4 = endTime.Day - startTime.Day;
			int num5 = endTime.Month - startTime.Month;
			int num6 = endTime.Year - startTime.Year;
			if (num < 0)
			{
				num2--;
				num += 60;
			}
			if (num2 < 0)
			{
				num3--;
				num2 += 60;
			}
			if (num3 < 0)
			{
				num4--;
				num3 += 24;
			}
			if (num4 < 0)
			{
				num5--;
				int num7 = (endTime.Month == 1) ? 12 : (endTime.Month - 1);
				int year = (num7 == 12) ? (endTime.Year - 1) : endTime.Year;
				num4 += DateTime.DaysInMonth(year, num7);
			}
			if (num5 < 0)
			{
				num6--;
				num5 += 12;
			}
			string text;
			if (num6 > 0)
			{
				text = Strings.Pluralize(num6, "year");
				if (num5 != 0)
				{
					text = text + ", " + Strings.Pluralize(num5, "month");
				}
				text += " ago";
			}
			else if (num5 > 0)
			{
				text = Strings.Pluralize(num5, "month");
				if (num4 != 0)
				{
					text = text + ", " + Strings.Pluralize(num4, "day");
				}
				text += " ago";
			}
			else if (num4 > 0)
			{
				text = Strings.Pluralize(num4, "day");
				if (num3 != 0)
				{
					text = text + ", " + Strings.Pluralize(num3, "hour");
				}
				text += " ago";
			}
			else if (num3 > 0)
			{
				text = Strings.Pluralize(num3, "hour");
				if (num2 != 0)
				{
					text = text + ", " + Strings.Pluralize(num2, "minute");
				}
				text += " ago";
			}
			else if (num2 > 0)
			{
				text = Strings.Pluralize(num2, "minute") + " ago";
			}
			else
			{
				text = Strings.Pluralize(num, "second") + " ago";
			}
			return text;
		}

		/// <summary>
		/// Counts the number of weekdays between two dates.
		/// </summary>
		/// <param name="startTime">The start time.</param>
		/// <param name="endTime">The end time.</param>
		/// <returns></returns>
		// Token: 0x06000522 RID: 1314 RVA: 0x00019720 File Offset: 0x00017920
		public static int CountWeekdays(DateTime startTime, DateTime endTime)
		{
			TimeSpan timeSpan = endTime - startTime;
			Console.WriteLine(timeSpan.Days);
			int num = 0;
			for (int i = 0; i < timeSpan.Days; i++)
			{
				DateTime dt = startTime.AddDays((double)i);
				if (Dates.IsWeekDay(dt))
				{
					num++;
				}
			}
			return num;
		}

		/// <summary>
		/// Counts the number of weekends between two dates.
		/// </summary>
		/// <param name="startTime">The start time.</param>
		/// <param name="endTime">The end time.</param>
		/// <returns></returns>
		// Token: 0x06000523 RID: 1315 RVA: 0x0001976C File Offset: 0x0001796C
		public static int CountWeekends(DateTime startTime, DateTime endTime)
		{
			TimeSpan timeSpan = endTime - startTime;
			Console.WriteLine(timeSpan.Days);
			int num = 0;
			for (int i = 0; i < timeSpan.Days; i++)
			{
				DateTime dt = startTime.AddDays((double)i);
				if (Dates.IsWeekEnd(dt))
				{
					num++;
				}
			}
			return num;
		}

		/// <summary>
		/// Verifies if the object is a date
		/// </summary>
		/// <param name="dt">The dt.</param>
		/// <returns>
		/// 	<c>true</c> if the specified dt is date; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000524 RID: 1316 RVA: 0x000197B8 File Offset: 0x000179B8
		public static bool IsDate(object dt)
		{
			DateTime dateTime;
			return DateTime.TryParse(dt.ToString(), out dateTime);
		}

		/// <summary>
		/// Checks to see if the date is a week day (Mon - Fri)
		/// </summary>
		/// <param name="dt">The dt.</param>
		/// <returns>
		/// 	<c>true</c> if [is week day] [the specified dt]; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000525 RID: 1317 RVA: 0x000197D2 File Offset: 0x000179D2
		public static bool IsWeekDay(DateTime dt)
		{
			return dt.DayOfWeek != DayOfWeek.Saturday && dt.DayOfWeek != DayOfWeek.Sunday;
		}

		/// <summary>
		/// Checks to see if the date is Saturday or Sunday
		/// </summary>
		/// <param name="dt">The dt.</param>
		/// <returns>
		/// 	<c>true</c> if [is week end] [the specified dt]; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000526 RID: 1318 RVA: 0x000197ED File Offset: 0x000179ED
		public static bool IsWeekEnd(DateTime dt)
		{
			return dt.DayOfWeek == DayOfWeek.Saturday || dt.DayOfWeek == DayOfWeek.Sunday;
		}

		/// <summary>
		/// Displays the difference in time between the two dates. Return example is "12 years 4 months 24 days 8 hours 33 minutes 5 seconds"
		/// </summary>
		/// <param name="startTime">The start time.</param>
		/// <param name="endTime">The end time.</param>
		/// <returns></returns>
		// Token: 0x06000527 RID: 1319 RVA: 0x00019808 File Offset: 0x00017A08
		public static string TimeDiff(DateTime startTime, DateTime endTime)
		{
			int num = endTime.Second - startTime.Second;
			int num2 = endTime.Minute - startTime.Minute;
			int num3 = endTime.Hour - startTime.Hour;
			int num4 = endTime.Day - startTime.Day;
			int num5 = endTime.Month - startTime.Month;
			int num6 = endTime.Year - startTime.Year;
			if (num < 0)
			{
				num2--;
				num += 60;
			}
			if (num2 < 0)
			{
				num3--;
				num2 += 60;
			}
			if (num3 < 0)
			{
				num4--;
				num3 += 24;
			}
			if (num4 < 0)
			{
				num5--;
				int num7 = (endTime.Month == 1) ? 12 : (endTime.Month - 1);
				int year = (num7 == 12) ? (endTime.Year - 1) : endTime.Year;
				num4 += DateTime.DaysInMonth(year, num7);
			}
			if (num5 < 0)
			{
				num6--;
				num5 += 12;
			}
			string text = Dates.FormatString("year", string.Empty, num6);
			string text2 = Dates.FormatString("month", text, num5);
			string text3 = Dates.FormatString("day", text2, num4);
			string text4 = Dates.FormatString("hour", text3, num3);
			string text5 = Dates.FormatString("minute", text4, num2);
			string text6 = Dates.FormatString("second", text5, num);
			return string.Concat(new string[]
			{
				text,
				text2,
				text3,
				text4,
				text5,
				text6
			});
		}

		/// <summary>
		/// Given a datetime object, returns the formatted month and day, i.e. "April 15th"
		/// </summary>
		/// <param name="date">The date to extract the string from</param>
		/// <returns></returns>
		// Token: 0x06000528 RID: 1320 RVA: 0x0001998B File Offset: 0x00017B8B
		public static string GetFormattedMonthAndDay(DateTime date)
		{
			return string.Format("{0:MMMM}", date) + " " + Dates.GetDateDayWithSuffix(date);
		}

		/// <summary>
		/// Given a datetime object, returns the formatted day, "15th"
		/// </summary>
		/// <param name="date">The date to extract the string from</param>
		/// <returns></returns>
		// Token: 0x06000529 RID: 1321 RVA: 0x000199B0 File Offset: 0x00017BB0
		public static string GetDateDayWithSuffix(DateTime date)
		{
			int day = date.Day;
			string arg = "th";
			if (day == 1 || day == 21 || day == 31)
			{
				arg = "st";
			}
			else if (day == 2 || day == 22)
			{
				arg = "nd";
			}
			else if (day == 3 || day == 23)
			{
				arg = "rd";
			}
			return day + arg;
		}

		/// <summary>
		/// Remove leading strings with zeros and adjust for singular/plural
		/// </summary>
		/// <param name="str">The STR.</param>
		/// <param name="previousStr">The previous STR.</param>
		/// <param name="t">The t.</param>
		/// <returns></returns>
		// Token: 0x0600052A RID: 1322 RVA: 0x00019A10 File Offset: 0x00017C10
		private static string FormatString(string str, string previousStr, int t)
		{
			if (t == 0 && previousStr.Length == 0)
			{
				return string.Empty;
			}
			string text = (t == 1) ? string.Empty : "s";
			return string.Concat(new object[]
			{
				t,
				" ",
				str,
				text,
				" "
			});
		}
	}
}
