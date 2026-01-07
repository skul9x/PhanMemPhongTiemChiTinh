using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x02000605 RID: 1541
	internal class c00067c
	{
		// Token: 0x06003AEB RID: 15083 RVA: 0x0013B37C File Offset: 0x0013957C
		internal c00067c(c000194 reader)
		{
			this.f000034 = new string(reader.m000543(4));
			this.f001d67 = reader.m00053d();
			this.f0000e0 = reader.m00053d();
			this.f000eca = reader.m00053d();
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x0013B3BC File Offset: 0x001395BC
		internal void m000006(c0002f8 p0)
		{
			for (int i = 0; i < this.f000034.Length; i++)
			{
				p0.m0000a5((byte)this.f000034[i]);
			}
			p0.m0000a9(this.f001d67);
			p0.m0000a9(this.f0000e0);
			p0.m0000a9(this.f000eca);
		}

		// Token: 0x06003AED RID: 15085 RVA: 0x0013B418 File Offset: 0x00139618
		internal c00067c m0000f3()
		{
			return (c00067c)base.MemberwiseClone();
		}

		// Token: 0x06003AEE RID: 15086 RVA: 0x0013B428 File Offset: 0x00139628
		internal static int m0011fc(byte[] p0, int p1, int p2)
		{
			int num = 0;
			int num2 = p1;
			int num3 = p2 / 4;
			int num4;
			int num5;
			int num6;
			int num7;
			for (int i = 0; i < num3; i++)
			{
				num4 = (int)p0[num2++];
				num5 = (int)p0[num2++];
				num6 = (int)p0[num2++];
				num7 = (int)p0[num2++];
				int num8 = num7 | num6 << 8 | num5 << 16 | num4 << 24;
				num += num8;
			}
			num4 = (int)((num2 < p2) ? p0[num2++] : 0);
			num5 = (int)((num2 < p2) ? p0[num2++] : 0);
			num6 = (int)((num2 < p2) ? p0[num2++] : 0);
			num7 = 0;
			int num9 = num7 | num6 << 8 | num5 << 16 | num4 << 24;
			return num + num9;
		}

		// Token: 0x04002AD5 RID: 10965
		internal const int f0000d5 = 16;

		// Token: 0x04002AD6 RID: 10966
		internal string f000034;

		// Token: 0x04002AD7 RID: 10967
		internal int f001d67;

		// Token: 0x04002AD8 RID: 10968
		internal int f0000e0;

		// Token: 0x04002AD9 RID: 10969
		internal int f000eca;
	}
}
