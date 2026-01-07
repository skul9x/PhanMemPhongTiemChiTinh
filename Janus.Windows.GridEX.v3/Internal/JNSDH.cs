using System;
using System.Collections;
using System.Globalization;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020001B5 RID: 437
	internal class JNSDH : IComparer
	{
		// Token: 0x06001C44 RID: 7236 RVA: 0x000A92FF File Offset: 0x000A74FF
		internal JNSDH(GridEX grid)
		{
			this.a = grid;
			this.a = DateTime.Today;
			this.a(null);
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000A9320 File Offset: 0x000A7520
		internal DateTime a()
		{
			return this.a;
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x000A9328 File Offset: 0x000A7528
		internal void a(DateTime A_1)
		{
			this.a = A_1;
			this.a(null);
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x000A9338 File Offset: 0x000A7538
		private string a(int A_1)
		{
			GridEXBuiltInText textID;
			switch (A_1)
			{
			case 1:
				textID = GridEXBuiltInText.OutlookDateOlder;
				goto IL_AF;
			case 2:
				textID = GridEXBuiltInText.OutlookDateLastMonth;
				goto IL_AF;
			case 3:
				textID = GridEXBuiltInText.OutlookDateEarlierThisMonth;
				goto IL_AF;
			case 4:
				textID = GridEXBuiltInText.OutlookDateThreeWeeksAgo;
				goto IL_AF;
			case 5:
				textID = GridEXBuiltInText.OutlookDateTwoWeeksAgo;
				goto IL_AF;
			case 6:
				textID = GridEXBuiltInText.OutlookDateLastWeek;
				goto IL_AF;
			case 7:
				textID = GridEXBuiltInText.OutlookDateYesterday;
				goto IL_AF;
			case 8:
				textID = GridEXBuiltInText.OutlookDateToday;
				goto IL_AF;
			case 16:
				textID = GridEXBuiltInText.OutlookDateTomorrow;
				goto IL_AF;
			case 17:
				textID = GridEXBuiltInText.OutlookDateNextWeek;
				goto IL_AF;
			case 18:
				textID = GridEXBuiltInText.OutlookDateTwoWeeksAway;
				goto IL_AF;
			case 19:
				textID = GridEXBuiltInText.OutlookDateThreeWeeksAway;
				goto IL_AF;
			case 20:
				textID = GridEXBuiltInText.OutlookDateLaterThisMonth;
				goto IL_AF;
			case 21:
				textID = GridEXBuiltInText.OutlookDateNextMonth;
				goto IL_AF;
			case 22:
				textID = GridEXBuiltInText.OutlookDateBeyondNextMonth;
				goto IL_AF;
			}
			textID = GridEXBuiltInText.OutlookDateEmpty;
			IL_AF:
			return this.a.BuiltInTexts[textID];
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x000A9408 File Offset: 0x000A7608
		private void a(object A_1)
		{
			this.a = new JNSDH.a[23];
			Calendar calendar = CultureInfo.CurrentCulture.Calendar;
			DateTimeFormatInfo dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
			DateTime dateTime = this.a();
			DateTime dateTime2 = this.a(calendar, dateTimeFormat, dateTime);
			DateTime t = this.b(calendar, dateTimeFormat, dateTime);
			this.a[0] = new JNSDH.a(A_1, JNSDH.DateRangeType.NullDate, this.a(0));
			DateTime dateTime3 = this.a(dateTime.AddMonths(-1));
			this.a[1] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.LessThanMinimum, this.a(1));
			DateTime dateTime4 = this.a(calendar, dateTime3);
			this.a[2] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(2));
			dateTime3 = calendar.AddWeeks(dateTime2, -3);
			if (dateTime3 > this.a(dateTime))
			{
				this.a[3] = new JNSDH.a(this.a(dateTime), dateTime3.AddDays(-1.0), JNSDH.DateRangeType.DateRange, this.a(3));
			}
			else
			{
				this.a[2].b = dateTime3.AddDays(-1.0);
				this.a[3] = new JNSDH.a(null, JNSDH.DateRangeType.Empty, global::a.a(""));
			}
			dateTime4 = this.b(calendar, dateTimeFormat, dateTime3);
			this.a[4] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(4));
			dateTime3 = dateTime4.AddDays(1.0);
			dateTime4 = this.b(calendar, dateTimeFormat, dateTime3);
			this.a[5] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(5));
			dateTime3 = dateTime4.AddDays(1.0);
			dateTime4 = this.b(calendar, dateTimeFormat, dateTime3);
			this.a[6] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(6));
			dateTime3 = dateTime.AddDays(-1.0);
			this.a[7] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.DateRange, this.a(7));
			this.a[8] = new JNSDH.a(null, JNSDH.DateRangeType.Empty, global::a.a(""));
			dateTime3 = dateTime.AddDays(1.0);
			this.a[16] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.DateRange, this.a(16));
			dateTime3 = dateTime2;
			int num = 9;
			while (dateTime3 <= t)
			{
				if (dateTime3 == this.a[7].a)
				{
					this.a[7].a = JNSDH.DateRangeType.Empty;
					this.a[num] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.DateRange, this.a(7));
				}
				else if (dateTime3 == dateTime)
				{
					this.a[num] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.DateRange, this.a(8));
				}
				else if (dateTime3 == this.a[16].a)
				{
					this.a[16].a = JNSDH.DateRangeType.Empty;
					this.a[num] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.DateRange, this.a(16));
				}
				else
				{
					string dayName = dateTimeFormat.GetDayName(calendar.GetDayOfWeek(dateTime3));
					this.a[num] = new JNSDH.a(dateTime3, dateTime3, JNSDH.DateRangeType.DateRange, dayName);
				}
				num++;
				dateTime3 = dateTime3.AddDays(1.0);
			}
			dateTime3 = t.AddDays(1.0);
			dateTime4 = this.b(calendar, dateTimeFormat, dateTime3);
			this.a[17] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(17));
			dateTime3 = dateTime4.AddDays(1.0);
			dateTime4 = this.b(calendar, dateTimeFormat, dateTime3);
			this.a[18] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(18));
			dateTime3 = dateTime4.AddDays(1.0);
			dateTime4 = this.b(calendar, dateTimeFormat, dateTime3);
			this.a[19] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(19));
			if (dateTime4 < this.a(calendar, dateTime))
			{
				this.a[20] = new JNSDH.a(dateTime4.AddDays(1.0), this.a(calendar, dateTime), JNSDH.DateRangeType.DateRange, this.a(20));
				dateTime3 = this.a(dateTime.AddMonths(1));
			}
			else
			{
				this.a[20] = new JNSDH.a(null, JNSDH.DateRangeType.Empty, global::a.a(""));
				dateTime3 = dateTime4.AddDays(1.0);
			}
			dateTime4 = this.a(calendar, dateTime3);
			this.a[21] = new JNSDH.a(dateTime3, dateTime4, JNSDH.DateRangeType.DateRange, this.a(21));
			dateTime4.AddDays(1.0);
			this.a[22] = new JNSDH.a(dateTime4, dateTime4, JNSDH.DateRangeType.GreaterThanMaximum, this.a(22));
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x000A9880 File Offset: 0x000A7A80
		private int a(object A_1)
		{
			for (int i = 0; i < this.a.Length; i++)
			{
				JNSDH.a a = this.a[i];
				if (a.a(A_1))
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x000A98B8 File Offset: 0x000A7AB8
		int IComparer.Compare(object x, object y)
		{
			return this.a(x).CompareTo(this.a(y));
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x000A98DC File Offset: 0x000A7ADC
		private DateTime a(Calendar A_1, DateTimeFormatInfo A_2, DateTime A_3)
		{
			DayOfWeek dayOfWeek = A_1.GetDayOfWeek(A_3);
			DayOfWeek firstDayOfWeek = A_2.FirstDayOfWeek;
			int num = firstDayOfWeek - dayOfWeek;
			if (num > 0)
			{
				num -= 7;
			}
			return A_3.AddDays((double)num);
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x000A9910 File Offset: 0x000A7B10
		private DateTime b(Calendar A_1, DateTimeFormatInfo A_2, DateTime A_3)
		{
			return this.a(A_1, A_2, A_3).AddDays(6.0);
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x000A9937 File Offset: 0x000A7B37
		private DateTime a(DateTime A_1)
		{
			return new DateTime(A_1.Year, A_1.Month, 1);
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x000A994D File Offset: 0x000A7B4D
		private DateTime a(Calendar A_1, DateTime A_2)
		{
			return new DateTime(A_2.Year, A_2.Month, A_1.GetDaysInMonth(A_2.Year, A_2.Month));
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000A9978 File Offset: 0x000A7B78
		internal string a(object A_1)
		{
			int num = this.a(A_1);
			return this.a[num].a;
		}

		// Token: 0x04000C18 RID: 3096
		private const int _Deleted;

		// Token: 0x04000C19 RID: 3097
		private const int $FD$A70;

		// Token: 0x04000C1A RID: 3098
		private const int $FD$A71;

		// Token: 0x04000C1B RID: 3099
		private const int $FD$A72;

		// Token: 0x04000C1C RID: 3100
		private const int $FD$A73;

		// Token: 0x04000C1D RID: 3101
		private const int $FD$A74;

		// Token: 0x04000C1E RID: 3102
		private const int $FD$A75;

		// Token: 0x04000C1F RID: 3103
		private const int $FD$A76;

		// Token: 0x04000C20 RID: 3104
		private const int $FD$A77;

		// Token: 0x04000C21 RID: 3105
		private const int $FD$A78;

		// Token: 0x04000C22 RID: 3106
		private const int $FD$A79;

		// Token: 0x04000C23 RID: 3107
		private const int $FD$A7A;

		// Token: 0x04000C24 RID: 3108
		private const int $FD$A7B;

		// Token: 0x04000C25 RID: 3109
		private const int $FD$A7C;

		// Token: 0x04000C26 RID: 3110
		private const int $FD$A7D;

		// Token: 0x04000C27 RID: 3111
		private const int $FD$A7E;

		// Token: 0x04000C28 RID: 3112
		private const int $FD$A7F;

		// Token: 0x04000C29 RID: 3113
		private const int $FD$A80;

		// Token: 0x04000C2A RID: 3114
		private JNSDH.a[] a;

		// Token: 0x04000C2B RID: 3115
		private GridEX a;

		// Token: 0x04000C2C RID: 3116
		private DateTime a;

		// Token: 0x020001B6 RID: 438
		internal enum DateRangeType
		{
			// Token: 0x04000C2E RID: 3118
			NullDate,
			// Token: 0x04000C2F RID: 3119
			DateRange,
			// Token: 0x04000C30 RID: 3120
			LessThanMinimum,
			// Token: 0x04000C31 RID: 3121
			GreaterThanMaximum,
			// Token: 0x04000C32 RID: 3122
			Empty
		}

		// Token: 0x020001B7 RID: 439
		internal class a
		{
			// Token: 0x06001C50 RID: 7248 RVA: 0x000A999A File Offset: 0x000A7B9A
			internal a(DateTime min, DateTime max, JNSDH.DateRangeType rangeType, string name)
			{
				this.a = min;
				this.b = max;
				this.a = name;
				this.a = rangeType;
			}

			// Token: 0x06001C51 RID: 7249 RVA: 0x000A99BF File Offset: 0x000A7BBF
			internal a(object nullValue, JNSDH.DateRangeType rangeType, string name)
			{
				this.a = nullValue;
				this.a = name;
				this.a = rangeType;
			}

			// Token: 0x06001C52 RID: 7250 RVA: 0x000A99DC File Offset: 0x000A7BDC
			internal bool a(object A_1)
			{
				if (this.a == JNSDH.DateRangeType.NullDate)
				{
					return A_1 == null || A_1 == DBNull.Value || A_1 == this.a;
				}
				if (!(A_1 is DateTime))
				{
					return false;
				}
				DateTime t = (DateTime)A_1;
				switch (this.a)
				{
				case JNSDH.DateRangeType.DateRange:
				{
					DateTime t2 = this.b.AddDays(1.0);
					return t >= this.a && t < t2;
				}
				case JNSDH.DateRangeType.LessThanMinimum:
					return t < this.a;
				case JNSDH.DateRangeType.GreaterThanMaximum:
					return t >= this.b;
				default:
					return false;
				}
			}

			// Token: 0x04000C33 RID: 3123
			internal object a;

			// Token: 0x04000C34 RID: 3124
			internal DateTime a;

			// Token: 0x04000C35 RID: 3125
			internal DateTime b;

			// Token: 0x04000C36 RID: 3126
			internal string a;

			// Token: 0x04000C37 RID: 3127
			internal JNSDH.DateRangeType a;
		}
	}
}
