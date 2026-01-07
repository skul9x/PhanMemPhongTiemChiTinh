using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;

namespace Aspose.Words.NS039
{
	// Token: 0x0200036B RID: 875
	internal class c000198 : BinaryReader
	{
		// Token: 0x06001F72 RID: 8050 RVA: 0x000A88A4 File Offset: 0x000A6AA4
		internal c000198(Stream stream) : base(stream)
		{
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x000A88B0 File Offset: 0x000A6AB0
		internal int[] m000544()
		{
			int p = base.ReadInt32();
			return this.m000544(p);
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x000A88CC File Offset: 0x000A6ACC
		internal int[] m000544(int p0)
		{
			int[] array = new int[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i] = base.ReadInt32();
			}
			return array;
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x000A88F8 File Offset: 0x000A6AF8
		internal int[] m00054d(int p0)
		{
			int[] array = new int[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i] = (int)base.ReadInt16();
			}
			return array;
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x000A8924 File Offset: 0x000A6B24
		internal float[] m00054e()
		{
			int p = base.ReadInt32();
			return this.m00054e(p);
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x000A8940 File Offset: 0x000A6B40
		internal float[] m00054e(int p0)
		{
			float[] array = new float[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i] = base.ReadSingle();
			}
			return array;
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x000A896C File Offset: 0x000A6B6C
		internal string m000545(int p0)
		{
			int count = p0 * 2;
			byte[] bytes = base.ReadBytes(count);
			return Encoding.Unicode.GetString(bytes, 0, count);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000A8994 File Offset: 0x000A6B94
		internal PointF m000546()
		{
			int num = base.ReadInt32();
			int num2 = base.ReadInt32();
			return new PointF((float)num, (float)num2);
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000A89B8 File Offset: 0x000A6BB8
		internal SizeF m000548()
		{
			int num = base.ReadInt32();
			int num2 = base.ReadInt32();
			return new SizeF((float)num, (float)num2);
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x000A89DC File Offset: 0x000A6BDC
		internal RectangleF m00054f()
		{
			int[] array = this.m000544(4);
			return RectangleF.FromLTRB((float)array[0], (float)array[1], (float)array[2], (float)array[3]);
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x000A8A08 File Offset: 0x000A6C08
		internal Color m0002c7()
		{
			byte red = base.ReadByte();
			byte green = base.ReadByte();
			byte blue = base.ReadByte();
			base.ReadByte();
			return Color.FromArgb(255, (int)red, (int)green, (int)blue);
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000A8A40 File Offset: 0x000A6C40
		internal Color m000550()
		{
			byte blue = base.ReadByte();
			byte green = base.ReadByte();
			byte red = base.ReadByte();
			byte alpha = base.ReadByte();
			return Color.FromArgb((int)alpha, (int)red, (int)green, (int)blue);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x000A8A74 File Offset: 0x000A6C74
		internal PointF[] m00054b()
		{
			int p = base.ReadInt32();
			return this.m00054b(p);
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x000A8A90 File Offset: 0x000A6C90
		internal PointF[] m00054b(int p0)
		{
			PointF[] array = new PointF[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i].X = (float)base.ReadInt32();
				array[i].Y = (float)base.ReadInt32();
			}
			return array;
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000A8AD8 File Offset: 0x000A6CD8
		internal PointF[] m000551()
		{
			int p = base.ReadInt32();
			return this.m000551(p);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000A8AF4 File Offset: 0x000A6CF4
		internal PointF[] m000551(int p0)
		{
			PointF[] array = new PointF[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i].X = (float)base.ReadInt16();
				array[i].Y = (float)base.ReadInt16();
			}
			return array;
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000A8B3C File Offset: 0x000A6D3C
		internal PointF[][] m00054c()
		{
			int num = base.ReadInt32();
			base.ReadInt32();
			PointF[][] array = new PointF[num][];
			int[] array2 = this.m000544(num);
			for (int i = 0; i < num; i++)
			{
				array[i] = this.m00054b(array2[i]);
			}
			return array;
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000A8B80 File Offset: 0x000A6D80
		internal PointF[][] m000552()
		{
			int num = base.ReadInt32();
			base.ReadInt32();
			PointF[][] array = new PointF[num][];
			int[] array2 = this.m000544(num);
			for (int i = 0; i < num; i++)
			{
				array[i] = this.m000551(array2[i]);
			}
			return array;
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000A8BC4 File Offset: 0x000A6DC4
		internal Matrix m000553()
		{
			float m = this.ReadSingle();
			float m2 = this.ReadSingle();
			float m3 = this.ReadSingle();
			float m4 = this.ReadSingle();
			float dx = this.ReadSingle();
			float dy = this.ReadSingle();
			return new Matrix(m, m2, m3, m4, dx, dy);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x000A8C0C File Offset: 0x000A6E0C
		internal enum000195[] m000554(int p0)
		{
			enum000195[] array = new enum000195[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i] = (enum000195)base.ReadByte();
			}
			return array;
		}
	}
}
