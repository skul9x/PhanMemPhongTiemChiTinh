using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000013 RID: 19
	internal class JNSW
	{
		// Token: 0x0600050B RID: 1291 RVA: 0x00031A40 File Offset: 0x0002FC40
		internal static Color a(Color A_0, Color A_1, int A_2)
		{
			if (A_2 > 100)
			{
				A_2 = 100;
			}
			int num = (int)A_0.R * (100 - A_2) / 100 + (int)A_1.R * A_2 / 100;
			int num2 = (int)A_0.G * (100 - A_2) / 100 + (int)A_1.G * A_2 / 100;
			int num3 = (int)A_0.B * (100 - A_2) / 100 + (int)A_1.B * A_2 / 100;
			if (num > 255)
			{
				num = 255;
			}
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num3 > 255)
			{
				num3 = 255;
			}
			return Color.FromArgb(num, num2, num3);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00031AE0 File Offset: 0x0002FCE0
		internal static Graphics a(IntPtr A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Graphics result;
			try
			{
				result = Graphics.FromHdc(A_0);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00031B1C File Offset: 0x0002FD1C
		internal static void a(Control A_0, bool A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionClipboard.AllClipboard);
			uipermission.Assert();
			try
			{
				A_0.AllowDrop = A_1;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00031B58 File Offset: 0x0002FD58
		internal static void b(Control A_0, bool A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				A_0.Capture = A_1;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00031B94 File Offset: 0x0002FD94
		internal static void a(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				A_0.Focus();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00031BD0 File Offset: 0x0002FDD0
		internal static Control a(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Control parent;
			try
			{
				parent = A_0.Parent;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return parent;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00031C0C File Offset: 0x0002FE0C
		internal static int a(ImageList A_0, int A_1, string A_2)
		{
			if (A_0 != null)
			{
				if (A_2.Length > 0)
				{
					if (A_0.Images.ContainsKey(A_2))
					{
						return A_0.Images.IndexOfKey(A_2);
					}
				}
				else if (A_1 >= 0 && A_1 < A_0.Images.Count)
				{
					return A_1;
				}
			}
			return -1;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00031C4C File Offset: 0x0002FE4C
		public static Bitmap a(Bitmap A_0)
		{
			Bitmap result;
			try
			{
				if (A_0 != null)
				{
					A_0.MakeTransparent(Color.Magenta);
				}
				result = A_0;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00031C84 File Offset: 0x0002FE84
		public static DateTime a(DateTime A_0, ScheduleDayOfWeek A_1, DateTime A_2)
		{
			DayOfWeek dayOfWeek = JNSW.a(A_1, (int)A_2.DayOfWeek);
			for (int i = 0; i < 8; i++)
			{
				DateTime result = A_0.AddDays((double)i);
				if (result.DayOfWeek == dayOfWeek)
				{
					return result;
				}
			}
			return A_0;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00031CC4 File Offset: 0x0002FEC4
		public static DateTime a(DateTime A_0, ScheduleDayOfWeek A_1)
		{
			DayOfWeek dayOfWeek = JNSW.a(A_1, (int)A_0.DayOfWeek);
			for (int i = 0; i < 8; i++)
			{
				DateTime result = A_0.AddDays((double)(-(double)i));
				if (result.DayOfWeek == dayOfWeek)
				{
					return result;
				}
			}
			return A_0;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00031D08 File Offset: 0x0002FF08
		internal static DayOfWeek a(ScheduleDayOfWeek A_0)
		{
			if (A_0 <= ScheduleDayOfWeek.Wednesday)
			{
				switch (A_0)
				{
				case ScheduleDayOfWeek.Sunday:
					return DayOfWeek.Sunday;
				case ScheduleDayOfWeek.Monday:
					return DayOfWeek.Monday;
				case ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday:
					break;
				case ScheduleDayOfWeek.Tuesday:
					return DayOfWeek.Tuesday;
				default:
					if (A_0 == ScheduleDayOfWeek.Wednesday)
					{
						return DayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_0 == ScheduleDayOfWeek.Thursday)
				{
					return DayOfWeek.Thursday;
				}
				if (A_0 == ScheduleDayOfWeek.Friday)
				{
					return DayOfWeek.Friday;
				}
				if (A_0 == ScheduleDayOfWeek.Saturday)
				{
					return DayOfWeek.Saturday;
				}
			}
			return DayOfWeek.Sunday;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00031D5C File Offset: 0x0002FF5C
		internal static DayOfWeek a(ScheduleDayOfWeek A_0, int A_1)
		{
			for (int i = A_1; i < 7; i++)
			{
				DayOfWeek dayOfWeek = (DayOfWeek)i;
				ScheduleDayOfWeek scheduleDayOfWeek = JNSW.a(dayOfWeek);
				if ((A_0 & scheduleDayOfWeek) != (ScheduleDayOfWeek)0)
				{
					return dayOfWeek;
				}
			}
			for (int j = 0; j > A_1; j--)
			{
				DayOfWeek dayOfWeek2 = (DayOfWeek)j;
				ScheduleDayOfWeek scheduleDayOfWeek2 = JNSW.a(dayOfWeek2);
				if ((A_0 & scheduleDayOfWeek2) != (ScheduleDayOfWeek)0)
				{
					return dayOfWeek2;
				}
			}
			return DayOfWeek.Sunday;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00031DA8 File Offset: 0x0002FFA8
		internal static bool a(DateTime A_0, DateTime A_1, ScheduleDayOfWeek A_2)
		{
			return JNSW.a(A_0, A_2).AddDays(7.0).Date > A_1.Date;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		internal static Office2007ColorScheme a(Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Office2007ColorScheme.Blue:
				return Office2007ColorScheme.Blue;
			case Office2007ColorScheme.Silver:
				return Office2007ColorScheme.Silver;
			case Office2007ColorScheme.Black:
				return Office2007ColorScheme.Black;
			case Office2007ColorScheme.Custom:
				return Office2007ColorScheme.Custom;
			default:
				return Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00031E1C File Offset: 0x0003001C
		internal static Office2007ColorScheme a(Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Office2007ColorScheme.Blue:
				return Office2007ColorScheme.Blue;
			case Office2007ColorScheme.Silver:
				return Office2007ColorScheme.Silver;
			case Office2007ColorScheme.Black:
				return Office2007ColorScheme.Black;
			case Office2007ColorScheme.Custom:
				return Office2007ColorScheme.Custom;
			default:
				return Office2007ColorScheme.Default;
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00031E50 File Offset: 0x00030050
		internal static DateTime a(DateTime A_0, ScheduleDayOfWeek A_1, OccurrenceInMonth A_2, ScheduleDayOfWeek A_3)
		{
			int num = 0;
			DateTime dateTime = new DateTime(A_0.Year, A_0.Month, 1);
			int num2 = DateTime.DaysInMonth(A_0.Year, A_0.Month);
			DateTime dateTime2 = DateTime.MinValue;
			ScheduleDayOfWeek scheduleDayOfWeek = ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday | ScheduleDayOfWeek.Saturday;
			if (A_2 == OccurrenceInMonth.Last && A_1 == scheduleDayOfWeek)
			{
				return dateTime.AddDays((double)(num2 - 1));
			}
			DateTime minValue = DateTime.MinValue;
			for (int i = 0; i < num2; i++)
			{
				A_0 = dateTime.AddDays((double)i);
				if ((JNSW.a(A_0.DayOfWeek) & A_1) != (ScheduleDayOfWeek)0)
				{
					num++;
					if (num == (int)A_2)
					{
						if (A_2 != OccurrenceInMonth.Last)
						{
							return A_0;
						}
						dateTime2 = A_0;
					}
					else if (num == 4 && A_2 == OccurrenceInMonth.Last)
					{
						dateTime2 = A_0;
					}
				}
			}
			if (A_2 == OccurrenceInMonth.Last && dateTime2 != DateTime.MinValue)
			{
				return dateTime2;
			}
			return A_0;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00031F0C File Offset: 0x0003010C
		internal static OccurrenceInMonth a(DateTime A_0, ScheduleDayOfWeek A_1)
		{
			int num = 0;
			DateTime dateTime = new DateTime(A_0.Year, A_0.Month, 1);
			int num2 = DateTime.DaysInMonth(A_0.Year, A_0.Month);
			for (int i = 0; i <= num2; i++)
			{
				DateTime d = dateTime.AddDays((double)i);
				if ((JNSW.a(d.DayOfWeek) & A_1) != (ScheduleDayOfWeek)0)
				{
					num++;
					if (d == A_0.Date)
					{
						break;
					}
				}
			}
			return (OccurrenceInMonth)num;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00031F84 File Offset: 0x00030184
		internal static ScheduleDayOfWeek a(DayOfWeek A_0)
		{
			switch (A_0)
			{
			case DayOfWeek.Monday:
				return ScheduleDayOfWeek.Monday;
			case DayOfWeek.Tuesday:
				return ScheduleDayOfWeek.Tuesday;
			case DayOfWeek.Wednesday:
				return ScheduleDayOfWeek.Wednesday;
			case DayOfWeek.Thursday:
				return ScheduleDayOfWeek.Thursday;
			case DayOfWeek.Friday:
				return ScheduleDayOfWeek.Friday;
			case DayOfWeek.Saturday:
				return ScheduleDayOfWeek.Saturday;
			default:
				return ScheduleDayOfWeek.Sunday;
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00031FC8 File Offset: 0x000301C8
		public static bool a(DateRange A_0, ScheduleDayOfWeek A_1, ScheduleHourRange A_2)
		{
			TimeSpan startTime = A_2.StartTime;
			TimeSpan endTime = A_2.EndTime;
			ScheduleDayOfWeek scheduleDayOfWeek = JNSW.a(A_0.Start.DayOfWeek);
			if ((A_1 & scheduleDayOfWeek) != (ScheduleDayOfWeek)0)
			{
				double totalDays = A_0.End.Subtract(A_0.Start).TotalDays;
				if (totalDays < 1.0 && A_0.End.Date > A_0.Start.Date && A_0.End.TimeOfDay >= A_0.Start.TimeOfDay)
				{
					return true;
				}
				if (totalDays >= 1.0)
				{
					return true;
				}
				TimeSpan timeOfDay = A_0.End.TimeOfDay;
				if (timeOfDay == TimeSpan.Zero && A_0.End.Date > A_0.Start.Date)
				{
					timeOfDay = new TimeSpan(1, 0, 0, 0);
				}
				if (A_0.Start.TimeOfDay >= startTime && timeOfDay <= endTime)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00032104 File Offset: 0x00030304
		public static string a(ScheduleDayOfWeek A_0)
		{
			string text = global::a.a("");
			if ((A_0 & ScheduleDayOfWeek.Monday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᒶᓘᓗᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & ScheduleDayOfWeek.Tuesday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᒽᓞᓎᓜᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & ScheduleDayOfWeek.Wednesday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᓀᓎᓍᓗᓎᓜᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & ScheduleDayOfWeek.Thursday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᒽᓑᓞᓛᓜᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & ScheduleDayOfWeek.Friday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᒯᓛᓒᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & ScheduleDayOfWeek.Saturday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᒼᓊᓝᓞᓛᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & ScheduleDayOfWeek.Sunday) != (ScheduleDayOfWeek)0)
			{
				text += global::a.a("ᒼᓞᓗᓍᓊᓢᒕᒉ");
			}
			return text.Remove(text.Length - 2, 2);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x000321CC File Offset: 0x000303CC
		public static string a(WorkingHourRecurrencePattern A_0)
		{
			string text = global::a.a("ᒸᓌᓌᓞᓛᓜᒉᓎᓟᓎᓛᓢᒉ");
			switch (A_0.RecurrenceType)
			{
			case RecurrenceType.Daily:
				switch (A_0.DailyRecurrenceMode)
				{
				case DailyRecurrenceMode.UseInterval:
					if (A_0.Interval == 1)
					{
						text += global::a.a("ᓍᓊᓢ");
					}
					else
					{
						text = text + A_0.Interval + global::a.a("ᒉᓍᓊᓢᓜ");
					}
					break;
				case DailyRecurrenceMode.WeekDays:
					text += global::a.a("ᓠᓎᓎᓔᓍᓊᓢ");
					break;
				case DailyRecurrenceMode.WeekendDays:
					text += global::a.a("ᓠᓎᓎᓔᓎᓗᓍᒉᓍᓊᓢ");
					break;
				}
				break;
			case RecurrenceType.Weekly:
				if (A_0.Interval > 1)
				{
					text = text + A_0.Interval + global::a.a("ᒉᓠᓎᓎᓔᓜᒉᓘᓗᒉ");
				}
				text += JNSW.a(A_0.DayOfWeek);
				break;
			case RecurrenceType.Monthly:
				if (A_0.Interval > 1)
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						global::a.a("ᓍᓊᓢᒉ"),
						A_0.DayOfMonth,
						global::a.a("ᒉᓘᓏᒉᓎᓟᓎᓛᓢᒉᓖᓘᓗᓝᓑ")
					});
				}
				else
				{
					object obj2 = text;
					text = string.Concat(new object[]
					{
						obj2,
						global::a.a("ᓍᓊᓢᒉ"),
						A_0.DayOfMonth,
						global::a.a("ᒉᓘᓏᒉᓎᓟᓎᓛᓢᒉ"),
						A_0.Interval,
						global::a.a("ᒉᓖᓘᓗᓝᓑᓜ")
					});
				}
				break;
			case RecurrenceType.MontNth:
			{
				object obj3 = text;
				text = string.Concat(new object[]
				{
					obj3,
					A_0.OccurrenceInMonth,
					global::a.a("ᒉ"),
					JNSW.a(A_0.DayOfWeek)
				});
				if (A_0.Interval > 1)
				{
					text += global::a.a("ᒉᓘᓏᒉᓎᓟᓎᓛᓢᒉᓖᓘᓗᓝᓑ");
				}
				else
				{
					object obj4 = text;
					text = string.Concat(new object[]
					{
						obj4,
						global::a.a("ᒉᓘᓏᒉᓎᓟᓎᓛᓢᒉ"),
						A_0.Interval,
						global::a.a("ᒉᓖᓘᓗᓝᓑᓜ")
					});
				}
				break;
			}
			case RecurrenceType.Yearly:
			{
				object obj5 = text;
				text = string.Concat(new object[]
				{
					obj5,
					DateTimeFormatInfo.CurrentInfo.GetMonthName(A_0.MonthOfYear),
					global::a.a("ᒉ"),
					A_0.DayOfMonth
				});
				break;
			}
			case RecurrenceType.YearNth:
			{
				object obj6 = text;
				text = string.Concat(new object[]
				{
					obj6,
					A_0.OccurrenceInMonth,
					global::a.a("ᒉ"),
					JNSW.a(A_0.DayOfWeek)
				});
				text = text + global::a.a("ᒉᓘᓏᒉ") + DateTimeFormatInfo.CurrentInfo.GetMonthName(A_0.MonthOfYear);
				break;
			}
			}
			text = text + global::a.a("ᒉᓎᓏᓏᓎᓌᓝᓒᓟᓎᒉ") + A_0.PatternStartDate.ToShortDateString();
			DateTime dateTime = DateTime.Today.Add(A_0.StartTime);
			DateTime dateTime2 = DateTime.Today.Add(A_0.EndTime);
			string text2 = text;
			return string.Concat(new string[]
			{
				text2,
				global::a.a("ᒉᓏᓛᓘᓖᒉ"),
				dateTime.ToShortTimeString(),
				global::a.a("ᒉᓝᓘᒉ"),
				dateTime2.ToShortTimeString()
			});
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00032588 File Offset: 0x00030788
		public static void a(Graphics A_0, Point A_1, int A_2, int A_3, Color A_4, int A_5)
		{
			Size size = new Size(6, 6);
			if (size.Width > 0 && size.Height > 0)
			{
				for (int i = 0; i < 5; i++)
				{
					int num = A_2 + A_3 * i;
					int num2 = num - A_5;
					if (num < 0)
					{
						num = 0;
					}
					if (num2 < 0)
					{
						num2 = 0;
					}
					Color color = Color.FromArgb(num, A_4);
					Color color2 = Color.FromArgb(num2, A_4);
					Rectangle rect = new Rectangle(A_1, size);
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 0f);
					Pen pen = new Pen(linearGradientBrush);
					Point pt = A_1;
					pt.X += 4;
					A_0.DrawLine(pen, A_1, pt);
					pen.Dispose();
					linearGradientBrush.Dispose();
					A_1.Offset(0, 1);
				}
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00032654 File Offset: 0x00030854
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00032708 File Offset: 0x00030908
		public static Rectangle a(Graphics A_0, ScrollBarStyle A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_1 == null || A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				return JNSW.a(A_0, A_1.c(), A_2);
			}
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
			case BorderStyle.Raised:
				pen = A_1.d();
				break;
			case BorderStyle.SunkenLight3D:
				pen = A_1.e();
				break;
			case BorderStyle.Sunken:
				pen = A_1.f();
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
				pen = A_1.e();
				break;
			case BorderStyle.Raised:
				pen = A_1.f();
				break;
			case BorderStyle.SunkenLight3D:
				pen = A_1.d();
				break;
			case BorderStyle.Sunken:
				pen = A_1.d();
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			if (A_3 == BorderStyle.Raised || A_3 == BorderStyle.Sunken)
			{
				A_2.Inflate(-1, -1);
				if (A_3 == BorderStyle.Raised)
				{
					pen = A_1.b();
				}
				else
				{
					pen = A_1.e();
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				if (A_3 == BorderStyle.Raised)
				{
					pen = A_1.e();
				}
				else
				{
					pen = A_1.b();
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			}
			if (A_3 != BorderStyle.None)
			{
				A_2.Inflate(-1, -1);
			}
			return A_2;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00032928 File Offset: 0x00030B28
		public static void a(Graphics A_0, Image A_1, Rectangle A_2, Rectangle A_3)
		{
			int i = A_2.X;
			for (int j = A_2.Y; j < A_2.Bottom; j += A_1.Height)
			{
				while (i < A_2.Right)
				{
					Rectangle destRect = new Rectangle(i, j, A_1.Width, A_1.Height);
					A_0.DrawImage(A_1, destRect, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel);
					i += A_1.Width;
				}
				i = A_2.X;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000329A4 File Offset: 0x00030BA4
		public static void b(Graphics A_0, Image A_1, Rectangle A_2, Rectangle A_3)
		{
			int x = A_2.X + (A_2.Width - A_1.Width) / 2;
			int y = A_2.Y + (A_2.Height - A_1.Height) / 2;
			A_0.DrawImage(A_1, new Rectangle(x, y, A_1.Width, A_1.Height), 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00032A0C File Offset: 0x00030C0C
		public static void c(Graphics A_0, Image A_1, Rectangle A_2, Rectangle A_3)
		{
			A_0.DrawImage(A_1, A_2, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00032A28 File Offset: 0x00030C28
		public static string a(Schedule A_0, object A_1)
		{
			string text = global::a.a("");
			if (A_1 is Schedule)
			{
				Schedule schedule = (Schedule)A_1;
				text = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ");
				if (schedule.Site != null)
				{
					text = text + global::a.a("ᒉᒑ") + schedule.Site.Name + global::a.a("ᒒ");
				}
			}
			else if (A_1 is ScheduleFieldCollection)
			{
				text = global::a.a("ᒯᓒᓎᓕᓍᓜ");
			}
			else if (A_1 is ScheduleAppointmentOwnerCollection)
			{
				text = global::a.a("ᒸᓠᓗᓎᓛᓜ");
			}
			else if (A_1 is ScheduleStoredFilterCollection)
			{
				text = global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ");
			}
			else if (A_1 is ScheduleField)
			{
				ScheduleField scheduleField = (ScheduleField)A_1;
				text = global::a.a("ᓄ") + scheduleField.Index + global::a.a("ᓆ");
				if (scheduleField.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + scheduleField.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is ScheduleAppointmentOwner)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)A_1;
				text = global::a.a("ᓄ") + scheduleAppointmentOwner.Index + global::a.a("ᓆ");
				if (scheduleAppointmentOwner.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + scheduleAppointmentOwner.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is ScheduleFormatConditionCollection)
			{
				text = global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ");
			}
			else if (A_1 is ScheduleFormatCondition)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)A_1;
				text = global::a.a("ᓄ") + scheduleFormatCondition.Index + global::a.a("ᓆ");
				if (scheduleFormatCondition.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + scheduleFormatCondition.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is ScheduleFormatStyle)
			{
				ScheduleFormatStyle scheduleFormatStyle = (ScheduleFormatStyle)A_1;
				if (scheduleFormatStyle.a == A_0)
				{
					text = scheduleFormatStyle.a;
				}
			}
			return text;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00032C52 File Offset: 0x00030E52
		public static bool a(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00032C64 File Offset: 0x00030E64
		public static int a(object A_0, object A_1, IComparer A_2)
		{
			return JNSW.a(A_0, A_1, A_2, true);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00032C70 File Offset: 0x00030E70
		public static int a(object A_0, object A_1, IComparer A_2, bool A_3)
		{
			int result = 0;
			try
			{
				if (A_2 == null)
				{
					if (A_0 == DBNull.Value)
					{
						A_0 = null;
					}
					if (A_1 == DBNull.Value)
					{
						A_1 = null;
					}
					if (A_0 is string && A_1 is string)
					{
						result = string.Compare((string)A_0, (string)A_1, A_3, CultureInfo.CurrentCulture);
					}
					else if (A_0 != null)
					{
						if (A_1 != null)
						{
							if (A_0 is IComparable)
							{
								result = ((IComparable)A_0).CompareTo(A_1);
							}
							else if (A_0 == A_1)
							{
								result = 0;
							}
							else
							{
								result = 1;
							}
						}
						else
						{
							result = 1;
						}
					}
					else if (A_1 != null)
					{
						result = -1;
					}
				}
				else
				{
					result = A_2.Compare(A_0, A_1);
				}
			}
			catch
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00032D18 File Offset: 0x00030F18
		public static bool a(object A_0, object A_1)
		{
			if (!(A_0 is string) || !(A_1 is string))
			{
				return false;
			}
			A_0 = ((string)A_0).ToUpper();
			A_1 = ((string)A_1).ToUpper();
			int num = ((string)A_0).IndexOf((string)A_1);
			return num > -1;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00032D6A File Offset: 0x00030F6A
		public static bool b(object A_0, object A_1)
		{
			if (!(A_0 is string) || !(A_1 is string))
			{
				return false;
			}
			A_0 = ((string)A_0).ToUpper();
			A_1 = ((string)A_1).ToUpper();
			return ((string)A_0).EndsWith((string)A_1);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00032DA9 File Offset: 0x00030FA9
		public static bool c(object A_0, object A_1)
		{
			if (!(A_0 is string) || !(A_1 is string))
			{
				return false;
			}
			A_0 = ((string)A_0).ToUpper();
			A_1 = ((string)A_1).ToUpper();
			return ((string)A_0).StartsWith((string)A_1);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00032DE8 File Offset: 0x00030FE8
		public static Color a(Color A_0, Color A_1, float A_2)
		{
			if (A_0 == Color.Empty)
			{
				return A_1;
			}
			if (A_1 == Color.Empty)
			{
				return A_0;
			}
			float num = (float)A_0.R * A_2 + (float)A_1.R * (1f - A_2);
			int num2 = (int)Math.Round((double)num, 0);
			float num3 = (float)A_0.G * A_2 + (float)A_1.G * (1f - A_2);
			int num4 = (int)Math.Round((double)num3, 0);
			float num5 = (float)A_0.B * A_2 + (float)A_1.B * (1f - A_2);
			int num6 = (int)Math.Round((double)num5, 0);
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num4 > 255)
			{
				num4 = 255;
			}
			if (num6 > 255)
			{
				num6 = 255;
			}
			return Color.FromArgb(num2, num4, num6);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00032EBD File Offset: 0x000310BD
		internal static bool a(VisualStyle A_0)
		{
			return A_0 == VisualStyle.Office2003 || A_0 == VisualStyle.VS2005 || A_0 == VisualStyle.Office2007;
		}

		// Token: 0x040001FF RID: 511
		public const string _Deleted;
	}
}
