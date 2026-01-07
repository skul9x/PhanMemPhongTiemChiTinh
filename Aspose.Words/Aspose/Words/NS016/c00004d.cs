using System;
using System.Drawing;

namespace Aspose.Words.NS016
{
	// Token: 0x02000250 RID: 592
	internal class c00004d
	{
		// Token: 0x060013F4 RID: 5108 RVA: 0x00051468 File Offset: 0x0004F668
		private c00004d()
		{
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0005151C File Offset: 0x0004F71C
		internal static enum000049 m000097(Color p0)
		{
			return c00004d.m000099(c00004d.m00009c(p0));
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0005152C File Offset: 0x0004F72C
		internal static Color m000098(enum000049 p0)
		{
			return c00004d.m00009d(c00004d.m00009b(p0));
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0005153C File Offset: 0x0004F73C
		internal static enum000049 m000099(int p0)
		{
			if (p0 == c000048.f00009e)
			{
				return enum000049.f00009e;
			}
			double num = double.MaxValue;
			enum000049 result = enum000049.f00009f;
			for (int i = 0; i < c00004d.f0000bd.Length; i++)
			{
				double num2 = c00004d.m00009a(c00004d.f0000bd[i], p0);
				if (num2 <= num)
				{
					result = (enum000049)i;
					num = num2;
				}
			}
			return result;
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x00051588 File Offset: 0x0004F788
		private static double m00009a(int p0, int p1)
		{
			byte b = (byte)(p0 & 255);
			byte b2 = (byte)((p0 & 65280) >> 8);
			byte b3 = (byte)((p0 & 16711680) >> 16);
			byte b4 = (byte)(p1 & 255);
			byte b5 = (byte)((p1 & 65280) >> 8);
			byte b6 = (byte)((p1 & 16711680) >> 16);
			return (double)(Math.Abs((int)(b - b4)) + Math.Abs((int)(b2 - b5)) + Math.Abs((int)(b3 - b6)));
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x000515F4 File Offset: 0x0004F7F4
		internal static int m00009b(enum000049 p0)
		{
			if (p0 < (enum000049)c00004d.f0000bd.Length)
			{
				return c00004d.f0000bd[(int)p0];
			}
			return c000048.f00009e;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00051610 File Offset: 0x0004F810
		internal static int m00009c(Color p0)
		{
			int num = 0;
			num |= (int)p0.R;
			num |= (int)p0.G << 8;
			num |= (int)p0.B << 16;
			return num | (int)(~(int)p0.A) << 24;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x00051654 File Offset: 0x0004F854
		internal static Color m00009d(int p0)
		{
			int red = p0 & 255;
			int green = p0 >> 8 & 255;
			int blue = p0 >> 16 & 255;
			int num = p0 >> 24 & 255;
			int alpha = ~num & 255;
			return Color.FromArgb(alpha, red, green, blue);
		}

		// Token: 0x040014C1 RID: 5313
		private static readonly int[] f0000bd = new int[]
		{
			c000048.f00009e,
			c000048.f00009f,
			c000048.f0000a0,
			c000048.f0000a1,
			c000048.f0000a2,
			c000048.f0000a3,
			c000048.f0000a4,
			c000048.f0000a5,
			c000048.f0000a6,
			c000048.f0000a7,
			c000048.f0000a8,
			c000048.f0000a9,
			c000048.f0000aa,
			c000048.f0000ab,
			c000048.f0000ac,
			c000048.f0000ad,
			c000048.f0000ae
		};
	}
}
