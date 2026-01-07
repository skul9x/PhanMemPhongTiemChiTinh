using System;
using System.Drawing;

namespace Crownwood.Magic.Common
{
	// Token: 0x02000013 RID: 19
	public class ConversionHelper
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00003A64 File Offset: 0x00002A64
		public static string SizeToString(Size size)
		{
			return (string)ConversionHelper._sc.ConvertTo(size, ConversionHelper._stringType);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003A90 File Offset: 0x00002A90
		public static Size StringToSize(string str)
		{
			return (Size)ConversionHelper._sc.ConvertFrom(str);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003AB8 File Offset: 0x00002AB8
		public static string PointToString(Point point)
		{
			return (string)ConversionHelper._pc.ConvertTo(point, ConversionHelper._stringType);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003AE4 File Offset: 0x00002AE4
		public static Point StringToPoint(string str)
		{
			return (Point)ConversionHelper._pc.ConvertFrom(str);
		}

		// Token: 0x0400000F RID: 15
		protected static SizeConverter _sc = new SizeConverter();

		// Token: 0x04000010 RID: 16
		protected static PointConverter _pc = new PointConverter();

		// Token: 0x04000011 RID: 17
		protected static Type _stringType = Type.GetType("System.String");
	}
}
