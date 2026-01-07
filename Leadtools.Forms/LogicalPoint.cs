using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Leadtools.Forms.Internal;
using Leadtools.Internal;

namespace Leadtools.Forms
{
	// Token: 0x02000010 RID: 16
	[DataContract(Name = "LogicalPoint")]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LogicalPoint
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00004C34 File Offset: 0x00002E34
		public LogicalPoint(double x, double y, LogicalUnit unit)
		{
			this.a = x;
			this.b = y;
			this.c = unit;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004C58 File Offset: 0x00002E58
		public LogicalPoint(LeadPoint point)
		{
			this.a = (double)point.X;
			this.b = (double)point.Y;
			this.c = LogicalUnit.Pixel;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004C88 File Offset: 0x00002E88
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				if (this.a == 0.0)
				{
					if (true)
					{
					}
					return this.b == 0.0;
				}
				return false;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004CC4 File Offset: 0x00002EC4
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00004CD8 File Offset: 0x00002ED8
		[LEADPropertyOrder(1)]
		[Category("\tLocation")]
		[DisplayName("\t\t\tX")]
		[Description("X position in units")]
		[DataMember(Name = "x", IsRequired = true, Order = 0)]
		public double X
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004CEC File Offset: 0x00002EEC
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004D00 File Offset: 0x00002F00
		[LEADPropertyOrder(2)]
		[Description("Y position in units")]
		[DataMember(Name = "y", IsRequired = true, Order = 1)]
		[DisplayName("\t\tY")]
		[Category("\tLocation")]
		public double Y
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004D14 File Offset: 0x00002F14
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00004D28 File Offset: 0x00002F28
		[LEADPropertyOrder(3)]
		[Category("\tLocation")]
		[Description("Unit of X and Y")]
		[DisplayName("\tUnit")]
		public LogicalUnit Unit
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004D3C File Offset: 0x00002F3C
		public static bool operator ==(LogicalPoint left, LogicalPoint right)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_82;
				case 2:
					if (left.Y == right.Y)
					{
						num = 0;
						continue;
					}
					return false;
				case 3:
					num = 2;
					continue;
				}
				if (true)
				{
				}
				if (left.X != right.X)
				{
					return false;
				}
				num = 3;
			}
			IL_82:
			return left.Unit == right.Unit;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public static bool operator !=(LogicalPoint left, LogicalPoint right)
		{
			return !(left == right);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004DE8 File Offset: 0x00002FE8
		public static LogicalPoint operator +(LogicalPoint point, LogicalSize size)
		{
			return LogicalPoint.Add(point, size);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004DFC File Offset: 0x00002FFC
		public static LogicalPoint operator -(LogicalPoint point, LogicalSize size)
		{
			return LogicalPoint.Subtract(point, size);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004E10 File Offset: 0x00003010
		public static LogicalPoint Add(LogicalPoint point, LogicalSize size)
		{
			if (point.c == size.Unit)
			{
				return new LogicalPoint(point.a + size.Width, point.b + size.Height, point.c);
			}
			if (true)
			{
			}
			double num = LogicalUnitConverter.Convert(size.Width, size.Unit, 0.0, point.c, 0.0);
			double num2 = LogicalUnitConverter.Convert(size.Height, size.Unit, 0.0, point.c, 0.0);
			return new LogicalPoint(point.a + num, point.b + num2, point.c);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004EDC File Offset: 0x000030DC
		public static LogicalPoint Subtract(LogicalPoint point, LogicalSize size)
		{
			if (point.c == size.Unit)
			{
				return new LogicalPoint(point.a - size.Width, point.b - size.Height, point.c);
			}
			if (true)
			{
			}
			double num = LogicalUnitConverter.Convert(size.Width, size.Unit, 0.0, point.c, 0.0);
			double num2 = LogicalUnitConverter.Convert(size.Height, size.Unit, 0.0, point.c, 0.0);
			return new LogicalPoint(point.a - num, point.b - num2, point.c);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004FA8 File Offset: 0x000031A8
		public override bool Equals(object obj)
		{
			int num = 1;
			LogicalPoint logicalPoint;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!(obj is LogicalPoint))
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					logicalPoint = (LogicalPoint)obj;
					num = 6;
					continue;
				case 2:
					return false;
				case 3:
					goto IL_6E;
				case 4:
					num = 5;
					continue;
				case 5:
					if (logicalPoint.b == this.b)
					{
						num = 3;
						continue;
					}
					return false;
				case 6:
					if (logicalPoint.a == this.a)
					{
						num = 4;
						continue;
					}
					return false;
				case 7:
					return false;
				}
				if (obj == null)
				{
					num = 7;
				}
				else
				{
					num = 0;
				}
			}
			return false;
			IL_6E:
			return logicalPoint.c == this.c;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000050A0 File Offset: 0x000032A0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000050C0 File Offset: 0x000032C0
		public override string ToString()
		{
			int a_ = 2;
			if (true)
			{
			}
			return string.Format(CultureInfo.CurrentCulture, <Module>.a("釩韫뛭췯觱쓳诵퓷\udaf9ꗻ쏽篿㌁礃★猇㠉焋猍洏", a_), new object[]
			{
				this.a,
				this.b,
				LogicalUnitConverter.GetUnitAbbreviation(this.c)
			});
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00005128 File Offset: 0x00003328
		public LeadPoint ToPoint(double dpiX, double dpiY)
		{
			if (this.c == LogicalUnit.Pixel)
			{
				if (true)
				{
				}
				return new LeadPoint((int)this.a, (int)this.b);
			}
			double num = LogicalUnitConverter.ConvertToPixels(this.a, this.c, dpiX);
			double num2 = LogicalUnitConverter.ConvertToPixels(this.b, this.c, dpiY);
			return new LeadPoint((int)num, (int)num2);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000518C File Offset: 0x0000338C
		public static LogicalPoint FromPoint(LeadPoint point)
		{
			return new LogicalPoint(point);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000051A0 File Offset: 0x000033A0
		public void Convert(double sourceDpiX, double sourceDpiY, LogicalUnit destinationUnit, double destinationDpiX, double destinationDpiY)
		{
			if (true)
			{
			}
			LogicalPoint logicalPoint = this.ConvertTo(sourceDpiX, sourceDpiY, destinationUnit, destinationDpiX, destinationDpiY);
			this.a = logicalPoint.a;
			this.b = logicalPoint.b;
			this.c = logicalPoint.c;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000051EC File Offset: 0x000033EC
		public LogicalPoint ConvertTo(double sourceDpiX, double sourceDpiY, LogicalUnit destinationUnit, double destinationDpiX, double destinationDpiY)
		{
			if (true)
			{
			}
			LogicalPoint result;
			result.a = LogicalUnitConverter.Convert(this.a, this.c, sourceDpiX, destinationUnit, destinationDpiX);
			result.b = LogicalUnitConverter.Convert(this.b, this.c, sourceDpiY, destinationUnit, destinationDpiY);
			result.c = destinationUnit;
			return result;
		}

		// Token: 0x04000031 RID: 49
		private double a;

		// Token: 0x04000032 RID: 50
		private double b;

		// Token: 0x04000033 RID: 51
		private LogicalUnit c;

		// Token: 0x04000034 RID: 52
		public static readonly LogicalPoint Empty = default(LogicalPoint);
	}
}
