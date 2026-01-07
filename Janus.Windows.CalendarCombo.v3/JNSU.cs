using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000015 RID: 21
	internal class JNSU
	{
		// Token: 0x0600025F RID: 607 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		internal JNSU()
		{
			this.a = new JNSR[7];
			this.a = new JNSR[6, 7];
			for (int i = 0; i < 7; i++)
			{
				this.a[i] = new JNSR();
				for (int j = 0; j < 6; j++)
				{
					this.a[j, i] = new JNSR();
				}
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000E117 File Offset: 0x0000C317
		internal int a()
		{
			return this.a;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000E11F File Offset: 0x0000C31F
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000E128 File Offset: 0x0000C328
		internal int b()
		{
			return this.b;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000E130 File Offset: 0x0000C330
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000E139 File Offset: 0x0000C339
		public bool a()
		{
			return this.a;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000E141 File Offset: 0x0000C341
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000E14A File Offset: 0x0000C34A
		public bool b()
		{
			return this.b;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000E152 File Offset: 0x0000C352
		public void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000E15B File Offset: 0x0000C35B
		internal int c()
		{
			return this.c;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000E163 File Offset: 0x0000C363
		internal void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000E16C File Offset: 0x0000C36C
		internal DateTime a()
		{
			return this.b;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000E174 File Offset: 0x0000C374
		internal void a(DateTime A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000E17D File Offset: 0x0000C37D
		internal DateTime b()
		{
			return this.c;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000E185 File Offset: 0x0000C385
		internal void b(DateTime A_1)
		{
			this.c = A_1;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000E190 File Offset: 0x0000C390
		internal string a()
		{
			DateTime dateTime = new DateTime(this.c, this.b, 1);
			return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000E1C7 File Offset: 0x0000C3C7
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000E1CF File Offset: 0x0000C3CF
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		internal JNSR a(int A_1)
		{
			return this.a[A_1];
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000E1E2 File Offset: 0x0000C3E2
		internal JNSR a(int A_1, int A_2)
		{
			return this.a[A_1, A_2];
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000E1F1 File Offset: 0x0000C3F1
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000E1F9 File Offset: 0x0000C3F9
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000E204 File Offset: 0x0000C404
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

		// Token: 0x06000276 RID: 630 RVA: 0x0000E38C File Offset: 0x0000C58C
		internal void a(int A_1, int A_2, int A_3, Point A_4, Size A_5)
		{
			this.b = new Size(A_1, A_2);
			this.a.Offset(A_4);
			int num = this.a.Bottom;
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
			this.b = new Rectangle(this.a.Left, this.a.Bottom, A_3, this.a().Height - this.a.Bottom);
			this.c = new Rectangle(this.a[6].a().Right, this.a.Bottom, A_3, this.b.Height);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000E4F4 File Offset: 0x0000C6F4
		internal void a(bool A_1, bool A_2, CalendarDayOfWeek A_3, DateTimeFormatInfo A_4)
		{
			DateTime dateTime = DateTime.MinValue;
			DateTime end = DateTime.MinValue;
			DateTime t = new DateTime(this.c, this.b, 1);
			int num;
			if (A_3 == CalendarDayOfWeek.Default)
			{
				num = (int)A_4.FirstDayOfWeek;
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
					JNSR jnsr = this.a[i, j];
					jnsr.a(dateTime2);
					if (dateTime2 < this.b || dateTime2 > this.c)
					{
						jnsr.b(false);
					}
					else
					{
						jnsr.b(true);
					}
					jnsr.c(true);
					jnsr.d(false);
					jnsr.e(false);
					jnsr.a(false);
					if (dateTime2.Month != this.b)
					{
						if (dateTime2 < t)
						{
							if (A_1)
							{
								jnsr.a(true);
							}
							else
							{
								jnsr.c(false);
							}
						}
						else if (A_2)
						{
							jnsr.a(true);
						}
						else
						{
							jnsr.c(false);
						}
					}
					if (jnsr.c())
					{
						jnsr.a(dateTime2.Day.ToString(A_4));
						if (dateTime == DateTime.MinValue)
						{
							dateTime = dateTime2;
						}
						end = dateTime2;
					}
					dateTime2 = dateTime2.AddDays(1.0);
				}
			}
			this.a = new JNSD(dateTime, end);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
		internal JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000E6BC File Offset: 0x0000C8BC
		internal Rectangle b()
		{
			return this.b;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
		internal Rectangle c()
		{
			return this.c;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000E6CC File Offset: 0x0000C8CC
		internal JNSR a(DateTime A_1)
		{
			if (A_1 >= this.a.a && A_1 <= this.a.b)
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

		// Token: 0x0600027C RID: 636 RVA: 0x0000E768 File Offset: 0x0000C968
		internal JNSR a(int A_1, int A_2, bool A_3)
		{
			JNSR jnsr = this.a[0, 0];
			JNSR jnsr2 = this.a[5, 6];
			if (A_2 < jnsr.a().Top || A_2 > jnsr2.a().Bottom)
			{
				return null;
			}
			if (A_1 < jnsr.a().Left || A_1 > jnsr2.a().Right)
			{
				return null;
			}
			A_1 -= jnsr.a().Left;
			A_2 -= jnsr.a().Top;
			int num = A_2 / this.b.Height;
			int num2 = A_1 / this.b.Width;
			JNSR jnsr3 = this.a[num, num2];
			if (jnsr3.c() || !A_3)
			{
				return jnsr3;
			}
			int num3 = num2;
			if (num == 0)
			{
				while (!jnsr3.c())
				{
					jnsr3 = this.a[num, num3];
					num3++;
				}
			}
			else
			{
				while (!jnsr3.c())
				{
					jnsr3 = this.a[num, num3];
					num3--;
				}
			}
			return jnsr3;
		}

		// Token: 0x040000DC RID: 220
		private DateTime a;

		// Token: 0x040000DD RID: 221
		private int a;

		// Token: 0x040000DE RID: 222
		private int b;

		// Token: 0x040000DF RID: 223
		private bool a;

		// Token: 0x040000E0 RID: 224
		private bool b;

		// Token: 0x040000E1 RID: 225
		private int c;

		// Token: 0x040000E2 RID: 226
		private DateTime b;

		// Token: 0x040000E3 RID: 227
		private DateTime c;

		// Token: 0x040000E4 RID: 228
		private Rectangle a;

		// Token: 0x040000E5 RID: 229
		private JNSR[] a;

		// Token: 0x040000E6 RID: 230
		private JNSR[,] a;

		// Token: 0x040000E7 RID: 231
		private Size a;

		// Token: 0x040000E8 RID: 232
		private JNSD a;

		// Token: 0x040000E9 RID: 233
		private Rectangle b;

		// Token: 0x040000EA RID: 234
		private Rectangle c;

		// Token: 0x040000EB RID: 235
		private Size b;
	}
}
