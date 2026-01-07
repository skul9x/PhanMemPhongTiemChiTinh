using System;

namespace Aspose.Words.NS058
{
	// Token: 0x020004AD RID: 1197
	internal class c000525
	{
		// Token: 0x06002B20 RID: 11040 RVA: 0x000F29A4 File Offset: 0x000F0BA4
		public c000525()
		{
			this.f0018b0 = new uint[5];
			this.f0018b1 = new byte[64];
			this.f0018b3 = new uint[80];
			this.m000da4();
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000F29D8 File Offset: 0x000F0BD8
		public byte[] m000da1(byte[] p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("input");
			}
			this.m000da2(p0, 0, p0.Length);
			this.f0018b4 = this.m000da3();
			this.m000da4();
			return this.f0018b4;
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x000F2A0C File Offset: 0x000F0C0C
		private void m000da2(byte[] p0, int p1, int p2)
		{
			if (this.f0018b2 != 0)
			{
				if (p2 < 64 - this.f0018b2)
				{
					Buffer.BlockCopy(p0, p1, this.f0018b1, this.f0018b2, p2);
					this.f0018b2 += p2;
					return;
				}
				int i = 64 - this.f0018b2;
				Buffer.BlockCopy(p0, p1, this.f0018b1, this.f0018b2, i);
				this.m000da5(this.f0018b1, 0);
				this.f0018b2 = 0;
				p1 += i;
				p2 -= i;
			}
			for (int i = 0; i < p2 - p2 % 64; i += 64)
			{
				this.m000da5(p0, p1 + i);
			}
			if (p2 % 64 != 0)
			{
				Buffer.BlockCopy(p0, p2 - p2 % 64 + p1, this.f0018b1, 0, p2 % 64);
				this.f0018b2 = p2 % 64;
			}
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000F2AD4 File Offset: 0x000F0CD4
		private byte[] m000da3()
		{
			byte[] array = new byte[20];
			this.m000da6(this.f0018b1, 0, this.f0018b2);
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					array[i * 4 + j] = (byte)(this.f0018b0[i] >> 8 * (3 - j));
				}
			}
			return array;
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000F2B30 File Offset: 0x000F0D30
		private void m000da4()
		{
			this.f000f4f = 0UL;
			this.f0018b2 = 0;
			this.f0018b0[0] = 1732584193U;
			this.f0018b0[1] = 4023233417U;
			this.f0018b0[2] = 2562383102U;
			this.f0018b0[3] = 271733878U;
			this.f0018b0[4] = 3285377520U;
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000F2B90 File Offset: 0x000F0D90
		private void m000da5(byte[] p0, int p1)
		{
			this.f000f4f += 64UL;
			for (int i = 0; i < 16; i++)
			{
				this.f0018b3[i] = (uint)((int)p0[p1 + 4 * i] << 24 | (int)p0[p1 + 4 * i + 1] << 16 | (int)p0[p1 + 4 * i + 2] << 8 | (int)p0[p1 + 4 * i + 3]);
			}
			for (int i = 16; i < 80; i++)
			{
				this.f0018b3[i] = ((this.f0018b3[i - 3] ^ this.f0018b3[i - 8] ^ this.f0018b3[i - 14] ^ this.f0018b3[i - 16]) << 1 | (this.f0018b3[i - 3] ^ this.f0018b3[i - 8] ^ this.f0018b3[i - 14] ^ this.f0018b3[i - 16]) >> 31);
			}
			uint num = this.f0018b0[0];
			uint num2 = this.f0018b0[1];
			uint num3 = this.f0018b0[2];
			uint num4 = this.f0018b0[3];
			uint num5 = this.f0018b0[4];
			num5 += (num << 5 | num >> 27) + (((num3 ^ num4) & num2) ^ num4) + 1518500249U + this.f0018b3[0];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (((num2 ^ num3) & num) ^ num3) + 1518500249U + this.f0018b3[1];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (((num ^ num2) & num5) ^ num2) + 1518500249U + this.f0018b3[2];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (((num5 ^ num) & num4) ^ num) + 1518500249U + this.f0018b3[3];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (((num4 ^ num5) & num3) ^ num5) + 1518500249U + this.f0018b3[4];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (((num3 ^ num4) & num2) ^ num4) + 1518500249U + this.f0018b3[5];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (((num2 ^ num3) & num) ^ num3) + 1518500249U + this.f0018b3[6];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (((num ^ num2) & num5) ^ num2) + 1518500249U + this.f0018b3[7];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (((num5 ^ num) & num4) ^ num) + 1518500249U + this.f0018b3[8];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (((num4 ^ num5) & num3) ^ num5) + 1518500249U + this.f0018b3[9];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (((num3 ^ num4) & num2) ^ num4) + 1518500249U + this.f0018b3[10];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (((num2 ^ num3) & num) ^ num3) + 1518500249U + this.f0018b3[11];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (((num ^ num2) & num5) ^ num2) + 1518500249U + this.f0018b3[12];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (((num5 ^ num) & num4) ^ num) + 1518500249U + this.f0018b3[13];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (((num4 ^ num5) & num3) ^ num5) + 1518500249U + this.f0018b3[14];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (((num3 ^ num4) & num2) ^ num4) + 1518500249U + this.f0018b3[15];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (((num2 ^ num3) & num) ^ num3) + 1518500249U + this.f0018b3[16];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (((num ^ num2) & num5) ^ num2) + 1518500249U + this.f0018b3[17];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (((num5 ^ num) & num4) ^ num) + 1518500249U + this.f0018b3[18];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (((num4 ^ num5) & num3) ^ num5) + 1518500249U + this.f0018b3[19];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 1859775393U + this.f0018b3[20];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 1859775393U + this.f0018b3[21];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 1859775393U + this.f0018b3[22];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 1859775393U + this.f0018b3[23];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 1859775393U + this.f0018b3[24];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 1859775393U + this.f0018b3[25];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 1859775393U + this.f0018b3[26];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 1859775393U + this.f0018b3[27];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 1859775393U + this.f0018b3[28];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 1859775393U + this.f0018b3[29];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 1859775393U + this.f0018b3[30];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 1859775393U + this.f0018b3[31];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 1859775393U + this.f0018b3[32];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 1859775393U + this.f0018b3[33];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 1859775393U + this.f0018b3[34];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 1859775393U + this.f0018b3[35];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 1859775393U + this.f0018b3[36];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 1859775393U + this.f0018b3[37];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 1859775393U + this.f0018b3[38];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 1859775393U + this.f0018b3[39];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + ((num2 & num3) | (num2 & num4) | (num3 & num4)) + 2400959708U + this.f0018b3[40];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + ((num & num2) | (num & num3) | (num2 & num3)) + 2400959708U + this.f0018b3[41];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + ((num5 & num) | (num5 & num2) | (num & num2)) + 2400959708U + this.f0018b3[42];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + ((num4 & num5) | (num4 & num) | (num5 & num)) + 2400959708U + this.f0018b3[43];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + ((num3 & num4) | (num3 & num5) | (num4 & num5)) + 2400959708U + this.f0018b3[44];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + ((num2 & num3) | (num2 & num4) | (num3 & num4)) + 2400959708U + this.f0018b3[45];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + ((num & num2) | (num & num3) | (num2 & num3)) + 2400959708U + this.f0018b3[46];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + ((num5 & num) | (num5 & num2) | (num & num2)) + 2400959708U + this.f0018b3[47];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + ((num4 & num5) | (num4 & num) | (num5 & num)) + 2400959708U + this.f0018b3[48];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + ((num3 & num4) | (num3 & num5) | (num4 & num5)) + 2400959708U + this.f0018b3[49];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + ((num2 & num3) | (num2 & num4) | (num3 & num4)) + 2400959708U + this.f0018b3[50];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + ((num & num2) | (num & num3) | (num2 & num3)) + 2400959708U + this.f0018b3[51];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + ((num5 & num) | (num5 & num2) | (num & num2)) + 2400959708U + this.f0018b3[52];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + ((num4 & num5) | (num4 & num) | (num5 & num)) + 2400959708U + this.f0018b3[53];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + ((num3 & num4) | (num3 & num5) | (num4 & num5)) + 2400959708U + this.f0018b3[54];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + ((num2 & num3) | (num2 & num4) | (num3 & num4)) + 2400959708U + this.f0018b3[55];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + ((num & num2) | (num & num3) | (num2 & num3)) + 2400959708U + this.f0018b3[56];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + ((num5 & num) | (num5 & num2) | (num & num2)) + 2400959708U + this.f0018b3[57];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + ((num4 & num5) | (num4 & num) | (num5 & num)) + 2400959708U + this.f0018b3[58];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + ((num3 & num4) | (num3 & num5) | (num4 & num5)) + 2400959708U + this.f0018b3[59];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 3395469782U + this.f0018b3[60];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 3395469782U + this.f0018b3[61];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 3395469782U + this.f0018b3[62];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 3395469782U + this.f0018b3[63];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 3395469782U + this.f0018b3[64];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 3395469782U + this.f0018b3[65];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 3395469782U + this.f0018b3[66];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 3395469782U + this.f0018b3[67];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 3395469782U + this.f0018b3[68];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 3395469782U + this.f0018b3[69];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 3395469782U + this.f0018b3[70];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 3395469782U + this.f0018b3[71];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 3395469782U + this.f0018b3[72];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 3395469782U + this.f0018b3[73];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 3395469782U + this.f0018b3[74];
			num3 = (num3 << 30 | num3 >> 2);
			num5 += (num << 5 | num >> 27) + (num2 ^ num3 ^ num4) + 3395469782U + this.f0018b3[75];
			num2 = (num2 << 30 | num2 >> 2);
			num4 += (num5 << 5 | num5 >> 27) + (num ^ num2 ^ num3) + 3395469782U + this.f0018b3[76];
			num = (num << 30 | num >> 2);
			num3 += (num4 << 5 | num4 >> 27) + (num5 ^ num ^ num2) + 3395469782U + this.f0018b3[77];
			num5 = (num5 << 30 | num5 >> 2);
			num2 += (num3 << 5 | num3 >> 27) + (num4 ^ num5 ^ num) + 3395469782U + this.f0018b3[78];
			num4 = (num4 << 30 | num4 >> 2);
			num += (num2 << 5 | num2 >> 27) + (num3 ^ num4 ^ num5) + 3395469782U + this.f0018b3[79];
			num3 = (num3 << 30 | num3 >> 2);
			this.f0018b0[0] += num;
			this.f0018b0[1] += num2;
			this.f0018b0[2] += num3;
			this.f0018b0[3] += num4;
			this.f0018b0[4] += num5;
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000F3C04 File Offset: 0x000F1E04
		private void m000da6(byte[] p0, int p1, int p2)
		{
			ulong num = this.f000f4f + (ulong)((long)p2);
			int num2 = 56 - (int)(num % 64UL);
			if (num2 < 1)
			{
				num2 += 64;
			}
			byte[] array = new byte[p2 + num2 + 8];
			for (int i = 0; i < p2; i++)
			{
				array[i] = p0[i + p1];
			}
			array[p2] = 128;
			for (int j = p2 + 1; j < p2 + num2; j++)
			{
				array[j] = 0;
			}
			ulong p3 = num << 3;
			this.m000da7(p3, array, p2 + num2);
			this.m000da5(array, 0);
			if (p2 + num2 + 8 == 128)
			{
				this.m000da5(array, 64);
			}
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000F3C9C File Offset: 0x000F1E9C
		internal void m000da7(ulong p0, byte[] p1, int p2)
		{
			p1[p2++] = (byte)(p0 >> 56);
			p1[p2++] = (byte)(p0 >> 48);
			p1[p2++] = (byte)(p0 >> 40);
			p1[p2++] = (byte)(p0 >> 32);
			p1[p2++] = (byte)(p0 >> 24);
			p1[p2++] = (byte)(p0 >> 16);
			p1[p2++] = (byte)(p0 >> 8);
			p1[p2] = (byte)p0;
		}

		// Token: 0x040022C4 RID: 8900
		private const int f0018af = 64;

		// Token: 0x040022C5 RID: 8901
		private uint[] f0018b0;

		// Token: 0x040022C6 RID: 8902
		private ulong f000f4f;

		// Token: 0x040022C7 RID: 8903
		private byte[] f0018b1;

		// Token: 0x040022C8 RID: 8904
		private int f0018b2;

		// Token: 0x040022C9 RID: 8905
		private uint[] f0018b3;

		// Token: 0x040022CA RID: 8906
		private byte[] f0018b4;
	}
}
