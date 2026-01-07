using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200049A RID: 1178
	internal class c000514
	{
		// Token: 0x06002A92 RID: 10898 RVA: 0x000EEE08 File Offset: 0x000ED008
		static c000514()
		{
			try
			{
				byte[] array = new byte[288];
				int i = 0;
				while (i < 144)
				{
					array[i++] = 8;
				}
				while (i < 256)
				{
					array[i++] = 9;
				}
				while (i < 280)
				{
					array[i++] = 7;
				}
				while (i < 288)
				{
					array[i++] = 8;
				}
				c000514.f00184b = new c000514(array);
				array = new byte[32];
				i = 0;
				while (i < 32)
				{
					array[i++] = 5;
				}
				c000514.f00184c = new c000514(array);
			}
			catch (Exception)
			{
				throw new InvalidOperationException(string.Intern("InflaterHuffmanTree: static tree length illegal"));
			}
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x000EEEC8 File Offset: 0x000ED0C8
		public c000514(byte[] codeLengths)
		{
			this.m000d73(codeLengths);
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x000EEED8 File Offset: 0x000ED0D8
		private void m000d73(byte[] p0)
		{
			int[] array = new int[c000514.f001849 + 1];
			int[] array2 = new int[c000514.f001849 + 1];
			foreach (int num in p0)
			{
				if (num > 0)
				{
					array[num]++;
				}
			}
			int num2 = 0;
			int num3 = 512;
			for (int j = 1; j <= c000514.f001849; j++)
			{
				array2[j] = num2;
				num2 += array[j] << 16 - j;
				if (j >= 10)
				{
					int num4 = array2[j] & 130944;
					int num5 = num2 & 130944;
					num3 += num5 - num4 >> 16 - j;
				}
			}
			this.f00184a = new short[num3];
			int num6 = 512;
			for (int k = c000514.f001849; k >= 10; k--)
			{
				int num7 = num2 & 130944;
				num2 -= array[k] << 16 - k;
				int num8 = num2 & 130944;
				for (int l = num8; l < num7; l += 128)
				{
					this.f00184a[(int)c000515.m000d75(l)] = (short)(-num6 << 4 | k);
					num6 += 1 << k - 9;
				}
			}
			for (int m = 0; m < p0.Length; m++)
			{
				int num9 = (int)p0[m];
				if (num9 != 0)
				{
					num2 = array2[num9];
					int num10 = (int)c000515.m000d75(num2);
					if (num9 <= 9)
					{
						do
						{
							this.f00184a[num10] = (short)(m << 4 | num9);
							num10 += 1 << num9;
						}
						while (num10 < 512);
					}
					else
					{
						int num11 = (int)this.f00184a[num10 & 511];
						int num12 = 1 << (num11 & 15);
						num11 = -(num11 >> 4);
						do
						{
							this.f00184a[num11 | num10 >> 9] = (short)(m << 4 | num9);
							num10 += 1 << num9;
						}
						while (num10 < num12);
					}
					array2[num9] = num2 + (1 << 16 - num9);
				}
			}
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x000EF0D4 File Offset: 0x000ED2D4
		public int m000d74(c000518 p0)
		{
			int num;
			if ((num = p0.m000d8c(9)) >= 0)
			{
				int num2;
				if ((num2 = (int)this.f00184a[num]) >= 0)
				{
					p0.m000d8d(num2 & 15);
					return num2 >> 4;
				}
				int num3 = -(num2 >> 4);
				int p = num2 & 15;
				if ((num = p0.m000d8c(p)) >= 0)
				{
					num2 = (int)this.f00184a[num3 | num >> 9];
					p0.m000d8d(num2 & 15);
					return num2 >> 4;
				}
				int p0003ab = p0.p0003ab;
				num = p0.m000d8c(p0003ab);
				num2 = (int)this.f00184a[num3 | num >> 9];
				if ((num2 & 15) <= p0003ab)
				{
					p0.m000d8d(num2 & 15);
					return num2 >> 4;
				}
				return -1;
			}
			else
			{
				int p0003ab2 = p0.p0003ab;
				num = p0.m000d8c(p0003ab2);
				int num2 = (int)this.f00184a[num];
				if (num2 >= 0 && (num2 & 15) <= p0003ab2)
				{
					p0.m000d8d(num2 & 15);
					return num2 >> 4;
				}
				return -1;
			}
		}

		// Token: 0x04002239 RID: 8761
		private static int f001849 = 15;

		// Token: 0x0400223A RID: 8762
		private short[] f00184a;

		// Token: 0x0400223B RID: 8763
		public static c000514 f00184b;

		// Token: 0x0400223C RID: 8764
		public static c000514 f00184c;
	}
}
