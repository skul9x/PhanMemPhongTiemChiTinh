using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS003;
using Aspose.Words.NS013;

namespace Aspose.Words.NS008
{
	// Token: 0x020000EA RID: 234
	internal class c000023 : i0001ad
	{
		// Token: 0x060009C3 RID: 2499 RVA: 0x00026688 File Offset: 0x00024888
		internal c000023(BinaryReader reader)
		{
			this.f001dfe = reader.ReadInt32();
			this.f001dff = reader.ReadInt32();
			this.f001e00 = reader.ReadInt32();
			this.f001e01 = reader.ReadInt32();
			this.f001e02 = reader.ReadInt32();
			int num = (int)reader.ReadUInt16();
			this.f001e03 = ((num & 1) != 0);
			this.f001e04 = (RelativeHorizontalPosition)((num & 6) >> 1);
			this.f001e05 = (RelativeVerticalPosition)((num & 24) >> 3);
			this.f001e06 = (WrapType)((num & 480) >> 5);
			this.f001e07 = (WrapSide)((num & 7680) >> 9);
			this.f001e08 = ((num & 8192) != 0);
			this.f001e09 = ((num & 16384) != 0);
			this.f001e0a = ((num & 32768) != 0);
			this.f001df9 = reader.ReadInt32();
			bool flag = c000023.f00000d;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00026770 File Offset: 0x00024970
		internal c000023(ShapeBase shape)
		{
			this.f001dfe = shape.p0000a6;
			this.f001e03 = false;
			this.f001e08 = false;
			if (shape.WrapType != WrapType.Inline)
			{
				this.f001dff = c00026e.m00040b(shape.Left);
				this.f001e00 = c00026e.m00040b(shape.Top);
				this.f001e01 = c00026e.m00040b(shape.Left + shape.Width);
				this.f001e02 = c00026e.m00040b(shape.Top + shape.Height);
				this.f001e04 = shape.RelativeHorizontalPosition;
				if (this.f001e04 > RelativeHorizontalPosition.Column)
				{
					this.f001e04 = RelativeHorizontalPosition.Column;
				}
				this.f001e05 = shape.RelativeVerticalPosition;
				if (this.f001e05 > RelativeVerticalPosition.Paragraph)
				{
					this.f001e05 = RelativeVerticalPosition.Paragraph;
				}
				this.f001e06 = shape.WrapType;
				this.f001e07 = shape.WrapSide;
				this.f001e09 = shape.BehindText;
				this.f001e0a = shape.AnchorLocked;
			}
			else
			{
				this.f001dff = 0;
				this.f001e00 = 0;
				this.f001e01 = c00026e.m00040b(shape.Width);
				this.f001e02 = c00026e.m00040b(shape.Height);
				this.f001e04 = RelativeHorizontalPosition.Column;
				this.f001e05 = RelativeVerticalPosition.Paragraph;
				this.f001e06 = WrapType.None;
				this.f001e07 = WrapSide.Both;
				this.f001e09 = false;
				this.f001e0a = true;
			}
			this.f001df9 = 0;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x000268C8 File Offset: 0x00024AC8
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001dfe);
			p0.Write(this.f001dff);
			p0.Write(this.f001e00);
			p0.Write(this.f001e01);
			p0.Write(this.f001e02);
			int num = 0;
			num |= (this.f001e03 ? 1 : 0);
			num |= (int)((int)this.f001e04 << 1);
			num |= (int)((int)this.f001e05 << 3);
			num |= (int)((int)this.f001e06 << 5);
			num |= (int)((int)this.f001e07 << 9);
			num |= (this.f001e08 ? 8192 : 0);
			num |= (this.f001e09 ? 16384 : 0);
			num |= (this.f001e0a ? 32768 : 0);
			p0.Write((ushort)num);
			p0.Write(this.f001df9);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002699C File Offset: 0x00024B9C
		internal void m000743(ShapeBase p0)
		{
			p0.Left = c00026e.m000806(this.f001dff);
			p0.Top = c00026e.m000806(this.f001e00);
			p0.m001379(c00026e.m000806(this.f001e01 - this.f001dff));
			p0.m00137b(c00026e.m000806(this.f001e02 - this.f001e00));
			c000023.m00124d(p0, 4097, this.f001e06);
			c000023.m00124d(p0, 4098, this.f001e07);
			c000023.m00124d(p0, 4099, this.f001e0a);
			c000023.m00124d(p0, 954, this.f001e09);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00026A54 File Offset: 0x00024C54
		private static void m00124d(ShapeBase p0, int p1, object p2)
		{
			if (!p0.p00027b.m000067(p1))
			{
				p0.p00027b.SetAttr(p1, p2);
			}
		}

		// Token: 0x04000844 RID: 2116
		internal const int f0000d5 = 26;

		// Token: 0x04000845 RID: 2117
		internal int f001dfe;

		// Token: 0x04000846 RID: 2118
		internal int f001dff;

		// Token: 0x04000847 RID: 2119
		internal int f001e00;

		// Token: 0x04000848 RID: 2120
		internal int f001e01;

		// Token: 0x04000849 RID: 2121
		internal int f001e02;

		// Token: 0x0400084A RID: 2122
		internal bool f001e03;

		// Token: 0x0400084B RID: 2123
		internal RelativeHorizontalPosition f001e04;

		// Token: 0x0400084C RID: 2124
		internal RelativeVerticalPosition f001e05;

		// Token: 0x0400084D RID: 2125
		internal WrapType f001e06;

		// Token: 0x0400084E RID: 2126
		internal WrapSide f001e07;

		// Token: 0x0400084F RID: 2127
		internal bool f001e08;

		// Token: 0x04000850 RID: 2128
		internal bool f001e09;

		// Token: 0x04000851 RID: 2129
		internal bool f001e0a;

		// Token: 0x04000852 RID: 2130
		internal int f001df9;

		// Token: 0x04000853 RID: 2131
		internal static bool f00000d;
	}
}
