using System;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x02000039 RID: 57
internal sealed class b4
{
	// Token: 0x0600020C RID: 524 RVA: 0x0000C4CC File Offset: 0x0000B4CC
	internal int b(ZStream A_0)
	{
		if (A_0 == null || A_0.s == null)
		{
			return -2;
		}
		A_0.total_in = (A_0.total_out = 0L);
		A_0.msg = null;
		A_0.s.af = ((A_0.s.ak != 0) ? 7 : 0);
		A_0.s.am.a(A_0, null);
		return 0;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000C52E File Offset: 0x0000B52E
	internal int a(ZStream A_0)
	{
		if (this.am != null)
		{
			this.am.a(A_0);
		}
		this.am = null;
		return 0;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000C54C File Offset: 0x0000B54C
	internal int b(ZStream A_0, int A_1)
	{
		A_0.msg = null;
		this.am = null;
		this.ak = 0;
		if (A_1 < 0)
		{
			A_1 = -A_1;
			this.ak = 1;
		}
		if (A_1 < 8 || A_1 > 15)
		{
			this.a(A_0);
			return -2;
		}
		this.al = A_1;
		A_0.s.am = new b9(A_0, (A_0.s.ak != 0) ? null : this, 1 << A_1);
		this.b(A_0);
		return 0;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000C5CC File Offset: 0x0000B5CC
	internal int a(ZStream A_0, int A_1)
	{
		if (A_0 == null || A_0.s == null || A_0.next_in == null)
		{
			return -2;
		}
		A_1 = ((A_1 == 4) ? -5 : 0);
		int num = -5;
		for (;;)
		{
			switch (A_0.s.af)
			{
			case 0:
				if (A_0.avail_in == 0)
				{
					return num;
				}
				num = A_1;
				A_0.avail_in--;
				A_0.total_in += 1L;
				if (((A_0.s.ag = (int)A_0.next_in[A_0.next_in_index++]) & 15) != 8)
				{
					A_0.s.af = 13;
					A_0.msg = "unknown compression method";
					A_0.s.aj = 5;
					continue;
				}
				if ((A_0.s.ag >> 4) + 8 > A_0.s.al)
				{
					A_0.s.af = 13;
					A_0.msg = "invalid window size";
					A_0.s.aj = 5;
					continue;
				}
				A_0.s.af = 1;
				goto IL_144;
			case 1:
				goto IL_144;
			case 2:
				goto IL_1EE;
			case 3:
				goto IL_258;
			case 4:
				goto IL_2CA;
			case 5:
				goto IL_33B;
			case 6:
				goto IL_3B7;
			case 7:
				num = A_0.s.am.a(A_0, num);
				if (num == -3)
				{
					A_0.s.af = 13;
					A_0.s.aj = 0;
					continue;
				}
				if (num == 0)
				{
					num = A_1;
				}
				if (num != 1)
				{
					return num;
				}
				num = A_1;
				A_0.s.am.a(A_0, A_0.s.ah);
				if (A_0.s.ak != 0)
				{
					A_0.s.af = 12;
					continue;
				}
				A_0.s.af = 8;
				goto IL_468;
			case 8:
				goto IL_468;
			case 9:
				goto IL_4D3;
			case 10:
				goto IL_546;
			case 11:
				goto IL_5B8;
			case 12:
				return 1;
			case 13:
				return -3;
			}
			break;
			IL_144:
			if (A_0.avail_in == 0)
			{
				return num;
			}
			num = A_1;
			A_0.avail_in--;
			A_0.total_in += 1L;
			int num2 = (int)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue);
			if (((A_0.s.ag << 8) + num2) % 31 != 0)
			{
				A_0.s.af = 13;
				A_0.msg = "incorrect header check";
				A_0.s.aj = 5;
				continue;
			}
			if ((num2 & 32) == 0)
			{
				A_0.s.af = 7;
				continue;
			}
			goto IL_1E2;
			IL_5B8:
			if (A_0.avail_in == 0)
			{
				return num;
			}
			num = A_1;
			A_0.avail_in--;
			A_0.total_in += 1L;
			A_0.s.ai += (long)((ulong)A_0.next_in[A_0.next_in_index++] & 255UL);
			if ((int)A_0.s.ah[0] != (int)A_0.s.ai)
			{
				A_0.s.af = 13;
				A_0.msg = "incorrect data check";
				A_0.s.aj = 5;
				continue;
			}
			goto IL_65A;
			IL_546:
			if (A_0.avail_in == 0)
			{
				return num;
			}
			num = A_1;
			A_0.avail_in--;
			A_0.total_in += 1L;
			A_0.s.ai += ((long)((long)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue) << 8) & 65280L);
			A_0.s.af = 11;
			goto IL_5B8;
			IL_4D3:
			if (A_0.avail_in == 0)
			{
				return num;
			}
			num = A_1;
			A_0.avail_in--;
			A_0.total_in += 1L;
			A_0.s.ai += ((long)((long)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue) << 16) & 16711680L);
			A_0.s.af = 10;
			goto IL_546;
			IL_468:
			if (A_0.avail_in == 0)
			{
				return num;
			}
			num = A_1;
			A_0.avail_in--;
			A_0.total_in += 1L;
			A_0.s.ai = (long)((int)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue) << 24 & -16777216);
			A_0.s.af = 9;
			goto IL_4D3;
		}
		return -2;
		IL_1E2:
		A_0.s.af = 2;
		IL_1EE:
		if (A_0.avail_in == 0)
		{
			return num;
		}
		num = A_1;
		A_0.avail_in--;
		A_0.total_in += 1L;
		A_0.s.ai = (long)((int)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue) << 24 & -16777216);
		A_0.s.af = 3;
		IL_258:
		if (A_0.avail_in == 0)
		{
			return num;
		}
		num = A_1;
		A_0.avail_in--;
		A_0.total_in += 1L;
		A_0.s.ai += ((long)((long)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue) << 16) & 16711680L);
		A_0.s.af = 4;
		IL_2CA:
		if (A_0.avail_in == 0)
		{
			return num;
		}
		num = A_1;
		A_0.avail_in--;
		A_0.total_in += 1L;
		A_0.s.ai += ((long)((long)(A_0.next_in[A_0.next_in_index++] & byte.MaxValue) << 8) & 65280L);
		A_0.s.af = 5;
		IL_33B:
		if (A_0.avail_in == 0)
		{
			return num;
		}
		A_0.avail_in--;
		A_0.total_in += 1L;
		A_0.s.ai += (long)((ulong)A_0.next_in[A_0.next_in_index++] & 255UL);
		A_0.adler = A_0.s.ai;
		A_0.s.af = 6;
		return 2;
		IL_3B7:
		A_0.s.af = 13;
		A_0.msg = "need dictionary";
		A_0.s.aj = 0;
		return -2;
		IL_65A:
		A_0.s.af = 12;
		return 1;
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000CC48 File Offset: 0x0000BC48
	internal int a(ZStream A_0, byte[] A_1, int A_2)
	{
		int a_ = 0;
		int num = A_2;
		if (A_0 == null || A_0.s == null || A_0.s.af != 6)
		{
			return -2;
		}
		if (A_0.u.a(1L, A_1, 0, A_2) != A_0.adler)
		{
			return -3;
		}
		A_0.adler = A_0.u.a(0L, null, 0, 0);
		if (num >= 1 << A_0.s.al)
		{
			num = (1 << A_0.s.al) - 1;
			a_ = A_2 - num;
		}
		A_0.s.am.a(A_1, a_, num);
		A_0.s.af = 7;
		return 0;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000CCF0 File Offset: 0x0000BCF0
	internal int c(ZStream A_0)
	{
		if (A_0 == null || A_0.s == null)
		{
			return -2;
		}
		if (A_0.s.af != 13)
		{
			A_0.s.af = 13;
			A_0.s.aj = 0;
		}
		int num;
		if ((num = A_0.avail_in) == 0)
		{
			return -5;
		}
		int num2 = A_0.next_in_index;
		int num3 = A_0.s.aj;
		while (num != 0 && num3 < 4)
		{
			if (A_0.next_in[num2] == b4.an[num3])
			{
				num3++;
			}
			else if (A_0.next_in[num2] != 0)
			{
				num3 = 0;
			}
			else
			{
				num3 = 4 - num3;
			}
			num2++;
			num--;
		}
		A_0.total_in += (long)(num2 - A_0.next_in_index);
		A_0.next_in_index = num2;
		A_0.avail_in = num;
		A_0.s.aj = num3;
		if (num3 != 4)
		{
			return -3;
		}
		long total_in = A_0.total_in;
		long total_out = A_0.total_out;
		this.b(A_0);
		A_0.total_in = total_in;
		A_0.total_out = total_out;
		A_0.s.af = 7;
		return 0;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000CDF7 File Offset: 0x0000BDF7
	internal int d(ZStream A_0)
	{
		if (A_0 == null || A_0.s == null || A_0.s.am == null)
		{
			return -2;
		}
		return A_0.s.am.a();
	}

	// Token: 0x0400018D RID: 397
	private const int a = 15;

	// Token: 0x0400018E RID: 398
	private const int b = 32;

	// Token: 0x0400018F RID: 399
	internal const int c = 0;

	// Token: 0x04000190 RID: 400
	internal const int d = 1;

	// Token: 0x04000191 RID: 401
	internal const int e = 2;

	// Token: 0x04000192 RID: 402
	internal const int f = 3;

	// Token: 0x04000193 RID: 403
	internal const int g = 4;

	// Token: 0x04000194 RID: 404
	private const int h = 8;

	// Token: 0x04000195 RID: 405
	private const int i = 0;

	// Token: 0x04000196 RID: 406
	private const int j = 1;

	// Token: 0x04000197 RID: 407
	private const int k = 2;

	// Token: 0x04000198 RID: 408
	private const int l = -1;

	// Token: 0x04000199 RID: 409
	private const int m = -2;

	// Token: 0x0400019A RID: 410
	private const int n = -3;

	// Token: 0x0400019B RID: 411
	private const int o = -4;

	// Token: 0x0400019C RID: 412
	private const int p = -5;

	// Token: 0x0400019D RID: 413
	private const int q = -6;

	// Token: 0x0400019E RID: 414
	private const int r = 0;

	// Token: 0x0400019F RID: 415
	private const int s = 1;

	// Token: 0x040001A0 RID: 416
	private const int t = 2;

	// Token: 0x040001A1 RID: 417
	private const int u = 3;

	// Token: 0x040001A2 RID: 418
	private const int v = 4;

	// Token: 0x040001A3 RID: 419
	private const int w = 5;

	// Token: 0x040001A4 RID: 420
	private const int x = 6;

	// Token: 0x040001A5 RID: 421
	private const int y = 7;

	// Token: 0x040001A6 RID: 422
	private const int z = 8;

	// Token: 0x040001A7 RID: 423
	private const int aa = 9;

	// Token: 0x040001A8 RID: 424
	private const int ab = 10;

	// Token: 0x040001A9 RID: 425
	private const int ac = 11;

	// Token: 0x040001AA RID: 426
	private const int ad = 12;

	// Token: 0x040001AB RID: 427
	private const int ae = 13;

	// Token: 0x040001AC RID: 428
	internal int af;

	// Token: 0x040001AD RID: 429
	internal int ag;

	// Token: 0x040001AE RID: 430
	internal long[] ah = new long[1];

	// Token: 0x040001AF RID: 431
	internal long ai;

	// Token: 0x040001B0 RID: 432
	internal int aj;

	// Token: 0x040001B1 RID: 433
	internal int ak;

	// Token: 0x040001B2 RID: 434
	internal int al;

	// Token: 0x040001B3 RID: 435
	internal b9 am;

	// Token: 0x040001B4 RID: 436
	private static byte[] an = new byte[]
	{
		0,
		0,
		(byte)SupportClass.Identity(255L),
		(byte)SupportClass.Identity(255L)
	};
}
