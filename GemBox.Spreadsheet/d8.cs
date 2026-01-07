using System;

// Token: 0x020000BF RID: 191
internal sealed class d8
{
	// Token: 0x0600073F RID: 1855 RVA: 0x000367E0 File Offset: 0x000357E0
	internal bool a()
	{
		return this.v;
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x000367E8 File Offset: 0x000357E8
	public d8()
	{
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x00036803 File Offset: 0x00035803
	public d8(bool A_0)
	{
		this.v = A_0;
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x00036828 File Offset: 0x00035828
	internal int a(ec A_0)
	{
		if (A_0 == null)
		{
			throw new bb("Codec is null.");
		}
		if (A_0.k == null)
		{
			throw new bb("InflateManager is null.");
		}
		A_0.d = (A_0.h = 0L);
		A_0.i = null;
		A_0.k.q = (A_0.k.a() ? 0 : 7);
		A_0.k.x.a(A_0, null);
		return 0;
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x0003689D File Offset: 0x0003589D
	internal int b(ec A_0)
	{
		if (this.x != null)
		{
			this.x.a(A_0);
		}
		this.x = null;
		return 0;
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x000368BC File Offset: 0x000358BC
	internal int b(ec A_0, int A_1)
	{
		A_0.i = null;
		this.x = null;
		if (A_1 < 8 || A_1 > 15)
		{
			this.b(A_0);
			throw new bb("Bad window size.");
		}
		this.w = A_1;
		A_0.k.x = new cd(A_0, A_0.k.a() ? this : null, 1 << A_1);
		this.a(A_0);
		return 0;
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x0003692C File Offset: 0x0003592C
	internal int a(ec A_0, int A_1)
	{
		if (A_0 == null)
		{
			throw new bb("Codec is null. ");
		}
		if (A_0.k == null)
		{
			throw new bb("InflateManager is null. ");
		}
		if (A_0.a == null)
		{
			throw new bb("InputBuffer is null. ");
		}
		A_1 = ((A_1 == 4) ? -5 : 0);
		int num = -5;
		for (;;)
		{
			switch (A_0.k.q)
			{
			case 0:
				if (A_0.c == 0)
				{
					return num;
				}
				num = A_1;
				A_0.c--;
				A_0.d += 1L;
				if (((A_0.k.r = (int)A_0.a[A_0.b++]) & 15) != 8)
				{
					A_0.k.q = 13;
					A_0.i = string.Format("unknown compression method (0x{0:X2})", A_0.k.r);
					A_0.k.u = 5;
					continue;
				}
				if ((A_0.k.r >> 4) + 8 > A_0.k.w)
				{
					A_0.k.q = 13;
					A_0.i = string.Format("invalid window size ({0})", (A_0.k.r >> 4) + 8);
					A_0.k.u = 5;
					continue;
				}
				A_0.k.q = 1;
				goto IL_190;
			case 1:
				goto IL_190;
			case 2:
				goto IL_23A;
			case 3:
				goto IL_2A4;
			case 4:
				goto IL_316;
			case 5:
				goto IL_387;
			case 6:
				goto IL_403;
			case 7:
				num = A_0.k.x.b(A_0, num);
				if (num == -3)
				{
					A_0.k.q = 13;
					A_0.k.u = 0;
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
				A_0.k.x.a(A_0, A_0.k.s);
				if (!A_0.k.a())
				{
					A_0.k.q = 12;
					continue;
				}
				A_0.k.q = 8;
				goto IL_4B4;
			case 8:
				goto IL_4B4;
			case 9:
				goto IL_51F;
			case 10:
				goto IL_592;
			case 11:
				goto IL_604;
			case 12:
				return 1;
			case 13:
				goto IL_6B5;
			}
			break;
			IL_190:
			if (A_0.c == 0)
			{
				return num;
			}
			num = A_1;
			A_0.c--;
			A_0.d += 1L;
			int num2 = (int)(A_0.a[A_0.b++] & byte.MaxValue);
			if (((A_0.k.r << 8) + num2) % 31 != 0)
			{
				A_0.k.q = 13;
				A_0.i = "incorrect header check";
				A_0.k.u = 5;
				continue;
			}
			if ((num2 & 32) == 0)
			{
				A_0.k.q = 7;
				continue;
			}
			goto IL_22E;
			IL_604:
			if (A_0.c == 0)
			{
				return num;
			}
			num = A_1;
			A_0.c--;
			A_0.d += 1L;
			A_0.k.t += (long)((ulong)A_0.a[A_0.b++] & 255UL);
			if ((int)A_0.k.s[0] != (int)A_0.k.t)
			{
				A_0.k.q = 13;
				A_0.i = "incorrect data check";
				A_0.k.u = 5;
				continue;
			}
			goto IL_6A6;
			IL_592:
			if (A_0.c == 0)
			{
				return num;
			}
			num = A_1;
			A_0.c--;
			A_0.d += 1L;
			A_0.k.t += ((long)((long)(A_0.a[A_0.b++] & byte.MaxValue) << 8) & 65280L);
			A_0.k.q = 11;
			goto IL_604;
			IL_51F:
			if (A_0.c == 0)
			{
				return num;
			}
			num = A_1;
			A_0.c--;
			A_0.d += 1L;
			A_0.k.t += ((long)((long)(A_0.a[A_0.b++] & byte.MaxValue) << 16) & 16711680L);
			A_0.k.q = 10;
			goto IL_592;
			IL_4B4:
			if (A_0.c == 0)
			{
				return num;
			}
			num = A_1;
			A_0.c--;
			A_0.d += 1L;
			A_0.k.t = (long)((int)(A_0.a[A_0.b++] & byte.MaxValue) << 24 & -16777216);
			A_0.k.q = 9;
			goto IL_51F;
		}
		throw new bb("Stream error.");
		IL_22E:
		A_0.k.q = 2;
		IL_23A:
		if (A_0.c == 0)
		{
			return num;
		}
		num = A_1;
		A_0.c--;
		A_0.d += 1L;
		A_0.k.t = (long)((int)(A_0.a[A_0.b++] & byte.MaxValue) << 24 & -16777216);
		A_0.k.q = 3;
		IL_2A4:
		if (A_0.c == 0)
		{
			return num;
		}
		num = A_1;
		A_0.c--;
		A_0.d += 1L;
		A_0.k.t += ((long)((long)(A_0.a[A_0.b++] & byte.MaxValue) << 16) & 16711680L);
		A_0.k.q = 4;
		IL_316:
		if (A_0.c == 0)
		{
			return num;
		}
		num = A_1;
		A_0.c--;
		A_0.d += 1L;
		A_0.k.t += ((long)((long)(A_0.a[A_0.b++] & byte.MaxValue) << 8) & 65280L);
		A_0.k.q = 5;
		IL_387:
		if (A_0.c == 0)
		{
			return num;
		}
		A_0.c--;
		A_0.d += 1L;
		A_0.k.t += (long)((ulong)A_0.a[A_0.b++] & 255UL);
		A_0.l = A_0.k.t;
		A_0.k.q = 6;
		return 2;
		IL_403:
		A_0.k.q = 13;
		A_0.i = "need dictionary";
		A_0.k.u = 0;
		return -2;
		IL_6A6:
		A_0.k.q = 12;
		return 1;
		IL_6B5:
		throw new bb(string.Format("Bad state ({0})", A_0.i));
	}

	// Token: 0x04000488 RID: 1160
	private const int a = 32;

	// Token: 0x04000489 RID: 1161
	private const int b = 8;

	// Token: 0x0400048A RID: 1162
	private const int c = 0;

	// Token: 0x0400048B RID: 1163
	private const int d = 1;

	// Token: 0x0400048C RID: 1164
	private const int e = 2;

	// Token: 0x0400048D RID: 1165
	private const int f = 3;

	// Token: 0x0400048E RID: 1166
	private const int g = 4;

	// Token: 0x0400048F RID: 1167
	private const int h = 5;

	// Token: 0x04000490 RID: 1168
	private const int i = 6;

	// Token: 0x04000491 RID: 1169
	private const int j = 7;

	// Token: 0x04000492 RID: 1170
	private const int k = 8;

	// Token: 0x04000493 RID: 1171
	private const int l = 9;

	// Token: 0x04000494 RID: 1172
	private const int m = 10;

	// Token: 0x04000495 RID: 1173
	private const int n = 11;

	// Token: 0x04000496 RID: 1174
	private const int o = 12;

	// Token: 0x04000497 RID: 1175
	private const int p = 13;

	// Token: 0x04000498 RID: 1176
	internal int q;

	// Token: 0x04000499 RID: 1177
	internal int r;

	// Token: 0x0400049A RID: 1178
	internal long[] s = new long[1];

	// Token: 0x0400049B RID: 1179
	internal long t;

	// Token: 0x0400049C RID: 1180
	internal int u;

	// Token: 0x0400049D RID: 1181
	private bool v = true;

	// Token: 0x0400049E RID: 1182
	internal int w;

	// Token: 0x0400049F RID: 1183
	internal cd x;

	// Token: 0x040004A0 RID: 1184
	private static byte[] y = new byte[]
	{
		0,
		0,
		byte.MaxValue,
		byte.MaxValue
	};
}
