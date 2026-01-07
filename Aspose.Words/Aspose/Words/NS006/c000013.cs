using System;

namespace Aspose.Words.NS006
{
	// Token: 0x020000D1 RID: 209
	internal class c000013
	{
		// Token: 0x060008C2 RID: 2242 RVA: 0x00021FF8 File Offset: 0x000201F8
		internal c000013()
		{
			this.f000030[0] = 1732584193U;
			this.f000030[1] = 4023233417U;
			this.f000030[2] = 2562383102U;
			this.f000030[3] = 271733878U;
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00022074 File Offset: 0x00020274
		// Note: this type is marked as 'beforefieldinit'.
		static c000013()
		{
			byte[] array = new byte[64];
			array[0] = 128;
			c000013.f00002e = array;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00022098 File Offset: 0x00020298
		internal void m000024(byte[] p0, int p1)
		{
			int num = (int)(this.f00002f[0] >> 3 & 63U);
			if (this.f00002f[0] + (uint)((uint)p1 << 3) < this.f00002f[0])
			{
				this.f00002f[1] += 1U;
			}
			this.f00002f[0] += (uint)((uint)p1 << 3);
			this.f00002f[1] += (uint)p1 >> 29;
			uint[] array = new uint[16];
			for (int i = 0; i < p1; i++)
			{
				this.f000031[num++] = p0[i];
				if (num == 64)
				{
					int j = 0;
					int num2 = 0;
					while (j < 16)
					{
						array[j] = (uint)((int)this.f000031[num2 + 3] << 24 | (int)this.f000031[num2 + 2] << 16 | (int)this.f000031[num2 + 1] << 8 | (int)this.f000031[num2]);
						j++;
						num2 += 4;
					}
					this.m000027(array);
					num = 0;
				}
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00022180 File Offset: 0x00020380
		internal void m000025()
		{
			uint[] array = new uint[]
			{
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				0U,
				this.f00002f[0],
				this.f00002f[1]
			};
			int num = (int)(this.f00002f[0] >> 3 & 63U);
			int p = (num < 56) ? (56 - num) : (120 - num);
			this.m000024(c000013.f00002e, p);
			int i = 0;
			int num2 = 0;
			while (i < 14)
			{
				array[i] = (uint)((int)this.f000031[num2 + 3] << 24 | (int)this.f000031[num2 + 2] << 16 | (int)this.f000031[num2 + 1] << 8 | (int)this.f000031[num2]);
				i++;
				num2 += 4;
			}
			this.m000027(array);
			this.m000026();
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00022234 File Offset: 0x00020434
		internal void m000026()
		{
			int i = 0;
			int num = 0;
			while (i < 4)
			{
				this.p000005[num] = (byte)(this.f000030[i] & 255U);
				this.p000005[num + 1] = (byte)(this.f000030[i] >> 8 & 255U);
				this.p000005[num + 2] = (byte)(this.f000030[i] >> 16 & 255U);
				this.p000005[num + 3] = (byte)(this.f000030[i] >> 24 & 255U);
				i++;
				num += 4;
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000222C0 File Offset: 0x000204C0
		private void m000027(uint[] p0)
		{
			uint num = this.f000030[0];
			uint num2 = this.f000030[1];
			uint num3 = this.f000030[2];
			uint num4 = this.f000030[3];
			c000013.m00002d(ref num, num2, num3, num4, p0[0], 7U, 3614090360U);
			c000013.m00002d(ref num4, num, num2, num3, p0[1], 12U, 3905402710U);
			c000013.m00002d(ref num3, num4, num, num2, p0[2], 17U, 606105819U);
			c000013.m00002d(ref num2, num3, num4, num, p0[3], 22U, 3250441966U);
			c000013.m00002d(ref num, num2, num3, num4, p0[4], 7U, 4118548399U);
			c000013.m00002d(ref num4, num, num2, num3, p0[5], 12U, 1200080426U);
			c000013.m00002d(ref num3, num4, num, num2, p0[6], 17U, 2821735955U);
			c000013.m00002d(ref num2, num3, num4, num, p0[7], 22U, 4249261313U);
			c000013.m00002d(ref num, num2, num3, num4, p0[8], 7U, 1770035416U);
			c000013.m00002d(ref num4, num, num2, num3, p0[9], 12U, 2336552879U);
			c000013.m00002d(ref num3, num4, num, num2, p0[10], 17U, 4294925233U);
			c000013.m00002d(ref num2, num3, num4, num, p0[11], 22U, 2304563134U);
			c000013.m00002d(ref num, num2, num3, num4, p0[12], 7U, 1804603682U);
			c000013.m00002d(ref num4, num, num2, num3, p0[13], 12U, 4254626195U);
			c000013.m00002d(ref num3, num4, num, num2, p0[14], 17U, 2792965006U);
			c000013.m00002d(ref num2, num3, num4, num, p0[15], 22U, 1236535329U);
			c000013.m00002e(ref num, num2, num3, num4, p0[1], 5U, 4129170786U);
			c000013.m00002e(ref num4, num, num2, num3, p0[6], 9U, 3225465664U);
			c000013.m00002e(ref num3, num4, num, num2, p0[11], 14U, 643717713U);
			c000013.m00002e(ref num2, num3, num4, num, p0[0], 20U, 3921069994U);
			c000013.m00002e(ref num, num2, num3, num4, p0[5], 5U, 3593408605U);
			c000013.m00002e(ref num4, num, num2, num3, p0[10], 9U, 38016083U);
			c000013.m00002e(ref num3, num4, num, num2, p0[15], 14U, 3634488961U);
			c000013.m00002e(ref num2, num3, num4, num, p0[4], 20U, 3889429448U);
			c000013.m00002e(ref num, num2, num3, num4, p0[9], 5U, 568446438U);
			c000013.m00002e(ref num4, num, num2, num3, p0[14], 9U, 3275163606U);
			c000013.m00002e(ref num3, num4, num, num2, p0[3], 14U, 4107603335U);
			c000013.m00002e(ref num2, num3, num4, num, p0[8], 20U, 1163531501U);
			c000013.m00002e(ref num, num2, num3, num4, p0[13], 5U, 2850285829U);
			c000013.m00002e(ref num4, num, num2, num3, p0[2], 9U, 4243563512U);
			c000013.m00002e(ref num3, num4, num, num2, p0[7], 14U, 1735328473U);
			c000013.m00002e(ref num2, num3, num4, num, p0[12], 20U, 2368359562U);
			c000013.m00002f(ref num, num2, num3, num4, p0[5], 4U, 4294588738U);
			c000013.m00002f(ref num4, num, num2, num3, p0[8], 11U, 2272392833U);
			c000013.m00002f(ref num3, num4, num, num2, p0[11], 16U, 1839030562U);
			c000013.m00002f(ref num2, num3, num4, num, p0[14], 23U, 4259657740U);
			c000013.m00002f(ref num, num2, num3, num4, p0[1], 4U, 2763975236U);
			c000013.m00002f(ref num4, num, num2, num3, p0[4], 11U, 1272893353U);
			c000013.m00002f(ref num3, num4, num, num2, p0[7], 16U, 4139469664U);
			c000013.m00002f(ref num2, num3, num4, num, p0[10], 23U, 3200236656U);
			c000013.m00002f(ref num, num2, num3, num4, p0[13], 4U, 681279174U);
			c000013.m00002f(ref num4, num, num2, num3, p0[0], 11U, 3936430074U);
			c000013.m00002f(ref num3, num4, num, num2, p0[3], 16U, 3572445317U);
			c000013.m00002f(ref num2, num3, num4, num, p0[6], 23U, 76029189U);
			c000013.m00002f(ref num, num2, num3, num4, p0[9], 4U, 3654602809U);
			c000013.m00002f(ref num4, num, num2, num3, p0[12], 11U, 3873151461U);
			c000013.m00002f(ref num3, num4, num, num2, p0[15], 16U, 530742520U);
			c000013.m00002f(ref num2, num3, num4, num, p0[2], 23U, 3299628645U);
			c000013.m000030(ref num, num2, num3, num4, p0[0], 6U, 4096336452U);
			c000013.m000030(ref num4, num, num2, num3, p0[7], 10U, 1126891415U);
			c000013.m000030(ref num3, num4, num, num2, p0[14], 15U, 2878612391U);
			c000013.m000030(ref num2, num3, num4, num, p0[5], 21U, 4237533241U);
			c000013.m000030(ref num, num2, num3, num4, p0[12], 6U, 1700485571U);
			c000013.m000030(ref num4, num, num2, num3, p0[3], 10U, 2399980690U);
			c000013.m000030(ref num3, num4, num, num2, p0[10], 15U, 4293915773U);
			c000013.m000030(ref num2, num3, num4, num, p0[1], 21U, 2240044497U);
			c000013.m000030(ref num, num2, num3, num4, p0[8], 6U, 1873313359U);
			c000013.m000030(ref num4, num, num2, num3, p0[15], 10U, 4264355552U);
			c000013.m000030(ref num3, num4, num, num2, p0[6], 15U, 2734768916U);
			c000013.m000030(ref num2, num3, num4, num, p0[13], 21U, 1309151649U);
			c000013.m000030(ref num, num2, num3, num4, p0[4], 6U, 4149444226U);
			c000013.m000030(ref num4, num, num2, num3, p0[11], 10U, 3174756917U);
			c000013.m000030(ref num3, num4, num, num2, p0[2], 15U, 718787259U);
			c000013.m000030(ref num2, num3, num4, num, p0[9], 21U, 3951481745U);
			this.f000030[0] += num;
			this.f000030[1] += num2;
			this.f000030[2] += num3;
			this.f000030[3] += num4;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00022844 File Offset: 0x00020A44
		private static uint m000028(uint p0, uint p1, uint p2)
		{
			return (p0 & p1) | (~p0 & p2);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00022850 File Offset: 0x00020A50
		private static uint m000029(uint p0, uint p1, uint p2)
		{
			return (p0 & p2) | (p1 & ~p2);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002285C File Offset: 0x00020A5C
		private static uint m00002a(uint p0, uint p1, uint p2)
		{
			return p0 ^ p1 ^ p2;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00022864 File Offset: 0x00020A64
		private static uint m00002b(uint p0, uint p1, uint p2)
		{
			return p1 ^ (p0 | ~p2);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002286C File Offset: 0x00020A6C
		private static uint m00002c(uint p0, uint p1)
		{
			return p0 << (int)p1 | p0 >> (int)(32U - p1);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00022880 File Offset: 0x00020A80
		private static void m00002d(ref uint p0, uint p1, uint p2, uint p3, uint p4, uint p5, uint p6)
		{
			p0 += c000013.m000028(p1, p2, p3) + p4 + p6;
			p0 = c000013.m00002c(p0, p5);
			p0 += p1;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x000228A8 File Offset: 0x00020AA8
		private static void m00002e(ref uint p0, uint p1, uint p2, uint p3, uint p4, uint p5, uint p6)
		{
			p0 += c000013.m000029(p1, p2, p3) + p4 + p6;
			p0 = c000013.m00002c(p0, p5);
			p0 += p1;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x000228D0 File Offset: 0x00020AD0
		private static void m00002f(ref uint p0, uint p1, uint p2, uint p3, uint p4, uint p5, uint p6)
		{
			p0 += c000013.m00002a(p1, p2, p3) + p4 + p6;
			p0 = c000013.m00002c(p0, p5);
			p0 += p1;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000228F8 File Offset: 0x00020AF8
		private static void m000030(ref uint p0, uint p1, uint p2, uint p3, uint p4, uint p5, uint p6)
		{
			p0 += c000013.m00002b(p1, p2, p3) + p4 + p6;
			p0 = c000013.m00002c(p0, p5);
			p0 += p1;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00022920 File Offset: 0x00020B20
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x00022928 File Offset: 0x00020B28
		internal byte[] p000005
		{
			get
			{
				return this.f000032;
			}
			set
			{
				this.f000032 = value;
			}
		}

		// Token: 0x040007D6 RID: 2006
		private const int f00001e = 7;

		// Token: 0x040007D7 RID: 2007
		private const int f00001f = 12;

		// Token: 0x040007D8 RID: 2008
		private const int f000020 = 17;

		// Token: 0x040007D9 RID: 2009
		private const int f000021 = 22;

		// Token: 0x040007DA RID: 2010
		private const int f000022 = 5;

		// Token: 0x040007DB RID: 2011
		private const int f000023 = 9;

		// Token: 0x040007DC RID: 2012
		private const int f000024 = 14;

		// Token: 0x040007DD RID: 2013
		private const int f000025 = 20;

		// Token: 0x040007DE RID: 2014
		private const int f000026 = 4;

		// Token: 0x040007DF RID: 2015
		private const int f000027 = 11;

		// Token: 0x040007E0 RID: 2016
		private const int f000028 = 16;

		// Token: 0x040007E1 RID: 2017
		private const int f000029 = 23;

		// Token: 0x040007E2 RID: 2018
		private const int f00002a = 6;

		// Token: 0x040007E3 RID: 2019
		private const int f00002b = 10;

		// Token: 0x040007E4 RID: 2020
		private const int f00002c = 15;

		// Token: 0x040007E5 RID: 2021
		private const int f00002d = 21;

		// Token: 0x040007E6 RID: 2022
		private static byte[] f00002e;

		// Token: 0x040007E7 RID: 2023
		private uint[] f00002f = new uint[2];

		// Token: 0x040007E8 RID: 2024
		private uint[] f000030 = new uint[4];

		// Token: 0x040007E9 RID: 2025
		private byte[] f000031 = new byte[64];

		// Token: 0x040007EA RID: 2026
		private byte[] f000032 = new byte[16];
	}
}
