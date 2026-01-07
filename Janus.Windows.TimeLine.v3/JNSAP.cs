using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200001B RID: 27
	internal class JNSAP
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x00021C60 File Offset: 0x0001FE60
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

		// Token: 0x060004A9 RID: 1193 RVA: 0x00021D00 File Offset: 0x0001FF00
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

		// Token: 0x060004AA RID: 1194 RVA: 0x00021D34 File Offset: 0x0001FF34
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

		// Token: 0x060004AB RID: 1195 RVA: 0x00021D68 File Offset: 0x0001FF68
		internal static DateTime a(DateTime A_0, DayOfWeek A_1)
		{
			int dayOfWeek = (int)A_0.DayOfWeek;
			int num;
			if (dayOfWeek > (int)A_1)
			{
				num = 6 - (dayOfWeek - (int)A_1);
			}
			else if (dayOfWeek == (int)A_1)
			{
				num = 6;
			}
			else
			{
				num = A_1 - (DayOfWeek)dayOfWeek - 1;
			}
			return A_0.AddDays((double)num);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00021DA4 File Offset: 0x0001FFA4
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

		// Token: 0x060004AD RID: 1197 RVA: 0x00021DE0 File Offset: 0x0001FFE0
		internal static bool a(VisualStyle A_0)
		{
			return A_0 == VisualStyle.Office2003 || A_0 == VisualStyle.VS2005 || A_0 == VisualStyle.Office2007;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00021DF4 File Offset: 0x0001FFF4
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

		// Token: 0x060004AF RID: 1199 RVA: 0x00021E30 File Offset: 0x00020030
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

		// Token: 0x060004B0 RID: 1200 RVA: 0x00021E6C File Offset: 0x0002006C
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

		// Token: 0x060004B1 RID: 1201 RVA: 0x00021EA8 File Offset: 0x000200A8
		public static string a(DayOfWeek A_0)
		{
			string text = global::a.a("");
			if ((A_0 & DayOfWeek.Monday) != (DayOfWeek)0)
			{
				text += global::a.a("ᒶᓘᓗᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & DayOfWeek.Tuesday) != (DayOfWeek)0)
			{
				text += global::a.a("ᒽᓞᓎᓜᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & DayOfWeek.Wednesday) != (DayOfWeek)0)
			{
				text += global::a.a("ᓀᓎᓍᓗᓎᓜᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & DayOfWeek.Thursday) != (DayOfWeek)0)
			{
				text += global::a.a("ᒽᓑᓞᓛᓜᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & DayOfWeek.Friday) != (DayOfWeek)0)
			{
				text += global::a.a("ᒯᓛᓒᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & DayOfWeek.Saturday) != (DayOfWeek)0)
			{
				text += global::a.a("ᒼᓊᓝᓞᓛᓍᓊᓢᒕᒉ");
			}
			if ((A_0 & DayOfWeek.Sunday) != (DayOfWeek)0)
			{
				text += global::a.a("ᒼᓞᓗᓍᓊᓢᒕᒉ");
			}
			return text.Remove(text.Length - 2, 2);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00021F70 File Offset: 0x00020170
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
				text += JNSAP.a(A_0.DayOfWeek);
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
					JNSAP.a(A_0.DayOfWeek)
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
					JNSAP.a(A_0.DayOfWeek)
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

		// Token: 0x060004B3 RID: 1203 RVA: 0x0002232C File Offset: 0x0002052C
		internal static DateTime a(DateTime A_0, DayOfWeek A_1, OccurrenceInMonth A_2)
		{
			int num = 0;
			DateTime dateTime = new DateTime(A_0.Year, A_0.Month, 1);
			int num2 = DateTime.DaysInMonth(A_0.Year, A_0.Month);
			DateTime dateTime2 = DateTime.MinValue;
			DayOfWeek dayOfWeek = DayOfWeek.Sunday | DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday | DayOfWeek.Saturday;
			if (A_2 == OccurrenceInMonth.Last && A_1 == dayOfWeek)
			{
				return dateTime.AddDays((double)(num2 - 1));
			}
			for (int i = 0; i < num2; i++)
			{
				A_0 = dateTime.AddDays((double)i);
				if ((JNSAP.a(A_0.DayOfWeek) & A_1) != (DayOfWeek)0)
				{
					num++;
					if (num == (int)A_2)
					{
						return A_0;
					}
					if (num == 4 && A_2 == OccurrenceInMonth.Last)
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

		// Token: 0x060004B4 RID: 1204 RVA: 0x000223D8 File Offset: 0x000205D8
		internal static OccurrenceInMonth a(DateTime A_0, DayOfWeek A_1)
		{
			int num = 0;
			DateTime dateTime = new DateTime(A_0.Year, A_0.Month, 1);
			int num2 = DateTime.DaysInMonth(A_0.Year, A_0.Month);
			for (int i = 0; i <= num2; i++)
			{
				DateTime d = dateTime.AddDays((double)i);
				if ((JNSAP.a(d.DayOfWeek) & A_1) != (DayOfWeek)0)
				{
					num++;
					if (d == A_0)
					{
						break;
					}
				}
			}
			return (OccurrenceInMonth)num;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0002244C File Offset: 0x0002064C
		public static DateTime a(DateTime A_0, DayOfWeek A_1, DateTime A_2)
		{
			DayOfWeek dayOfWeek = JNSAP.a(A_1, (int)A_2.DayOfWeek);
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

		// Token: 0x060004B6 RID: 1206 RVA: 0x0002248C File Offset: 0x0002068C
		internal static DayOfWeek a(DayOfWeek A_0, int A_1)
		{
			for (int i = A_1; i < 7; i++)
			{
				DayOfWeek dayOfWeek = (DayOfWeek)i;
				DayOfWeek dayOfWeek2 = JNSAP.a(dayOfWeek);
				if ((A_0 & dayOfWeek2) != (DayOfWeek)0)
				{
					return dayOfWeek;
				}
			}
			for (int j = 0; j > A_1; j--)
			{
				DayOfWeek dayOfWeek3 = (DayOfWeek)j;
				DayOfWeek dayOfWeek4 = JNSAP.a(dayOfWeek3);
				if ((A_0 & dayOfWeek4) != (DayOfWeek)0)
				{
					return dayOfWeek3;
				}
			}
			return DayOfWeek.Sunday;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000224D8 File Offset: 0x000206D8
		internal static DayOfWeek a(DayOfWeek A_0)
		{
			if (A_0 <= DayOfWeek.Wednesday)
			{
				switch (A_0)
				{
				case DayOfWeek.Sunday:
					return DayOfWeek.Sunday;
				case DayOfWeek.Monday:
					return DayOfWeek.Monday;
				case DayOfWeek.Sunday | DayOfWeek.Monday:
					break;
				case DayOfWeek.Tuesday:
					return DayOfWeek.Tuesday;
				default:
					if (A_0 == DayOfWeek.Wednesday)
					{
						return DayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_0 == DayOfWeek.Thursday)
				{
					return DayOfWeek.Thursday;
				}
				if (A_0 == DayOfWeek.Friday)
				{
					return DayOfWeek.Friday;
				}
				if (A_0 == DayOfWeek.Saturday)
				{
					return DayOfWeek.Saturday;
				}
			}
			return DayOfWeek.Sunday;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0002252C File Offset: 0x0002072C
		internal static Image a(Color A_0, Color A_1, Color A_2, bool A_3)
		{
			Bitmap bitmap = new Bitmap(14, 14);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.Transparent);
			Rectangle rectangle = new Rectangle(1, 1, 11, 11);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.White, A_1, LinearGradientMode.ForwardDiagonal);
			linearGradientBrush.Blend = new Blend(3)
			{
				Positions = new float[]
				{
					0f,
					0.3f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.1f,
					1f
				}
			};
			graphics.FillRectangle(linearGradientBrush, rectangle);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(JNSAP.a(A_0, Color.White, 0.5f));
			JNSAP.a(graphics, pen, rectangle);
			pen.Dispose();
			pen = new Pen(JNSAP.a(A_2, Color.White, 0.75f));
			graphics.DrawLine(pen, rectangle.X, rectangle.Y + 1, rectangle.X, rectangle.Bottom - 2);
			graphics.DrawLine(pen, rectangle.X + 1, rectangle.Y, rectangle.Right - 2, rectangle.Y);
			pen.Dispose();
			pen = new Pen(JNSAP.a(A_2, Color.Black, 0.75f));
			graphics.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 1, rectangle.Right - 1, rectangle.Bottom - 2);
			graphics.DrawLine(pen, rectangle.X + 1, rectangle.Bottom - 1, rectangle.Right - 2, rectangle.Bottom - 1);
			rectangle.Inflate(-3, -3);
			rectangle.Width--;
			rectangle.Height--;
			graphics.DrawLine(pen, rectangle.X, rectangle.Y + rectangle.Height / 2, rectangle.Right, rectangle.Y + rectangle.Height / 2);
			if (!A_3)
			{
				graphics.DrawLine(pen, rectangle.X + rectangle.Width / 2, rectangle.Y, rectangle.X + rectangle.Width / 2, rectangle.Bottom);
			}
			pen.Dispose();
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00022784 File Offset: 0x00020984
		internal static Image b(Color A_0, Color A_1, Color A_2, bool A_3)
		{
			Bitmap bitmap = new Bitmap(14, 14);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.Transparent);
			Rectangle rectangle = new Rectangle(1, 1, 11, 11);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.White, A_1, LinearGradientMode.ForwardDiagonal);
			linearGradientBrush.Blend = new Blend(3)
			{
				Positions = new float[]
				{
					0f,
					0.3f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.1f,
					1f
				}
			};
			graphics.FillRectangle(linearGradientBrush, rectangle);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(JNSAP.a(A_0, Color.White, 0.5f));
			JNSAP.a(graphics, pen, rectangle);
			pen.Dispose();
			pen = new Pen(JNSAP.a(A_2, Color.White, 0.75f));
			graphics.DrawLine(pen, rectangle.X, rectangle.Y + 1, rectangle.X, rectangle.Bottom - 2);
			graphics.DrawLine(pen, rectangle.X + 1, rectangle.Y, rectangle.Right - 2, rectangle.Y);
			pen.Dispose();
			pen = new Pen(JNSAP.a(A_2, Color.Black, 0.75f));
			graphics.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 1, rectangle.Right - 1, rectangle.Bottom - 2);
			graphics.DrawLine(pen, rectangle.X + 1, rectangle.Bottom - 1, rectangle.Right - 2, rectangle.Bottom - 1);
			rectangle.Inflate(-3, -3);
			rectangle.Width--;
			rectangle.Height--;
			if (A_3)
			{
				graphics.DrawLine(pen, rectangle.X, rectangle.Y + rectangle.Height / 2, rectangle.X + rectangle.Width / 2, rectangle.Y);
				graphics.DrawLine(pen, rectangle.X + rectangle.Width / 2, rectangle.Y, rectangle.Right, rectangle.Y + rectangle.Height / 2);
				graphics.DrawLine(pen, rectangle.X, rectangle.Y + 1 + rectangle.Height / 2, rectangle.X + rectangle.Width / 2, rectangle.Y + 1);
				graphics.DrawLine(pen, rectangle.X + rectangle.Width / 2, rectangle.Y + 1, rectangle.Right, rectangle.Y + rectangle.Height / 2 + 1);
			}
			else
			{
				rectangle.Y++;
				graphics.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2);
				graphics.DrawLine(pen, rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2, rectangle.Right, rectangle.Y);
				graphics.DrawLine(pen, rectangle.X, rectangle.Y + 1, rectangle.X + rectangle.Width / 2, rectangle.Y + 1 + rectangle.Height / 2);
				graphics.DrawLine(pen, rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2 + 1, rectangle.Right, rectangle.Y + 1);
			}
			pen.Dispose();
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00022B52 File Offset: 0x00020D52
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

		// Token: 0x060004BB RID: 1211 RVA: 0x00022B90 File Offset: 0x00020D90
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

		// Token: 0x060004BC RID: 1212 RVA: 0x00022BC8 File Offset: 0x00020DC8
		public static bool a(DateRange A_0, DayOfWeek A_1, TimeLineHourRange A_2)
		{
			TimeSpan startTime = A_2.StartTime;
			TimeSpan endTime = A_2.EndTime;
			DayOfWeek dayOfWeek = JNSAP.a(A_0.Start.DayOfWeek);
			if ((A_1 & dayOfWeek) != (DayOfWeek)0)
			{
				if (A_0.End.Subtract(A_0.Start).TotalDays >= 1.0)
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

		// Token: 0x060004BD RID: 1213 RVA: 0x00022CA4 File Offset: 0x00020EA4
		public static DayOfWeek a(DayOfWeek A_0)
		{
			switch (A_0)
			{
			case DayOfWeek.Monday:
				return DayOfWeek.Monday;
			case DayOfWeek.Tuesday:
				return DayOfWeek.Tuesday;
			case DayOfWeek.Wednesday:
				return DayOfWeek.Wednesday;
			case DayOfWeek.Thursday:
				return DayOfWeek.Thursday;
			case DayOfWeek.Friday:
				return DayOfWeek.Friday;
			case DayOfWeek.Saturday:
				return DayOfWeek.Saturday;
			default:
				return DayOfWeek.Sunday;
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00022CE8 File Offset: 0x00020EE8
		public static DayOfWeek b(DayOfWeek A_0)
		{
			if (A_0 <= DayOfWeek.Wednesday)
			{
				switch (A_0)
				{
				case DayOfWeek.Monday:
					return DayOfWeek.Monday;
				case DayOfWeek.Sunday | DayOfWeek.Monday:
					break;
				case DayOfWeek.Tuesday:
					return DayOfWeek.Tuesday;
				default:
					if (A_0 == DayOfWeek.Wednesday)
					{
						return DayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_0 == DayOfWeek.Thursday)
				{
					return DayOfWeek.Thursday;
				}
				if (A_0 == DayOfWeek.Friday)
				{
					return DayOfWeek.Friday;
				}
				if (A_0 == DayOfWeek.Saturday)
				{
					return DayOfWeek.Saturday;
				}
			}
			return DayOfWeek.Sunday;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00022D34 File Offset: 0x00020F34
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00022DE8 File Offset: 0x00020FE8
		public static Rectangle a(Graphics A_0, ScrollBarStyle A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_1 == null || A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				return JNSAP.a(A_0, A_1.c(), A_2);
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

		// Token: 0x060004C1 RID: 1217 RVA: 0x00023008 File Offset: 0x00021208
		public static bool a(object A_0)
		{
			bool result;
			try
			{
				if (A_0 == null)
				{
					result = false;
				}
				else
				{
					Convert.ToDouble(A_0);
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00023040 File Offset: 0x00021240
		public static bool b(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00023054 File Offset: 0x00021254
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

		// Token: 0x060004C4 RID: 1220 RVA: 0x0002312C File Offset: 0x0002132C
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

		// Token: 0x060004C5 RID: 1221 RVA: 0x0002317E File Offset: 0x0002137E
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

		// Token: 0x060004C6 RID: 1222 RVA: 0x000231BD File Offset: 0x000213BD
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

		// Token: 0x060004C7 RID: 1223 RVA: 0x000231FC File Offset: 0x000213FC
		private static int a(object A_0, object A_1, GroupInterval A_2)
		{
			int result = 0;
			try
			{
				if (A_0 == DBNull.Value)
				{
					A_0 = null;
				}
				if (A_1 == DBNull.Value)
				{
					A_1 = null;
				}
				if (A_0 != null && !(A_0 is DateTime))
				{
					try
					{
						A_0 = Convert.ToDateTime(A_0);
					}
					catch
					{
						A_0 = null;
					}
				}
				if (A_1 != null && !(A_1 is DateTime))
				{
					try
					{
						A_1 = Convert.ToDateTime(A_1);
					}
					catch
					{
						A_1 = null;
					}
				}
				if (A_0 != null)
				{
					if (A_1 != null)
					{
						DateTime dateTime = (DateTime)A_0;
						DateTime value = (DateTime)A_1;
						switch (A_2)
						{
						case GroupInterval.Date:
							dateTime = dateTime.Date;
							value = value.Date;
							result = dateTime.CompareTo(value);
							break;
						case GroupInterval.Month:
							if (dateTime.Year > value.Year)
							{
								result = 1;
							}
							else if (dateTime.Year < value.Year)
							{
								result = -1;
							}
							else if (dateTime.Month > value.Month)
							{
								result = 1;
							}
							else if (dateTime.Month < value.Month)
							{
								result = -1;
							}
							else
							{
								result = 0;
							}
							break;
						case GroupInterval.Quarter:
							if (dateTime.Year > value.Year)
							{
								result = 1;
							}
							else if (dateTime.Year < value.Year)
							{
								result = -1;
							}
							else
							{
								int num = (dateTime.Month - 1) / 3 + 1;
								int num2 = (value.Month - 1) / 3 + 1;
								if (num > num2)
								{
									result = 1;
								}
								else if (num < num2)
								{
									result = -1;
								}
								else
								{
									result = 0;
								}
							}
							break;
						case GroupInterval.Year:
							if (dateTime.Year > value.Year)
							{
								result = 1;
							}
							else if (dateTime.Year < value.Year)
							{
								result = -1;
							}
							else
							{
								result = 0;
							}
							break;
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
			catch
			{
			}
			return result;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00023400 File Offset: 0x00021600
		public static int a(object A_0, object A_1, IComparer A_2)
		{
			return JNSAP.b(A_0, A_1, A_2, true);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0002340C File Offset: 0x0002160C
		internal static int a(object A_0, object A_1, IComparer A_2, bool A_3)
		{
			int result = 0;
			if (A_0 != null && A_0 != DBNull.Value)
			{
				Type.GetTypeCode(A_0.GetType());
			}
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
								if (A_1.GetType() == A_0.GetType())
								{
									result = ((IComparable)A_0).CompareTo(A_1);
									goto IL_CB;
								}
								try
								{
									object obj = Convert.ChangeType(A_1, A_0.GetType());
									result = ((IComparable)A_0).CompareTo(obj);
									goto IL_CB;
								}
								catch
								{
									result = 1;
									goto IL_CB;
								}
							}
							if (A_0 == A_1)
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
				IL_CB:;
			}
			catch
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00023508 File Offset: 0x00021708
		public static int b(object A_0, object A_1, IComparer A_2, bool A_3)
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

		// Token: 0x060004CB RID: 1227 RVA: 0x000235B0 File Offset: 0x000217B0
		public static int a(object A_0, object A_1, IComparer A_2, GroupInterval A_3)
		{
			int result = 0;
			try
			{
				if (A_2 == null)
				{
					if (A_3 == GroupInterval.Date || A_3 == GroupInterval.Month || A_3 == GroupInterval.Quarter || A_3 == GroupInterval.Year)
					{
						result = JNSAP.a(A_0, A_1, A_3);
					}
					else
					{
						result = JNSAP.a(A_0, A_1, null);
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

		// Token: 0x060004CC RID: 1228 RVA: 0x0002360C File Offset: 0x0002180C
		public static Pen a(Color A_0, Color A_1)
		{
			Bitmap bitmap = new Bitmap(8, 8);
			Graphics graphics = Graphics.FromImage(bitmap);
			Brush brush = new SolidBrush(Color.FromArgb(255, A_1));
			graphics.FillRectangle(brush, 0, 0, 8, 8);
			brush.Dispose();
			Color color = Color.FromArgb(255, A_0);
			for (int i = 0; i < 8; i++)
			{
				if (i % 2 == 0)
				{
					for (int j = 0; j < 8; j += 2)
					{
						bitmap.SetPixel(i, j, color);
					}
				}
				else
				{
					for (int k = 1; k < 8; k += 2)
					{
						bitmap.SetPixel(i, k, color);
					}
				}
			}
			if (A_1.Equals(Color.Empty))
			{
				bitmap.MakeTransparent(A_1);
			}
			brush = new TextureBrush(bitmap);
			Pen result = new Pen(brush, 1f);
			bitmap.Dispose();
			brush.Dispose();
			return result;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x000236EC File Offset: 0x000218EC
		public static string a(TimeLine A_0, object A_1)
		{
			string text = global::a.a("");
			if (A_1 is TimeLine)
			{
				TimeLine timeLine = (TimeLine)A_1;
				text = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ");
				if (timeLine.Site != null)
				{
					text = text + global::a.a("ᒉᒑ") + timeLine.Site.Name + global::a.a("ᒒ");
				}
			}
			else if (A_1 is TimeLineFieldCollection)
			{
				text = global::a.a("ᒯᓒᓎᓕᓍᓜ");
			}
			else if (A_1 is TimeLineStoredFilterCollection)
			{
				text = global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ");
			}
			else if (A_1 is TimeLineField)
			{
				TimeLineField timeLineField = (TimeLineField)A_1;
				text = global::a.a("ᓄ") + timeLineField.Index + global::a.a("ᓆ");
				if (timeLineField.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + timeLineField.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is TimeLineGroupHeaderTotalCollection)
			{
				text = global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕᓜ");
			}
			else if (A_1 is TimeLineGroupHeaderTotal)
			{
				TimeLineGroupHeaderTotal timeLineGroupHeaderTotal = (TimeLineGroupHeaderTotal)A_1;
				text = global::a.a("ᓄ") + timeLineGroupHeaderTotal.a().IndexOf(timeLineGroupHeaderTotal) + global::a.a("ᓆ");
				if (timeLineGroupHeaderTotal.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + timeLineGroupHeaderTotal.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is TimeLineFormatConditionCollection)
			{
				text = global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ");
			}
			else if (A_1 is TimeLineFormatCondition)
			{
				TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)A_1;
				text = global::a.a("ᓄ") + timeLineFormatCondition.Index + global::a.a("ᓆ");
				if (timeLineFormatCondition.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + timeLineFormatCondition.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is TimeLineGroupCollection)
			{
				text = global::a.a("ᒰᓛᓘᓞᓙᓜ");
			}
			else if (A_1 is TimeLineGroup)
			{
				TimeLineGroup timeLineGroup = (TimeLineGroup)A_1;
				text = global::a.a("ᓄ") + timeLineGroup.Index + global::a.a("ᓆ");
				if (timeLineGroup.Field != null)
				{
					if (timeLineGroup.Field.Key.Length > 0)
					{
						text = text + global::a.a("ᒉᒖᒉᒐ") + timeLineGroup.Field.Key + global::a.a("ᒐ");
					}
					else
					{
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							global::a.a("ᒉᒖᒉᒯᓒᓎᓕᓍᓄ"),
							timeLineGroup.Field.Index,
							global::a.a("ᓆ")
						});
					}
				}
			}
			else if (A_1 is TimeLineFormatStyle)
			{
				TimeLineFormatStyle timeLineFormatStyle = (TimeLineFormatStyle)A_1;
				if (timeLineFormatStyle.a == A_0)
				{
					text = timeLineFormatStyle.a;
				}
			}
			return text;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00023A08 File Offset: 0x00021C08
		internal static Rectangle a(RectangleF A_0)
		{
			int num = (int)Math.Round((double)A_0.Left, 0);
			int num2 = (int)Math.Round((double)A_0.Top, 0);
			int num3;
			if (A_0.Width + (float)num >= 2.1474836E+09f)
			{
				if (num > 0)
				{
					num3 = int.MaxValue - num;
				}
				else
				{
					num3 = int.MaxValue;
				}
			}
			else
			{
				num3 = (int)Math.Round((double)A_0.Width, 0);
				num3++;
			}
			int height;
			if (A_0.Height + (float)num2 >= 2.1474836E+09f)
			{
				if (num2 > 0)
				{
					height = int.MaxValue - num2;
				}
				else
				{
					height = int.MaxValue;
				}
			}
			else
			{
				height = (int)Math.Round((double)A_0.Height, 0);
			}
			return new Rectangle(num, num2, num3, height);
		}
	}
}
