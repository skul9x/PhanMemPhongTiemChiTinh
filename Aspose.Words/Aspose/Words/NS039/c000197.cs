using System;
using System.Drawing;
using System.IO;
using System.Text;

namespace Aspose.Words.NS039
{
	// Token: 0x0200036A RID: 874
	internal class c000197 : BinaryReader
	{
		// Token: 0x06001F65 RID: 8037 RVA: 0x000A8680 File Offset: 0x000A6880
		internal c000197(Stream stream) : base(stream)
		{
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x000A868C File Offset: 0x000A688C
		internal int[] m000544()
		{
			ushort p = base.ReadUInt16();
			return this.m000544((int)p);
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x000A86A8 File Offset: 0x000A68A8
		internal int[] m000544(int p0)
		{
			int[] array = new int[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i] = (int)base.ReadInt16();
			}
			return array;
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x000A86D4 File Offset: 0x000A68D4
		internal string m000545(int p0)
		{
			StringBuilder stringBuilder = new StringBuilder(p0);
			for (int i = 0; i < p0; i++)
			{
				byte b = base.ReadByte();
				if (b == 0)
				{
					break;
				}
				stringBuilder.Append((char)b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x000A870C File Offset: 0x000A690C
		internal PointF m000546()
		{
			short num = base.ReadInt16();
			short num2 = base.ReadInt16();
			return new PointF((float)num2, (float)num);
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x000A8730 File Offset: 0x000A6930
		internal Point m000547()
		{
			short y = base.ReadInt16();
			short x = base.ReadInt16();
			return new Point((int)x, (int)y);
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x000A8754 File Offset: 0x000A6954
		internal SizeF m000548()
		{
			short num = base.ReadInt16();
			short num2 = base.ReadInt16();
			return new SizeF((float)num2, (float)num);
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x000A8778 File Offset: 0x000A6978
		internal RectangleF m000549()
		{
			int[] array = this.m000544(4);
			return RectangleF.FromLTRB((float)array[3], (float)array[2], (float)array[1], (float)array[0]);
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x000A87A4 File Offset: 0x000A69A4
		internal RectangleF m00054a()
		{
			int[] array = this.m000544(4);
			return new RectangleF((float)array[3], (float)array[2], (float)array[1], (float)array[0]);
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x000A87D0 File Offset: 0x000A69D0
		internal Color m0002c7()
		{
			byte red = base.ReadByte();
			byte green = base.ReadByte();
			byte blue = base.ReadByte();
			base.ReadByte();
			return Color.FromArgb((int)red, (int)green, (int)blue);
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x000A8804 File Offset: 0x000A6A04
		internal PointF[] m00054b()
		{
			ushort p = base.ReadUInt16();
			return this.m00054b((int)p);
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x000A8820 File Offset: 0x000A6A20
		internal PointF[] m00054b(int p0)
		{
			PointF[] array = new PointF[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i].X = (float)base.ReadInt16();
				array[i].Y = (float)base.ReadInt16();
			}
			return array;
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x000A8868 File Offset: 0x000A6A68
		internal PointF[][] m00054c()
		{
			ushort num = base.ReadUInt16();
			PointF[][] array = new PointF[(int)num][];
			int[] array2 = this.m000544((int)num);
			for (int i = 0; i < (int)num; i++)
			{
				array[i] = this.m00054b(array2[i]);
			}
			return array;
		}
	}
}
