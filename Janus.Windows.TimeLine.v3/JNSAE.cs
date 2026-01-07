using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000033 RID: 51
	internal class JNSAE
	{
		// Token: 0x060006CD RID: 1741 RVA: 0x0002CAF8 File Offset: 0x0002ACF8
		internal JNSAE()
		{
			this.a = new JNSW[7];
			this.a = new JNSW[6, 7];
			for (int i = 0; i < 7; i++)
			{
				this.a[i] = new JNSW();
				for (int j = 0; j < 6; j++)
				{
					this.a[j, i] = new JNSW();
				}
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0002CB5B File Offset: 0x0002AD5B
		internal int a()
		{
			return this.a;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0002CB63 File Offset: 0x0002AD63
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0002CB6C File Offset: 0x0002AD6C
		internal int b()
		{
			return this.b;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0002CB74 File Offset: 0x0002AD74
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0002CB7D File Offset: 0x0002AD7D
		public bool a()
		{
			return this.a;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0002CB85 File Offset: 0x0002AD85
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0002CB8E File Offset: 0x0002AD8E
		public bool b()
		{
			return this.b;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0002CB96 File Offset: 0x0002AD96
		public void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0002CB9F File Offset: 0x0002AD9F
		internal int c()
		{
			return this.c;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0002CBA7 File Offset: 0x0002ADA7
		internal void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0002CBB0 File Offset: 0x0002ADB0
		internal DateTime a()
		{
			return this.b;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0002CBB8 File Offset: 0x0002ADB8
		internal void a(DateTime A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0002CBC1 File Offset: 0x0002ADC1
		internal DateTime b()
		{
			return this.c;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0002CBC9 File Offset: 0x0002ADC9
		internal void b(DateTime A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002CBD4 File Offset: 0x0002ADD4
		internal string a()
		{
			DateTime dateTime = new DateTime(this.c, this.b, 1);
			return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0002CC0B File Offset: 0x0002AE0B
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0002CC13 File Offset: 0x0002AE13
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0002CC1C File Offset: 0x0002AE1C
		internal JNSW a(int A_1)
		{
			return this.a[A_1];
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0002CC26 File Offset: 0x0002AE26
		internal JNSW a(int A_1, int A_2)
		{
			return this.a[A_1, A_2];
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002CC35 File Offset: 0x0002AE35
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002CC3D File Offset: 0x0002AE3D
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002CC48 File Offset: 0x0002AE48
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

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002CDD0 File Offset: 0x0002AFD0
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

		// Token: 0x060006E5 RID: 1765 RVA: 0x0002CF38 File Offset: 0x0002B138
		internal void a(bool A_1, bool A_2, DayOfWeek A_3)
		{
			DateTime dateTime = DateTime.MinValue;
			DateTime end = DateTime.MinValue;
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			DateTime t = new DateTime(this.c, this.b, 1);
			int num = (int)JNSAP.a(A_3);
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
					JNSW jnsw = this.a[i, j];
					jnsw.a(dateTime2);
					if (dateTime2 < this.b || dateTime2 > this.c)
					{
						jnsw.b(false);
					}
					else
					{
						jnsw.b(true);
					}
					jnsw.c(true);
					jnsw.d(false);
					jnsw.e(false);
					jnsw.a(false);
					if (dateTime2.Month != this.b)
					{
						if (dateTime2 < t)
						{
							if (A_1)
							{
								jnsw.a(true);
							}
							else
							{
								jnsw.c(false);
							}
						}
						else if (A_2)
						{
							jnsw.a(true);
						}
						else
						{
							jnsw.c(false);
						}
					}
					if (jnsw.c())
					{
						jnsw.a(dateTime2.Day.ToString(Application.CurrentCulture));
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

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002D0F7 File Offset: 0x0002B2F7
		internal DateRange a()
		{
			return this.a;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002D0FF File Offset: 0x0002B2FF
		internal Rectangle b()
		{
			return this.b;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002D107 File Offset: 0x0002B307
		internal Rectangle c()
		{
			return this.c;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0002D110 File Offset: 0x0002B310
		internal JNSW a(DateTime A_1)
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

		// Token: 0x060006EA RID: 1770 RVA: 0x0002D1AC File Offset: 0x0002B3AC
		internal JNSW a(int A_1, int A_2, bool A_3)
		{
			JNSW jnsw = this.a[0, 0];
			JNSW jnsw2 = this.a[5, 6];
			if (A_2 < jnsw.a().Top || A_2 > jnsw2.a().Bottom)
			{
				return null;
			}
			if (A_1 < jnsw.a().Left || A_1 > jnsw2.a().Right)
			{
				return null;
			}
			A_1 -= jnsw.a().Left;
			A_2 -= jnsw.a().Top;
			int num = A_2 / this.b.Height;
			int num2 = A_1 / this.b.Width;
			JNSW jnsw3 = this.a[num, num2];
			if (jnsw3.c() || !A_3)
			{
				return jnsw3;
			}
			int num3 = num2;
			if (num == 0)
			{
				while (!jnsw3.c())
				{
					jnsw3 = this.a[num, num3];
					num3++;
				}
			}
			else
			{
				while (!jnsw3.c())
				{
					jnsw3 = this.a[num, num3];
					num3--;
				}
			}
			return jnsw3;
		}

		// Token: 0x040002D0 RID: 720
		private DateTime a;

		// Token: 0x040002D1 RID: 721
		private int a;

		// Token: 0x040002D2 RID: 722
		private int b;

		// Token: 0x040002D3 RID: 723
		private bool a;

		// Token: 0x040002D4 RID: 724
		private bool b;

		// Token: 0x040002D5 RID: 725
		private int c;

		// Token: 0x040002D6 RID: 726
		private DateTime b;

		// Token: 0x040002D7 RID: 727
		private DateTime c;

		// Token: 0x040002D8 RID: 728
		private Rectangle a;

		// Token: 0x040002D9 RID: 729
		private JNSW[] a;

		// Token: 0x040002DA RID: 730
		private JNSW[,] a;

		// Token: 0x040002DB RID: 731
		private Size a;

		// Token: 0x040002DC RID: 732
		private DateRange a;

		// Token: 0x040002DD RID: 733
		private Rectangle b;

		// Token: 0x040002DE RID: 734
		private Rectangle c;

		// Token: 0x040002DF RID: 735
		private Size b;
	}
}
