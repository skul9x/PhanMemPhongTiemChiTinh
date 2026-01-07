using System;
using System.Drawing;
using System.Globalization;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls.Calendar
{
	// Token: 0x020001BD RID: 445
	internal class JNSEM
	{
		// Token: 0x06001C66 RID: 7270 RVA: 0x000A9F3C File Offset: 0x000A813C
		internal JNSEM()
		{
			this.a = new JNSEN[7];
			this.a = new JNSEN[6, 7];
			for (int i = 0; i < 7; i++)
			{
				this.a[i] = new JNSEN();
				for (int j = 0; j < 6; j++)
				{
					this.a[j, i] = new JNSEN();
				}
			}
			this.a.c = true;
			this.a.d = true;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x000A9FB7 File Offset: 0x000A81B7
		internal int a()
		{
			return this.a;
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000A9FBF File Offset: 0x000A81BF
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000A9FC8 File Offset: 0x000A81C8
		internal int b()
		{
			return this.b;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000A9FD0 File Offset: 0x000A81D0
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000A9FD9 File Offset: 0x000A81D9
		internal int c()
		{
			return this.c;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x000A9FE1 File Offset: 0x000A81E1
		internal void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000A9FEC File Offset: 0x000A81EC
		internal string a()
		{
			DateTime dateTime = new DateTime(this.c, this.b, 1);
			return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), JNSDI.a());
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000AA023 File Offset: 0x000A8223
		internal JNSDJ a()
		{
			return this.a;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000AA02B File Offset: 0x000A822B
		internal Rectangle a()
		{
			return this.a.a;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000AA038 File Offset: 0x000A8238
		internal void a(Rectangle A_1)
		{
			this.a.a = A_1;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x000AA046 File Offset: 0x000A8246
		internal JNSEN a(int A_1)
		{
			return this.a[A_1];
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x000AA050 File Offset: 0x000A8250
		internal JNSEN a(int A_1, int A_2)
		{
			return this.a[A_1, A_2];
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000AA05F File Offset: 0x000A825F
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000AA067 File Offset: 0x000A8267
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000AA070 File Offset: 0x000A8270
		internal void a(int A_1, int A_2, int A_3, Point A_4)
		{
			this.b = new Size(A_1, A_2);
			this.a.a.Offset(A_4);
			int num = this.a.a.Bottom;
			int num2 = A_3 + A_4.X;
			for (int i = 0; i < 7; i++)
			{
				this.a[i].a(new Rectangle(num2, num, A_1, A_2 + 1));
				num2 += A_1;
			}
			num++;
			for (int j = 0; j < 6; j++)
			{
				num += A_2;
				num2 = A_4.X + A_3;
				for (int i = 0; i < 7; i++)
				{
					this.a[j, i].a(new Rectangle(num2, num, A_1, A_2));
					num2 += A_1;
				}
			}
			this.a(new Size(this.a[5, 6].a().Right + A_3, this.a[5, 6].a().Bottom));
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000AA16C File Offset: 0x000A836C
		internal void a(bool A_1, bool A_2, DaysOfWeekEnum A_3)
		{
			object obj = null;
			object end = null;
			DateTimeFormatInfo dateTimeFormat = JNSDI.a().DateTimeFormat;
			DateTime t = new DateTime(this.c, this.b, 1);
			int num;
			if (A_3 == DaysOfWeekEnum.Default)
			{
				num = (int)dateTimeFormat.FirstDayOfWeek;
			}
			else
			{
				num = (int)A_3;
			}
			int num2 = (int)t.DayOfWeek;
			num2 -= num;
			if (num2 < 0)
			{
				num2 += 7;
			}
			DateTime dateTime = t.AddDays((double)(-(double)num2));
			this.a = dateTime;
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					JNSEN jnsen = this.a[i, j];
					jnsen.a(dateTime);
					jnsen.b(true);
					jnsen.c(false);
					jnsen.d(false);
					jnsen.a(false);
					if (dateTime.Month != this.b)
					{
						if (dateTime < t)
						{
							if (A_1)
							{
								jnsen.a(true);
							}
							else
							{
								jnsen.b(false);
							}
						}
						else if (A_2)
						{
							jnsen.a(true);
						}
						else
						{
							jnsen.b(false);
						}
					}
					if (jnsen.b())
					{
						jnsen.a(dateTime.Day.ToString(JNSDI.a()));
						if (obj == null)
						{
							obj = dateTime;
						}
						end = dateTime;
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
			this.a = new JNSDO(obj, end);
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000AA2DA File Offset: 0x000A84DA
		internal JNSDO a()
		{
			return this.a;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000AA2E4 File Offset: 0x000A84E4
		internal JNSEN a(object A_1)
		{
			if (A_1 is DateTime || (JNSDI.a(A_1, this.a.a()) >= 0 && JNSDI.a(A_1, this.a.b()) <= 0))
			{
				DateTime dateTime = (DateTime)A_1;
				int num;
				if (dateTime.Month == this.a.Month)
				{
					num = dateTime.Day - this.a.Day;
				}
				else
				{
					DateTime date = dateTime.Date;
					DateTime date2 = this.a.Date;
					num = date.Subtract(date2).Days;
				}
				int num2 = num / 7;
				int num3 = num % 7;
				return this.a[num2, num3];
			}
			return null;
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000AA398 File Offset: 0x000A8598
		internal JNSEN b(int A_1, int A_2)
		{
			JNSEN jnsen = this.a[0, 0];
			JNSEN jnsen2 = this.a[5, 6];
			if (A_2 < jnsen.a().Top || A_2 > jnsen2.a().Bottom)
			{
				return null;
			}
			if (A_1 < jnsen.a().Left || A_1 > jnsen2.a().Right)
			{
				return null;
			}
			A_1 -= jnsen.a().Left;
			A_2 -= jnsen.a().Top;
			int num = A_2 / this.b.Height;
			int num2 = A_1 / this.b.Width;
			return this.a[num, num2];
		}

		// Token: 0x04000C5B RID: 3163
		private JNSDO a;

		// Token: 0x04000C5C RID: 3164
		private DateTime a;

		// Token: 0x04000C5D RID: 3165
		private int a;

		// Token: 0x04000C5E RID: 3166
		private int b;

		// Token: 0x04000C5F RID: 3167
		private int c;

		// Token: 0x04000C60 RID: 3168
		private JNSDJ a;

		// Token: 0x04000C61 RID: 3169
		private JNSEN[] a;

		// Token: 0x04000C62 RID: 3170
		private JNSEN[,] a;

		// Token: 0x04000C63 RID: 3171
		private Size a;

		// Token: 0x04000C64 RID: 3172
		private Size b;
	}
}
