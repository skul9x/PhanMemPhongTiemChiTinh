using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Leadtools.Forms.Internal;
using Leadtools.Internal;

namespace Leadtools.Forms
{
	// Token: 0x02000012 RID: 18
	[DataContract(Name = "LogicalSize")]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LogicalSize
	{
		// Token: 0x060000BF RID: 191 RVA: 0x0000683C File Offset: 0x00004A3C
		public LogicalSize(LogicalPoint pt)
		{
			this.a = pt.X;
			this.b = pt.Y;
			this.c = pt.Unit;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006870 File Offset: 0x00004A70
		public LogicalSize(double width, double height, LogicalUnit unit)
		{
			this.a = width;
			this.b = height;
			this.c = unit;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006894 File Offset: 0x00004A94
		public LogicalSize(LeadSize size)
		{
			this.a = (double)size.Width;
			this.b = (double)size.Height;
			this.c = LogicalUnit.Pixel;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000068C4 File Offset: 0x00004AC4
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00006900 File Offset: 0x00004B00
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00006914 File Offset: 0x00004B14
		[Category("\tSize")]
		[DisplayName("\t\t\tWidth")]
		[LEADPropertyOrder(1)]
		[Description("Width in units")]
		[DataMember(Name = "width", IsRequired = true, Order = 0)]
		public double Width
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00006928 File Offset: 0x00004B28
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000693C File Offset: 0x00004B3C
		[DisplayName("\t\tHeight")]
		[DataMember(Name = "height", IsRequired = true, Order = 1)]
		[Category("\tSize")]
		[Description("Height in units")]
		[LEADPropertyOrder(2)]
		public double Height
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00006950 File Offset: 0x00004B50
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00006964 File Offset: 0x00004B64
		[Category("\tSize")]
		[Description("Unit of Width and Height")]
		[LEADPropertyOrder(3)]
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

		// Token: 0x060000C9 RID: 201 RVA: 0x00006978 File Offset: 0x00004B78
		public static LogicalSize operator +(LogicalSize size1, LogicalSize size2)
		{
			return LogicalSize.Add(size1, size2);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000698C File Offset: 0x00004B8C
		public static LogicalSize operator -(LogicalSize size1, LogicalSize size2)
		{
			return LogicalSize.Subtract(size1, size2);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000069A0 File Offset: 0x00004BA0
		public static LogicalSize Add(LogicalSize size1, LogicalSize size2)
		{
			if (size1.c == size2.c)
			{
				if (true)
				{
				}
				return new LogicalSize(size1.a + size2.a, size1.b + size2.b, size1.c);
			}
			double num = LogicalUnitConverter.Convert(size2.a, size2.c, 0.0, size1.c, 0.0);
			double num2 = LogicalUnitConverter.Convert(size2.b, size2.c, 0.0, size1.c, 0.0);
			return new LogicalSize(size1.a + num, size1.b + num2, size1.c);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006A6C File Offset: 0x00004C6C
		public static LogicalSize Subtract(LogicalSize size1, LogicalSize size2)
		{
			if (size1.c == size2.c)
			{
				return new LogicalSize(size1.a - size2.a, size1.b - size2.b, size1.c);
			}
			if (true)
			{
			}
			double num = LogicalUnitConverter.Convert(size2.a, size2.c, 0.0, size1.c, 0.0);
			double num2 = LogicalUnitConverter.Convert(size2.b, size2.c, 0.0, size1.c, 0.0);
			return new LogicalSize(size1.a - num, size1.b - num2, size1.c);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006B38 File Offset: 0x00004D38
		public static bool operator ==(LogicalSize size1, LogicalSize size2)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_82;
				case 1:
					num = 2;
					continue;
				case 2:
					if (size1.Height == size2.Height)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return false;
				}
				if (size1.Width != size2.Width)
				{
					return false;
				}
				num = 1;
			}
			IL_82:
			return size1.Unit == size2.Unit;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006BCC File Offset: 0x00004DCC
		public static bool operator !=(LogicalSize size1, LogicalSize size2)
		{
			return !(size1 == size2);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006BE4 File Offset: 0x00004DE4
		public override bool Equals(object obj)
		{
			int num = 2;
			LogicalSize logicalSize;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_6E;
				case 1:
					return false;
				case 3:
					return false;
				case 4:
					if (logicalSize.b == this.b)
					{
						num = 0;
						continue;
					}
					return false;
				case 5:
					num = 4;
					continue;
				case 6:
					if (!(obj is LogicalSize))
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					logicalSize = (LogicalSize)obj;
					num = 7;
					continue;
				case 7:
					if (logicalSize.a == this.a)
					{
						num = 5;
						continue;
					}
					return false;
				}
				if (obj == null)
				{
					num = 1;
				}
				else
				{
					num = 6;
				}
			}
			return false;
			IL_6E:
			return logicalSize.c == this.c;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006CDC File Offset: 0x00004EDC
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006CFC File Offset: 0x00004EFC
		public override string ToString()
		{
			int a_ = 10;
			if (true)
			{
			}
			return string.Format(CultureInfo.CurrentCulture, <Module>.a("觱迳ꇵ釷黹裻雽㷿礁㐃笅␇⨉䐋欍礏甑簓戕┗愙ⴛ挝\u001f夡ᘣ嬥唧圩", a_), new object[]
			{
				this.a,
				this.b,
				LogicalUnitConverter.GetUnitAbbreviation(this.c)
			});
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006D64 File Offset: 0x00004F64
		public static explicit operator LogicalPoint(LogicalSize size)
		{
			return new LogicalPoint(size.a, size.b, size.c);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006D8C File Offset: 0x00004F8C
		public LogicalPoint ToLogicalPoint()
		{
			return new LogicalPoint(this.a, this.b, this.c);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006DB0 File Offset: 0x00004FB0
		public LeadSize ToSize(double dpiX, double dpiY)
		{
			if (this.c == LogicalUnit.Pixel)
			{
				if (true)
				{
				}
				return new LeadSize((int)this.a, (int)this.b);
			}
			double num = LogicalUnitConverter.ConvertToPixels(this.a, this.c, dpiX);
			double num2 = LogicalUnitConverter.ConvertToPixels(this.b, this.c, dpiY);
			return new LeadSize((int)num, (int)num2);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00006E14 File Offset: 0x00005014
		public static LogicalSize FromSize(LeadSize size)
		{
			return new LogicalSize(size);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006E28 File Offset: 0x00005028
		public void Convert(double sourceDpiX, double sourceDpiY, LogicalUnit destinationUnit, double destinationDpiX, double destinationDpiY)
		{
			if (true)
			{
			}
			LogicalSize logicalSize = this.ConvertTo(sourceDpiX, sourceDpiY, destinationUnit, destinationDpiX, destinationDpiY);
			this.a = logicalSize.a;
			this.b = logicalSize.b;
			this.c = logicalSize.c;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006E74 File Offset: 0x00005074
		public LogicalSize ConvertTo(double sourceDpiX, double sourceDpiY, LogicalUnit destinationUnit, double destinationDpiX, double destinationDpiY)
		{
			if (true)
			{
			}
			LogicalSize result;
			result.a = LogicalUnitConverter.Convert(this.a, this.c, sourceDpiX, destinationUnit, destinationDpiX);
			result.b = LogicalUnitConverter.Convert(this.b, this.c, sourceDpiY, destinationUnit, destinationDpiY);
			result.c = destinationUnit;
			return result;
		}

		// Token: 0x0400003B RID: 59
		private double a;

		// Token: 0x0400003C RID: 60
		private double b;

		// Token: 0x0400003D RID: 61
		private LogicalUnit c;

		// Token: 0x0400003E RID: 62
		public static readonly LogicalSize Empty = default(LogicalSize);
	}
}
