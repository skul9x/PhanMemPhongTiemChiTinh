using System;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x02000342 RID: 834
	internal static class LeadDoubleTools
	{
		// Token: 0x06000E15 RID: 3605 RVA: 0x00021E7C File Offset: 0x0002127C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool AreClose(double value1, double value2)
		{
			if (value1 == value2)
			{
				return true;
			}
			double num = (Math.Abs(value1) + Math.Abs(value2) + 10.0) * 2.220446049250313E-16;
			double num2 = value1 - value2;
			int num3;
			if (-num < num2 && num > num2)
			{
				num3 = 1;
			}
			else
			{
				num3 = 0;
			}
			return (byte)num3 != 0;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00021EC8 File Offset: 0x000212C8
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool LessThan(double value1, double value2)
		{
			int num;
			if (value1 < value2 && !LeadDoubleTools.AreClose(value1, value2))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00021EEC File Offset: 0x000212EC
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool GreaterThan(double value1, double value2)
		{
			int num;
			if (value1 > value2 && !LeadDoubleTools.AreClose(value1, value2))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00021F10 File Offset: 0x00021310
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool LessThanOrClose(double value1, double value2)
		{
			int num;
			if (value1 >= value2 && !LeadDoubleTools.AreClose(value1, value2))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00021F34 File Offset: 0x00021334
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool GreaterThanOrClose(double value1, double value2)
		{
			int num;
			if (value1 <= value2 && !LeadDoubleTools.AreClose(value1, value2))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00021F58 File Offset: 0x00021358
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsOne(double value)
		{
			return ((Math.Abs(value - 1.0) >= 2.220446049250313E-15) ? 0 : 1) != 0;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00021F88 File Offset: 0x00021388
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsZero(double value)
		{
			return ((Math.Abs(value) >= 2.220446049250313E-15) ? 0 : 1) != 0;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00021FAC File Offset: 0x000213AC
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool AreClosePoints(LeadPointD point1, LeadPointD point2)
		{
			double x = point2._x;
			double x2 = point1._x;
			int num;
			if (LeadDoubleTools.AreClose(x2, x))
			{
				double y = point2._y;
				double y2 = point1._y;
				if (LeadDoubleTools.AreClose(y2, y))
				{
					num = 1;
					goto IL_3A;
				}
			}
			num = 0;
			IL_3A:
			return (byte)num != 0;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00021FF8 File Offset: 0x000213F8
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool AreCloseSizes(LeadSizeD size1, LeadSizeD size2)
		{
			double width = size2._width;
			double width2 = size1._width;
			int num;
			if (LeadDoubleTools.AreClose(width2, width))
			{
				double height = size2._height;
				double height2 = size1._height;
				if (LeadDoubleTools.AreClose(height2, height))
				{
					num = 1;
					goto IL_3A;
				}
			}
			num = 0;
			IL_3A:
			return (byte)num != 0;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00022044 File Offset: 0x00021444
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool AreCloseRects(LeadRectD rect1, LeadRectD rect2)
		{
			if (((rect1._width >= 0.0) ? 0 : 1) != 0)
			{
				return ((rect2._width >= 0.0) ? 0 : 1) != 0;
			}
			int num;
			if (((rect2._width >= 0.0) ? 0 : 1) == 0)
			{
				double x = rect2._x;
				double x2 = rect1._x;
				if (LeadDoubleTools.AreClose(x2, x))
				{
					double y = rect2._y;
					double y2 = rect1._y;
					if (LeadDoubleTools.AreClose(y2, y))
					{
						double height = rect2._height;
						double height2 = rect1._height;
						if (LeadDoubleTools.AreClose(height2, height))
						{
							double width = rect2._width;
							double width2 = rect1._width;
							if (LeadDoubleTools.AreClose(width2, width))
							{
								num = 1;
								goto IL_BE;
							}
						}
					}
				}
			}
			num = 0;
			IL_BE:
			return (byte)num != 0;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00022114 File Offset: 0x00021514
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsBetweenZeroAndOne(double val)
		{
			int num;
			if (val <= 0.0 && !LeadDoubleTools.AreClose(val, 0.0))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			int num3;
			if ((byte)num != 0)
			{
				int num2;
				if (val >= 1.0 && !LeadDoubleTools.AreClose(val, 1.0))
				{
					num2 = 0;
				}
				else
				{
					num2 = 1;
				}
				if ((byte)num2 != 0)
				{
					num3 = 1;
					goto IL_54;
				}
			}
			num3 = 0;
			IL_54:
			return (byte)num3 != 0;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00022178 File Offset: 0x00021578
		public static int DoubleToInt(double val)
		{
			if (0.0 >= val)
			{
				return (int)(val - 0.5);
			}
			return (int)(val + 0.5);
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x000221AC File Offset: 0x000215AC
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool RectHasNaN(LeadRectD r)
		{
			double x = r._x;
			int num;
			if (!double.IsNaN(x))
			{
				double y = r._y;
				if (!double.IsNaN(y))
				{
					double height = r._height;
					if (!double.IsNaN(height))
					{
						double width = r._width;
						if (!double.IsNaN(width))
						{
							num = 0;
							goto IL_48;
						}
					}
				}
			}
			num = 1;
			IL_48:
			return (byte)num != 0;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00022204 File Offset: 0x00021604
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsNaN(double value)
		{
			return double.IsNaN(value);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00022218 File Offset: 0x00021618
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsInfinity(double value)
		{
			int num;
			if (value != double.PositiveInfinity && value != double.NegativeInfinity)
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00022248 File Offset: 0x00021648
		public static double NormalizeAngle(double angle)
		{
			if (angle > 360.0)
			{
				do
				{
					angle -= 360.0;
				}
				while (angle > 360.0);
			}
			if (angle < 0.0)
			{
				do
				{
					angle += 360.0;
				}
				while (angle < 0.0);
			}
			return angle;
		}
	}
}
