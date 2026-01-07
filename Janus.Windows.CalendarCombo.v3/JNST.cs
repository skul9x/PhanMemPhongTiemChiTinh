using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000035 RID: 53
	internal class JNST
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00013970 File Offset: 0x00011B70
		internal JNST(bool literal, string text, MaskedValidation maskedValidation, bool useCompatibleTextRendering)
		{
			this.a = new JNSQ(!useCompatibleTextRendering);
			this.a.b(true);
			this.a = maskedValidation;
			if (literal || text.Length == 0)
			{
				this.a = PortionType.Literal;
				this.a = text;
			}
			else
			{
				this.b = text;
				if (text.StartsWith(global::a.a("ᒶᒶᒶᒶ")))
				{
					this.a = PortionType.MonthName;
				}
				else if (text.StartsWith(global::a.a("ᒶᒶᒶ")))
				{
					this.a = PortionType.MonthAbbreviated;
				}
				else if (text.StartsWith(global::a.a("ᒶ")))
				{
					this.a = PortionType.Month;
				}
				else if (text.StartsWith(global::a.a("ᓍᓍᓍ")))
				{
					this.a = PortionType.DayOfWeek;
				}
				else if (text.StartsWith(global::a.a("ᓍ")))
				{
					this.a = PortionType.Day;
				}
				else if (text.StartsWith(global::a.a("ᓢ")))
				{
					this.a = PortionType.Year;
				}
				else if (text.StartsWith(global::a.a("ᓑ")))
				{
					this.a = PortionType.Hour12;
				}
				else if (text.StartsWith(global::a.a("ᒱ")))
				{
					this.a = PortionType.Hour24;
				}
				else if (text.StartsWith(global::a.a("ᓖ")))
				{
					this.a = PortionType.Minute;
				}
				else if (text.StartsWith(global::a.a("ᓜ")))
				{
					this.a = PortionType.Second;
				}
				else if (text.StartsWith(global::a.a("ᓝ")))
				{
					this.a = PortionType.AMPM;
				}
				else if (text.StartsWith(global::a.a("ᒘ")))
				{
					this.a = PortionType.DateSeparator;
					this.a = DateTimeFormatInfo.CurrentInfo.DateSeparator;
				}
				else if (text.StartsWith(global::a.a("ᒣ")))
				{
					this.a = DateTimeFormatInfo.CurrentInfo.TimeSeparator;
					this.a = PortionType.TimeSeparator;
				}
			}
			PortionType portionType = this.a;
			switch (portionType)
			{
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
			case PortionType.DayOfWeek:
				break;
			case PortionType.Day:
			case PortionType.Year:
				goto IL_262;
			default:
				switch (portionType)
				{
				case PortionType.DateSeparator:
				case PortionType.TimeSeparator:
				case PortionType.Literal:
					break;
				default:
					goto IL_262;
				}
				break;
			}
			this.a.a(StringAlignment.Center);
			return;
			IL_262:
			this.a.a(StringAlignment.Far);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00013BEC File Offset: 0x00011DEC
		public bool a()
		{
			PortionType portionType = this.a;
			switch (portionType)
			{
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				return this.c.Length == this.a.Length || (this.c.Length == 2 && !char.IsLetter(this.c, 0) && !char.IsLetter(this.c, 1));
			case PortionType.Day:
				break;
			case PortionType.Year:
				return this.c.Length == 4;
			default:
				if (portionType == PortionType.AMPM)
				{
					return this.c.ToUpper() == DateTimeFormatInfo.CurrentInfo.AMDesignator.ToUpper() || this.c.ToUpper() == DateTimeFormatInfo.CurrentInfo.PMDesignator.ToUpper();
				}
				break;
			}
			return this.c.Length == 2;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00013CD7 File Offset: 0x00011ED7
		public void a(Graphics A_1, Font A_2, int A_3, int A_4, int A_5, DateTime A_6)
		{
			this.b(A_1, A_2, A_3, A_4, A_5, A_6);
			this.a.X = this.a.X - this.a.Width;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00013D08 File Offset: 0x00011F08
		public void b(Graphics A_1, Font A_2, int A_3, int A_4, int A_5, DateTime A_6)
		{
			float num = 0f;
			switch (this.a)
			{
			case PortionType.Month:
			case PortionType.Day:
			case PortionType.Hour12:
			case PortionType.Hour24:
			case PortionType.Minute:
			case PortionType.Second:
				num = this.a.a(A_1, global::a.a("ᒙᒙ"), A_2, 0).Width;
				break;
			case PortionType.MonthAbbreviated:
			{
				string[] array = DateTimeFormatInfo.CurrentInfo.AbbreviatedMonthNames;
				for (int i = 0; i < array.Length; i++)
				{
					float width = this.a.a(A_1, array[i], A_2, 0).Width;
					if (width > num)
					{
						num = width;
					}
				}
				break;
			}
			case PortionType.MonthName:
			{
				string[] array = DateTimeFormatInfo.CurrentInfo.MonthNames;
				for (int j = 0; j < array.Length; j++)
				{
					float width = this.a.a(A_1, array[j], A_2, 0).Width;
					if (width > num)
					{
						num = width;
					}
				}
				break;
			}
			case PortionType.Year:
				if (this.a)
				{
					num = this.a.a(A_1, global::a.a("ᒙᒙᒙᒙ"), A_2, 0).Width;
				}
				else
				{
					num = this.a.a(A_1, this.a(DateTime.Now, false), A_2, 0).Width;
				}
				break;
			case PortionType.DayOfWeek:
			{
				string[] array2;
				if (this.b == global::a.a("ᓍᓍᓍ"))
				{
					array2 = DateTimeFormatInfo.CurrentInfo.AbbreviatedDayNames;
				}
				else
				{
					array2 = DateTimeFormatInfo.CurrentInfo.DayNames;
				}
				for (int k = 0; k < array2.Length; k++)
				{
					float width2 = this.a.a(A_1, array2[k], A_2, 0).Width;
					if (width2 > num)
					{
						num = width2;
					}
				}
				break;
			}
			case PortionType.AMPM:
			{
				string text = this.a(new DateTime(2000, 1, 1, 1, 0, 0), false);
				float num2 = 0f;
				float num3 = 0f;
				if (text != null && text.Length > 0)
				{
					num2 = this.a.a(A_1, text, A_2, 0).Width;
				}
				text = this.a(new DateTime(2000, 1, 1, 13, 0, 0), false);
				if (text != null && text.Length > 0)
				{
					num3 = this.a.a(A_1, text, A_2, 0).Width;
				}
				if (num3 > num2)
				{
					num = num3;
				}
				else
				{
					num = num2;
				}
				break;
			}
			case PortionType.DateSeparator:
			case PortionType.TimeSeparator:
			case PortionType.Literal:
				num = this.a.a(A_1, this.a, A_2, 0).Width;
				break;
			}
			num = (float)Math.Round((double)num, 0);
			this.a = new Rectangle(A_3, A_4, (int)num, A_5);
			this.a.c();
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00013FCD File Offset: 0x000121CD
		public PortionType a()
		{
			return this.a;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00013FD5 File Offset: 0x000121D5
		public void a(PortionType A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00013FE0 File Offset: 0x000121E0
		public bool b()
		{
			PortionType portionType = this.a;
			if (portionType != PortionType.DayOfWeek)
			{
				switch (portionType)
				{
				case PortionType.DateSeparator:
				case PortionType.TimeSeparator:
				case PortionType.Literal:
					break;
				default:
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00014014 File Offset: 0x00012214
		public DateTime a(DateTime A_1, JNSK A_2, DateTime A_3)
		{
			int num = A_1.Year;
			int num2 = A_1.Month;
			int num3 = A_1.Day;
			int num4 = A_1.Hour;
			int num5 = A_1.Minute;
			int num6 = A_1.Second;
			switch (this.a)
			{
			case PortionType.Month:
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				num2 += A_2.b;
				if (num2 > DateTimeFormatInfo.CurrentInfo.Calendar.GetMonthsInYear(num))
				{
					num2 -= DateTimeFormatInfo.CurrentInfo.Calendar.GetMonthsInYear(num);
				}
				break;
			case PortionType.Day:
				num3 += A_2.c;
				if (num3 > DateTime.DaysInMonth(num, num2))
				{
					num3 -= DateTime.DaysInMonth(num, num2);
				}
				break;
			case PortionType.Year:
				num += A_2.a;
				if (num > A_3.Year)
				{
					num = A_3.Year;
				}
				this.a = num;
				break;
			case PortionType.Hour12:
				if (num4 < 12)
				{
					num4 += A_2.d;
				}
				else
				{
					num4 += A_2.d;
					if (num4 > 23)
					{
						num4 = 0;
					}
				}
				break;
			case PortionType.Hour24:
				num4 += A_2.d;
				if (num4 > 23)
				{
					num4 -= 24;
				}
				break;
			case PortionType.Minute:
				num5 += A_2.e;
				if (num5 > 59)
				{
					num5 -= 60;
				}
				break;
			case PortionType.Second:
				num6 += A_2.f;
				if (num6 > 59)
				{
					num6 -= 60;
				}
				break;
			case PortionType.AMPM:
				if (num4 < 12)
				{
					num4 += 12;
				}
				else
				{
					num4 -= 12;
				}
				break;
			}
			if (num3 > DateTime.DaysInMonth(num, num2))
			{
				num3 = DateTime.DaysInMonth(num, num2);
			}
			return new DateTime(num, num2, num3, num4, num5, num6);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000141C0 File Offset: 0x000123C0
		public DateTime b(DateTime A_1, JNSK A_2, DateTime A_3)
		{
			int num = A_1.Year;
			int num2 = A_1.Month;
			int num3 = A_1.Day;
			int num4 = A_1.Hour;
			int num5 = A_1.Minute;
			int num6 = A_1.Second;
			switch (this.a)
			{
			case PortionType.Month:
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				num2 -= A_2.b;
				if (num2 < 1)
				{
					num2 += 12;
				}
				break;
			case PortionType.Day:
				num3 -= A_2.c;
				if (num3 < 1)
				{
					num3 += DateTime.DaysInMonth(num, num2);
				}
				break;
			case PortionType.Year:
				num -= A_2.a;
				if (num < A_3.Year)
				{
					num = A_3.Year;
				}
				this.a = num;
				break;
			case PortionType.Hour12:
				if (num4 < 12)
				{
					num4 -= A_2.d;
					if (num4 < 0)
					{
						num4 += 24;
					}
				}
				else
				{
					num4 -= A_2.d;
					if (num4 < 0)
					{
						num4 += 12;
					}
				}
				break;
			case PortionType.Hour24:
				num4 -= A_2.d;
				if (num4 < 0)
				{
					num4 += 24;
				}
				break;
			case PortionType.Minute:
				num5 -= A_2.e;
				if (num5 < 0)
				{
					num5 += 60;
				}
				break;
			case PortionType.Second:
				num6 -= A_2.f;
				if (num6 < 0)
				{
					num6 += 60;
				}
				break;
			case PortionType.AMPM:
				if (num4 < 12)
				{
					num4 += 12;
				}
				else
				{
					num4 -= 12;
				}
				break;
			}
			if (num3 > DateTime.DaysInMonth(num, num2))
			{
				num3 = DateTime.DaysInMonth(num, num2);
			}
			return new DateTime(num, num2, num3, num4, num5, num6);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00014348 File Offset: 0x00012548
		public string a()
		{
			return this.a;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00014350 File Offset: 0x00012550
		public void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00014359 File Offset: 0x00012559
		public string b()
		{
			return this.b;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00014361 File Offset: 0x00012561
		public void b(string A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001436C File Offset: 0x0001256C
		public string a(DateTime A_1, bool A_2)
		{
			if (this.b && (this.a || this.a == MaskedValidation.OnLeave))
			{
				return this.a;
			}
			if (A_2 && this.a != PortionType.Literal && this.a != PortionType.DateSeparator && this.a != PortionType.TimeSeparator)
			{
				return global::a.a("");
			}
			PortionType portionType = this.a;
			if (portionType != PortionType.Year)
			{
				switch (portionType)
				{
				case PortionType.DateSeparator:
				case PortionType.TimeSeparator:
				case PortionType.Literal:
					return this.a;
				}
			}
			else if (this.a)
			{
				return this.a.ToString(Application.CurrentCulture);
			}
			if (this.b.Length == 1)
			{
				return A_1.ToString(global::a.a("ᒎ") + this.b, Application.CurrentCulture);
			}
			return A_1.ToString(this.b, Application.CurrentCulture);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001444C File Offset: 0x0001264C
		public void a(DateTime A_1)
		{
			this.c = global::a.a("");
			switch (this.a)
			{
			case PortionType.Month:
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				this.a = A_1.Month;
				break;
			case PortionType.Day:
				this.a = A_1.Day;
				break;
			case PortionType.Year:
				this.a = DateTimeFormatInfo.CurrentInfo.Calendar.GetYear(A_1);
				if (!this.b)
				{
					this.c = this.a.ToString(Application.CurrentCulture);
					this.a = this.c;
				}
				break;
			case PortionType.Hour12:
				this.a = A_1.Hour;
				if (this.a > 12)
				{
					this.a -= 12;
				}
				break;
			case PortionType.Hour24:
				this.a = A_1.Hour;
				break;
			case PortionType.Minute:
				this.a = A_1.Minute;
				break;
			case PortionType.Second:
				this.a = A_1.Second;
				break;
			case PortionType.AMPM:
				if (A_1.Hour < 12)
				{
					this.a = 0;
				}
				else
				{
					this.a = 1;
				}
				break;
			}
			this.a = A_1;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001458A File Offset: 0x0001278A
		public MaskedValidation a()
		{
			return this.a;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00014592 File Offset: 0x00012792
		public void a(MaskedValidation A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001459B File Offset: 0x0001279B
		public bool c()
		{
			return this.a;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000145A3 File Offset: 0x000127A3
		public void a(bool A_1)
		{
			if (!this.b())
			{
				return;
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == MaskedValidation.OnChange)
				{
					this.b = false;
				}
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000145D0 File Offset: 0x000127D0
		public DateTime a(DateTime A_1)
		{
			if (this.b)
			{
				DateTime result = A_1;
				switch (this.a)
				{
				case PortionType.Month:
				case PortionType.MonthAbbreviated:
				case PortionType.MonthName:
					if (this.a <= 0 || this.a >= 13)
					{
						return result;
					}
					try
					{
						return new DateTime(A_1.Year, this.a, A_1.Day, A_1.Hour, A_1.Minute, A_1.Second);
					}
					catch
					{
						result = new DateTime(A_1.Year, this.a, DateTime.DaysInMonth(A_1.Year, this.a), A_1.Hour, A_1.Minute, A_1.Second);
						return result;
					}
					break;
				case PortionType.Day:
					if (this.a > 0 && this.a <= DateTime.DaysInMonth(A_1.Year, A_1.Month))
					{
						result = new DateTime(A_1.Year, A_1.Month, this.a, A_1.Hour, A_1.Minute, A_1.Second);
						return result;
					}
					return result;
				case PortionType.Year:
				{
					int year = A_1.Year;
					if (this.c.Length > 0)
					{
						try
						{
							int year2 = int.Parse(this.c);
							this.a = CultureInfo.CurrentCulture.Calendar.ToFourDigitYear(year2);
							year = CultureInfo.CurrentCulture.Calendar.ToDateTime(this.a, 1, 1, A_1.Hour, A_1.Minute, A_1.Second, 0).Year;
						}
						catch
						{
						}
					}
					try
					{
						result = new DateTime(year, A_1.Month, A_1.Day, A_1.Hour, A_1.Minute, A_1.Second);
					}
					catch
					{
						result = new DateTime(year, A_1.Month, DateTime.DaysInMonth(year, A_1.Month), A_1.Hour, A_1.Minute, A_1.Second);
					}
					return result;
				}
				case PortionType.DayOfWeek:
					return result;
				case PortionType.Hour12:
					if (this.a <= 0 || this.a >= 13)
					{
						return result;
					}
					if (A_1.Hour <= 11)
					{
						result = new DateTime(A_1.Year, A_1.Month, A_1.Day, this.a, A_1.Minute, A_1.Second);
						return result;
					}
					if (this.a == 12)
					{
						result = new DateTime(A_1.Year, A_1.Month, A_1.Day, 12, A_1.Minute, A_1.Second);
						return result;
					}
					result = new DateTime(A_1.Year, A_1.Month, A_1.Day, this.a + 12, A_1.Minute, A_1.Second);
					return result;
				case PortionType.Hour24:
					if (this.a >= 0 && this.a < 24)
					{
						result = new DateTime(A_1.Year, A_1.Month, A_1.Day, this.a, A_1.Minute, A_1.Second);
						return result;
					}
					return result;
				case PortionType.Minute:
					if (this.a >= 0 && this.a < 60)
					{
						result = new DateTime(A_1.Year, A_1.Month, A_1.Day, A_1.Hour, this.a, A_1.Second);
						return result;
					}
					return result;
				case PortionType.Second:
					break;
				case PortionType.AMPM:
					if (this.a == 0)
					{
						if (A_1.Hour > 11)
						{
							result = new DateTime(A_1.Year, A_1.Month, A_1.Day, A_1.Hour - 12, A_1.Minute, A_1.Second);
							return result;
						}
						return result;
					}
					else
					{
						if (A_1.Hour < 12)
						{
							result = new DateTime(A_1.Year, A_1.Month, A_1.Day, A_1.Hour + 12, A_1.Minute, A_1.Second);
							return result;
						}
						return result;
					}
					break;
				default:
					return result;
				}
				if (this.a >= 0 && this.a < 60)
				{
					result = new DateTime(A_1.Year, A_1.Month, A_1.Day, A_1.Hour, A_1.Minute, this.a);
				}
				return result;
			}
			return A_1;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00014A60 File Offset: 0x00012C60
		public bool d()
		{
			return this.b;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00014A68 File Offset: 0x00012C68
		public void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00014A71 File Offset: 0x00012C71
		public int a()
		{
			return this.a;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00014A79 File Offset: 0x00012C79
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00014A84 File Offset: 0x00012C84
		public bool a(char A_1, DateTime A_2)
		{
			bool flag = false;
			PortionType portionType = this.a;
			switch (portionType)
			{
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				flag = this.c(A_1, A_2);
				if (flag)
				{
					try
					{
						if (this.a == PortionType.MonthName)
						{
							this.a = DateTimeFormatInfo.CurrentInfo.MonthNames[this.a - 1];
						}
						else
						{
							this.a = DateTimeFormatInfo.CurrentInfo.AbbreviatedMonthNames[this.a - 1];
						}
						break;
					}
					catch
					{
						break;
					}
				}
				flag = this.b(A_1, A_2);
				break;
			default:
				if (portionType == PortionType.AMPM)
				{
					flag = this.d(A_1, A_2);
				}
				else
				{
					flag = this.c(A_1, A_2);
				}
				break;
			}
			if (flag)
			{
				this.b = true;
			}
			return flag;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00014B38 File Offset: 0x00012D38
		private bool b(char A_1, DateTime A_2)
		{
			string text = this.c + A_1;
			text = text.ToUpper();
			string[] array;
			if (this.a == PortionType.MonthAbbreviated)
			{
				array = DateTimeFormatInfo.CurrentInfo.AbbreviatedMonthNames;
			}
			else
			{
				array = DateTimeFormatInfo.CurrentInfo.MonthNames;
			}
			int num = this.a;
			if (num < 0)
			{
				num = 0;
			}
			for (int i = num; i < array.Length; i++)
			{
				if (array[i].ToUpper().StartsWith(text))
				{
					this.a = i + 1;
					this.a = array[i];
					this.c = text;
					return true;
				}
			}
			for (int j = 0; j < num; j++)
			{
				if (array[j].ToUpper().StartsWith(text))
				{
					this.a = j + 1;
					this.a = array[j];
					this.c = text;
					return true;
				}
			}
			if (this.c == global::a.a(""))
			{
				return false;
			}
			this.c = global::a.a("");
			return this.b(A_1, A_2);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00014C34 File Offset: 0x00012E34
		private bool c(char A_1, DateTime A_2)
		{
			if (!char.IsDigit(A_1))
			{
				return false;
			}
			string a_ = this.c + A_1;
			if (!this.a(a_))
			{
				a_ = A_1.ToString();
				return this.a(a_);
			}
			return true;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00014C78 File Offset: 0x00012E78
		private bool a(string A_1)
		{
			if (A_1 == global::a.a("ᒙ"))
			{
				this.c = global::a.a("ᒙ");
				this.a = global::a.a("ᒙ");
				return true;
			}
			int a_ = this.a;
			try
			{
				a_ = int.Parse(A_1);
			}
			catch
			{
			}
			if (this.a(a_))
			{
				this.a = a_;
				this.c = A_1;
				this.a = this.c;
				return true;
			}
			return false;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00014D04 File Offset: 0x00012F04
		private bool a(int A_1)
		{
			switch (this.a)
			{
			case PortionType.Month:
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				return A_1 > 0 && A_1 < 13;
			case PortionType.Day:
				if (this.a == MaskedValidation.OnLeave)
				{
					return A_1 > 0 && A_1 <= 31;
				}
				return A_1 > 0 && A_1 <= DateTime.DaysInMonth(this.a.Year, this.a.Month);
			case PortionType.Year:
				return A_1 > 0 && A_1 < 10000;
			case PortionType.Hour12:
				return A_1 > 0 && A_1 < 13;
			case PortionType.Hour24:
				return A_1 >= 0 && A_1 < 24;
			case PortionType.Minute:
			case PortionType.Second:
				return A_1 >= 0 && A_1 <= 59;
			}
			return false;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00014DCC File Offset: 0x00012FCC
		private DateTime b(DateTime A_1)
		{
			if (A_1.Hour > 11)
			{
				return A_1.AddHours(-12.0);
			}
			return A_1;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00014DEB File Offset: 0x00012FEB
		private DateTime c(DateTime A_1)
		{
			if (A_1.Hour < 12)
			{
				return A_1.AddHours(12.0);
			}
			return A_1;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00014E0C File Offset: 0x0001300C
		private bool d(char A_1, DateTime A_2)
		{
			string value = this.c + char.ToUpper(A_1);
			if (DateTimeFormatInfo.CurrentInfo.AMDesignator.ToUpper().StartsWith(value))
			{
				this.a = 0;
				this.c = value;
				this.a = DateTimeFormatInfo.CurrentInfo.AMDesignator;
				return true;
			}
			if (DateTimeFormatInfo.CurrentInfo.PMDesignator.ToUpper().StartsWith(value))
			{
				this.a = 1;
				this.c = value;
				this.a = DateTimeFormatInfo.CurrentInfo.PMDesignator;
				return true;
			}
			if (this.c.Length <= 0)
			{
				return false;
			}
			value = new string(char.ToUpper(A_1), 1);
			if (DateTimeFormatInfo.CurrentInfo.AMDesignator.ToUpper().StartsWith(value))
			{
				this.a = 0;
				this.c = value;
				this.a = DateTimeFormatInfo.CurrentInfo.AMDesignator;
				return true;
			}
			if (DateTimeFormatInfo.CurrentInfo.PMDesignator.ToUpper().StartsWith(value))
			{
				this.a = 1;
				this.c = value;
				this.a = DateTimeFormatInfo.CurrentInfo.PMDesignator;
				return true;
			}
			return false;
		}

		// Token: 0x040001AA RID: 426
		public Rectangle a;

		// Token: 0x040001AB RID: 427
		private JNSQ a;

		// Token: 0x040001AC RID: 428
		private PortionType a;

		// Token: 0x040001AD RID: 429
		private string a = global::a.a("");

		// Token: 0x040001AE RID: 430
		private string b = global::a.a("");

		// Token: 0x040001AF RID: 431
		private DateTime a;

		// Token: 0x040001B0 RID: 432
		private MaskedValidation a;

		// Token: 0x040001B1 RID: 433
		private bool a;

		// Token: 0x040001B2 RID: 434
		private bool b;

		// Token: 0x040001B3 RID: 435
		private string c = global::a.a("");

		// Token: 0x040001B4 RID: 436
		private int a;
	}
}
