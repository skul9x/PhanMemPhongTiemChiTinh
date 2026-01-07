using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000026 RID: 38
	internal class JNSN
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00012400 File Offset: 0x00010600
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

		// Token: 0x06000348 RID: 840 RVA: 0x00012434 File Offset: 0x00010634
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

		// Token: 0x06000349 RID: 841 RVA: 0x00012468 File Offset: 0x00010668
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

		// Token: 0x0600034A RID: 842 RVA: 0x00012508 File Offset: 0x00010708
		internal static void a(Control A_0, bool A_1)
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

		// Token: 0x0600034B RID: 843 RVA: 0x00012544 File Offset: 0x00010744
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

		// Token: 0x0600034C RID: 844 RVA: 0x00012580 File Offset: 0x00010780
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

		// Token: 0x0600034D RID: 845 RVA: 0x00012658 File Offset: 0x00010858
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0001270C File Offset: 0x0001090C
		public static Rectangle a(Graphics A_0, ControlStyle A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Color controlColor = A_1.ControlColor;
			Color color;
			Color color2;
			Color color3;
			Color color4;
			if (controlColor.Equals(SystemColors.Control) || controlColor.Equals(SystemColors.Window))
			{
				color = SystemColors.ControlDark;
				color2 = SystemColors.ControlDarkDark;
				color3 = SystemColors.ControlLight;
				color4 = SystemColors.ControlLightLight;
			}
			else
			{
				color = ControlPaint.Dark(controlColor, 0f);
				color2 = ControlPaint.Dark(controlColor);
				color3 = ControlPaint.Light(controlColor);
				color4 = ControlPaint.LightLight(controlColor);
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				if (A_1.a == null)
				{
					if (A_1.a().IsEmpty)
					{
						pen = new Pen(color);
					}
					else
					{
						pen = new Pen(A_1.a());
					}
					A_2 = JNSN.a(A_0, pen, A_2);
					pen.Dispose();
				}
				else
				{
					A_2 = JNSN.a(A_0, A_1.a.FlatBorderPen, A_2);
				}
				return A_2;
			}
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
			case BorderStyle.Raised:
				pen = new Pen(color4);
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = new Pen(color);
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			pen.Dispose();
			pen = null;
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
				pen = new Pen(color);
				break;
			case BorderStyle.Raised:
				pen = new Pen(color2);
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = new Pen(color4);
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			if (A_3 == BorderStyle.Raised || A_3 == BorderStyle.Sunken)
			{
				A_2.Inflate(-1, -1);
				if (A_3 == BorderStyle.Raised)
				{
					pen = new Pen(color3);
				}
				else
				{
					pen = new Pen(color2);
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				pen.Dispose();
				if (A_3 == BorderStyle.Raised)
				{
					pen = new Pen(color);
				}
				else
				{
					pen = new Pen(color3);
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				pen.Dispose();
			}
			if (A_3 != BorderStyle.None)
			{
				A_2.Inflate(-1, -1);
			}
			return A_2;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00012A1C File Offset: 0x00010C1C
		public static void a(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4)
		{
			int i = A_1 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Top + (A_2.Height - num) / 2;
			}
			else
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 + num - 1;
			}
			int num3 = A_2.Left + (A_2.Width - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(A_4, num3, num2 - A_3, num3, num2);
				}
				else
				{
					A_0.DrawLine(A_4, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_3;
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00012AB8 File Offset: 0x00010CB8
		public static DatePortion a(PortionType A_0)
		{
			switch (A_0)
			{
			case PortionType.Month:
			case PortionType.MonthAbbreviated:
			case PortionType.MonthName:
				return DatePortion.Month;
			case PortionType.Day:
			case PortionType.DayOfWeek:
				return DatePortion.Day;
			case PortionType.Year:
				return DatePortion.Year;
			case PortionType.Hour12:
			case PortionType.Hour24:
				return DatePortion.Hour;
			case PortionType.Minute:
				return DatePortion.Minute;
			case PortionType.Second:
				return DatePortion.Second;
			case PortionType.AMPM:
				return DatePortion.AMPM;
			default:
				return DatePortion.None;
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00012B0C File Offset: 0x00010D0C
		public static PortionType a(DatePortion A_0)
		{
			switch (A_0)
			{
			case DatePortion.Day:
				return PortionType.Day;
			case DatePortion.Year:
				return PortionType.Year;
			case DatePortion.Hour:
				return PortionType.Hour12;
			case DatePortion.Minute:
				return PortionType.Minute;
			case DatePortion.Second:
				return PortionType.Second;
			case DatePortion.AMPM:
				return PortionType.AMPM;
			default:
				return PortionType.Day;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00012B4C File Offset: 0x00010D4C
		public static int a(object A_0, object A_1, IComparer A_2, CultureInfo A_3)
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
						result = A_3.CompareInfo.Compare((string)A_0, (string)A_1);
					}
					else if (A_0 != null)
					{
						if (A_1 != null)
						{
							if (A_0 is IComparable)
							{
								result = ((IComparable)A_0).CompareTo(A_1);
							}
						}
						else
						{
							result = 1;
						}
					}
					else if (A_0 == null)
					{
						if (A_1 != null)
						{
							result = -1;
						}
					}
					else if (A_1 != null)
					{
						result = 1;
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
	}
}
