using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000009 RID: 9
	internal class JNSAI
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x00030E50 File Offset: 0x0002F050
		internal JNSAI(WorkingHoursSchema schema)
		{
			this.a = new JNSBD[7];
			this.a = new JNSBD[6, 7];
			for (int i = 0; i < 7; i++)
			{
				this.a[i] = new JNSBD();
				for (int j = 0; j < 6; j++)
				{
					this.a[j, i] = new JNSBD();
				}
			}
			this.a = schema;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00030EBA File Offset: 0x0002F0BA
		internal int a()
		{
			return this.a;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00030EC2 File Offset: 0x0002F0C2
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00030ECB File Offset: 0x0002F0CB
		internal int b()
		{
			return this.b;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00030ED3 File Offset: 0x0002F0D3
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00030EDC File Offset: 0x0002F0DC
		public bool a()
		{
			return this.a;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00030EE4 File Offset: 0x0002F0E4
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00030EED File Offset: 0x0002F0ED
		public bool b()
		{
			return this.b;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00030EF5 File Offset: 0x0002F0F5
		public void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00030EFE File Offset: 0x0002F0FE
		internal int c()
		{
			return this.c;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00030F06 File Offset: 0x0002F106
		internal void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00030F0F File Offset: 0x0002F10F
		internal DateTime a()
		{
			return this.b;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00030F17 File Offset: 0x0002F117
		internal void a(DateTime A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00030F20 File Offset: 0x0002F120
		internal DateTime b()
		{
			return this.c;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00030F28 File Offset: 0x0002F128
		internal void b(DateTime A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00030F34 File Offset: 0x0002F134
		internal string a()
		{
			DateTime dateTime = new DateTime(this.c, this.b, 1);
			return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00030F6B File Offset: 0x0002F16B
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00030F73 File Offset: 0x0002F173
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00030F7C File Offset: 0x0002F17C
		internal JNSBD a(int A_1)
		{
			return this.a[A_1];
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00030F86 File Offset: 0x0002F186
		internal JNSBD a(int A_1, int A_2)
		{
			return this.a[A_1, A_2];
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00030F95 File Offset: 0x0002F195
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00030F9D File Offset: 0x0002F19D
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00030FA8 File Offset: 0x0002F1A8
		internal void a(int A_1, int A_2, int A_3, Point A_4)
		{
			this.b = new Size(A_1, A_2);
			this.a.Offset(A_4);
			int num = this.a.Bottom;
			int num2 = A_3 + A_4.X + this.a.Left;
			for (int i = 0; i < 7; i++)
			{
				this.a[i].a(new Rectangle(num2, num, A_1, A_2 + 1));
				num2 += A_1;
			}
			num++;
			for (int j = 0; j < 6; j++)
			{
				num += A_2;
				num2 = A_4.X + A_3 + this.a.Left;
				for (int i = 0; i < 7; i++)
				{
					this.a[j, i].a(new Rectangle(num2, num, A_1, A_2));
					num2 += A_1;
				}
			}
			this.a(new Size(this.a[5, 6].a().Right + A_3, this.a[5, 6].a().Bottom));
			this.b = new Rectangle(A_4.X + this.a.Left, this.a.Bottom, A_3, this.a().Height - this.a.Height);
			this.c = new Rectangle(this.a[6].a().Right, this.a.Bottom, A_3, this.b.Height);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00031130 File Offset: 0x0002F330
		internal void a(int A_1, int A_2, int A_3, int A_4, Point A_5)
		{
			this.b = new Size(A_1, A_2);
			this.a.Offset(A_5);
			int num = this.a.Bottom;
			int num2 = A_3 + A_4 + A_5.X;
			for (int i = 0; i < 7; i++)
			{
				this.a[i].a(new Rectangle(num2, num, A_1, A_2 + 1));
				num2 += A_1;
			}
			num++;
			int num3 = this.a().Height + 1;
			for (int j = 0; j < 6; j++)
			{
				num += A_2;
				num3 += A_2;
				num2 = A_5.X + A_4 + A_3;
				for (int i = 0; i < 7; i++)
				{
					this.a[j, i].a(new Rectangle(num2, num, A_1, A_2));
					num2 += A_1;
				}
			}
			this.a(new Size(this.a().Width, num3 + A_2));
			this.b = new Rectangle(this.a.Left, this.a.Bottom, A_4, num3 - this.a.Height);
			this.c = new Rectangle(this.a[6].a().Right, this.a.Bottom, A_4, this.b.Height);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00031288 File Offset: 0x0002F488
		internal void a(bool A_1, bool A_2, CalendarDayOfWeek A_3)
		{
			DateTime dateTime = DateTime.MinValue;
			DateTime end = DateTime.MinValue;
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			DateTime t = new DateTime(this.c, this.b, 1);
			int num;
			if (A_3 == CalendarDayOfWeek.Default)
			{
				num = (int)currentInfo.FirstDayOfWeek;
			}
			else
			{
				num = (int)A_3;
			}
			int num2 = (int)t.DayOfWeek;
			if (num2 > num)
			{
				num2 -= num;
			}
			else if (num2 < num)
			{
				num2 = 7 - (num - num2);
			}
			else
			{
				num2 = 0;
			}
			DateTime dateTime2;
			if (num2 == 0 && A_1)
			{
				dateTime2 = t.AddDays(-7.0);
			}
			else
			{
				dateTime2 = t.AddDays((double)(-(double)num2));
			}
			this.a = dateTime2;
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					JNSBD jnsbd = this.a[i, j];
					jnsbd.a(dateTime2);
					if (dateTime2 < this.b || dateTime2 > this.c)
					{
						jnsbd.b(false);
					}
					else
					{
						jnsbd.b(true);
					}
					this.a(jnsbd, dateTime2);
					jnsbd.c(true);
					jnsbd.d(false);
					jnsbd.e(false);
					jnsbd.a(false);
					if (dateTime2.Month != this.b)
					{
						if (dateTime2 < t)
						{
							if (A_1)
							{
								jnsbd.a(true);
							}
							else
							{
								jnsbd.c(false);
							}
						}
						else if (A_2)
						{
							jnsbd.a(true);
						}
						else
						{
							jnsbd.c(false);
						}
					}
					if (jnsbd.c())
					{
						jnsbd.a(dateTime2.Day.ToString(Application.CurrentCulture));
						if (dateTime == DateTime.MinValue)
						{
							dateTime = dateTime2;
						}
						end = dateTime2;
					}
					dateTime2 = dateTime2.AddDays(1.0);
				}
			}
			this.a = new DateRange(dateTime, end);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0003145B File Offset: 0x0002F65B
		internal Rectangle b()
		{
			return this.b;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00031463 File Offset: 0x0002F663
		internal Rectangle c()
		{
			return this.c;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0003146C File Offset: 0x0002F66C
		private void a(JNSBD A_1, DateTime A_2)
		{
			if (!A_1.b() || this.a == null)
			{
				A_1.a(null);
				return;
			}
			ScheduleHourRange scheduleHourRange = this.a.a(new DateRange(A_2, A_2.AddDays(1.0)));
			if (scheduleHourRange != null)
			{
				A_1.a(scheduleHourRange.FormatStyle);
				return;
			}
			A_1.a(null);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000314CA File Offset: 0x0002F6CA
		internal bool a(DateTime A_1)
		{
			return !(A_1 == DateTime.MinValue) && (A_1 > this.a.Start && A_1 < this.a.End);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00031504 File Offset: 0x0002F704
		internal DateRange a()
		{
			return this.a;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0003150C File Offset: 0x0002F70C
		internal JNSBD a(DateTime A_1)
		{
			if (A_1 >= this.a.Start && A_1 <= this.a.End)
			{
				int num;
				if (A_1.Month == this.a.Month)
				{
					num = A_1.Day - this.a.Day;
				}
				else
				{
					DateTime date = A_1.Date;
					DateTime date2 = this.a.Date;
					num = date.Subtract(date2).Days;
				}
				int num2 = num / 7;
				int num3 = num % 7;
				return this.a[num2, num3];
			}
			return null;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000315A8 File Offset: 0x0002F7A8
		internal JNSBD a(int A_1, int A_2, bool A_3)
		{
			JNSBD result;
			try
			{
				JNSBD jnsbd = this.a[0, 0];
				JNSBD jnsbd2 = this.a[5, 6];
				if (A_2 < jnsbd.a().Top || A_2 > jnsbd2.a().Bottom)
				{
					result = null;
				}
				else if (A_1 < jnsbd.a().Left || A_1 > jnsbd2.a().Right)
				{
					result = null;
				}
				else
				{
					A_1 -= jnsbd.a().Left;
					A_2 -= jnsbd.a().Top;
					int num = A_2 / this.b.Height;
					int num2 = A_1 / this.b.Width;
					if (num > 5)
					{
						num = 5;
					}
					if (num2 > 6)
					{
						num2 = 6;
					}
					JNSBD jnsbd3 = this.a[num, num2];
					if (jnsbd3.c() || !A_3)
					{
						result = jnsbd3;
					}
					else
					{
						int num3 = num2;
						if (num == 0)
						{
							while (!jnsbd3.c())
							{
								if (num3 > 6)
								{
									return null;
								}
								jnsbd3 = this.a[num, num3];
								num3++;
							}
						}
						else
						{
							while (!jnsbd3.c())
							{
								if (num3 < 0)
								{
									return null;
								}
								jnsbd3 = this.a[num, num3];
								num3--;
							}
						}
						result = jnsbd3;
					}
				}
			}
			catch
			{
				result = this.a(A_1, A_2, A_3);
			}
			return result;
		}

		// Token: 0x040001CA RID: 458
		private WorkingHoursSchema a;

		// Token: 0x040001CB RID: 459
		private DateRange a;

		// Token: 0x040001CC RID: 460
		private DateTime a;

		// Token: 0x040001CD RID: 461
		private int a;

		// Token: 0x040001CE RID: 462
		private int b;

		// Token: 0x040001CF RID: 463
		private bool a;

		// Token: 0x040001D0 RID: 464
		private bool b;

		// Token: 0x040001D1 RID: 465
		private int c;

		// Token: 0x040001D2 RID: 466
		private DateTime b;

		// Token: 0x040001D3 RID: 467
		private DateTime c;

		// Token: 0x040001D4 RID: 468
		private Rectangle a;

		// Token: 0x040001D5 RID: 469
		private JNSBD[] a;

		// Token: 0x040001D6 RID: 470
		private JNSBD[,] a;

		// Token: 0x040001D7 RID: 471
		private Size a;

		// Token: 0x040001D8 RID: 472
		private Rectangle b;

		// Token: 0x040001D9 RID: 473
		private Rectangle c;

		// Token: 0x040001DA RID: 474
		private Size b;
	}
}
