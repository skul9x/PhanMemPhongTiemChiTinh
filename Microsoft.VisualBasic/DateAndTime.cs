using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The DateAndTime module contains the procedures and properties used in date and time operations. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000020 RID: 32
	[StandardModule]
	public sealed class DateAndTime
	{
		/// <summary>
		///               Returns or sets a Date value containing the current date according to your system.
		///           </summary>
		/// <returns>
		///               Returns or sets a Date value containing the current date according to your system.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00005E28 File Offset: 0x00004E28
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00005E3C File Offset: 0x00004E3C
		public static DateTime Today
		{
			get
			{
				return DateTime.Today;
			}
			[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
			set
			{
				Utils.SetDate(value);
			}
		}

		/// <summary>
		///               Returns a Date value containing the current date and time according to your system.
		///           </summary>
		/// <returns>
		///               Returns a Date value containing the current date and time according to your system.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00005E44 File Offset: 0x00004E44
		public static DateTime Now
		{
			get
			{
				return DateTime.Now;
			}
		}

		/// <summary>
		///               Returns or sets a Date value containing the current time of day according to your system.
		///           </summary>
		/// <returns>
		///               Returns or sets a Date value containing the current time of day according to your system.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00005E58 File Offset: 0x00004E58
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00005E90 File Offset: 0x00004E90
		public static DateTime TimeOfDay
		{
			get
			{
				DateTime now = DateTime.Now;
				long ticks = now.TimeOfDay.Ticks;
				now = new DateTime(checked(ticks - ticks % 10000000L));
				return now;
			}
			[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
			set
			{
				Utils.SetTime(value);
			}
		}

		/// <summary>
		///               Returns or sets a String value representing the current time of day according to your system.
		///           </summary>
		/// <returns>
		///               Returns or sets a String value representing the current time of day according to your system.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005E98 File Offset: 0x00004E98
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00005ED8 File Offset: 0x00004ED8
		public static string TimeString
		{
			get
			{
				DateTime dateTime = new DateTime(DateTime.Now.TimeOfDay.Ticks);
				DateTime dateTime2 = dateTime;
				return dateTime2.ToString("HH:mm:ss", Utils.GetInvariantCultureInfo());
			}
			[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
			set
			{
				DateTime time;
				try
				{
					time = DateType.FromString(value, Utils.GetInvariantCultureInfo());
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(value, 32),
						"Date"
					})), 5);
				}
				Utils.SetTime(time);
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005F6C File Offset: 0x00004F6C
		private static bool IsDBCSCulture()
		{
			return Marshal.SystemMaxDBCSCharSize != 1;
		}

		/// <summary>
		///               Returns or sets a String value representing the current date according to your system.
		///           </summary>
		/// <returns>
		///               Returns or sets a String value representing the current date according to your system.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005F84 File Offset: 0x00004F84
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00005FC8 File Offset: 0x00004FC8
		public static string DateString
		{
			get
			{
				if (DateAndTime.IsDBCSCulture())
				{
					return DateTime.Today.ToString("yyyy\\-MM\\-dd", Utils.GetInvariantCultureInfo());
				}
				return DateTime.Today.ToString("MM\\-dd\\-yyyy", Utils.GetInvariantCultureInfo());
			}
			[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
			set
			{
				DateTime date;
				try
				{
					string s = Utils.ToHalfwidthNumbers(value, Utils.GetCultureInfo());
					if (DateAndTime.IsDBCSCulture())
					{
						date = DateTime.ParseExact(s, DateAndTime.AcceptedDateFormatsDBCS, Utils.GetInvariantCultureInfo(), DateTimeStyles.AllowWhiteSpaces);
					}
					else
					{
						date = DateTime.ParseExact(s, DateAndTime.AcceptedDateFormatsSBCS, Utils.GetInvariantCultureInfo(), DateTimeStyles.AllowWhiteSpaces);
					}
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(value, 32),
						"Date"
					})), 5);
				}
				Utils.SetDate(date);
			}
		}

		/// <summary>
		///               Returns a Double value representing the number of seconds elapsed since midnight.
		///           </summary>
		/// <returns>
		///               Returns a Double value representing the number of seconds elapsed since midnight.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000608C File Offset: 0x0000508C
		public static double Timer
		{
			get
			{
				return (double)(DateTime.Now.Ticks % 864000000000L) / 10000000.0;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000060BC File Offset: 0x000050BC
		private static Calendar CurrentCalendar
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture.Calendar;
			}
		}

		/// <summary>
		///               Returns a Date value containing a date and time value to which a specified time interval has been added.
		///           </summary>
		/// <returns>
		///               Returns a Date value containing a date and time value to which a specified time interval has been added.
		///           </returns>
		/// <param name="Interval">
		///               Required. DateInterval enumeration value or String expression representing the time interval you want to add.
		///           </param>
		/// <param name="Number">
		///               Required. Double. Floating-point expression representing the number of intervals you want to add. <paramref name="Number" /> can be positive (to get date/time values in the future) or negative (to get date/time values in the past). It can contain a fractional part when <paramref name="Interval" /> specifies hours, minutes, or seconds. For other values of <paramref name="Interval" />, any fractional part of <paramref name="Number" /> is ignored.
		///           </param>
		/// <param name="DateValue">
		///               Required. Date. An expression representing the date and time to which the interval is to be added. <paramref name="DateValue" /> itself is not changed in the calling program.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000109 RID: 265 RVA: 0x000060D8 File Offset: 0x000050D8
		public static DateTime DateAdd(DateInterval Interval, double Number, DateTime DateValue)
		{
			int num = checked((int)Math.Round(Conversion.Fix(Number)));
			switch (Interval)
			{
			case DateInterval.Year:
				return DateAndTime.CurrentCalendar.AddYears(DateValue, num);
			case DateInterval.Quarter:
				return DateValue.AddMonths(checked(num * 3));
			case DateInterval.Month:
				return DateAndTime.CurrentCalendar.AddMonths(DateValue, num);
			case DateInterval.DayOfYear:
			case DateInterval.Day:
			case DateInterval.Weekday:
				return DateValue.AddDays((double)num);
			case DateInterval.WeekOfYear:
				return DateValue.AddDays((double)num * 7.0);
			case DateInterval.Hour:
				return DateValue.AddHours((double)num);
			case DateInterval.Minute:
				return DateValue.AddMinutes((double)num);
			case DateInterval.Second:
				return DateValue.AddSeconds((double)num);
			default:
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Interval"
				}));
			}
		}

		/// <summary>
		///               Returns a Long value specifying the number of time intervals between two Date values.
		///           </summary>
		/// <returns>
		///               Returns a Long value specifying the number of time intervals between two Date values.
		///           </returns>
		/// <param name="Interval">
		///               Required. DateInterval enumeration value or String expression representing the time interval you want to use as the unit of difference between <paramref name="Date1" /> and <paramref name="Date2" />.
		///           </param>
		/// <param name="Date1">
		///               Required. Date. The first date/time value you want to use in the calculation. 
		///           </param>
		/// <param name="Date2">
		///               Required. Date. The second date/time value you want to use in the calculation.
		///           </param>
		/// <param name="DayOfWeek">
		///               Optional. A value chosen from the FirstDayOfWeek enumeration that specifies the first day of the week. If not specified, FirstDayOfWeek.Sunday is used.
		///           </param>
		/// <param name="WeekOfYear">
		///               Optional. A value chosen from the FirstWeekOfYear enumeration that specifies the first week of the year. If not specified, FirstWeekOfYear.Jan1 is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600010A RID: 266 RVA: 0x000061A4 File Offset: 0x000051A4
		public static long DateDiff(DateInterval Interval, DateTime Date1, DateTime Date2, FirstDayOfWeek DayOfWeek = FirstDayOfWeek.Sunday, FirstWeekOfYear WeekOfYear = FirstWeekOfYear.Jan1)
		{
			TimeSpan timeSpan = Date2.Subtract(Date1);
			checked
			{
				switch (Interval)
				{
				case DateInterval.Year:
				{
					Calendar currentCalendar = DateAndTime.CurrentCalendar;
					return unchecked((long)(checked(currentCalendar.GetYear(Date2) - currentCalendar.GetYear(Date1))));
				}
				case DateInterval.Quarter:
				{
					Calendar currentCalendar = DateAndTime.CurrentCalendar;
					return unchecked((long)(checked((currentCalendar.GetYear(Date2) - currentCalendar.GetYear(Date1)) * 4 + (currentCalendar.GetMonth(Date2) - 1) / 3 - (currentCalendar.GetMonth(Date1) - 1) / 3)));
				}
				case DateInterval.Month:
				{
					Calendar currentCalendar = DateAndTime.CurrentCalendar;
					return unchecked((long)(checked((currentCalendar.GetYear(Date2) - currentCalendar.GetYear(Date1)) * 12 + currentCalendar.GetMonth(Date2) - currentCalendar.GetMonth(Date1))));
				}
				case DateInterval.DayOfYear:
				case DateInterval.Day:
					return (long)Math.Round(Conversion.Fix(timeSpan.TotalDays));
				case DateInterval.WeekOfYear:
					Date1 = Date1.AddDays((double)(0 - DateAndTime.GetDayOfWeek(Date1, DayOfWeek)));
					Date2 = Date2.AddDays((double)(0 - DateAndTime.GetDayOfWeek(Date2, DayOfWeek)));
					return (long)Math.Round(Conversion.Fix(Date2.Subtract(Date1).TotalDays)) / 7L;
				case DateInterval.Weekday:
					return (long)Math.Round(Conversion.Fix(timeSpan.TotalDays)) / 7L;
				case DateInterval.Hour:
					return (long)Math.Round(Conversion.Fix(timeSpan.TotalHours));
				case DateInterval.Minute:
					return (long)Math.Round(Conversion.Fix(timeSpan.TotalMinutes));
				case DateInterval.Second:
					return (long)Math.Round(Conversion.Fix(timeSpan.TotalSeconds));
				default:
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Interval"
					}));
				}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006328 File Offset: 0x00005328
		private static int GetDayOfWeek(DateTime dt, FirstDayOfWeek weekdayFirst)
		{
			if (weekdayFirst < FirstDayOfWeek.System || weekdayFirst > FirstDayOfWeek.Saturday)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
			checked
			{
				if (weekdayFirst == FirstDayOfWeek.System)
				{
					weekdayFirst = (FirstDayOfWeek)(Utils.GetDateTimeFormatInfo().FirstDayOfWeek + 1);
				}
				return (dt.DayOfWeek - (DayOfWeek)weekdayFirst + 8) % 7 + 1;
			}
		}

		/// <summary>
		///               Returns an Integer value containing the specified component of a given Date value.
		///           </summary>
		/// <returns>
		///               Returns an Integer value containing the specified component of a given Date value.
		///           </returns>
		/// <param name="Interval">
		///               Required. DateInterval enumeration value or String expression representing the part of the date/time value you want to return.
		///           </param>
		/// <param name="DateValue">
		///               Required. Date value that you want to evaluate.
		///           </param>
		/// <param name="FirstDayOfWeekValue">
		///               Optional. A value chosen from the FirstDayOfWeek enumeration that specifies the first day of the week. If not specified, FirstDayOfWeek.Sunday is used.
		///           </param>
		/// <param name="FirstWeekOfYearValue">
		///               Optional. A value chosen from the FirstWeekOfYear enumeration that specifies the first week of the year. If not specified, FirstWeekOfYear.Jan1 is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600010C RID: 268 RVA: 0x00006368 File Offset: 0x00005368
		public static int DatePart(DateInterval Interval, DateTime DateValue, FirstDayOfWeek FirstDayOfWeekValue = FirstDayOfWeek.Sunday, FirstWeekOfYear FirstWeekOfYearValue = FirstWeekOfYear.Jan1)
		{
			checked
			{
				switch (Interval)
				{
				case DateInterval.Year:
					return DateAndTime.CurrentCalendar.GetYear(DateValue);
				case DateInterval.Quarter:
					return (DateValue.Month - 1) / 3 + 1;
				case DateInterval.Month:
					return DateAndTime.CurrentCalendar.GetMonth(DateValue);
				case DateInterval.DayOfYear:
					return DateAndTime.CurrentCalendar.GetDayOfYear(DateValue);
				case DateInterval.Day:
					return DateAndTime.CurrentCalendar.GetDayOfMonth(DateValue);
				case DateInterval.WeekOfYear:
				{
					DayOfWeek firstDayOfWeek;
					if (FirstDayOfWeekValue == FirstDayOfWeek.System)
					{
						firstDayOfWeek = Utils.GetCultureInfo().DateTimeFormat.FirstDayOfWeek;
					}
					else
					{
						firstDayOfWeek = (DayOfWeek)(FirstDayOfWeekValue - 1);
					}
					CalendarWeekRule rule;
					switch (FirstWeekOfYearValue)
					{
					case FirstWeekOfYear.System:
						rule = Utils.GetCultureInfo().DateTimeFormat.CalendarWeekRule;
						break;
					case FirstWeekOfYear.Jan1:
						rule = CalendarWeekRule.FirstDay;
						break;
					case FirstWeekOfYear.FirstFourDays:
						rule = CalendarWeekRule.FirstFourDayWeek;
						break;
					case FirstWeekOfYear.FirstFullWeek:
						rule = CalendarWeekRule.FirstFullWeek;
						break;
					}
					return DateAndTime.CurrentCalendar.GetWeekOfYear(DateValue, rule, firstDayOfWeek);
				}
				case DateInterval.Weekday:
					return DateAndTime.Weekday(DateValue, FirstDayOfWeekValue);
				case DateInterval.Hour:
					return DateAndTime.CurrentCalendar.GetHour(DateValue);
				case DateInterval.Minute:
					return DateAndTime.CurrentCalendar.GetMinute(DateValue);
				case DateInterval.Second:
					return DateAndTime.CurrentCalendar.GetSecond(DateValue);
				default:
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Interval"
					}));
				}
			}
		}

		/// <summary>
		///               Returns a Date value containing a date and time value to which a specified time interval has been added.
		///           </summary>
		/// <returns>
		///               Returns a Date value containing a date and time value to which a specified time interval has been added.
		///           </returns>
		/// <param name="Interval">
		///               Required. DateInterval enumeration value or String expression representing the time interval you want to add.
		///           </param>
		/// <param name="Number">
		///               Required. Double. Floating-point expression representing the number of intervals you want to add. <paramref name="Number" /> can be positive (to get date/time values in the future) or negative (to get date/time values in the past). It can contain a fractional part when <paramref name="Interval" /> specifies hours, minutes, or seconds. For other values of <paramref name="Interval" />, any fractional part of <paramref name="Number" /> is ignored.
		///           </param>
		/// <param name="DateValue">
		///               Required. Date. An expression representing the date and time to which the interval is to be added. <paramref name="DateValue" /> itself is not changed in the calling program.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600010D RID: 269 RVA: 0x00006490 File Offset: 0x00005490
		public static DateTime DateAdd(string Interval, double Number, object DateValue)
		{
			DateTime dateValue;
			try
			{
				dateValue = Conversions.ToDate(DateValue);
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw new InvalidCastException(Utils.GetResourceString("Argument_InvalidDateValue1", new string[]
				{
					"DateValue"
				}));
			}
			return DateAndTime.DateAdd(DateAndTime.DateIntervalFromString(Interval), Number, dateValue);
		}

		/// <summary>
		///               Returns a Long value specifying the number of time intervals between two Date values.
		///           </summary>
		/// <returns>
		///               Returns a Long value specifying the number of time intervals between two Date values.
		///           </returns>
		/// <param name="Interval">
		///               Required. DateInterval enumeration value or String expression representing the time interval you want to use as the unit of difference between <paramref name="Date1" /> and <paramref name="Date2" />.
		///           </param>
		/// <param name="Date1">
		///               Required. Date. The first date/time value you want to use in the calculation. 
		///           </param>
		/// <param name="Date2">
		///               Required. Date. The second date/time value you want to use in the calculation.
		///           </param>
		/// <param name="DayOfWeek">
		///               Optional. A value chosen from the FirstDayOfWeek enumeration that specifies the first day of the week. If not specified, FirstDayOfWeek.Sunday is used.
		///           </param>
		/// <param name="WeekOfYear">
		///               Optional. A value chosen from the FirstWeekOfYear enumeration that specifies the first week of the year. If not specified, FirstWeekOfYear.Jan1 is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600010E RID: 270 RVA: 0x00006518 File Offset: 0x00005518
		public static long DateDiff(string Interval, object Date1, object Date2, FirstDayOfWeek DayOfWeek = FirstDayOfWeek.Sunday, FirstWeekOfYear WeekOfYear = FirstWeekOfYear.Jan1)
		{
			DateTime date;
			try
			{
				date = Conversions.ToDate(Date1);
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw new InvalidCastException(Utils.GetResourceString("Argument_InvalidDateValue1", new string[]
				{
					"Date1"
				}));
			}
			DateTime date2;
			try
			{
				date2 = Conversions.ToDate(Date2);
			}
			catch (StackOverflowException ex4)
			{
				throw ex4;
			}
			catch (OutOfMemoryException ex5)
			{
				throw ex5;
			}
			catch (ThreadAbortException ex6)
			{
				throw ex6;
			}
			catch (Exception)
			{
				throw new InvalidCastException(Utils.GetResourceString("Argument_InvalidDateValue1", new string[]
				{
					"Date2"
				}));
			}
			return DateAndTime.DateDiff(DateAndTime.DateIntervalFromString(Interval), date, date2, DayOfWeek, WeekOfYear);
		}

		/// <summary>
		///               Returns an Integer value containing the specified component of a given Date value.
		///           </summary>
		/// <returns>
		///               Returns an Integer value containing the specified component of a given Date value.
		///           </returns>
		/// <param name="Interval">
		///               Required. DateInterval enumeration value or String expression representing the part of the date/time value you want to return.
		///           </param>
		/// <param name="DateValue">
		///               Required. Date value that you want to evaluate.
		///           </param>
		/// <param name="DayOfWeek">
		///               Optional. A value chosen from the FirstDayOfWeek enumeration that specifies the first day of the week. If not specified, FirstDayOfWeek.Sunday is used.
		///           </param>
		/// <param name="WeekOfYear">
		///               Optional. A value chosen from the FirstWeekOfYear enumeration that specifies the first week of the year. If not specified, FirstWeekOfYear.Jan1 is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600010F RID: 271 RVA: 0x00006610 File Offset: 0x00005610
		public static int DatePart(string Interval, object DateValue, FirstDayOfWeek DayOfWeek = FirstDayOfWeek.Sunday, FirstWeekOfYear WeekOfYear = FirstWeekOfYear.Jan1)
		{
			DateTime dateValue;
			try
			{
				dateValue = Conversions.ToDate(DateValue);
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw new InvalidCastException(Utils.GetResourceString("Argument_InvalidDateValue1", new string[]
				{
					"DateValue"
				}));
			}
			return DateAndTime.DatePart(DateAndTime.DateIntervalFromString(Interval), dateValue, DayOfWeek, WeekOfYear);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006698 File Offset: 0x00005698
		private static DateInterval DateIntervalFromString(string Interval)
		{
			if (Interval != null)
			{
				Interval = Interval.ToUpperInvariant();
			}
			string left = Interval;
			if (Operators.CompareString(left, "YYYY", false) == 0)
			{
				return DateInterval.Year;
			}
			if (Operators.CompareString(left, "Y", false) == 0)
			{
				return DateInterval.DayOfYear;
			}
			if (Operators.CompareString(left, "M", false) == 0)
			{
				return DateInterval.Month;
			}
			if (Operators.CompareString(left, "D", false) == 0)
			{
				return DateInterval.Day;
			}
			if (Operators.CompareString(left, "H", false) == 0)
			{
				return DateInterval.Hour;
			}
			if (Operators.CompareString(left, "N", false) == 0)
			{
				return DateInterval.Minute;
			}
			if (Operators.CompareString(left, "S", false) == 0)
			{
				return DateInterval.Second;
			}
			if (Operators.CompareString(left, "WW", false) == 0)
			{
				return DateInterval.WeekOfYear;
			}
			if (Operators.CompareString(left, "W", false) == 0)
			{
				return DateInterval.Weekday;
			}
			if (Operators.CompareString(left, "Q", false) == 0)
			{
				return DateInterval.Quarter;
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
			{
				"Interval"
			}));
		}

		/// <summary>
		///               Returns a Date value representing a specified year, month, and day, with the time information set to midnight (00:00:00).
		///           </summary>
		/// <returns>
		///               Returns a Date value representing a specified year, month, and day, with the time information set to midnight (00:00:00).
		///           </returns>
		/// <param name="Year">
		///               Required. Integer expression from 1 through 9999. However, values below this range are also accepted. If <paramref name="Year" /> is 0 through 99, it is interpreted as being between 1930 and 2029, as explained in the "Remarks" section below. If <paramref name="Year" /> is less than 1, it is subtracted from the current year.
		///           </param>
		/// <param name="Month">
		///               Required. Integer expression from 1 through 12. However, values outside this range are also accepted. The value of <paramref name="Month" /> is offset by 1 and applied to January of the calculated year. In other words, (<paramref name="Month" /> - 1) is added to January. The year is recalculated if necessary. The following results illustrate this effect:
		///
		///               If <paramref name="Month" /> is 1, the result is January of the calculated year.
		///
		///               If <paramref name="Month" /> is 0, the result is December of the previous year.
		///
		///               If <paramref name="Month" /> is -1, the result is November of the previous year.
		///
		///               If <paramref name="Month" /> is 13, the result is January of the following year.
		///           </param>
		/// <param name="Day">
		///               Required. Integer expression from 1 through 31. However, values outside this range are also accepted. The value of <paramref name="Day" /> is offset by 1 and applied to the first day of the calculated month. In other words, (<paramref name="Day" /> - 1) is added to the first of the month. The month and year are recalculated if necessary. The following results illustrate this effect:
		///
		///               If <paramref name="Day" /> is 1, the result is the first day of the calculated month.
		///
		///               If <paramref name="Day" /> is 0, the result is the last day of the previous month.
		///
		///               If <paramref name="Day" /> is -1, the result is the penultimate day of the previous month.
		///
		///               If <paramref name="Day" /> is past the end of the current month, the result is the appropriate day of the following month. For example, if <paramref name="Month" /> is 4 and <paramref name="Day" /> is 31, the result is May 1.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000111 RID: 273 RVA: 0x0000677C File Offset: 0x0000577C
		public static DateTime DateSerial(int Year, int Month, int Day)
		{
			Calendar currentCalendar = DateAndTime.CurrentCalendar;
			checked
			{
				if (Year < 0)
				{
					Year = currentCalendar.GetYear(DateTime.Today) + Year;
				}
				else if (Year < 100)
				{
					Year = currentCalendar.ToFourDigitYear(Year);
				}
				if (currentCalendar is GregorianCalendar && Month >= 1 && Month <= 12 && Day >= 1 && Day <= 28)
				{
					DateTime result = new DateTime(Year, Month, Day);
					return result;
				}
				DateTime dateTime;
				try
				{
					dateTime = currentCalendar.ToDateTime(Year, 1, 1, 0, 0, 0, 0);
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Year"
					})), 5);
				}
				try
				{
					dateTime = currentCalendar.AddMonths(dateTime, Month - 1);
				}
				catch (StackOverflowException ex4)
				{
					throw ex4;
				}
				catch (OutOfMemoryException ex5)
				{
					throw ex5;
				}
				catch (ThreadAbortException ex6)
				{
					throw ex6;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Month"
					})), 5);
				}
				try
				{
					dateTime = currentCalendar.AddDays(dateTime, Day - 1);
				}
				catch (StackOverflowException ex7)
				{
					throw ex7;
				}
				catch (OutOfMemoryException ex8)
				{
					throw ex8;
				}
				catch (ThreadAbortException ex9)
				{
					throw ex9;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Day"
					})), 5);
				}
				return dateTime;
			}
		}

		/// <summary>
		///               Returns a Date value representing a specified hour, minute, and second, with the date information set relative to January 1 of the year 1.
		///           </summary>
		/// <returns>
		///               Returns a Date value representing a specified hour, minute, and second, with the date information set relative to January 1 of the year 1.
		///           </returns>
		/// <param name="Hour">
		///               Required. Integer expression from 0 through 23. However, values outside this range are also accepted.
		///           </param>
		/// <param name="Minute">
		///               Required. Integer expression from 0 through 59. However, values outside this range are also accepted. The value of <paramref name="Minute" /> is added to the calculated hour, so a negative value specifies minutes before that hour.
		///           </param>
		/// <param name="Second">
		///               Required. Integer expression from 0 through 59. However, values outside this range are also accepted. The value of <paramref name="Second" /> is added to the calculated minute, so a negative value specifies seconds before that minute.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000112 RID: 274 RVA: 0x00006944 File Offset: 0x00005944
		public static DateTime TimeSerial(int Hour, int Minute, int Second)
		{
			checked
			{
				int num = Hour * 60 * 60 + Minute * 60 + Second;
				if (num < 0)
				{
					num += 86400;
				}
				DateTime result = new DateTime(unchecked((long)num) * 10000000L);
				return result;
			}
		}

		/// <summary>
		///               Returns a Date value containing the date information represented by a string, with the time information set to midnight (00:00:00).
		///           </summary>
		/// <returns>
		///               Returns a Date value containing the date information represented by a string, with the time information set to midnight (00:00:00).
		///           </returns>
		/// <param name="StringDate">
		///               Required. String expression representing a date/time value from 00:00:00 on January 1 of the year 1 through 23:59:59 on December 31, 9999.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000113 RID: 275 RVA: 0x00006980 File Offset: 0x00005980
		public static DateTime DateValue(string StringDate)
		{
			return Conversions.ToDate(StringDate).Date;
		}

		/// <summary>
		///               Returns a Date value containing the time information represented by a string, with the date information set to January 1 of the year 1.
		///           </summary>
		/// <returns>
		///               Returns a Date value containing the time information represented by a string, with the date information set to January 1 of the year 1.
		///           </returns>
		/// <param name="StringTime">
		///               Required. String expression representing a date/time value from 00:00:00 on January 1 of the year 1 through 23:59:59 on December 31, 9999.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000114 RID: 276 RVA: 0x0000699C File Offset: 0x0000599C
		public static DateTime TimeValue(string StringTime)
		{
			DateTime result = new DateTime(Conversions.ToDate(StringTime).Ticks % 864000000000L);
			return result;
		}

		/// <summary>
		///               Returns an Integer value from 1 through 9999 representing the year.
		///           </summary>
		/// <returns>
		///               Returns an Integer value from 1 through 9999 representing the year.
		///           </returns>
		/// <param name="DateValue">
		///               Required. Date value from which you want to extract the year.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000115 RID: 277 RVA: 0x000069CC File Offset: 0x000059CC
		public static int Year(DateTime DateValue)
		{
			return DateAndTime.CurrentCalendar.GetYear(DateValue);
		}

		/// <summary>
		///               Returns an Integer value from 1 through 12 representing the month of the year.
		///           </summary>
		/// <returns>
		///               Returns an Integer value from 1 through 12 representing the month of the year.
		///           </returns>
		/// <param name="DateValue">
		///               Required. Date value from which you want to extract the month.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000116 RID: 278 RVA: 0x000069E4 File Offset: 0x000059E4
		public static int Month(DateTime DateValue)
		{
			return DateAndTime.CurrentCalendar.GetMonth(DateValue);
		}

		/// <summary>
		///               Returns an Integer value from 1 through 31 representing the day of the month.
		///           </summary>
		/// <returns>
		///               Returns an Integer value from 1 through 31 representing the day of the month.
		///           </returns>
		/// <param name="DateValue">
		///               Required. Date value from which you want to extract the day.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000117 RID: 279 RVA: 0x000069FC File Offset: 0x000059FC
		public static int Day(DateTime DateValue)
		{
			return DateAndTime.CurrentCalendar.GetDayOfMonth(DateValue);
		}

		/// <summary>
		///               Returns an Integer value from 0 through 23 representing the hour of the day.
		///           </summary>
		/// <returns>
		///               Returns an Integer value from 0 through 23 representing the hour of the day.
		///           </returns>
		/// <param name="TimeValue">
		///               Required. Date value from which you want to extract the hour.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000118 RID: 280 RVA: 0x00006A14 File Offset: 0x00005A14
		public static int Hour(DateTime TimeValue)
		{
			return DateAndTime.CurrentCalendar.GetHour(TimeValue);
		}

		/// <summary>
		///               Returns an Integer value from 0 through 59 representing the minute of the hour.
		///           </summary>
		/// <returns>
		///               Returns an Integer value from 0 through 59 representing the minute of the hour.
		///           </returns>
		/// <param name="TimeValue">
		///               Required. Date value from which you want to extract the minute.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000119 RID: 281 RVA: 0x00006A2C File Offset: 0x00005A2C
		public static int Minute(DateTime TimeValue)
		{
			return DateAndTime.CurrentCalendar.GetMinute(TimeValue);
		}

		/// <summary>
		///               Returns an Integer value from 0 through 59 representing the second of the minute.
		///           </summary>
		/// <returns>
		///               Returns an Integer value from 0 through 59 representing the second of the minute.
		///           </returns>
		/// <param name="TimeValue">
		///               Required. Date value from which you want to extract the second.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600011A RID: 282 RVA: 0x00006A44 File Offset: 0x00005A44
		public static int Second(DateTime TimeValue)
		{
			return DateAndTime.CurrentCalendar.GetSecond(TimeValue);
		}

		/// <summary>
		///               Returns an Integer value containing a number representing the day of the week.
		///           </summary>
		/// <returns>
		///               Returns an Integer value containing a number representing the day of the week.
		///           </returns>
		/// <param name="DateValue">
		///               Required. Date value for which you want to determine the day of the week.
		///           </param>
		/// <param name="DayOfWeek">
		///               Optional. A value chosen from the FirstDayOfWeek enumeration that specifies the first day of the week. If not specified, FirstDayOfWeek.Sunday is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600011B RID: 283 RVA: 0x00006A5C File Offset: 0x00005A5C
		public static int Weekday(DateTime DateValue, FirstDayOfWeek DayOfWeek = FirstDayOfWeek.Sunday)
		{
			checked
			{
				if (DayOfWeek == FirstDayOfWeek.System)
				{
					DayOfWeek = (FirstDayOfWeek)(DateTimeFormatInfo.CurrentInfo.FirstDayOfWeek + 1);
				}
				else if (DayOfWeek < FirstDayOfWeek.Sunday || DayOfWeek > FirstDayOfWeek.Saturday)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"DayOfWeek"
					}));
				}
				int num = (int)(DateAndTime.CurrentCalendar.GetDayOfWeek(DateValue) + 1);
				return (num - (int)DayOfWeek + 7) % 7 + 1;
			}
		}

		/// <summary>
		///               Returns a String value containing the name of the specified month.
		///           </summary>
		/// <returns>
		///               Returns a String value containing the name of the specified month.
		///           </returns>
		/// <param name="Month">
		///               Required. Integer. The numeric designation of the month, from 1 through 13; 1 indicates January and 12 indicates December. You can use the value 13 with a 13-month calendar. If your system is using a 12-month calendar and <paramref name="Month" /> is 13, MonthName returns an empty string.
		///           </param>
		/// <param name="Abbreviate">
		///               Optional. Boolean value that indicates if the month name is to be abbreviated. If omitted, the default is False, which means the month name is not abbreviated.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600011C RID: 284 RVA: 0x00006ABC File Offset: 0x00005ABC
		public static string MonthName(int Month, bool Abbreviate = false)
		{
			if (Month < 1 || Month > 13)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Month"
				}));
			}
			string text;
			if (Abbreviate)
			{
				text = Utils.GetDateTimeFormatInfo().GetAbbreviatedMonthName(Month);
			}
			else
			{
				text = Utils.GetDateTimeFormatInfo().GetMonthName(Month);
			}
			if (text.Length == 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Month"
				}));
			}
			return text;
		}

		/// <summary>
		///               Returns a String value containing the name of the specified weekday.
		///           </summary>
		/// <returns>
		///               Returns a String value containing the name of the specified weekday.
		///           </returns>
		/// <param name="Weekday">
		///               Required. Integer. The numeric designation for the weekday, from 1 through 7; 1 indicates the first day of the week and 7 indicates the last day of the week. The identities of the first and last days depend on the setting of <paramref name="FirstDayOfWeekValue" />.
		///           </param>
		/// <param name="Abbreviate">
		///               Optional. Boolean value that indicates if the weekday name is to be abbreviated. If omitted, the default is False, which means the weekday name is not abbreviated.
		///           </param>
		/// <param name="FirstDayOfWeekValue">
		///               Optional. A value chosen from the FirstDayOfWeek enumeration that specifies the first day of the week. If not specified, FirstDayOfWeek.System is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600011D RID: 285 RVA: 0x00006B3C File Offset: 0x00005B3C
		public static string WeekdayName(int Weekday, bool Abbreviate = false, FirstDayOfWeek FirstDayOfWeekValue = FirstDayOfWeek.System)
		{
			if (Weekday < 1 || Weekday > 7)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Weekday"
				}));
			}
			if (FirstDayOfWeekValue < FirstDayOfWeek.System || FirstDayOfWeekValue > FirstDayOfWeek.Saturday)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"FirstDayOfWeekValue"
				}));
			}
			DateTimeFormatInfo dateTimeFormatInfo = (DateTimeFormatInfo)Utils.GetCultureInfo().GetFormat(typeof(DateTimeFormatInfo));
			checked
			{
				if (FirstDayOfWeekValue == FirstDayOfWeek.System)
				{
					FirstDayOfWeekValue = (FirstDayOfWeek)(dateTimeFormatInfo.FirstDayOfWeek + 1);
				}
				string text;
				try
				{
					if (Abbreviate)
					{
						text = dateTimeFormatInfo.GetAbbreviatedDayName((DayOfWeek)((Weekday + FirstDayOfWeekValue - 2) % FirstDayOfWeek.Saturday));
					}
					else
					{
						text = dateTimeFormatInfo.GetDayName((DayOfWeek)((Weekday + FirstDayOfWeekValue - 2) % FirstDayOfWeek.Saturday));
					}
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Weekday"
					}));
				}
				if (text.Length == 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Weekday"
					}));
				}
				return text;
			}
		}

		// Token: 0x040000F0 RID: 240
		private static string[] AcceptedDateFormatsDBCS = new string[]
		{
			"yyyy-M-d",
			"y-M-d",
			"yyyy/M/d",
			"y/M/d"
		};

		// Token: 0x040000F1 RID: 241
		private static string[] AcceptedDateFormatsSBCS = new string[]
		{
			"M-d-yyyy",
			"M-d-y",
			"M/d/yyyy",
			"M/d/y"
		};
	}
}
