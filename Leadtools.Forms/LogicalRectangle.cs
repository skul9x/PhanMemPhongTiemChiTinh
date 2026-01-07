using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Forms.Internal;
using Leadtools.Internal;

namespace Leadtools.Forms
{
	// Token: 0x02000011 RID: 17
	[DataContract(Name = "LogicalRectangle")]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LogicalRectangle
	{
		// Token: 0x0600008D RID: 141 RVA: 0x0000525C File Offset: 0x0000345C
		public static LogicalRectangle FromLTRB(double left, double top, double right, double bottom, LogicalUnit unit)
		{
			if (true)
			{
			}
			return new LogicalRectangle(left, top, right - left, bottom - top, unit);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005280 File Offset: 0x00003480
		public LogicalRectangle(double x, double y, double width, double height, LogicalUnit unit)
		{
			this.a = x;
			this.b = y;
			this.c = width;
			this.d = height;
			this.e = unit;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000052B4 File Offset: 0x000034B4
		public LogicalRectangle(LogicalPoint location, LogicalSize size)
		{
			if (location.Unit != size.Unit)
			{
				size = size.ConvertTo(0.0, 0.0, location.Unit, 0.0, 0.0);
			}
			this.a = location.X;
			this.b = location.Y;
			this.c = size.Width;
			this.d = size.Height;
			this.e = location.Unit;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000534C File Offset: 0x0000354C
		public LogicalRectangle(LeadRect rect)
		{
			this.a = (double)rect.X;
			this.b = (double)rect.Y;
			this.c = (double)rect.Width;
			this.d = (double)rect.Height;
			this.e = LogicalUnit.Pixel;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00005398 File Offset: 0x00003598
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000053AC File Offset: 0x000035AC
		[DisplayName("\t\t\t\t\tX")]
		[LEADPropertyOrder(1)]
		[Description("X (left) position in units")]
		[DataMember(Name = "x", IsRequired = true, Order = 0)]
		[Category("\tBounds")]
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000053C0 File Offset: 0x000035C0
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000053D4 File Offset: 0x000035D4
		[Category("\tBounds")]
		[Description("Y (top) position in units")]
		[DataMember(Name = "y", IsRequired = true, Order = 1)]
		[DisplayName("\t\t\t\tY")]
		[LEADPropertyOrder(2)]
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000053E8 File Offset: 0x000035E8
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000053FC File Offset: 0x000035FC
		[Description("Width in units")]
		[LEADPropertyOrder(3)]
		[DataMember(Name = "width", IsRequired = true, Order = 2)]
		[DisplayName("\t\t\tWidth")]
		[Category("\tBounds")]
		public double Width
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00005410 File Offset: 0x00003610
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00005424 File Offset: 0x00003624
		[DataMember(Name = "height", IsRequired = true, Order = 3)]
		[LEADPropertyOrder(4)]
		[Description("Height in units")]
		[DisplayName("\t\tHeight")]
		[Category("\tBounds")]
		public double Height
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00005438 File Offset: 0x00003638
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000544C File Offset: 0x0000364C
		[DisplayName("\tUnit")]
		[Description("Unit of X, Y, Width and Height")]
		[Category("\tBounds")]
		[LEADPropertyOrder(5)]
		public LogicalUnit Unit
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00005460 File Offset: 0x00003660
		[Browsable(false)]
		public double Left
		{
			get
			{
				return this.X;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005474 File Offset: 0x00003674
		[Browsable(false)]
		public double Top
		{
			get
			{
				return this.Y;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00005488 File Offset: 0x00003688
		[Browsable(false)]
		public double Right
		{
			get
			{
				return this.X + this.Width;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000054A4 File Offset: 0x000036A4
		[Browsable(false)]
		public double Bottom
		{
			get
			{
				return this.Y + this.Height;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000054C0 File Offset: 0x000036C0
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				if (this.c > 0.0)
				{
					if (true)
					{
					}
					return this.d <= 0.0;
				}
				return true;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00005500 File Offset: 0x00003700
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00005524 File Offset: 0x00003724
		[XmlIgnore]
		[Browsable(false)]
		public LogicalPoint Location
		{
			get
			{
				return new LogicalPoint(this.a, this.b, this.e);
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						value = value.ConvertTo(0.0, 0.0, this.e, 0.0, 0.0);
						num = 2;
						continue;
					case 2:
						goto IL_7C;
					}
					if (value.Unit == this.e)
					{
						goto IL_86;
					}
					num = 1;
				}
				IL_7C:
				if (true)
				{
				}
				IL_86:
				this.a = value.X;
				this.b = value.Y;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000055D4 File Offset: 0x000037D4
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000055F8 File Offset: 0x000037F8
		[Browsable(false)]
		[XmlIgnore]
		public LogicalSize Size
		{
			get
			{
				return new LogicalSize(this.c, this.d, this.e);
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						value = value.ConvertTo(0.0, 0.0, this.e, 0.0, 0.0);
						num = 2;
						continue;
					case 2:
						goto IL_7C;
					}
					if (value.Unit == this.e)
					{
						goto IL_86;
					}
					num = 0;
				}
				IL_7C:
				if (true)
				{
				}
				IL_86:
				this.c = value.Width;
				this.d = value.Height;
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000056A8 File Offset: 0x000038A8
		public override bool Equals(object obj)
		{
			int num = 9;
			LogicalRectangle logicalRectangle;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (logicalRectangle.c == this.c)
					{
						num = 1;
						continue;
					}
					return false;
				case 1:
					num = 2;
					continue;
				case 2:
					if (true)
					{
					}
					if (logicalRectangle.d == this.d)
					{
						num = 5;
						continue;
					}
					return false;
				case 3:
					return false;
				case 4:
					if (logicalRectangle.b == this.b)
					{
						num = 10;
						continue;
					}
					return false;
				case 5:
					goto IL_121;
				case 6:
					num = 4;
					continue;
				case 7:
					return false;
				case 8:
					if (!(obj is LogicalRectangle))
					{
						num = 3;
						continue;
					}
					logicalRectangle = (LogicalRectangle)obj;
					num = 11;
					continue;
				case 10:
					num = 0;
					continue;
				case 11:
					if (logicalRectangle.a == this.a)
					{
						num = 6;
						continue;
					}
					return false;
				}
				if (obj == null)
				{
					num = 7;
				}
				else
				{
					num = 8;
				}
			}
			return false;
			IL_121:
			return logicalRectangle.e == this.e;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005814 File Offset: 0x00003A14
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005834 File Offset: 0x00003A34
		public static bool operator ==(LogicalRectangle left, LogicalRectangle right)
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (left.c == right.c)
					{
						num = 7;
						continue;
					}
					return false;
				case 1:
					if (left.d == right.d)
					{
						num = 3;
						continue;
					}
					return false;
				case 2:
					if (left.b == right.b)
					{
						num = 5;
						continue;
					}
					return false;
				case 3:
					goto IL_84;
				case 4:
					if (true)
					{
					}
					num = 2;
					continue;
				case 5:
					num = 0;
					continue;
				case 7:
					num = 1;
					continue;
				}
				if (left.a != right.a)
				{
					return false;
				}
				num = 4;
			}
			IL_84:
			return left.e == right.e;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005938 File Offset: 0x00003B38
		public static bool operator !=(LogicalRectangle left, LogicalRectangle right)
		{
			return !(left == right);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005950 File Offset: 0x00003B50
		public override string ToString()
		{
			int a_ = 5;
			if (true)
			{
			}
			return string.Format(CultureInfo.CurrentCulture, <Module>.a("雬铮꧰컲軴쟶蓸ퟺ\uddfc꛾㰀砂㐄稆┈⬊娌明甐朒純⨖战⤚怜㌞Ġ欢䀤並丨䌪夬ሮ䨰2䠴᜶䈸༺䀼䈾㱀", a_), new object[]
			{
				this.a,
				this.b,
				this.c,
				this.d,
				LogicalUnitConverter.GetUnitAbbreviation(this.e)
			});
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000059D4 File Offset: 0x00003BD4
		public LeadRect ToRectangle(double dpiX, double dpiY)
		{
			int num = 1;
			LeadRect result;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return result;
				case 2:
					return result;
				case 3:
					result = new LeadRect((int)this.a, (int)this.b, (int)this.c, (int)this.d);
					num = 0;
					continue;
				}
				if (this.e == LogicalUnit.Pixel)
				{
					num = 3;
				}
				else
				{
					double num2 = LogicalUnitConverter.ConvertToPixels(this.a, this.e, dpiX);
					double num3 = LogicalUnitConverter.ConvertToPixels(this.b, this.e, dpiY);
					double num4 = LogicalUnitConverter.ConvertToPixels(this.c, this.e, dpiX);
					double num5 = LogicalUnitConverter.ConvertToPixels(this.d, this.e, dpiY);
					result = new LeadRect((int)num2, (int)num3, (int)num4, (int)num5);
					if (true)
					{
					}
					num = 2;
				}
			}
			return result;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005AC8 File Offset: 0x00003CC8
		public static LogicalRectangle FromRectangle(LeadRect rect)
		{
			return new LogicalRectangle(rect);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005ADC File Offset: 0x00003CDC
		public void Convert(double sourceDpiX, double sourceDpiY, LogicalUnit destinationUnit, double destinationDpiX, double destinationDpiY)
		{
			if (true)
			{
			}
			LogicalRectangle logicalRectangle = this.ConvertTo(sourceDpiX, sourceDpiY, destinationUnit, destinationDpiX, destinationDpiY);
			this.a = logicalRectangle.a;
			this.b = logicalRectangle.b;
			this.c = logicalRectangle.c;
			this.d = logicalRectangle.d;
			this.e = logicalRectangle.e;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005B40 File Offset: 0x00003D40
		public LogicalRectangle ConvertTo(double sourceDpiX, double sourceDpiY, LogicalUnit destinationUnit, double destinationDpiX, double destinationDpiY)
		{
			if (true)
			{
			}
			LogicalRectangle result;
			result.a = LogicalUnitConverter.Convert(this.a, this.e, sourceDpiX, destinationUnit, destinationDpiX);
			result.b = LogicalUnitConverter.Convert(this.b, this.e, sourceDpiY, destinationUnit, destinationDpiY);
			result.c = LogicalUnitConverter.Convert(this.c, this.e, sourceDpiX, destinationUnit, destinationDpiX);
			result.d = LogicalUnitConverter.Convert(this.d, this.e, sourceDpiY, destinationUnit, destinationDpiY);
			result.e = destinationUnit;
			return result;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005BD0 File Offset: 0x00003DD0
		public bool Contains(double x, double y)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					goto IL_7C;
				case 3:
					num = 5;
					continue;
				case 4:
					if (x < this.a + this.c)
					{
						num = 3;
						continue;
					}
					return false;
				case 5:
					if (this.b <= y)
					{
						num = 2;
						continue;
					}
					return false;
				}
				if (this.a > x)
				{
					return false;
				}
				num = 0;
			}
			IL_7C:
			return y < this.b + this.d;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005C88 File Offset: 0x00003E88
		public bool Contains(LeadPoint pt)
		{
			return this.Contains((double)pt.X, (double)pt.Y);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005CAC File Offset: 0x00003EAC
		public bool Contains(LogicalPoint pt)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_82;
				case 1:
					pt.Convert(0.0, 0.0, this.e, 0.0, 0.0);
					num = 0;
					continue;
				}
				if (true)
				{
				}
				if (pt.Unit == this.e)
				{
					break;
				}
				num = 1;
			}
			IL_82:
			return this.Contains(pt.X, pt.Y);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005D54 File Offset: 0x00003F54
		public bool Contains(LogicalRectangle rect)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					rect.Convert(0.0, 0.0, this.e, 0.0, 0.0);
					num = 1;
					continue;
				case 1:
					goto IL_130;
				case 2:
					goto IL_89;
				case 4:
					num = 5;
					continue;
				case 5:
					if (this.b <= rect.b)
					{
						num = 2;
						continue;
					}
					return false;
				case 6:
					num = 7;
					continue;
				case 7:
					if (rect.a + rect.c <= this.a + this.c)
					{
						num = 4;
						continue;
					}
					return false;
				case 8:
					if (this.a <= rect.a)
					{
						num = 6;
						continue;
					}
					return false;
				}
				if (rect.Unit != this.e)
				{
					num = 0;
					continue;
				}
				IL_130:
				num = 8;
			}
			IL_89:
			return rect.b + rect.d <= this.b + this.d;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005EC4 File Offset: 0x000040C4
		public bool Contains(LeadRect rect)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
					if (this.b <= (double)rect.Y)
					{
						num = 4;
						continue;
					}
					return false;
				case 3:
					if ((double)(rect.X + rect.Width) <= this.a + this.c)
					{
						num = 5;
						continue;
					}
					return false;
				case 4:
					goto IL_A2;
				case 5:
					num = 1;
					continue;
				}
				if (this.a > (double)rect.X)
				{
					return false;
				}
				if (true)
				{
				}
				num = 0;
			}
			IL_A2:
			return (double)(rect.Y + rect.Height) <= this.b + this.d;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005FB4 File Offset: 0x000041B4
		public void Inflate(double x, double y)
		{
			if (true)
			{
			}
			this.a -= x;
			this.b -= y;
			this.c += x * 2.0;
			this.d += y * 2.0;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006018 File Offset: 0x00004218
		public void Inflate(LogicalSize size)
		{
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					size.Convert(0.0, 0.0, this.e, 0.0, 0.0);
					num = 1;
					continue;
				case 1:
					goto IL_82;
				}
				if (size.Unit == this.e)
				{
					break;
				}
				num = 0;
			}
			IL_82:
			this.Inflate(size.Width, size.Height);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000060C0 File Offset: 0x000042C0
		public static LogicalRectangle Inflate(LogicalRectangle rect, double x, double y)
		{
			rect.Inflate(x, y);
			return rect;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000060D8 File Offset: 0x000042D8
		public void Intersect(LeadRect rect)
		{
			if (true)
			{
			}
			LogicalRectangle rect2 = new LogicalRectangle((double)rect.X, (double)rect.Y, (double)rect.Width, (double)rect.Height, this.e);
			LogicalRectangle logicalRectangle = LogicalRectangle.Intersect(this, rect2);
			this.a = logicalRectangle.a;
			this.b = logicalRectangle.b;
			this.c = logicalRectangle.c;
			this.d = logicalRectangle.d;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000615C File Offset: 0x0000435C
		public void Intersect(LogicalRectangle rect)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_82;
				case 2:
					rect.Convert(0.0, 0.0, this.e, 0.0, 0.0);
					num = 1;
					continue;
				}
				if (true)
				{
				}
				if (rect.e == this.e)
				{
					break;
				}
				num = 2;
			}
			IL_82:
			LogicalRectangle logicalRectangle = LogicalRectangle.Intersect(this, rect);
			this.a = logicalRectangle.a;
			this.b = logicalRectangle.b;
			this.c = logicalRectangle.c;
			this.d = logicalRectangle.d;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006230 File Offset: 0x00004430
		public static LogicalRectangle Intersect(LogicalRectangle rect1, LogicalRectangle rect2)
		{
			int num = 3;
			double num2;
			double num3;
			double num4;
			double num5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						num = 6;
						continue;
					}
					goto IL_167;
				case 1:
					goto IL_74;
				case 2:
					num = 0;
					continue;
				case 4:
					if (num4 >= num5)
					{
						num = 2;
						continue;
					}
					goto IL_167;
				case 5:
					rect2.Convert(0.0, 0.0, rect1.e, 0.0, 0.0);
					num = 1;
					continue;
				case 6:
					goto IL_6F;
				}
				if (rect2.e != rect1.e)
				{
					num = 5;
					continue;
				}
				IL_74:
				num5 = Math.Max(rect1.a, rect2.a);
				num4 = Math.Min(rect1.a + rect1.c, rect2.a + rect2.c);
				num3 = Math.Max(rect1.b, rect2.b);
				num2 = Math.Min(rect1.b + rect1.d, rect2.b + rect2.d);
				num = 4;
			}
			IL_6F:
			return new LogicalRectangle(num5, num3, num4 - num5, num2 - num3, rect1.e);
			IL_167:
			if (true)
			{
			}
			return LogicalRectangle.Empty;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000063B4 File Offset: 0x000045B4
		public bool IntersectsWith(LeadRect rect)
		{
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 2:
					if ((double)rect.Y < this.b + this.d)
					{
						num = 5;
						continue;
					}
					return false;
				case 3:
					if (this.a < (double)(rect.X + rect.Width))
					{
						num = 0;
						continue;
					}
					return false;
				case 4:
					num = 3;
					continue;
				case 5:
					goto IL_A6;
				}
				if ((double)rect.X >= this.a + this.c)
				{
					return false;
				}
				num = 4;
			}
			IL_A6:
			return this.b < (double)(rect.Y + rect.Height);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000064A0 File Offset: 0x000046A0
		public bool IntersectsWith(LogicalRectangle rect)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.a < rect.a + rect.c)
					{
						num = 1;
						continue;
					}
					return false;
				case 1:
					num = 8;
					continue;
				case 3:
					if (rect.a < this.a + this.c)
					{
						num = 6;
						continue;
					}
					return false;
				case 4:
					goto IL_126;
				case 5:
					goto IL_88;
				case 6:
					num = 0;
					continue;
				case 7:
					if (true)
					{
					}
					rect.Convert(0.0, 0.0, this.e, 0.0, 0.0);
					num = 4;
					continue;
				case 8:
					if (rect.b < this.b + this.d)
					{
						num = 5;
						continue;
					}
					return false;
				}
				if (rect.e != this.e)
				{
					num = 7;
					continue;
				}
				IL_126:
				num = 3;
			}
			IL_88:
			return this.b < rect.b + rect.d;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000660C File Offset: 0x0000480C
		public static LogicalRectangle Union(LogicalRectangle rect1, LogicalRectangle rect2)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					rect2.Convert(0.0, 0.0, rect1.e, 0.0, 0.0);
					num = 1;
					continue;
				case 1:
					goto IL_7C;
				}
				if (rect2.e == rect1.e)
				{
					goto IL_86;
				}
				num = 0;
			}
			IL_7C:
			if (true)
			{
			}
			IL_86:
			double num2 = Math.Min(rect1.a, rect2.a);
			double num3 = Math.Max(rect1.a + rect1.c, rect2.a + rect2.c);
			double num4 = Math.Min(rect1.b, rect2.b);
			double num5 = Math.Max(rect1.b + rect1.d, rect2.b + rect2.d);
			return new LogicalRectangle(num2, num4, num3 - num2, num5 - num4, rect1.e);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006724 File Offset: 0x00004924
		public void Offset(LeadPoint pos)
		{
			this.Offset((double)pos.X, (double)pos.Y);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00006748 File Offset: 0x00004948
		public void Offset(double x, double y)
		{
			if (true)
			{
			}
			this.a += x;
			this.b += y;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000677C File Offset: 0x0000497C
		public void Offset(LogicalPoint pt)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					pt.Convert(0.0, 0.0, this.e, 0.0, 0.0);
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					goto IL_82;
				}
				if (pt.Unit == this.e)
				{
					break;
				}
				num = 0;
			}
			IL_82:
			this.Offset(pt.X, pt.Y);
		}

		// Token: 0x04000035 RID: 53
		private double a;

		// Token: 0x04000036 RID: 54
		private double b;

		// Token: 0x04000037 RID: 55
		private double c;

		// Token: 0x04000038 RID: 56
		private double d;

		// Token: 0x04000039 RID: 57
		private LogicalUnit e;

		// Token: 0x0400003A RID: 58
		public static readonly LogicalRectangle Empty = default(LogicalRectangle);
	}
}
