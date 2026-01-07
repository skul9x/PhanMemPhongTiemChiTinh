using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Leadtools.Forms.Internal;
using Leadtools.Internal;

namespace Leadtools.Forms
{
	// Token: 0x02000006 RID: 6
	[DataContract(Name = "LogicalLength")]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LogicalLength
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000021E4 File Offset: 0x000003E4
		public LogicalLength(double value, LogicalUnit unit)
		{
			this.a = value;
			this.b = unit;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002200 File Offset: 0x00000400
		public LogicalLength(double value)
		{
			this.a = value;
			this.b = LogicalUnit.Pixel;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000221C File Offset: 0x0000041C
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.a == 0.0;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000223C File Offset: 0x0000043C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002250 File Offset: 0x00000450
		[LEADPropertyOrder(1)]
		[Description("Value in units")]
		[Category("\tValue")]
		[DataMember(Name = "value", IsRequired = true, Order = 0)]
		[DisplayName("\t\tValue")]
		public double Value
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002264 File Offset: 0x00000464
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002278 File Offset: 0x00000478
		[LEADPropertyOrder(2)]
		[Description("Unit of Value")]
		[Category("\tValue")]
		[DisplayName("\tUnit")]
		public LogicalUnit Unit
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

		// Token: 0x0600000C RID: 12 RVA: 0x0000228C File Offset: 0x0000048C
		public static bool operator ==(LogicalLength left, LogicalLength right)
		{
			if (left.Value == right.Value)
			{
				if (true)
				{
				}
				return left.Unit == right.Unit;
			}
			return false;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022C8 File Offset: 0x000004C8
		public static bool operator !=(LogicalLength left, LogicalLength right)
		{
			return !(left == right);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022E0 File Offset: 0x000004E0
		public static LogicalLength operator +(LogicalLength left, LogicalLength right)
		{
			return LogicalLength.Add(left, right);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022F4 File Offset: 0x000004F4
		public static LogicalLength operator -(LogicalLength left, LogicalLength right)
		{
			return LogicalLength.Subtract(left, right);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002308 File Offset: 0x00000508
		public static LogicalLength Add(LogicalLength left, LogicalLength right)
		{
			if (left.b == right.b)
			{
				if (true)
				{
				}
				return new LogicalLength(left.a + right.a, left.b);
			}
			double num = LogicalUnitConverter.Convert(right.a, right.b, 0.0, left.b, 0.0);
			return new LogicalLength(left.a + num, left.b);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002390 File Offset: 0x00000590
		public static LogicalLength Subtract(LogicalLength left, LogicalLength right)
		{
			if (left.b == right.b)
			{
				return new LogicalLength(left.a - right.a, left.b);
			}
			if (true)
			{
			}
			double num = LogicalUnitConverter.Convert(right.a, right.b, 0.0, left.b, 0.0);
			return new LogicalLength(left.a - num, left.b);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002418 File Offset: 0x00000618
		public override bool Equals(object obj)
		{
			int num = 2;
			LogicalLength logicalLength;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_6A;
				case 1:
					if (true)
					{
					}
					if (!(obj is LogicalLength))
					{
						num = 3;
						continue;
					}
					logicalLength = (LogicalLength)obj;
					num = 4;
					continue;
				case 3:
					return false;
				case 4:
					if (logicalLength.a == this.a)
					{
						num = 0;
						continue;
					}
					return false;
				case 5:
					return false;
				}
				if (obj == null)
				{
					num = 5;
				}
				else
				{
					num = 1;
				}
			}
			return false;
			IL_6A:
			return logicalLength.b == this.b;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024D4 File Offset: 0x000006D4
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024F4 File Offset: 0x000006F4
		public override string ToString()
		{
			int a_ = 13;
			if (true)
			{
			}
			return string.Format(CultureInfo.CurrentCulture, <Module>.a("軴賶꿸髺釼諾搀㸂縄㜆琈⬊瘌㸎氐渒栔", a_), new object[]
			{
				this.a,
				LogicalUnitConverter.GetUnitAbbreviation(this.b)
			});
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002550 File Offset: 0x00000750
		public double ToPixels(double dpi)
		{
			if (this.b == LogicalUnit.Pixel)
			{
				if (true)
				{
				}
				return this.a;
			}
			return LogicalUnitConverter.ConvertToPixels(this.a, this.b, dpi);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000258C File Offset: 0x0000078C
		public static LogicalLength FromPixels(double value)
		{
			return new LogicalLength(value);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000025A0 File Offset: 0x000007A0
		public void Convert(double sourceDpi, LogicalUnit destinationUnit, double destinationDpi)
		{
			if (true)
			{
			}
			LogicalLength logicalLength = this.ConvertTo(sourceDpi, destinationUnit, destinationDpi);
			this.a = logicalLength.a;
			this.b = logicalLength.b;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000025DC File Offset: 0x000007DC
		public LogicalLength ConvertTo(double sourceDpi, LogicalUnit destinationUnit, double destinationDpi)
		{
			if (true)
			{
			}
			LogicalLength result;
			result.a = LogicalUnitConverter.Convert(this.a, this.b, sourceDpi, destinationUnit, destinationDpi);
			result.b = destinationUnit;
			return result;
		}

		// Token: 0x0400000D RID: 13
		private double a;

		// Token: 0x0400000E RID: 14
		private LogicalUnit b;

		// Token: 0x0400000F RID: 15
		public static readonly LogicalLength Empty = default(LogicalLength);
	}
}
