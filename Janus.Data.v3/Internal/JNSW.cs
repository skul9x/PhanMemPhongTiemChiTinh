using System;
using System.Globalization;

namespace Janus.Data.Internal
{
	// Token: 0x02000038 RID: 56
	internal class JNSW
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x00012687 File Offset: 0x00011687
		internal JNSW(DataSourceManager manager)
		{
			this.a = manager;
			this.a = DateTime.Today;
			this.a(null);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000126A8 File Offset: 0x000116A8
		private string a(OutlookDateRange A_1)
		{
			return this.a.a(A_1);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000126B8 File Offset: 0x000116B8
		private void a(object A_1)
		{
			this.a = new JNSW.a[23];
			Calendar calendar = CultureInfo.CurrentCulture.Calendar;
			DateTimeFormatInfo dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
			DateTime dateTime = JNSW.a(calendar, dateTimeFormat, this.a);
			DateTime t = JNSW.b(calendar, dateTimeFormat, this.a);
			this.a[0] = new JNSW.a(A_1, JNSW.DateRangeType.NullDate, this.a(OutlookDateRange.NullDate));
			DateTime dateTime2 = JNSW.a(this.a.AddMonths(-1));
			this.a[1] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.LessThanMinimum, this.a(OutlookDateRange.Older));
			DateTime dateTime3 = JNSW.a(calendar, dateTime2);
			this.a[2] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.LastMonth));
			dateTime2 = calendar.AddWeeks(dateTime, -3);
			if (dateTime2 > JNSW.a(this.a))
			{
				this.a[3] = new JNSW.a(JNSW.a(this.a), dateTime2.AddDays(-1.0), JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.EarlierThisMonth));
			}
			else
			{
				this.a[2].b = dateTime2.AddDays(-1.0);
				this.a[3] = new JNSW.a(null, JNSW.DateRangeType.Empty, global::a.a(""));
			}
			dateTime3 = JNSW.b(calendar, dateTimeFormat, dateTime2);
			this.a[4] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.ThreeWeeksAgo));
			dateTime2 = dateTime3.AddDays(1.0);
			dateTime3 = JNSW.b(calendar, dateTimeFormat, dateTime2);
			this.a[5] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.TwoWeeksAgo));
			dateTime2 = dateTime3.AddDays(1.0);
			dateTime3 = JNSW.b(calendar, dateTimeFormat, dateTime2);
			this.a[6] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.LastWeek));
			dateTime2 = this.a.AddDays(-1.0);
			this.a[7] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.Yesterday));
			this.a[8] = new JNSW.a(null, JNSW.DateRangeType.Empty, global::a.a(""));
			dateTime2 = this.a.AddDays(1.0);
			this.a[16] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.Tomorrow));
			dateTime2 = dateTime;
			int num = 9;
			while (dateTime2 <= t)
			{
				if (dateTime2 == this.a[7].a)
				{
					this.a[7].a = JNSW.DateRangeType.Empty;
					this.a[num] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.Yesterday));
				}
				else if (dateTime2 == this.a)
				{
					this.a[num] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.Today));
				}
				else if (dateTime2 == this.a[16].a)
				{
					this.a[16].a = JNSW.DateRangeType.Empty;
					this.a[num] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.Tomorrow));
				}
				else
				{
					string dayName = dateTimeFormat.GetDayName(calendar.GetDayOfWeek(dateTime2));
					this.a[num] = new JNSW.a(dateTime2, dateTime2, JNSW.DateRangeType.DateRange, dayName);
				}
				num++;
				dateTime2 = dateTime2.AddDays(1.0);
			}
			dateTime2 = t.AddDays(1.0);
			dateTime3 = JNSW.b(calendar, dateTimeFormat, dateTime2);
			this.a[17] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.NextWeek));
			dateTime2 = dateTime3.AddDays(1.0);
			dateTime3 = JNSW.b(calendar, dateTimeFormat, dateTime2);
			this.a[18] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.TwoWeeksAway));
			dateTime2 = dateTime3.AddDays(1.0);
			dateTime3 = JNSW.b(calendar, dateTimeFormat, dateTime2);
			this.a[19] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.ThreeWeeksAway));
			if (dateTime3 < JNSW.a(calendar, this.a))
			{
				this.a[20] = new JNSW.a(dateTime3.AddDays(1.0), JNSW.a(calendar, this.a), JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.LaterThisMonth));
				dateTime2 = JNSW.a(this.a.AddMonths(1));
			}
			else
			{
				this.a[20] = new JNSW.a(null, JNSW.DateRangeType.Empty, global::a.a(""));
				dateTime2 = dateTime3.AddDays(1.0);
			}
			dateTime3 = JNSW.a(calendar, dateTime2);
			this.a[21] = new JNSW.a(dateTime2, dateTime3, JNSW.DateRangeType.DateRange, this.a(OutlookDateRange.NextMonth));
			dateTime3.AddDays(1.0);
			this.a[22] = new JNSW.a(dateTime3, dateTime3, JNSW.DateRangeType.GreaterThanMaximum, this.a(OutlookDateRange.BeyondNextMonth));
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00012B44 File Offset: 0x00011B44
		internal OutlookDateRange a(object A_1)
		{
			for (int i = 0; i < this.a.Length; i++)
			{
				JNSW.a a = this.a[i];
				if (a.a(A_1))
				{
					return (OutlookDateRange)i;
				}
			}
			return OutlookDateRange.NullDate;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00012B7C File Offset: 0x00011B7C
		private static DateTime a(Calendar A_0, DateTimeFormatInfo A_1, DateTime A_2)
		{
			DayOfWeek dayOfWeek = A_0.GetDayOfWeek(A_2);
			DayOfWeek firstDayOfWeek = A_1.FirstDayOfWeek;
			int num = firstDayOfWeek - dayOfWeek;
			if (num > 0)
			{
				num -= 7;
			}
			return A_2.AddDays((double)num);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00012BB0 File Offset: 0x00011BB0
		private static DateTime b(Calendar A_0, DateTimeFormatInfo A_1, DateTime A_2)
		{
			return JNSW.a(A_0, A_1, A_2).AddDays(6.0);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00012BD6 File Offset: 0x00011BD6
		private static DateTime a(DateTime A_0)
		{
			return new DateTime(A_0.Year, A_0.Month, 1);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00012BEC File Offset: 0x00011BEC
		private static DateTime a(Calendar A_0, DateTime A_1)
		{
			return new DateTime(A_1.Year, A_1.Month, A_0.GetDaysInMonth(A_1.Year, A_1.Month));
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00012C18 File Offset: 0x00011C18
		internal string b(OutlookDateRange A_1)
		{
			return this.a[(int)A_1].a;
		}

		// Token: 0x0400014E RID: 334
		private JNSW.a[] a;

		// Token: 0x0400014F RID: 335
		private DataSourceManager a;

		// Token: 0x04000150 RID: 336
		private DateTime a;

		// Token: 0x0200007B RID: 123
		internal enum DateRangeType
		{
			// Token: 0x0400020B RID: 523
			NullDate,
			// Token: 0x0400020C RID: 524
			DateRange,
			// Token: 0x0400020D RID: 525
			LessThanMinimum,
			// Token: 0x0400020E RID: 526
			GreaterThanMaximum,
			// Token: 0x0400020F RID: 527
			Empty
		}

		// Token: 0x0200007C RID: 124
		internal class a
		{
			// Token: 0x06000855 RID: 2133 RVA: 0x000171DB File Offset: 0x000161DB
			internal a(DateTime min, DateTime max, JNSW.DateRangeType rangeType, string name)
			{
				this.a = min;
				this.b = max;
				this.a = name;
				this.a = rangeType;
			}

			// Token: 0x06000856 RID: 2134 RVA: 0x00017200 File Offset: 0x00016200
			internal a(object nullValue, JNSW.DateRangeType rangeType, string name)
			{
				this.a = nullValue;
				this.a = name;
				this.a = rangeType;
			}

			// Token: 0x06000857 RID: 2135 RVA: 0x00017220 File Offset: 0x00016220
			internal bool a(object A_1)
			{
				if (this.a == JNSW.DateRangeType.NullDate)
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
				case JNSW.DateRangeType.DateRange:
				{
					DateTime t2 = this.b.AddDays(1.0);
					return t >= this.a && t < t2;
				}
				case JNSW.DateRangeType.LessThanMinimum:
					return t < this.a;
				case JNSW.DateRangeType.GreaterThanMaximum:
					return t >= this.b;
				default:
					return false;
				}
			}

			// Token: 0x04000210 RID: 528
			internal object a;

			// Token: 0x04000211 RID: 529
			internal DateTime a;

			// Token: 0x04000212 RID: 530
			internal DateTime b;

			// Token: 0x04000213 RID: 531
			internal string a;

			// Token: 0x04000214 RID: 532
			internal JNSW.DateRangeType a;
		}
	}
}
