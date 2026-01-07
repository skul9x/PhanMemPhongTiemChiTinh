using System;

// Token: 0x020000BE RID: 190
internal sealed class fg
{
	// Token: 0x0600073A RID: 1850 RVA: 0x000356AA File Offset: 0x000346AA
	internal fg()
	{
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x000356B2 File Offset: 0x000346B2
	internal void a(int A_0, int A_1, int[] A_2, int A_3, int[] A_4, int A_5, ec A_6)
	{
		this.l = 0;
		this.t = (byte)A_0;
		this.u = (byte)A_1;
		this.v = A_2;
		this.w = A_3;
		this.x = A_4;
		this.y = A_5;
		this.n = null;
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x000356F4 File Offset: 0x000346F4
	internal int a(cd A_0, ec A_1, int A_2)
	{
		int num = A_1.b;
		int num2 = A_1.c;
		int num3 = A_0.x;
		int i = A_0.w;
		int num4 = A_0.ac;
		int num5 = (num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4);
		for (;;)
		{
			int num6;
			switch (this.l)
			{
			case 0:
				if (num5 >= 258 && num2 >= 10)
				{
					A_0.x = num3;
					A_0.w = i;
					A_1.c = num2;
					A_1.d += (long)(num - A_1.b);
					A_1.b = num;
					A_0.ac = num4;
					A_2 = this.a((int)this.t, (int)this.u, this.v, this.w, this.x, this.y, A_0, A_1);
					num = A_1.b;
					num2 = A_1.c;
					num3 = A_0.x;
					i = A_0.w;
					num4 = A_0.ac;
					num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
					if (A_2 != 0)
					{
						this.l = ((A_2 == 1) ? 7 : 9);
						continue;
					}
				}
				this.p = (int)this.t;
				this.n = this.v;
				this.o = this.w;
				this.l = 1;
				goto IL_199;
			case 1:
				goto IL_199;
			case 2:
				num6 = this.r;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_34F;
					}
					A_2 = 0;
					num2--;
					num3 |= (int)(A_1.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.m += (num3 & fg.k[num6]);
				num3 >>= num6;
				i -= num6;
				this.p = (int)this.u;
				this.n = this.x;
				this.o = this.y;
				this.l = 3;
				goto IL_412;
			case 3:
				goto IL_412;
			case 4:
				num6 = this.r;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_596;
					}
					A_2 = 0;
					num2--;
					num3 |= (int)(A_1.a[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.s += (num3 & fg.k[num6]);
				num3 >>= num6;
				i -= num6;
				this.l = 5;
				goto IL_635;
			case 5:
				goto IL_635;
			case 6:
				if (num5 == 0)
				{
					if (num4 == A_0.aa && A_0.ab != 0)
					{
						num4 = 0;
						num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
					}
					if (num5 == 0)
					{
						A_0.ac = num4;
						A_2 = A_0.a(A_1, A_2);
						num4 = A_0.ac;
						num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
						if (num4 == A_0.aa && A_0.ab != 0)
						{
							num4 = 0;
							num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
						}
						if (num5 == 0)
						{
							goto Block_44;
						}
					}
				}
				A_2 = 0;
				A_0.z[num4++] = (byte)this.q;
				num5--;
				this.l = 0;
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
			num6 = this.p;
			while (i < num6)
			{
				if (num2 == 0)
				{
					goto IL_1AB;
				}
				A_2 = 0;
				num2--;
				num3 |= (int)(A_1.a[num++] & byte.MaxValue) << i;
				i += 8;
			}
			int num7 = (this.o + (num3 & fg.k[num6])) * 3;
			num3 = c9.a(num3, this.n[num7 + 1]);
			i -= this.n[num7 + 1];
			int num8 = this.n[num7];
			if (num8 == 0)
			{
				this.q = this.n[num7 + 2];
				this.l = 6;
				continue;
			}
			if ((num8 & 16) != 0)
			{
				this.r = (num8 & 15);
				this.m = this.n[num7 + 2];
				this.l = 2;
				continue;
			}
			if ((num8 & 64) == 0)
			{
				this.p = num8;
				this.o = num7 / 3 + this.n[num7 + 2];
				continue;
			}
			if ((num8 & 32) != 0)
			{
				this.l = 7;
				continue;
			}
			goto IL_2DF;
			IL_412:
			num6 = this.p;
			while (i < num6)
			{
				if (num2 == 0)
				{
					goto IL_424;
				}
				A_2 = 0;
				num2--;
				num3 |= (int)(A_1.a[num++] & byte.MaxValue) << i;
				i += 8;
			}
			num7 = (this.o + (num3 & fg.k[num6])) * 3;
			num3 >>= this.n[num7 + 1];
			i -= this.n[num7 + 1];
			num8 = this.n[num7];
			if ((num8 & 16) != 0)
			{
				this.r = (num8 & 15);
				this.s = this.n[num7 + 2];
				this.l = 4;
				continue;
			}
			if ((num8 & 64) == 0)
			{
				this.p = num8;
				this.o = num7 / 3 + this.n[num7 + 2];
				continue;
			}
			goto IL_526;
			IL_635:
			int j;
			for (j = num4 - this.s; j < 0; j += A_0.aa)
			{
			}
			while (this.m != 0)
			{
				if (num5 == 0)
				{
					if (num4 == A_0.aa && A_0.ab != 0)
					{
						num4 = 0;
						num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
					}
					if (num5 == 0)
					{
						A_0.ac = num4;
						A_2 = A_0.a(A_1, A_2);
						num4 = A_0.ac;
						num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
						if (num4 == A_0.aa && A_0.ab != 0)
						{
							num4 = 0;
							num5 = ((num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4));
						}
						if (num5 == 0)
						{
							goto Block_32;
						}
					}
				}
				A_0.z[num4++] = A_0.z[j++];
				num5--;
				if (j == A_0.aa)
				{
					j = 0;
				}
				this.m--;
			}
			this.l = 0;
		}
		A_2 = -2;
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_1AB:
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_2DF:
		this.l = 9;
		A_1.i = "invalid literal/length code";
		A_2 = -3;
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_34F:
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_424:
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_526:
		this.l = 9;
		A_1.i = "invalid distance code";
		A_2 = -3;
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_596:
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		Block_32:
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		Block_44:
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_8DB:
		if (i > 7)
		{
			i -= 8;
			num2++;
			num--;
		}
		A_0.ac = num4;
		A_2 = A_0.a(A_1, A_2);
		num4 = A_0.ac;
		int num9 = (num4 < A_0.ab) ? (A_0.ab - num4 - 1) : (A_0.aa - num4);
		if (A_0.ab != A_0.ac)
		{
			A_0.x = num3;
			A_0.w = i;
			A_1.c = num2;
			A_1.d += (long)(num - A_1.b);
			A_1.b = num;
			A_0.ac = num4;
			return A_0.a(A_1, A_2);
		}
		this.l = 8;
		IL_98A:
		A_2 = 1;
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
		IL_9D4:
		A_2 = -3;
		A_0.x = num3;
		A_0.w = i;
		A_1.c = num2;
		A_1.d += (long)(num - A_1.b);
		A_1.b = num;
		A_0.ac = num4;
		return A_0.a(A_1, A_2);
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x0003616C File Offset: 0x0003516C
	internal int a(int A_0, int A_1, int[] A_2, int A_3, int[] A_4, int A_5, cd A_6, ec A_7)
	{
		int num = A_7.b;
		int num2 = A_7.c;
		int num3 = A_6.x;
		int i = A_6.w;
		int num4 = A_6.ac;
		int num5 = (num4 < A_6.ab) ? (A_6.ab - num4 - 1) : (A_6.aa - num4);
		int num6 = fg.k[A_0];
		int num7 = fg.k[A_1];
		int num10;
		int num11;
		for (;;)
		{
			if (i >= 20)
			{
				int num8 = num3 & num6;
				int num9 = (A_3 + num8) * 3;
				if ((num10 = A_2[num9]) == 0)
				{
					num3 >>= A_2[num9 + 1];
					i -= A_2[num9 + 1];
					A_6.z[num4++] = (byte)A_2[num9 + 2];
					num5--;
				}
				else
				{
					for (;;)
					{
						num3 >>= A_2[num9 + 1];
						i -= A_2[num9 + 1];
						if ((num10 & 16) != 0)
						{
							break;
						}
						if ((num10 & 64) != 0)
						{
							goto IL_4B3;
						}
						num8 += A_2[num9 + 2];
						num8 += (num3 & fg.k[num10]);
						num9 = (A_3 + num8) * 3;
						if ((num10 = A_2[num9]) == 0)
						{
							goto Block_20;
						}
					}
					num10 &= 15;
					num11 = A_2[num9 + 2] + (num3 & fg.k[num10]);
					num3 >>= num10;
					for (i -= num10; i < 15; i += 8)
					{
						num2--;
						num3 |= (int)(A_7.a[num++] & byte.MaxValue) << i;
					}
					num8 = (num3 & num7);
					num9 = (A_5 + num8) * 3;
					num10 = A_4[num9];
					for (;;)
					{
						num3 >>= A_4[num9 + 1];
						i -= A_4[num9 + 1];
						if ((num10 & 16) != 0)
						{
							break;
						}
						if ((num10 & 64) != 0)
						{
							goto IL_3C1;
						}
						num8 += A_4[num9 + 2];
						num8 += (num3 & fg.k[num10]);
						num9 = (A_5 + num8) * 3;
						num10 = A_4[num9];
					}
					num10 &= 15;
					while (i < num10)
					{
						num2--;
						num3 |= (int)(A_7.a[num++] & byte.MaxValue) << i;
						i += 8;
					}
					int num12 = A_4[num9 + 2] + (num3 & fg.k[num10]);
					num3 >>= num10;
					i -= num10;
					num5 -= num11;
					int num13;
					if (num4 >= num12)
					{
						num13 = num4 - num12;
						if (num4 - num13 > 0 && 2 > num4 - num13)
						{
							A_6.z[num4++] = A_6.z[num13++];
							A_6.z[num4++] = A_6.z[num13++];
							num11 -= 2;
						}
						else
						{
							Array.Copy(A_6.z, num13, A_6.z, num4, 2);
							num4 += 2;
							num13 += 2;
							num11 -= 2;
						}
					}
					else
					{
						num13 = num4 - num12;
						do
						{
							num13 += A_6.aa;
						}
						while (num13 < 0);
						num10 = A_6.aa - num13;
						if (num11 > num10)
						{
							num11 -= num10;
							if (num4 - num13 > 0 && num10 > num4 - num13)
							{
								do
								{
									A_6.z[num4++] = A_6.z[num13++];
								}
								while (--num10 != 0);
							}
							else
							{
								Array.Copy(A_6.z, num13, A_6.z, num4, num10);
								num4 += num10;
								num13 += num10;
							}
							num13 = 0;
						}
					}
					if (num4 - num13 > 0 && num11 > num4 - num13)
					{
						do
						{
							A_6.z[num4++] = A_6.z[num13++];
						}
						while (--num11 != 0);
						goto IL_5C0;
					}
					Array.Copy(A_6.z, num13, A_6.z, num4, num11);
					num4 += num11;
					num13 += num11;
					goto IL_5C0;
					Block_20:
					num3 >>= A_2[num9 + 1];
					i -= A_2[num9 + 1];
					A_6.z[num4++] = (byte)A_2[num9 + 2];
					num5--;
				}
				IL_5C0:
				if (num5 < 258 || num2 < 10)
				{
					goto IL_5D2;
				}
			}
			else
			{
				num2--;
				num3 |= (int)(A_7.a[num++] & byte.MaxValue) << i;
				i += 8;
			}
		}
		IL_3C1:
		A_7.i = "invalid distance code";
		num11 = A_7.c - num2;
		num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
		num2 += num11;
		num -= num11;
		i -= num11 << 3;
		A_6.x = num3;
		A_6.w = i;
		A_7.c = num2;
		A_7.d += (long)(num - A_7.b);
		A_7.b = num;
		A_6.ac = num4;
		return -3;
		IL_4B3:
		if ((num10 & 32) != 0)
		{
			num11 = A_7.c - num2;
			num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
			num2 += num11;
			num -= num11;
			i -= num11 << 3;
			A_6.x = num3;
			A_6.w = i;
			A_7.c = num2;
			A_7.d += (long)(num - A_7.b);
			A_7.b = num;
			A_6.ac = num4;
			return 1;
		}
		A_7.i = "invalid literal/length code";
		num11 = A_7.c - num2;
		num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
		num2 += num11;
		num -= num11;
		i -= num11 << 3;
		A_6.x = num3;
		A_6.w = i;
		A_7.c = num2;
		A_7.d += (long)(num - A_7.b);
		A_7.b = num;
		A_6.ac = num4;
		return -3;
		IL_5D2:
		num11 = A_7.c - num2;
		num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
		num2 += num11;
		num -= num11;
		i -= num11 << 3;
		A_6.x = num3;
		A_6.w = i;
		A_7.c = num2;
		A_7.d += (long)(num - A_7.b);
		A_7.b = num;
		A_6.ac = num4;
		return 0;
	}

	// Token: 0x0400046F RID: 1135
	private const int a = 0;

	// Token: 0x04000470 RID: 1136
	private const int b = 1;

	// Token: 0x04000471 RID: 1137
	private const int c = 2;

	// Token: 0x04000472 RID: 1138
	private const int d = 3;

	// Token: 0x04000473 RID: 1139
	private const int e = 4;

	// Token: 0x04000474 RID: 1140
	private const int f = 5;

	// Token: 0x04000475 RID: 1141
	private const int g = 6;

	// Token: 0x04000476 RID: 1142
	private const int h = 7;

	// Token: 0x04000477 RID: 1143
	private const int i = 8;

	// Token: 0x04000478 RID: 1144
	private const int j = 9;

	// Token: 0x04000479 RID: 1145
	private static readonly int[] k = new int[]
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

	// Token: 0x0400047A RID: 1146
	internal int l;

	// Token: 0x0400047B RID: 1147
	internal int m;

	// Token: 0x0400047C RID: 1148
	internal int[] n;

	// Token: 0x0400047D RID: 1149
	internal int o;

	// Token: 0x0400047E RID: 1150
	internal int p;

	// Token: 0x0400047F RID: 1151
	internal int q;

	// Token: 0x04000480 RID: 1152
	internal int r;

	// Token: 0x04000481 RID: 1153
	internal int s;

	// Token: 0x04000482 RID: 1154
	internal byte t;

	// Token: 0x04000483 RID: 1155
	internal byte u;

	// Token: 0x04000484 RID: 1156
	internal int[] v;

	// Token: 0x04000485 RID: 1157
	internal int w;

	// Token: 0x04000486 RID: 1158
	internal int[] x;

	// Token: 0x04000487 RID: 1159
	internal int y;
}
