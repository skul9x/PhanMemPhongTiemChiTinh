using System;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x02000065 RID: 101
internal sealed class b9
{
	// Token: 0x0600045C RID: 1116 RVA: 0x000186B4 File Offset: 0x000176B4
	internal b9(ZStream A_0, object A_1, int A_2)
	{
		this.ah = new int[4320];
		this.ai = new byte[A_2];
		this.aj = A_2;
		this.am = A_1;
		this.w = 0;
		this.a(A_0, null);
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00018718 File Offset: 0x00017718
	internal void a(ZStream A_0, long[] A_1)
	{
		if (A_1 != null)
		{
			A_1[0] = this.an;
		}
		if (this.w == 4 || this.w == 5)
		{
			this.aa = null;
		}
		if (this.w == 6)
		{
			this.ad.a(A_0);
		}
		this.w = 0;
		this.af = 0;
		this.ag = 0;
		this.ak = (this.al = 0);
		if (this.am != null)
		{
			A_0.adler = (this.an = A_0.u.a(0L, null, 0, 0));
		}
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x000187AC File Offset: 0x000177AC
	internal int a(ZStream A_0, int A_1)
	{
		int num = A_0.next_in_index;
		int num2 = A_0.avail_in;
		int num3 = this.ag;
		int i = this.af;
		int num4 = this.al;
		int num5 = (num4 < this.ak) ? (this.ak - num4 - 1) : (this.aj - num4);
		int num6;
		for (;;)
		{
			switch (this.w)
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
					num3 |= (int)(A_0.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				num6 = (num3 & 7);
				this.ae = (num6 & 1);
				switch (SupportClass.URShift(num6, 1))
				{
				case 0:
					num3 = SupportClass.URShift(num3, 3);
					i -= 3;
					num6 = (i & 7);
					num3 = SupportClass.URShift(num3, num6);
					i -= num6;
					this.w = 1;
					continue;
				case 1:
				{
					int[] array = new int[1];
					int[] array2 = new int[1];
					int[][] array3 = new int[1][];
					int[][] array4 = new int[1][];
					cr.a(array, array2, array3, array4, A_0);
					this.ad = new cg(array[0], array2[0], array3[0], array4[0], A_0);
					num3 = SupportClass.URShift(num3, 3);
					i -= 3;
					this.w = 6;
					continue;
				}
				case 2:
					num3 = SupportClass.URShift(num3, 3);
					i -= 3;
					this.w = 3;
					continue;
				case 3:
					goto IL_1CD;
				default:
					continue;
				}
				break;
			case 1:
				while (i < 32)
				{
					if (num2 == 0)
					{
						goto IL_23D;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				if ((SupportClass.URShift(~num3, 16) & 65535) != (num3 & 65535))
				{
					goto Block_8;
				}
				this.x = (num3 & 65535);
				i = (num3 = 0);
				this.w = ((this.x != 0) ? 2 : ((this.ae != 0) ? 7 : 0));
				continue;
			case 2:
				if (num2 == 0)
				{
					goto Block_11;
				}
				if (num5 == 0)
				{
					if (num4 == this.aj && this.ak != 0)
					{
						num4 = 0;
						num5 = ((num4 < this.ak) ? (this.ak - num4 - 1) : (this.aj - num4));
					}
					if (num5 == 0)
					{
						this.al = num4;
						A_1 = this.b(A_0, A_1);
						num4 = this.al;
						num5 = ((num4 < this.ak) ? (this.ak - num4 - 1) : (this.aj - num4));
						if (num4 == this.aj && this.ak != 0)
						{
							num4 = 0;
							num5 = ((num4 < this.ak) ? (this.ak - num4 - 1) : (this.aj - num4));
						}
						if (num5 == 0)
						{
							goto Block_21;
						}
					}
				}
				A_1 = 0;
				num6 = this.x;
				if (num6 > num2)
				{
					num6 = num2;
				}
				if (num6 > num5)
				{
					num6 = num5;
				}
				Array.Copy(A_0.next_in, num, this.ai, num4, num6);
				num += num6;
				num2 -= num6;
				num4 += num6;
				num5 -= num6;
				if ((this.x -= num6) == 0)
				{
					this.w = ((this.ae != 0) ? 7 : 0);
					continue;
				}
				continue;
			case 3:
				while (i < 14)
				{
					if (num2 == 0)
					{
						goto IL_515;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				num6 = (this.y = (num3 & 16383));
				if ((num6 & 31) > 29 || (num6 >> 5 & 31) > 29)
				{
					goto IL_5A3;
				}
				num6 = 258 + (num6 & 31) + (num6 >> 5 & 31);
				this.aa = new int[num6];
				num3 = SupportClass.URShift(num3, 14);
				i -= 14;
				this.z = 0;
				this.w = 4;
				goto IL_6E1;
			case 4:
				goto IL_6E1;
			case 5:
				goto IL_7B9;
			case 6:
				goto IL_B63;
			case 7:
				goto IL_C2C;
			case 8:
				goto IL_CC1;
			case 9:
				goto IL_D08;
			}
			break;
			IL_6E1:
			while (this.z < 4 + SupportClass.URShift(this.y, 10))
			{
				while (i < 3)
				{
					if (num2 == 0)
					{
						goto IL_646;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.aa[b9.v[this.z++]] = (num3 & 7);
				num3 = SupportClass.URShift(num3, 3);
				i -= 3;
			}
			while (this.z < 19)
			{
				this.aa[b9.v[this.z++]] = 0;
			}
			this.ab[0] = 7;
			num6 = cr.a(this.aa, this.ab, this.ac, this.ah, A_0);
			if (num6 != 0)
			{
				goto Block_33;
			}
			this.z = 0;
			this.w = 5;
			for (;;)
			{
				IL_7B9:
				num6 = this.y;
				if (this.z >= 258 + (num6 & 31) + (num6 >> 5 & 31))
				{
					break;
				}
				num6 = this.ab[0];
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_7F0;
					}
					A_1 = 0;
					num2--;
					num3 |= (int)(A_0.next_in[num++] & byte.MaxValue) << i;
					i += 8;
				}
				int num7 = this.ac[0];
				num6 = this.ah[(this.ac[0] + (num3 & b9.u[num6])) * 3 + 1];
				int num8 = this.ah[(this.ac[0] + (num3 & b9.u[num6])) * 3 + 2];
				if (num8 < 16)
				{
					num3 = SupportClass.URShift(num3, num6);
					i -= num6;
					this.aa[this.z++] = num8;
				}
				else
				{
					int num9 = (num8 == 18) ? 7 : (num8 - 14);
					int num10 = (num8 == 18) ? 11 : 3;
					while (i < num6 + num9)
					{
						if (num2 == 0)
						{
							goto IL_8FF;
						}
						A_1 = 0;
						num2--;
						num3 |= (int)(A_0.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num3 = SupportClass.URShift(num3, num6);
					i -= num6;
					num10 += (num3 & b9.u[num9]);
					num3 = SupportClass.URShift(num3, num9);
					i -= num9;
					num9 = this.z;
					num6 = this.y;
					if (num9 + num10 > 258 + (num6 & 31) + (num6 >> 5 & 31) || (num8 == 16 && num9 < 1))
					{
						goto IL_9C9;
					}
					num8 = ((num8 == 16) ? this.aa[num9 - 1] : 0);
					do
					{
						this.aa[num9++] = num8;
					}
					while (--num10 != 0);
					this.z = num9;
				}
			}
			this.ac[0] = -1;
			int[] array5 = new int[1];
			int[] array6 = new int[1];
			int[] array7 = new int[1];
			int[] array8 = new int[1];
			array5[0] = 9;
			array6[0] = 6;
			num6 = this.y;
			num6 = cr.a(257 + (num6 & 31), 1 + (num6 >> 5 & 31), this.aa, array5, array6, array7, array8, this.ah, A_0);
			if (num6 != 0)
			{
				goto Block_47;
			}
			this.ad = new cg(array5[0], array6[0], this.ah, array7[0], this.ah, array8[0], A_0);
			this.aa = null;
			this.w = 6;
			IL_B63:
			this.ag = num3;
			this.af = i;
			A_0.avail_in = num2;
			A_0.total_in += (long)(num - A_0.next_in_index);
			A_0.next_in_index = num;
			this.al = num4;
			if ((A_1 = this.ad.a(this, A_0, A_1)) != 1)
			{
				goto Block_49;
			}
			A_1 = 0;
			this.ad.a(A_0);
			num = A_0.next_in_index;
			num2 = A_0.avail_in;
			num3 = this.ag;
			i = this.af;
			num4 = this.al;
			num5 = ((num4 < this.ak) ? (this.ak - num4 - 1) : (this.aj - num4));
			if (this.ae != 0)
			{
				goto IL_C25;
			}
			this.w = 0;
		}
		A_1 = -2;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_8C:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_1CD:
		num3 = SupportClass.URShift(num3, 3);
		i -= 3;
		this.w = 9;
		A_0.msg = "invalid block type";
		A_1 = -3;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_23D:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		Block_8:
		this.w = 9;
		A_0.msg = "invalid stored block lengths";
		A_1 = -3;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		Block_11:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		Block_21:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_515:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_5A3:
		this.w = 9;
		A_0.msg = "too many length or distance symbols";
		A_1 = -3;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_646:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		Block_33:
		A_1 = num6;
		if (A_1 == -3)
		{
			this.aa = null;
			this.w = 9;
		}
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_7F0:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_8FF:
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_9C9:
		this.aa = null;
		this.w = 9;
		A_0.msg = "invalid bit length repeat";
		A_1 = -3;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		Block_47:
		if (num6 == -3)
		{
			this.aa = null;
			this.w = 9;
		}
		A_1 = num6;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		Block_49:
		return this.b(A_0, A_1);
		IL_C25:
		this.w = 7;
		IL_C2C:
		this.al = num4;
		A_1 = this.b(A_0, A_1);
		num4 = this.al;
		int num11 = (num4 < this.ak) ? (this.ak - num4 - 1) : (this.aj - num4);
		if (this.ak != this.al)
		{
			this.ag = num3;
			this.af = i;
			A_0.avail_in = num2;
			A_0.total_in += (long)(num - A_0.next_in_index);
			A_0.next_in_index = num;
			this.al = num4;
			return this.b(A_0, A_1);
		}
		this.w = 8;
		IL_CC1:
		A_1 = 1;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
		IL_D08:
		A_1 = -3;
		this.ag = num3;
		this.af = i;
		A_0.avail_in = num2;
		A_0.total_in += (long)(num - A_0.next_in_index);
		A_0.next_in_index = num;
		this.al = num4;
		return this.b(A_0, A_1);
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x00019550 File Offset: 0x00018550
	internal void a(ZStream A_0)
	{
		this.a(A_0, null);
		this.ai = null;
		this.ah = null;
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x00019568 File Offset: 0x00018568
	internal void a(byte[] A_0, int A_1, int A_2)
	{
		Array.Copy(A_0, A_1, this.ai, 0, A_2);
		this.al = A_2;
		this.ak = A_2;
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x00019594 File Offset: 0x00018594
	internal int a()
	{
		if (this.w != 1)
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x000195A4 File Offset: 0x000185A4
	internal int b(ZStream A_0, int A_1)
	{
		int num = A_0.next_out_index;
		int num2 = this.ak;
		int num3 = ((num2 <= this.al) ? this.al : this.aj) - num2;
		if (num3 > A_0.avail_out)
		{
			num3 = A_0.avail_out;
		}
		if (num3 != 0 && A_1 == -5)
		{
			A_1 = 0;
		}
		A_0.avail_out -= num3;
		A_0.total_out += (long)num3;
		if (this.am != null)
		{
			A_0.adler = (this.an = A_0.u.a(this.an, this.ai, num2, num3));
		}
		Array.Copy(this.ai, num2, A_0.next_out, num, num3);
		num += num3;
		num2 += num3;
		if (num2 == this.aj)
		{
			num2 = 0;
			if (this.al == this.aj)
			{
				this.al = 0;
			}
			num3 = this.al - num2;
			if (num3 > A_0.avail_out)
			{
				num3 = A_0.avail_out;
			}
			if (num3 != 0 && A_1 == -5)
			{
				A_1 = 0;
			}
			A_0.avail_out -= num3;
			A_0.total_out += (long)num3;
			if (this.am != null)
			{
				A_0.adler = (this.an = A_0.u.a(this.an, this.ai, num2, num3));
			}
			Array.Copy(this.ai, num2, A_0.next_out, num, num3);
			num += num3;
			num2 += num3;
		}
		A_0.next_out_index = num;
		this.ak = num2;
		return A_1;
	}

	// Token: 0x0400033F RID: 831
	private const int a = 1440;

	// Token: 0x04000340 RID: 832
	private const int b = 0;

	// Token: 0x04000341 RID: 833
	private const int c = 1;

	// Token: 0x04000342 RID: 834
	private const int d = 2;

	// Token: 0x04000343 RID: 835
	private const int e = -1;

	// Token: 0x04000344 RID: 836
	private const int f = -2;

	// Token: 0x04000345 RID: 837
	private const int g = -3;

	// Token: 0x04000346 RID: 838
	private const int h = -4;

	// Token: 0x04000347 RID: 839
	private const int i = -5;

	// Token: 0x04000348 RID: 840
	private const int j = -6;

	// Token: 0x04000349 RID: 841
	private const int k = 0;

	// Token: 0x0400034A RID: 842
	private const int l = 1;

	// Token: 0x0400034B RID: 843
	private const int m = 2;

	// Token: 0x0400034C RID: 844
	private const int n = 3;

	// Token: 0x0400034D RID: 845
	private const int o = 4;

	// Token: 0x0400034E RID: 846
	private const int p = 5;

	// Token: 0x0400034F RID: 847
	private const int q = 6;

	// Token: 0x04000350 RID: 848
	private const int r = 7;

	// Token: 0x04000351 RID: 849
	private const int s = 8;

	// Token: 0x04000352 RID: 850
	private const int t = 9;

	// Token: 0x04000353 RID: 851
	private static readonly int[] u = new int[]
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

	// Token: 0x04000354 RID: 852
	internal static readonly int[] v = new int[]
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

	// Token: 0x04000355 RID: 853
	internal int w;

	// Token: 0x04000356 RID: 854
	internal int x;

	// Token: 0x04000357 RID: 855
	internal int y;

	// Token: 0x04000358 RID: 856
	internal int z;

	// Token: 0x04000359 RID: 857
	internal int[] aa;

	// Token: 0x0400035A RID: 858
	internal int[] ab = new int[1];

	// Token: 0x0400035B RID: 859
	internal int[] ac = new int[1];

	// Token: 0x0400035C RID: 860
	internal cg ad;

	// Token: 0x0400035D RID: 861
	internal int ae;

	// Token: 0x0400035E RID: 862
	internal int af;

	// Token: 0x0400035F RID: 863
	internal int ag;

	// Token: 0x04000360 RID: 864
	internal int[] ah;

	// Token: 0x04000361 RID: 865
	internal byte[] ai;

	// Token: 0x04000362 RID: 866
	internal int aj;

	// Token: 0x04000363 RID: 867
	internal int ak;

	// Token: 0x04000364 RID: 868
	internal int al;

	// Token: 0x04000365 RID: 869
	internal object am;

	// Token: 0x04000366 RID: 870
	internal long an;
}
