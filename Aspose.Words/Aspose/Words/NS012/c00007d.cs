using System;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS058;

namespace Aspose.Words.NS012
{
	// Token: 0x02000148 RID: 328
	internal class c00007d
	{
		// Token: 0x06000C00 RID: 3072 RVA: 0x00032394 File Offset: 0x00030594
		internal void m000133(int p0)
		{
			this.f00019b = 4;
			this.f00019c = 50000;
			this.f000016 = c00007d.f00019d;
			byte[] array = new byte[32];
			this.f000016.CopyTo(array, 0);
			string s = c0001c3.m000636(p0).ToString("X8");
			byte[] bytes = Encoding.Unicode.GetBytes(s);
			bytes.CopyTo(array, 16);
			this.f00019a = c00007d.m000135(array, this.f00019c);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00032410 File Offset: 0x00030610
		internal void m000134(string p0)
		{
			this.f00019b = 4;
			this.f00019c = 50000;
			this.f000016 = c00007d.f00019d;
			byte[] array = new byte[16 + Encoding.Unicode.GetByteCount(p0)];
			this.f000016.CopyTo(array, 0);
			byte[] bytes = Encoding.Unicode.GetBytes(p0);
			bytes.CopyTo(array, 16);
			this.f00019a = c00007d.m000135(array, this.f00019c);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00032484 File Offset: 0x00030684
		private static byte[] m000135(byte[] p0, int p1)
		{
			c000525 c = new c000525();
			byte[] array = c.m000da1(p0);
			byte[] array2 = new byte[24];
			for (int i = 0; i < p1; i++)
			{
				array.CopyTo(array2, 0);
				c0001c3.m00063a(i, array2, 20);
				array = c.m000da1(array2);
			}
			return array;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x000324D0 File Offset: 0x000306D0
		internal c00007d m0000f3()
		{
			return (c00007d)base.MemberwiseClone();
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000324E0 File Offset: 0x000306E0
		internal bool p00003f
		{
			get
			{
				return this.f00019a == null;
			}
		}

		// Token: 0x04000A45 RID: 2629
		internal const int f000198 = 50000;

		// Token: 0x04000A46 RID: 2630
		internal const int f000199 = 4;

		// Token: 0x04000A47 RID: 2631
		internal byte[] f00019a;

		// Token: 0x04000A48 RID: 2632
		internal byte[] f000016;

		// Token: 0x04000A49 RID: 2633
		internal int f00019b;

		// Token: 0x04000A4A RID: 2634
		internal int f00019c;

		// Token: 0x04000A4B RID: 2635
		internal static readonly byte[] f00019d = new byte[]
		{
			132,
			138,
			142,
			151,
			223,
			100,
			34,
			191,
			254,
			55,
			72,
			114,
			162,
			241,
			42,
			237
		};
	}
}
