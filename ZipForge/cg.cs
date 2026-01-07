using System;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x0200002F RID: 47
internal sealed class cg
{
	// Token: 0x060001A1 RID: 417 RVA: 0x00009A0A File Offset: 0x00008A0A
	internal cg(int A_0, int A_1, int[] A_2, int A_3, int[] A_4, int A_5, ZStream A_6)
	{
		this.u = 0;
		this.ac = (byte)A_0;
		this.ad = (byte)A_1;
		this.ae = A_2;
		this.af = A_3;
		this.ag = A_4;
		this.ah = A_5;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00009A48 File Offset: 0x00008A48
	internal cg(int A_0, int A_1, int[] A_2, int[] A_3, ZStream A_4)
	{
		this.u = 0;
		this.ac = (byte)A_0;
		this.ad = (byte)A_1;
		this.ae = A_2;
		this.af = 0;
		this.ag = A_3;
		this.ah = 0;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00009A84 File Offset: 0x00008A84
	internal int a(b9 A_0, ZStream A_1, int A_2)
	{
		int num = A_1.next_in_index;
		int num2 = A_1.avail_in;
		int num3 = A_0.ag;
		int i = A_0.af;
		int num4 = A_0.al;
		int num5 = (num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4);
		for (;;)
		{
			int num6;
			switch (this.u)
			{
			case 0:
				if (num5 >= 258 && num2 >= 10)
				{
					A_0.ag = num3;
					A_0.af = i;
					A_1.avail_in = num2;
					A_1.total_in += (long)(num - A_1.next_in_index);
					A_1.next_in_index = num;
					A_0.al = num4;
					A_2 = this.a((int)this.ac, (int)this.ad, this.ae, this.af, this.ag, this.ah, A_0, A_1);
					num = A_1.next_in_index;
					num2 = A_1.avail_in;
					num3 = A_0.ag;
					i = A_0.af;
					num4 = A_0.al;
					num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
					if (A_2 != 0)
					{
						this.u = ((A_2 == 1) ? 7 : 9);
						continue;
					}
				}
				this.y = (int)this.ac;
				this.w = this.ae;
				this.x = this.af;
				this.u = 1;
				goto IL_199;
			case 1:
				goto IL_199;
			case 2:
				num6 = this.aa;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_34F;
					}
					A_2 = 0;
					num2--;
					num3 |= (int)(A_1.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.v += (num3 & cg.t[num6]);
				num3 >>= num6;
				i -= num6;
				this.y = (int)this.ad;
				this.w = this.ag;
				this.x = this.ah;
				this.u = 3;
				goto IL_412;
			case 3:
				goto IL_412;
			case 4:
				num6 = this.aa;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_596;
					}
					A_2 = 0;
					num2--;
					num3 |= (int)(A_1.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.ab += (num3 & cg.t[num6]);
				num3 >>= num6;
				i -= num6;
				this.u = 5;
				goto IL_635;
			case 5:
				goto IL_635;
			case 6:
				if (num5 == 0)
				{
					if (num4 == A_0.aj && A_0.ak != 0)
					{
						num4 = 0;
						num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
					}
					if (num5 == 0)
					{
						A_0.al = num4;
						A_2 = A_0.b(A_1, A_2);
						num4 = A_0.al;
						num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
						if (num4 == A_0.aj && A_0.ak != 0)
						{
							num4 = 0;
							num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
						}
						if (num5 == 0)
						{
							goto Block_44;
						}
					}
				}
				A_2 = 0;
				A_0.ai[num4++] = (byte)this.z;
				num5--;
				this.u = 0;
				continue;
			case 7:
				goto IL_8DB;
			case 8:
				goto IL_98A;
			case 9:
				goto IL_9D4;
			}
			break;
			IL_199:
			num6 = this.y;
			while (i < num6)
			{
				if (num2 == 0)
				{
					goto IL_1AB;
				}
				A_2 = 0;
				num2--;
				num3 |= (int)(A_1.next_in[num++] & byte.MaxValue) << i;
				i += 8;
			}
			int num7 = (this.x + (num3 & cg.t[num6])) * 3;
			num3 = SupportClass.URShift(num3, this.w[num7 + 1]);
			i -= this.w[num7 + 1];
			int num8 = this.w[num7];
			if (num8 == 0)
			{
				this.z = this.w[num7 + 2];
				this.u = 6;
				continue;
			}
			if ((num8 & 16) != 0)
			{
				this.aa = (num8 & 15);
				this.v = this.w[num7 + 2];
				this.u = 2;
				continue;
			}
			if ((num8 & 64) == 0)
			{
				this.y = num8;
				this.x = num7 / 3 + this.w[num7 + 2];
				continue;
			}
			if ((num8 & 32) != 0)
			{
				this.u = 7;
				continue;
			}
			goto IL_2DF;
			IL_412:
			num6 = this.y;
			while (i < num6)
			{
				if (num2 == 0)
				{
					goto IL_424;
				}
				A_2 = 0;
				num2--;
				num3 |= (int)(A_1.next_in[num++] & byte.MaxValue) << i;
				i += 8;
			}
			num7 = (this.x + (num3 & cg.t[num6])) * 3;
			num3 >>= this.w[num7 + 1];
			i -= this.w[num7 + 1];
			num8 = this.w[num7];
			if ((num8 & 16) != 0)
			{
				this.aa = (num8 & 15);
				this.ab = this.w[num7 + 2];
				this.u = 4;
				continue;
			}
			if ((num8 & 64) == 0)
			{
				this.y = num8;
				this.x = num7 / 3 + this.w[num7 + 2];
				continue;
			}
			goto IL_526;
			IL_635:
			int j;
			for (j = num4 - this.ab; j < 0; j += A_0.aj)
			{
			}
			while (this.v != 0)
			{
				if (num5 == 0)
				{
					if (num4 == A_0.aj && A_0.ak != 0)
					{
						num4 = 0;
						num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
					}
					if (num5 == 0)
					{
						A_0.al = num4;
						A_2 = A_0.b(A_1, A_2);
						num4 = A_0.al;
						num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
						if (num4 == A_0.aj && A_0.ak != 0)
						{
							num4 = 0;
							num5 = ((num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4));
						}
						if (num5 == 0)
						{
							goto Block_32;
						}
					}
				}
				A_0.ai[num4++] = A_0.ai[j++];
				num5--;
				if (j == A_0.aj)
				{
					j = 0;
				}
				this.v--;
			}
			this.u = 0;
		}
		A_2 = -2;
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_1AB:
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_2DF:
		this.u = 9;
		A_1.msg = "invalid literal/length code";
		A_2 = -3;
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_34F:
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_424:
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_526:
		this.u = 9;
		A_1.msg = "invalid distance code";
		A_2 = -3;
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_596:
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		Block_32:
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		Block_44:
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_8DB:
		if (i > 7)
		{
			i -= 8;
			num2++;
			num--;
		}
		A_0.al = num4;
		A_2 = A_0.b(A_1, A_2);
		num4 = A_0.al;
		int num9 = (num4 < A_0.ak) ? (A_0.ak - num4 - 1) : (A_0.aj - num4);
		if (A_0.ak != A_0.al)
		{
			A_0.ag = num3;
			A_0.af = i;
			A_1.avail_in = num2;
			A_1.total_in += (long)(num - A_1.next_in_index);
			A_1.next_in_index = num;
			A_0.al = num4;
			return A_0.b(A_1, A_2);
		}
		this.u = 8;
		IL_98A:
		A_2 = 1;
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
		IL_9D4:
		A_2 = -3;
		A_0.ag = num3;
		A_0.af = i;
		A_1.avail_in = num2;
		A_1.total_in += (long)(num - A_1.next_in_index);
		A_1.next_in_index = num;
		A_0.al = num4;
		return A_0.b(A_1, A_2);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000A4FA File Offset: 0x000094FA
	internal void a(ZStream A_0)
	{
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000A4FC File Offset: 0x000094FC
	internal int a(int A_0, int A_1, int[] A_2, int A_3, int[] A_4, int A_5, b9 A_6, ZStream A_7)
	{
		int num = A_7.next_in_index;
		int num2 = A_7.avail_in;
		int num3 = A_6.ag;
		int i = A_6.af;
		int num4 = A_6.al;
		int num5 = (num4 < A_6.ak) ? (A_6.ak - num4 - 1) : (A_6.aj - num4);
		int num6 = cg.t[A_0];
		int num7 = cg.t[A_1];
		int num9;
		int num10;
		for (;;)
		{
			if (i >= 20)
			{
				int num8 = num3 & num6;
				if ((num9 = A_2[(A_3 + num8) * 3]) == 0)
				{
					num3 >>= A_2[(A_3 + num8) * 3 + 1];
					i -= A_2[(A_3 + num8) * 3 + 1];
					A_6.ai[num4++] = (byte)A_2[(A_3 + num8) * 3 + 2];
					num5--;
				}
				else
				{
					for (;;)
					{
						num3 >>= A_2[(A_3 + num8) * 3 + 1];
						i -= A_2[(A_3 + num8) * 3 + 1];
						if ((num9 & 16) != 0)
						{
							break;
						}
						if ((num9 & 64) != 0)
						{
							goto IL_4D3;
						}
						num8 += A_2[(A_3 + num8) * 3 + 2];
						num8 += (num3 & cg.t[num9]);
						if ((num9 = A_2[(A_3 + num8) * 3]) == 0)
						{
							goto Block_20;
						}
					}
					num9 &= 15;
					num10 = A_2[(A_3 + num8) * 3 + 2] + (num3 & cg.t[num9]);
					num3 >>= num9;
					for (i -= num9; i < 15; i += 8)
					{
						num2--;
						num3 |= (int)(A_7.next_in[num++] & byte.MaxValue) << i;
					}
					num8 = (num3 & num7);
					num9 = A_4[(A_5 + num8) * 3];
					for (;;)
					{
						num3 >>= A_4[(A_5 + num8) * 3 + 1];
						i -= A_4[(A_5 + num8) * 3 + 1];
						if ((num9 & 16) != 0)
						{
							break;
						}
						if ((num9 & 64) != 0)
						{
							goto IL_3D9;
						}
						num8 += A_4[(A_5 + num8) * 3 + 2];
						num8 += (num3 & cg.t[num9]);
						num9 = A_4[(A_5 + num8) * 3];
					}
					num9 &= 15;
					while (i < num9)
					{
						num2--;
						num3 |= (int)(A_7.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					int num11 = A_4[(A_5 + num8) * 3 + 2] + (num3 & cg.t[num9]);
					num3 >>= num9;
					i -= num9;
					num5 -= num10;
					int num12;
					if (num4 >= num11)
					{
						num12 = num4 - num11;
						if (num4 - num12 > 0 && 2 > num4 - num12)
						{
							A_6.ai[num4++] = A_6.ai[num12++];
							num10--;
							A_6.ai[num4++] = A_6.ai[num12++];
							num10--;
						}
						else
						{
							Array.Copy(A_6.ai, num12, A_6.ai, num4, 2);
							num4 += 2;
							num12 += 2;
							num10 -= 2;
						}
					}
					else
					{
						num12 = num4 - num11;
						do
						{
							num12 += A_6.aj;
						}
						while (num12 < 0);
						num9 = A_6.aj - num12;
						if (num10 > num9)
						{
							num10 -= num9;
							if (num4 - num12 > 0 && num9 > num4 - num12)
							{
								do
								{
									A_6.ai[num4++] = A_6.ai[num12++];
								}
								while (--num9 != 0);
							}
							else
							{
								Array.Copy(A_6.ai, num12, A_6.ai, num4, num9);
								num4 += num9;
								num12 += num9;
							}
							num12 = 0;
						}
					}
					if (num4 - num12 > 0 && num10 > num4 - num12)
					{
						do
						{
							A_6.ai[num4++] = A_6.ai[num12++];
						}
						while (--num10 != 0);
						goto IL_5E0;
					}
					Array.Copy(A_6.ai, num12, A_6.ai, num4, num10);
					num4 += num10;
					num12 += num10;
					goto IL_5E0;
					Block_20:
					num3 >>= A_2[(A_3 + num8) * 3 + 1];
					i -= A_2[(A_3 + num8) * 3 + 1];
					A_6.ai[num4++] = (byte)A_2[(A_3 + num8) * 3 + 2];
					num5--;
				}
				IL_5E0:
				if (num5 < 258 || num2 < 10)
				{
					goto IL_5F2;
				}
			}
			else
			{
				num2--;
				num3 |= (int)(A_7.next_in[num++] & byte.MaxValue) << i;
				i += 8;
			}
		}
		IL_3D9:
		A_7.msg = "invalid distance code";
		num10 = A_7.avail_in - num2;
		num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
		num2 += num10;
		num -= num10;
		i -= num10 << 3;
		A_6.ag = num3;
		A_6.af = i;
		A_7.avail_in = num2;
		A_7.total_in += (long)(num - A_7.next_in_index);
		A_7.next_in_index = num;
		A_6.al = num4;
		return -3;
		IL_4D3:
		if ((num9 & 32) != 0)
		{
			num10 = A_7.avail_in - num2;
			num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
			num2 += num10;
			num -= num10;
			i -= num10 << 3;
			A_6.ag = num3;
			A_6.af = i;
			A_7.avail_in = num2;
			A_7.total_in += (long)(num - A_7.next_in_index);
			A_7.next_in_index = num;
			A_6.al = num4;
			return 1;
		}
		A_7.msg = "invalid literal/length code";
		num10 = A_7.avail_in - num2;
		num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
		num2 += num10;
		num -= num10;
		i -= num10 << 3;
		A_6.ag = num3;
		A_6.af = i;
		A_7.avail_in = num2;
		A_7.total_in += (long)(num - A_7.next_in_index);
		A_7.next_in_index = num;
		A_6.al = num4;
		return -3;
		IL_5F2:
		num10 = A_7.avail_in - num2;
		num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
		num2 += num10;
		num -= num10;
		i -= num10 << 3;
		A_6.ag = num3;
		A_6.af = i;
		A_7.avail_in = num2;
		A_7.total_in += (long)(num - A_7.next_in_index);
		A_7.next_in_index = num;
		A_6.al = num4;
		return 0;
	}

	// Token: 0x04000138 RID: 312
	private const int a = 0;

	// Token: 0x04000139 RID: 313
	private const int b = 1;

	// Token: 0x0400013A RID: 314
	private const int c = 2;

	// Token: 0x0400013B RID: 315
	private const int d = -1;

	// Token: 0x0400013C RID: 316
	private const int e = -2;

	// Token: 0x0400013D RID: 317
	private const int f = -3;

	// Token: 0x0400013E RID: 318
	private const int g = -4;

	// Token: 0x0400013F RID: 319
	private const int h = -5;

	// Token: 0x04000140 RID: 320
	private const int i = -6;

	// Token: 0x04000141 RID: 321
	private const int j = 0;

	// Token: 0x04000142 RID: 322
	private const int k = 1;

	// Token: 0x04000143 RID: 323
	private const int l = 2;

	// Token: 0x04000144 RID: 324
	private const int m = 3;

	// Token: 0x04000145 RID: 325
	private const int n = 4;

	// Token: 0x04000146 RID: 326
	private const int o = 5;

	// Token: 0x04000147 RID: 327
	private const int p = 6;

	// Token: 0x04000148 RID: 328
	private const int q = 7;

	// Token: 0x04000149 RID: 329
	private const int r = 8;

	// Token: 0x0400014A RID: 330
	private const int s = 9;

	// Token: 0x0400014B RID: 331
	private static readonly int[] t = new int[]
	{
		0,
		1,
		3,
		7,
		15,
		31,
		63,
		127,
		255,
		511,
		1023,
		2047,
		4095,
		8191,
		16383,
		32767,
		65535
	};

	// Token: 0x0400014C RID: 332
	internal int u;

	// Token: 0x0400014D RID: 333
	internal int v;

	// Token: 0x0400014E RID: 334
	internal int[] w;

	// Token: 0x0400014F RID: 335
	internal int x;

	// Token: 0x04000150 RID: 336
	internal int y;

	// Token: 0x04000151 RID: 337
	internal int z;

	// Token: 0x04000152 RID: 338
	internal int aa;

	// Token: 0x04000153 RID: 339
	internal int ab;

	// Token: 0x04000154 RID: 340
	internal byte ac;

	// Token: 0x04000155 RID: 341
	internal byte ad;

	// Token: 0x04000156 RID: 342
	internal int[] ae;

	// Token: 0x04000157 RID: 343
	internal int af;

	// Token: 0x04000158 RID: 344
	internal int[] ag;

	// Token: 0x04000159 RID: 345
	internal int ah;
}
