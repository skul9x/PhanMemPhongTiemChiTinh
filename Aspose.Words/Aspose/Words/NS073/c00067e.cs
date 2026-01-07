using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x02000606 RID: 1542
	internal class c00067e
	{
		// Token: 0x06003AEF RID: 15087 RVA: 0x0013B4D8 File Offset: 0x001396D8
		internal c00067e(c000194 reader, bool isLocaShort, c000677 horizontalMetrics)
		{
			this.f000053 = reader;
			this.f001d72 = isLocaShort;
			this.f001cfc = horizontalMetrics;
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x0013B4F8 File Offset: 0x001396F8
		internal MemoryStream p000543
		{
			get
			{
				return this.f001cfe;
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06003AF1 RID: 15089 RVA: 0x0013B500 File Offset: 0x00139700
		internal MemoryStream p000544
		{
			get
			{
				return this.f001cff;
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x0013B508 File Offset: 0x00139708
		internal MemoryStream p000545
		{
			get
			{
				return this.f001d00;
			}
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x0013B510 File Offset: 0x00139710
		internal int m0011fd(c00067c p0, c00067c p1, c00002f p2)
		{
			this.m0011fe(p0);
			this.m001200(p1, p2);
			this.m0011ff();
			return this.f001d74.Count - 1;
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x0013B534 File Offset: 0x00139734
		private void m0011fe(c00067c p0)
		{
			this.f000053.p000110.Position = (long)p0.f0000e0;
			if (this.f001d72)
			{
				int num = p0.f000eca / 2;
				this.f001d73 = new int[num];
				for (int i = 0; i < num; i++)
				{
					this.f001d73[i] = (int)(this.f000053.m000540() * 2);
				}
				return;
			}
			int num2 = p0.f000eca / 4;
			this.f001d73 = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				this.f001d73[j] = this.f000053.m00053d();
			}
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x0013B5CC File Offset: 0x001397CC
		private void m0011ff()
		{
			this.f001cfe = new MemoryStream();
			c0002f8 c0002f = new c0002f8(this.f001cfe);
			if (this.f001d72)
			{
				for (int i = 0; i < this.f001d74.Count; i++)
				{
					c0002f.m000991((ushort)(this.f001d74[i] / 2));
				}
			}
			else
			{
				for (int j = 0; j < this.f001d74.Count; j++)
				{
					c0002f.m0000a9(this.f001d74[j]);
				}
			}
			c0002f.m00019d();
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x0013B654 File Offset: 0x00139854
		private void m001200(c00067c p0, c00002f p1)
		{
			c00002f c00002f = new c00002f();
			for (int i = 0; i < p1.p000006; i++)
			{
				int num = p1.m00006c(i);
				int p2 = (int)p1.m00006b(i);
				c00002f.m000063(p2, num);
			}
			this.f001d74 = new c000091();
			this.f001cff = new MemoryStream();
			c0002f8 c0002f = new c0002f8(this.f001cff);
			this.f001d00 = new MemoryStream();
			c0002f8 c0002f2 = new c0002f8(this.f001d00);
			for (int j = 0; j < c00002f.p000006; j++)
			{
				this.f001d74.Add((int)c0002f.p000110.Position);
				int num2 = (int)c00002f.m00006b(j);
				this.f000053.p000110.Position = (long)(p0.f0000e0 + this.f001d73[num2]);
				int p3 = this.f001d73[num2 + 1] - this.f001d73[num2];
				short num3 = this.f000053.m00053f();
				if (num3 <= 0)
				{
					c0002f.m0000a7(num3);
					byte[] array = this.f000053.m000542(8);
					c0002f.m000992(array, 0, array.Length);
					c00067e.enum00067f enum00067f;
					do
					{
						enum00067f = (c00067e.enum00067f)this.f000053.m000540();
						c0002f.m000991((ushort)enum00067f);
						int num4 = (int)this.f000053.m000540();
						object obj = p1.get_p000013(num4);
						int num5;
						if (obj != null)
						{
							num5 = (int)obj;
						}
						else
						{
							int num6 = c00002f.m00006c(c00002f.p000006 - 1);
							num5 = num6 + 1;
							p1.m000063(num4, num5);
							c00002f.m000063(num5, num4);
						}
						byte[] array2 = this.f000053.m000542(c00067e.m001201(enum00067f));
						c0002f.m000991((ushort)num5);
						c0002f.m000992(array2, 0, array2.Length);
					}
					while ((enum00067f & c00067e.enum00067f.f001d7a) != (c00067e.enum00067f)0);
					if ((enum00067f & c00067e.enum00067f.f001d7d) != (c00067e.enum00067f)0)
					{
						int num7 = (int)this.f000053.m000540();
						byte[] array3 = this.f000053.m000542(num7);
						c0002f.m000991((ushort)num7);
						c0002f.m000992(array3, 0, array3.Length);
					}
				}
				else
				{
					this.f000053.p000110.Position -= 2L;
					byte[] array4 = this.f000053.m000542(p3);
					c0002f.m000992(array4, 0, array4.Length);
				}
				if (c0001c3.m00063f(c0002f.p000110.Position))
				{
					c0002f.m0000a5(0);
				}
				this.f001cfc.m0011f1(num2).m000006(c0002f2);
			}
			c0002f.m00019d();
			this.f001d74.Add((int)c0002f.p000110.Position);
			c0002f2.m00019d();
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x0013B904 File Offset: 0x00139B04
		private static int m001201(c00067e.enum00067f p0)
		{
			int num;
			if ((p0 & c00067e.enum00067f.f001d75) != (c00067e.enum00067f)0)
			{
				num = 4;
			}
			else
			{
				num = 2;
			}
			if ((p0 & c00067e.enum00067f.f001d78) != (c00067e.enum00067f)0)
			{
				num += 2;
			}
			else if ((p0 & c00067e.enum00067f.f001d7b) != (c00067e.enum00067f)0)
			{
				num += 4;
			}
			else if ((p0 & c00067e.enum00067f.f001d7c) != (c00067e.enum00067f)0)
			{
				num += 8;
			}
			return num;
		}

		// Token: 0x04002ADA RID: 10970
		private c000194 f000053;

		// Token: 0x04002ADB RID: 10971
		private bool f001d72;

		// Token: 0x04002ADC RID: 10972
		private c000677 f001cfc;

		// Token: 0x04002ADD RID: 10973
		private int[] f001d73;

		// Token: 0x04002ADE RID: 10974
		private c000091 f001d74;

		// Token: 0x04002ADF RID: 10975
		private MemoryStream f001cfe;

		// Token: 0x04002AE0 RID: 10976
		private MemoryStream f001cff;

		// Token: 0x04002AE1 RID: 10977
		private MemoryStream f001d00;

		// Token: 0x02000607 RID: 1543
		[Flags]
		private enum enum00067f
		{
			// Token: 0x04002AE3 RID: 10979
			f001d75 = 1,
			// Token: 0x04002AE4 RID: 10980
			f001d76 = 2,
			// Token: 0x04002AE5 RID: 10981
			f001d77 = 4,
			// Token: 0x04002AE6 RID: 10982
			f001d78 = 8,
			// Token: 0x04002AE7 RID: 10983
			f001d79 = 16,
			// Token: 0x04002AE8 RID: 10984
			f001d7a = 32,
			// Token: 0x04002AE9 RID: 10985
			f001d7b = 64,
			// Token: 0x04002AEA RID: 10986
			f001d7c = 128,
			// Token: 0x04002AEB RID: 10987
			f001d7d = 256,
			// Token: 0x04002AEC RID: 10988
			f001d7e = 512
		}
	}
}
