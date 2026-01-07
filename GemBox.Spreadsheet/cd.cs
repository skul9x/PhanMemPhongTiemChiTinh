using System;

// Token: 0x020000BD RID: 189
internal sealed class cd
{
	// Token: 0x06000734 RID: 1844 RVA: 0x00034624 File Offset: 0x00033624
	internal cd(ec A_0, object A_1, int A_2)
	{
		this.y = new int[4320];
		this.z = new byte[A_2];
		this.aa = A_2;
		this.ad = A_1;
		this.n = 0;
		this.a(A_0, null);
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x000346A0 File Offset: 0x000336A0
	internal void a(ec A_0, long[] A_1)
	{
		if (A_1 != null)
		{
			A_1[0] = this.ae;
		}
		if (this.n != 4)
		{
			int num = this.n;
		}
		int num2 = this.n;
		this.n = 0;
		this.w = 0;
		this.x = 0;
		this.ab = (this.ac = 0);
		if (this.ad != null)
		{
			A_0.l = (this.ae = global::m.a(0L, null, 0, 0));
		}
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0003471C File Offset: 0x0003371C
	internal int b(ec A_0, int A_1)
	{
		int num = A_0.b;
		int num2 = A_0.c;
		int num3 = this.x;
		int i = this.w;
		int num4 = this.ac;
		int num5 = (num4 < this.ab) ? (this.ab - num4 - 1) : (this.aa - num4);
		int num6;
		for (;;)
		{
			switch (this.n)
			{
			case 0:
				while (i < 3)
				{
					if (num2 == 0)
					{
						goto IL_8C;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				num6 = (num3 & 7);
				this.v = (num6 & 1);
				switch (c9.a(num6, 1))
				{
				case 0:
					num3 = c9.a(num3, 3);
					i -= 3;
					num6 = (i & 7);
					num3 = c9.a(num3, num6);
					i -= num6;
					this.n = 1;
					continue;
				case 1:
				{
					int[] array = new int[1];
					int[] array2 = new int[1];
					int[][] array3 = new int[1][];
					int[][] array4 = new int[1][];
					fe.a(array, array2, array3, array4, A_0);
					this.u.a(array[0], array2[0], array3[0], 0, array4[0], 0, A_0);
					num3 = c9.a(num3, 3);
					i -= 3;
					this.n = 6;
					continue;
				}
				case 2:
					num3 = c9.a(num3, 3);
					i -= 3;
					this.n = 3;
					continue;
				case 3:
					goto IL_1CF;
				default:
					continue;
				}
				break;
			case 1:
				while (i < 32)
				{
					if (num2 == 0)
					{
						goto IL_23F;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				if ((c9.a(~num3, 16) & 65535) != (num3 & 65535))
				{
					goto Block_8;
				}
				this.o = (num3 & 65535);
				i = (num3 = 0);
				this.n = ((this.o != 0) ? 2 : ((this.v != 0) ? 7 : 0));
				continue;
			case 2:
				if (num2 == 0)
				{
					goto Block_11;
				}
				if (num5 == 0)
				{
					if (num4 == this.aa && this.ab != 0)
					{
						num4 = 0;
						num5 = ((num4 < this.ab) ? (this.ab - num4 - 1) : (this.aa - num4));
					}
					if (num5 == 0)
					{
						this.ac = num4;
						A_1 = this.a(A_0, A_1);
						num4 = this.ac;
						num5 = ((num4 < this.ab) ? (this.ab - num4 - 1) : (this.aa - num4));
						if (num4 == this.aa && this.ab != 0)
						{
							num4 = 0;
							num5 = ((num4 < this.ab) ? (this.ab - num4 - 1) : (this.aa - num4));
						}
						if (num5 == 0)
						{
							goto Block_21;
						}
					}
				}
				A_1 = 0;
				num6 = this.o;
				if (num6 > num2)
				{
					num6 = num2;
				}
				if (num6 > num5)
				{
					num6 = num5;
				}
				Array.Copy(A_0.a, num, this.z, num4, num6);
				num += num6;
				num2 -= num6;
				num4 += num6;
				num5 -= num6;
				if ((this.o -= num6) == 0)
				{
					this.n = ((this.v != 0) ? 7 : 0);
					continue;
				}
				continue;
			case 3:
				while (i < 14)
				{
					if (num2 == 0)
					{
						goto IL_517;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				num6 = (this.p = (num3 & 16383));
				if ((num6 & 31) > 29 || (num6 >> 5 & 31) > 29)
				{
					goto IL_5A5;
				}
				num6 = 258 + (num6 & 31) + (num6 >> 5 & 31);
				if (this.r == null || this.r.Length < num6)
				{
					this.r = new int[num6];
				}
				else
				{
					for (int j = 0; j < num6; j++)
					{
						this.r[j] = 0;
					}
				}
				num3 = c9.a(num3, 14);
				i -= 14;
				this.q = 0;
				this.n = 4;
				goto IL_712;
			case 4:
				goto IL_712;
			case 5:
				goto IL_7F0;
			case 6:
				goto IL_BA1;
			case 7:
				goto IL_C5E;
			case 8:
				goto IL_CF3;
			case 9:
				goto IL_D3A;
			}
			break;
			IL_712:
			while (this.q < 4 + c9.a(this.p, 10))
			{
				while (i < 3)
				{
					if (num2 == 0)
					{
						goto IL_677;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.r[cd.m[this.q++]] = (num3 & 7);
				num3 = c9.a(num3, 3);
				i -= 3;
			}
			while (this.q < 19)
			{
				this.r[cd.m[this.q++]] = 0;
			}
			this.s[0] = 7;
			num6 = this.af.a(this.r, this.s, this.t, this.y, A_0);
			if (num6 != 0)
			{
				goto Block_34;
			}
			this.q = 0;
			this.n = 5;
			for (;;)
			{
				IL_7F0:
				num6 = this.p;
				if (this.q >= 258 + (num6 & 31) + (num6 >> 5 & 31))
				{
					break;
				}
				num6 = this.s[0];
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_827;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				int num7 = this.t[0];
				num6 = this.y[(this.t[0] + (num3 & cd.l[num6])) * 3 + 1];
				int num8 = this.y[(this.t[0] + (num3 & cd.l[num6])) * 3 + 2];
				if (num8 < 16)
				{
					num3 = c9.a(num3, num6);
					i -= num6;
					this.r[this.q++] = num8;
				}
				else
				{
					int num9 = (num8 == 18) ? 7 : (num8 - 14);
					int num10 = (num8 == 18) ? 11 : 3;
					while (i < num6 + num9)
					{
						if (num2 == 0)
						{
							goto IL_936;
						}
						A_1 = 0;
						num2--;
						num3 |= (int)(A_0.a[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num3 = c9.a(num3, num6);
					i -= num6;
					num10 += (num3 & cd.l[num9]);
					num3 = c9.a(num3, num9);
					i -= num9;
					num9 = this.q;
					num6 = this.p;
					if (num9 + num10 > 258 + (num6 & 31) + (num6 >> 5 & 31) || (num8 == 16 && num9 < 1))
					{
						goto IL_A00;
					}
					num8 = ((num8 == 16) ? this.r[num9 - 1] : 0);
					do
					{
						this.r[num9++] = num8;
					}
					while (--num10 != 0);
					this.q = num9;
				}
			}
			this.t[0] = -1;
			int[] array5 = new int[]
			{
				9
			};
			int[] array6 = new int[]
			{
				6
			};
			int[] array7 = new int[1];
			int[] array8 = new int[1];
			num6 = this.p;
			num6 = this.af.a(257 + (num6 & 31), 1 + (num6 >> 5 & 31), this.r, array5, array6, array7, array8, this.y, A_0);
			if (num6 != 0)
			{
				goto Block_48;
			}
			this.u.a(array5[0], array6[0], this.y, array7[0], this.y, array8[0], A_0);
			this.n = 6;
			IL_BA1:
			this.x = num3;
			this.w = i;
			A_0.c = num2;
			A_0.d += (long)(num - A_0.b);
			A_0.b = num;
			this.ac = num4;
			if ((A_1 = this.u.a(this, A_0, A_1)) != 1)
			{
				goto Block_50;
			}
			A_1 = 0;
			num = A_0.b;
			num2 = A_0.c;
			num3 = this.x;
			i = this.w;
			num4 = this.ac;
			num5 = ((num4 < this.ab) ? (this.ab - num4 - 1) : (this.aa - num4));
			if (this.v != 0)
			{
				goto IL_C57;
			}
			this.n = 0;
		}
		A_1 = -2;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_8C:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_1CF:
		num3 = c9.a(num3, 3);
		i -= 3;
		this.n = 9;
		A_0.i = "invalid block type";
		A_1 = -3;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_23F:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		Block_8:
		this.n = 9;
		A_0.i = "invalid stored block lengths";
		A_1 = -3;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		Block_11:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		Block_21:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_517:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_5A5:
		this.n = 9;
		A_0.i = "too many length or distance symbols";
		A_1 = -3;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_677:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		Block_34:
		A_1 = num6;
		if (A_1 == -3)
		{
			this.r = null;
			this.n = 9;
		}
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_827:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_936:
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_A00:
		this.r = null;
		this.n = 9;
		A_0.i = "invalid bit length repeat";
		A_1 = -3;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		Block_48:
		if (num6 == -3)
		{
			this.r = null;
			this.n = 9;
		}
		A_1 = num6;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		Block_50:
		return this.a(A_0, A_1);
		IL_C57:
		this.n = 7;
		IL_C5E:
		this.ac = num4;
		A_1 = this.a(A_0, A_1);
		num4 = this.ac;
		int num11 = (num4 < this.ab) ? (this.ab - num4 - 1) : (this.aa - num4);
		if (this.ab != this.ac)
		{
			this.x = num3;
			this.w = i;
			A_0.c = num2;
			A_0.d += (long)(num - A_0.b);
			A_0.b = num;
			this.ac = num4;
			return this.a(A_0, A_1);
		}
		this.n = 8;
		IL_CF3:
		A_1 = 1;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
		IL_D3A:
		A_1 = -3;
		this.x = num3;
		this.w = i;
		A_0.c = num2;
		A_0.d += (long)(num - A_0.b);
		A_0.b = num;
		this.ac = num4;
		return this.a(A_0, A_1);
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x000354F2 File Offset: 0x000344F2
	internal void a(ec A_0)
	{
		this.a(A_0, null);
		this.z = null;
		this.y = null;
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0003550C File Offset: 0x0003450C
	internal int a(ec A_0, int A_1)
	{
		int num = A_0.f;
		int num2 = this.ab;
		int num3 = ((num2 <= this.ac) ? this.ac : this.aa) - num2;
		if (num3 > A_0.g)
		{
			num3 = A_0.g;
		}
		if (num3 != 0 && A_1 == -5)
		{
			A_1 = 0;
		}
		A_0.g -= num3;
		A_0.h += (long)num3;
		if (this.ad != null)
		{
			A_0.l = (this.ae = global::m.a(this.ae, this.z, num2, num3));
		}
		Array.Copy(this.z, num2, A_0.e, num, num3);
		num += num3;
		num2 += num3;
		if (num2 == this.aa)
		{
			num2 = 0;
			if (this.ac == this.aa)
			{
				this.ac = 0;
			}
			num3 = this.ac - num2;
			if (num3 > A_0.g)
			{
				num3 = A_0.g;
			}
			if (num3 != 0 && A_1 == -5)
			{
				A_1 = 0;
			}
			A_0.g -= num3;
			A_0.h += (long)num3;
			if (this.ad != null)
			{
				A_0.l = (this.ae = global::m.a(this.ae, this.z, num2, num3));
			}
			Array.Copy(this.z, num2, A_0.e, num, num3);
			num += num3;
			num2 += num3;
		}
		A_0.f = num;
		this.ab = num2;
		return A_1;
	}

	// Token: 0x0400044F RID: 1103
	private const int a = 1440;

	// Token: 0x04000450 RID: 1104
	private const int b = 0;

	// Token: 0x04000451 RID: 1105
	private const int c = 1;

	// Token: 0x04000452 RID: 1106
	private const int d = 2;

	// Token: 0x04000453 RID: 1107
	private const int e = 3;

	// Token: 0x04000454 RID: 1108
	private const int f = 4;

	// Token: 0x04000455 RID: 1109
	private const int g = 5;

	// Token: 0x04000456 RID: 1110
	private const int h = 6;

	// Token: 0x04000457 RID: 1111
	private const int i = 7;

	// Token: 0x04000458 RID: 1112
	private const int j = 8;

	// Token: 0x04000459 RID: 1113
	private const int k = 9;

	// Token: 0x0400045A RID: 1114
	private static readonly int[] l = new int[]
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

	// Token: 0x0400045B RID: 1115
	internal static readonly int[] m = new int[]
	{
		16,
		17,
		18,
		0,
		8,
		7,
		9,
		6,
		10,
		5,
		11,
		4,
		12,
		3,
		13,
		2,
		14,
		1,
		15
	};

	// Token: 0x0400045C RID: 1116
	internal int n;

	// Token: 0x0400045D RID: 1117
	internal int o;

	// Token: 0x0400045E RID: 1118
	internal int p;

	// Token: 0x0400045F RID: 1119
	internal int q;

	// Token: 0x04000460 RID: 1120
	internal int[] r;

	// Token: 0x04000461 RID: 1121
	internal int[] s = new int[1];

	// Token: 0x04000462 RID: 1122
	internal int[] t = new int[1];

	// Token: 0x04000463 RID: 1123
	internal fg u = new fg();

	// Token: 0x04000464 RID: 1124
	internal int v;

	// Token: 0x04000465 RID: 1125
	internal int w;

	// Token: 0x04000466 RID: 1126
	internal int x;

	// Token: 0x04000467 RID: 1127
	internal int[] y;

	// Token: 0x04000468 RID: 1128
	internal byte[] z;

	// Token: 0x04000469 RID: 1129
	internal int aa;

	// Token: 0x0400046A RID: 1130
	internal int ab;

	// Token: 0x0400046B RID: 1131
	internal int ac;

	// Token: 0x0400046C RID: 1132
	internal object ad;

	// Token: 0x0400046D RID: 1133
	internal long ae;

	// Token: 0x0400046E RID: 1134
	internal fe af = new fe();
}
