using System;

namespace Aspose.Words.NS058
{
	// Token: 0x020004AA RID: 1194
	internal class c000521 : c000526
	{
		// Token: 0x06002B05 RID: 11013 RVA: 0x000F2098 File Offset: 0x000F0298
		public c000521()
		{
			this.f0017fc = new uint[4];
			this.f001f2b = new uint[2];
			this.f001888 = new byte[64];
			this.f001f2d = new byte[16];
			this.f001f2c = new uint[16];
			this.Initialize();
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000F20F0 File Offset: 0x000F02F0
		public override void Initialize()
		{
			this.f001f2b[0] = 0U;
			this.f001f2b[1] = 0U;
			this.f0017fc[0] = 1732584193U;
			this.f0017fc[1] = 4023233417U;
			this.f0017fc[2] = 2562383102U;
			this.f0017fc[3] = 271733878U;
			Array.Clear(this.f001888, 0, 64);
			Array.Clear(this.f001f2c, 0, 16);
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000F2160 File Offset: 0x000F0360
		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
			int num = (int)(this.f001f2b[0] >> 3 & 63U);
			this.f001f2b[0] += (uint)((uint)cbSize << 3);
			if ((ulong)this.f001f2b[0] < (ulong)((long)((long)cbSize << 3)))
			{
				this.f001f2b[1] += 1U;
			}
			this.f001f2b[1] += (uint)(cbSize >> 29);
			int num2 = 64 - num;
			int num3 = 0;
			if (cbSize >= num2)
			{
				Buffer.BlockCopy(array, ibStart, this.f001888, num, num2);
				this.m0013b7(this.f0017fc, this.f001888, 0);
				num3 = num2;
				while (num3 + 63 < cbSize)
				{
					this.m0013b7(this.f0017fc, array, num3);
					num3 += 64;
				}
				num = 0;
			}
			Buffer.BlockCopy(array, ibStart + num3, this.f001888, num, cbSize - num3);
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000F2224 File Offset: 0x000F0424
		protected override byte[] HashFinal()
		{
			byte[] array = new byte[8];
			this.m001175(array, this.f001f2b);
			uint num = this.f001f2b[0] >> 3 & 63U;
			int num2 = (int)((num < 56U) ? (56U - num) : (120U - num));
			this.HashCore(this.m0013b5(num2), 0, num2);
			this.HashCore(array, 0, 8);
			this.m001175(this.f001f2d, this.f0017fc);
			this.Initialize();
			return this.f001f2d;
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000F229C File Offset: 0x000F049C
		private byte[] m0013b5(int p0)
		{
			if (p0 > 0)
			{
				byte[] array = new byte[p0];
				array[0] = 128;
				return array;
			}
			return null;
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000F22C0 File Offset: 0x000F04C0
		private uint m000028(uint p0, uint p1, uint p2)
		{
			return (p0 & p1) | (~p0 & p2);
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x000F22CC File Offset: 0x000F04CC
		private uint m000029(uint p0, uint p1, uint p2)
		{
			return (p0 & p1) | (p0 & p2) | (p1 & p2);
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000F22DC File Offset: 0x000F04DC
		private uint m00002a(uint p0, uint p1, uint p2)
		{
			return p0 ^ p1 ^ p2;
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x000F22E4 File Offset: 0x000F04E4
		private uint m0013b6(uint p0, byte p1)
		{
			return p0 << (int)p1 | p0 >> (int)(32 - p1);
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x000F22F8 File Offset: 0x000F04F8
		private void m00002d(ref uint p0, uint p1, uint p2, uint p3, uint p4, byte p5)
		{
			p0 += this.m000028(p1, p2, p3) + p4;
			p0 = this.m0013b6(p0, p5);
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000F2318 File Offset: 0x000F0518
		private void m00002e(ref uint p0, uint p1, uint p2, uint p3, uint p4, byte p5)
		{
			p0 += this.m000029(p1, p2, p3) + p4 + 1518500249U;
			p0 = this.m0013b6(p0, p5);
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000F2340 File Offset: 0x000F0540
		private void m00002f(ref uint p0, uint p1, uint p2, uint p3, uint p4, byte p5)
		{
			p0 += this.m00002a(p1, p2, p3) + p4 + 1859775393U;
			p0 = this.m0013b6(p0, p5);
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000F2368 File Offset: 0x000F0568
		private void m001175(byte[] p0, uint[] p1)
		{
			int num = 0;
			for (int i = 0; i < p0.Length; i += 4)
			{
				p0[i] = (byte)p1[num];
				p0[i + 1] = (byte)(p1[num] >> 8);
				p0[i + 2] = (byte)(p1[num] >> 16);
				p0[i + 3] = (byte)(p1[num] >> 24);
				num++;
			}
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000F23B4 File Offset: 0x000F05B4
		private void m000d8b(uint[] p0, byte[] p1, int p2)
		{
			int i = 0;
			int num = p2;
			while (i < p0.Length)
			{
				p0[i] = (uint)((int)p1[num] | (int)p1[num + 1] << 8 | (int)p1[num + 2] << 16 | (int)p1[num + 3] << 24);
				i++;
				num += 4;
			}
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000F23F8 File Offset: 0x000F05F8
		private void m0013b7(uint[] p0, byte[] p1, int p2)
		{
			uint num = p0[0];
			uint num2 = p0[1];
			uint num3 = p0[2];
			uint num4 = p0[3];
			this.m000d8b(this.f001f2c, p1, p2);
			this.m00002d(ref num, num2, num3, num4, this.f001f2c[0], 3);
			this.m00002d(ref num4, num, num2, num3, this.f001f2c[1], 7);
			this.m00002d(ref num3, num4, num, num2, this.f001f2c[2], 11);
			this.m00002d(ref num2, num3, num4, num, this.f001f2c[3], 19);
			this.m00002d(ref num, num2, num3, num4, this.f001f2c[4], 3);
			this.m00002d(ref num4, num, num2, num3, this.f001f2c[5], 7);
			this.m00002d(ref num3, num4, num, num2, this.f001f2c[6], 11);
			this.m00002d(ref num2, num3, num4, num, this.f001f2c[7], 19);
			this.m00002d(ref num, num2, num3, num4, this.f001f2c[8], 3);
			this.m00002d(ref num4, num, num2, num3, this.f001f2c[9], 7);
			this.m00002d(ref num3, num4, num, num2, this.f001f2c[10], 11);
			this.m00002d(ref num2, num3, num4, num, this.f001f2c[11], 19);
			this.m00002d(ref num, num2, num3, num4, this.f001f2c[12], 3);
			this.m00002d(ref num4, num, num2, num3, this.f001f2c[13], 7);
			this.m00002d(ref num3, num4, num, num2, this.f001f2c[14], 11);
			this.m00002d(ref num2, num3, num4, num, this.f001f2c[15], 19);
			this.m00002e(ref num, num2, num3, num4, this.f001f2c[0], 3);
			this.m00002e(ref num4, num, num2, num3, this.f001f2c[4], 5);
			this.m00002e(ref num3, num4, num, num2, this.f001f2c[8], 9);
			this.m00002e(ref num2, num3, num4, num, this.f001f2c[12], 13);
			this.m00002e(ref num, num2, num3, num4, this.f001f2c[1], 3);
			this.m00002e(ref num4, num, num2, num3, this.f001f2c[5], 5);
			this.m00002e(ref num3, num4, num, num2, this.f001f2c[9], 9);
			this.m00002e(ref num2, num3, num4, num, this.f001f2c[13], 13);
			this.m00002e(ref num, num2, num3, num4, this.f001f2c[2], 3);
			this.m00002e(ref num4, num, num2, num3, this.f001f2c[6], 5);
			this.m00002e(ref num3, num4, num, num2, this.f001f2c[10], 9);
			this.m00002e(ref num2, num3, num4, num, this.f001f2c[14], 13);
			this.m00002e(ref num, num2, num3, num4, this.f001f2c[3], 3);
			this.m00002e(ref num4, num, num2, num3, this.f001f2c[7], 5);
			this.m00002e(ref num3, num4, num, num2, this.f001f2c[11], 9);
			this.m00002e(ref num2, num3, num4, num, this.f001f2c[15], 13);
			this.m00002f(ref num, num2, num3, num4, this.f001f2c[0], 3);
			this.m00002f(ref num4, num, num2, num3, this.f001f2c[8], 9);
			this.m00002f(ref num3, num4, num, num2, this.f001f2c[4], 11);
			this.m00002f(ref num2, num3, num4, num, this.f001f2c[12], 15);
			this.m00002f(ref num, num2, num3, num4, this.f001f2c[2], 3);
			this.m00002f(ref num4, num, num2, num3, this.f001f2c[10], 9);
			this.m00002f(ref num3, num4, num, num2, this.f001f2c[6], 11);
			this.m00002f(ref num2, num3, num4, num, this.f001f2c[14], 15);
			this.m00002f(ref num, num2, num3, num4, this.f001f2c[1], 3);
			this.m00002f(ref num4, num, num2, num3, this.f001f2c[9], 9);
			this.m00002f(ref num3, num4, num, num2, this.f001f2c[5], 11);
			this.m00002f(ref num2, num3, num4, num, this.f001f2c[13], 15);
			this.m00002f(ref num, num2, num3, num4, this.f001f2c[3], 3);
			this.m00002f(ref num4, num, num2, num3, this.f001f2c[11], 9);
			this.m00002f(ref num3, num4, num, num2, this.f001f2c[7], 11);
			this.m00002f(ref num2, num3, num4, num, this.f001f2c[15], 15);
			p0[0] += num;
			p0[1] += num2;
			p0[2] += num3;
			p0[3] += num4;
		}

		// Token: 0x040022B1 RID: 8881
		private const int f00001e = 3;

		// Token: 0x040022B2 RID: 8882
		private const int f00001f = 7;

		// Token: 0x040022B3 RID: 8883
		private const int f000020 = 11;

		// Token: 0x040022B4 RID: 8884
		private const int f000021 = 19;

		// Token: 0x040022B5 RID: 8885
		private const int f000022 = 3;

		// Token: 0x040022B6 RID: 8886
		private const int f000023 = 5;

		// Token: 0x040022B7 RID: 8887
		private const int f000024 = 9;

		// Token: 0x040022B8 RID: 8888
		private const int f000025 = 13;

		// Token: 0x040022B9 RID: 8889
		private const int f000026 = 3;

		// Token: 0x040022BA RID: 8890
		private const int f000027 = 9;

		// Token: 0x040022BB RID: 8891
		private const int f000028 = 11;

		// Token: 0x040022BC RID: 8892
		private const int f000029 = 15;

		// Token: 0x040022BD RID: 8893
		private uint[] f0017fc;

		// Token: 0x040022BE RID: 8894
		private byte[] f001888;

		// Token: 0x040022BF RID: 8895
		private uint[] f001f2b;

		// Token: 0x040022C0 RID: 8896
		private uint[] f001f2c;

		// Token: 0x040022C1 RID: 8897
		private byte[] f001f2d;
	}
}
