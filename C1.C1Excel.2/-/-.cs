using System;

namespace \u008C\u0083\u0002
{
	// Token: 0x020000C0 RID: 192
	internal class \u0091\u0083\u0002
	{
		// Token: 0x060007E6 RID: 2022 RVA: 0x0003C658 File Offset: 0x00038E58
		internal \u0091\u0083\u0002(\u0096\u0083\u0002 z, object checkfn, int w)
		{
			this.\u0084 = new int[4320];
			this.\u0089 = new byte[w];
			this.\u008A = w;
			this.\u0086 = checkfn;
			this.\u001C = 0;
			this.\u0015\u0010\u0002(z, null);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0003C6BC File Offset: 0x00038EBC
		internal void \u0015\u0010\u0002(\u0096\u0083\u0002 z, long[] c)
		{
			if (c != null)
			{
				c[0] = this.\u008D;
			}
			if (this.\u001C == 4 || this.\u001C == 5)
			{
				this.\u007F = null;
			}
			this.\u001C = 0;
			this.\u0087 = 0;
			this.\u0088 = 0;
			this.\u008B = (this.\u008C = 0);
			if (this.\u0086 != null)
			{
				z.\u008B = (this.\u008D = z.\u007F.\u0092\u0093\u0002(0L, null, 0, 0));
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0003C73C File Offset: 0x00038F3C
		internal int \u001D\u0094\u0002(\u0096\u0083\u0002 z, int r)
		{
			int num = z.\u0082;
			int num2 = z.\u0083;
			int num3 = this.\u0088;
			int i = this.\u0087;
			int num4 = this.\u008C;
			int num5 = (num4 < this.\u008B) ? (this.\u008B - num4 - 1) : (this.\u008A - num4);
			int num6;
			for (;;)
			{
				switch (this.\u001C)
				{
				case 0:
					while (i < 3)
					{
						if (num2 == 0)
						{
							goto IL_8C;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num6 = (num3 & 7);
					this.\u0083 = (num6 & 1);
					switch (num6 >> 1)
					{
					case 0:
						num3 >>= 3;
						i -= 3;
						num6 = (i & 7);
						num3 >>= num6;
						i -= num6;
						this.\u001C = 1;
						continue;
					case 1:
					{
						int[] array = new int[1];
						int[] array2 = new int[1];
						int[][] array3 = new int[1][];
						int[][] array4 = new int[1][];
						\u0094\u0083\u0002.\u008A\u0094\u0002(array, array2, array3, array4, z);
						this.\u0082 = new \u0092\u0083\u0002(array[0], array2[0], array3[0], array4[0], z);
						num3 >>= 3;
						i -= 3;
						this.\u001C = 6;
						continue;
					}
					case 2:
						num3 >>= 3;
						i -= 3;
						this.\u001C = 3;
						continue;
					case 3:
						goto IL_1BC;
					default:
						continue;
					}
					break;
				case 1:
					while (i < 32)
					{
						if (num2 == 0)
						{
							goto IL_228;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					if ((~num3 >> 16 & 65535) != (num3 & 65535))
					{
						goto Block_8;
					}
					this.\u001D = (num3 & 65535);
					i = (num3 = 0);
					this.\u001C = ((this.\u001D != 0) ? 2 : ((this.\u0083 != 0) ? 7 : 0));
					continue;
				case 2:
					if (num2 == 0)
					{
						goto Block_11;
					}
					if (num5 == 0)
					{
						if (num4 == this.\u008A && this.\u008B != 0)
						{
							num4 = 0;
							num5 = ((num4 < this.\u008B) ? (this.\u008B - num4 - 1) : (this.\u008A - num4));
						}
						if (num5 == 0)
						{
							this.\u008C = num4;
							r = this.\u007F\u0094\u0002(z, r);
							num4 = this.\u008C;
							num5 = ((num4 < this.\u008B) ? (this.\u008B - num4 - 1) : (this.\u008A - num4));
							if (num4 == this.\u008A && this.\u008B != 0)
							{
								num4 = 0;
								num5 = ((num4 < this.\u008B) ? (this.\u008B - num4 - 1) : (this.\u008A - num4));
							}
							if (num5 == 0)
							{
								goto Block_21;
							}
						}
					}
					r = 0;
					num6 = this.\u001D;
					if (num6 > num2)
					{
						num6 = num2;
					}
					if (num6 > num5)
					{
						num6 = num5;
					}
					Array.Copy(z.\u0081, num, this.\u0089, num4, num6);
					num += num6;
					num2 -= num6;
					num4 += num6;
					num5 -= num6;
					if ((this.\u001D -= num6) == 0)
					{
						this.\u001C = ((this.\u0083 != 0) ? 7 : 0);
						continue;
					}
					continue;
				case 3:
					while (i < 14)
					{
						if (num2 == 0)
						{
							goto IL_4FC;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num6 = (this.\u001E = (num3 & 16383));
					if ((num6 & 31) > 29 || (num6 >> 5 & 31) > 29)
					{
						goto IL_58A;
					}
					num6 = 258 + (num6 & 31) + (num6 >> 5 & 31);
					this.\u007F = new int[num6];
					num3 >>= 14;
					i -= 14;
					this.\u001F = 0;
					this.\u001C = 4;
					goto IL_6C0;
				case 4:
					goto IL_6C0;
				case 5:
					goto IL_794;
				case 6:
					goto IL_B34;
				case 7:
					goto IL_BF1;
				case 8:
					goto IL_C86;
				case 9:
					goto IL_CCD;
				}
				break;
				IL_6C0:
				while (this.\u001F < 4 + (this.\u001E >> 10))
				{
					while (i < 3)
					{
						if (num2 == 0)
						{
							goto IL_629;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					this.\u007F[\u0091\u0083\u0002.\u001B[this.\u001F++]] = (num3 & 7);
					num3 >>= 3;
					i -= 3;
				}
				while (this.\u001F < 19)
				{
					this.\u007F[\u0091\u0083\u0002.\u001B[this.\u001F++]] = 0;
				}
				this.\u0080[0] = 7;
				num6 = \u0094\u0083\u0002.\u0088\u0094\u0002(this.\u007F, this.\u0080, this.\u0081, this.\u0084, z);
				if (num6 != 0)
				{
					goto Block_33;
				}
				this.\u001F = 0;
				this.\u001C = 5;
				for (;;)
				{
					IL_794:
					num6 = this.\u001E;
					if (this.\u001F >= 258 + (num6 & 31) + (num6 >> 5 & 31))
					{
						break;
					}
					num6 = this.\u0080[0];
					while (i < num6)
					{
						if (num2 == 0)
						{
							goto IL_7CB;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					int num7 = this.\u0081[0];
					num6 = this.\u0084[(this.\u0081[0] + (num3 & \u0091\u0083\u0002.\u001A[num6])) * 3 + 1];
					int num8 = this.\u0084[(this.\u0081[0] + (num3 & \u0091\u0083\u0002.\u001A[num6])) * 3 + 2];
					if (num8 < 16)
					{
						num3 >>= num6;
						i -= num6;
						this.\u007F[this.\u001F++] = num8;
					}
					else
					{
						int num9 = (num8 == 18) ? 7 : (num8 - 14);
						int num10 = (num8 == 18) ? 11 : 3;
						while (i < num6 + num9)
						{
							if (num2 == 0)
							{
								goto IL_8D9;
							}
							r = 0;
							num2--;
							num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
							i += 8;
						}
						num3 >>= num6;
						i -= num6;
						num10 += (num3 & \u0091\u0083\u0002.\u001A[num9]);
						num3 >>= num9;
						i -= num9;
						num9 = this.\u001F;
						num6 = this.\u001E;
						if (num9 + num10 > 258 + (num6 & 31) + (num6 >> 5 & 31) || (num8 == 16 && num9 < 1))
						{
							goto IL_9A1;
						}
						num8 = ((num8 == 16) ? this.\u007F[num9 - 1] : 0);
						do
						{
							this.\u007F[num9++] = num8;
						}
						while (--num10 != 0);
						this.\u001F = num9;
					}
				}
				this.\u0081[0] = -1;
				int[] array5 = new int[1];
				int[] array6 = new int[1];
				int[] array7 = new int[1];
				int[] array8 = new int[1];
				array5[0] = 9;
				array6[0] = 6;
				num6 = this.\u001E;
				num6 = \u0094\u0083\u0002.\u0089\u0094\u0002(257 + (num6 & 31), 1 + (num6 >> 5 & 31), this.\u007F, array5, array6, array7, array8, this.\u0084, z);
				this.\u007F = null;
				if (num6 != 0)
				{
					goto Block_47;
				}
				this.\u0082 = new \u0092\u0083\u0002(array5[0], array6[0], this.\u0084, array7[0], this.\u0084, array8[0], z);
				this.\u001C = 6;
				IL_B34:
				this.\u0088 = num3;
				this.\u0087 = i;
				z.\u0083 = num2;
				z.\u0084 += (long)(num - z.\u0082);
				z.\u0082 = num;
				this.\u008C = num4;
				if ((r = this.\u0082.\u001D\u0094\u0002(this, z, r)) != 1)
				{
					goto Block_49;
				}
				r = 0;
				num = z.\u0082;
				num2 = z.\u0083;
				num3 = this.\u0088;
				i = this.\u0087;
				num4 = this.\u008C;
				num5 = ((num4 < this.\u008B) ? (this.\u008B - num4 - 1) : (this.\u008A - num4));
				if (this.\u0083 != 0)
				{
					goto IL_BEA;
				}
				this.\u001C = 0;
			}
			r = -2;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_8C:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_1BC:
			num3 >>= 3;
			i -= 3;
			this.\u001C = 9;
			z.\u008A = "invalid block type";
			r = -3;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_228:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			Block_8:
			this.\u001C = 9;
			z.\u008A = "invalid stored block lengths";
			r = -3;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			Block_11:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			Block_21:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_4FC:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_58A:
			this.\u001C = 9;
			z.\u008A = "too many length or distance symbols";
			r = -3;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_629:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			Block_33:
			this.\u007F = null;
			r = num6;
			if (r == -3)
			{
				this.\u001C = 9;
			}
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_7CB:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_8D9:
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_9A1:
			this.\u007F = null;
			this.\u001C = 9;
			z.\u008A = "invalid bit length repeat";
			r = -3;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			Block_47:
			if (num6 == -3)
			{
				this.\u001C = 9;
			}
			r = num6;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			Block_49:
			return this.\u007F\u0094\u0002(z, r);
			IL_BEA:
			this.\u001C = 7;
			IL_BF1:
			this.\u008C = num4;
			r = this.\u007F\u0094\u0002(z, r);
			num4 = this.\u008C;
			int num11 = (num4 < this.\u008B) ? (this.\u008B - num4 - 1) : (this.\u008A - num4);
			if (this.\u008B != this.\u008C)
			{
				this.\u0088 = num3;
				this.\u0087 = i;
				z.\u0083 = num2;
				z.\u0084 += (long)(num - z.\u0082);
				z.\u0082 = num;
				this.\u008C = num4;
				return this.\u007F\u0094\u0002(z, r);
			}
			this.\u001C = 8;
			IL_C86:
			r = 1;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
			IL_CCD:
			r = -3;
			this.\u0088 = num3;
			this.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			this.\u008C = num4;
			return this.\u007F\u0094\u0002(z, r);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0003D4A8 File Offset: 0x00039CA8
		internal void \u001E\u0094\u0002(\u0096\u0083\u0002 z)
		{
			this.\u0015\u0010\u0002(z, null);
			this.\u0089 = null;
			this.\u0084 = null;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0003D4C0 File Offset: 0x00039CC0
		internal void \u001F\u0094\u0002(byte[] d, int start, int n)
		{
			Array.Copy(d, start, this.\u0089, 0, n);
			this.\u008C = n;
			this.\u008B = n;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0003D4EC File Offset: 0x00039CEC
		internal int \u007F\u0094\u0002(\u0096\u0083\u0002 z, int r)
		{
			int num = z.\u0087;
			int num2 = this.\u008B;
			int num3 = ((num2 <= this.\u008C) ? this.\u008C : this.\u008A) - num2;
			if (num3 > z.\u0088)
			{
				num3 = z.\u0088;
			}
			if (num3 != 0 && r == -5)
			{
				r = 0;
			}
			z.\u0088 -= num3;
			z.\u0089 += (long)num3;
			if (this.\u0086 != null)
			{
				z.\u008B = (this.\u008D = z.\u007F.\u0092\u0093\u0002(this.\u008D, this.\u0089, num2, num3));
			}
			Array.Copy(this.\u0089, num2, z.\u0086, num, num3);
			num += num3;
			num2 += num3;
			if (num2 == this.\u008A)
			{
				num2 = 0;
				if (this.\u008C == this.\u008A)
				{
					this.\u008C = 0;
				}
				num3 = this.\u008C - num2;
				if (num3 > z.\u0088)
				{
					num3 = z.\u0088;
				}
				if (num3 != 0 && r == -5)
				{
					r = 0;
				}
				z.\u0088 -= num3;
				z.\u0089 += (long)num3;
				if (this.\u0086 != null)
				{
					z.\u008B = (this.\u008D = z.\u007F.\u0092\u0093\u0002(this.\u008D, this.\u0089, num2, num3));
				}
				Array.Copy(this.\u0089, num2, z.\u0086, num, num3);
				num += num3;
				num2 += num3;
			}
			z.\u0087 = num;
			this.\u008B = num2;
			return r;
		}

		// Token: 0x04000719 RID: 1817
		private const int \u0001 = 1440;

		// Token: 0x0400071A RID: 1818
		private const int \u0002 = 0;

		// Token: 0x0400071B RID: 1819
		private const int \u0003 = 1;

		// Token: 0x0400071C RID: 1820
		private const int \u0004 = 2;

		// Token: 0x0400071D RID: 1821
		private const int \u0005 = -1;

		// Token: 0x0400071E RID: 1822
		private const int \u0006 = -2;

		// Token: 0x0400071F RID: 1823
		private const int \u0007 = -3;

		// Token: 0x04000720 RID: 1824
		private const int \u0008 = -4;

		// Token: 0x04000721 RID: 1825
		private const int \u000E = -5;

		// Token: 0x04000722 RID: 1826
		private const int \u000F = -6;

		// Token: 0x04000723 RID: 1827
		private const int \u0010 = 0;

		// Token: 0x04000724 RID: 1828
		private const int \u0011 = 1;

		// Token: 0x04000725 RID: 1829
		private const int \u0012 = 2;

		// Token: 0x04000726 RID: 1830
		private const int \u0013 = 3;

		// Token: 0x04000727 RID: 1831
		private const int \u0014 = 4;

		// Token: 0x04000728 RID: 1832
		private const int \u0015 = 5;

		// Token: 0x04000729 RID: 1833
		private const int \u0016 = 6;

		// Token: 0x0400072A RID: 1834
		private const int \u0017 = 7;

		// Token: 0x0400072B RID: 1835
		private const int \u0018 = 8;

		// Token: 0x0400072C RID: 1836
		private const int \u0019 = 9;

		// Token: 0x0400072D RID: 1837
		private static int[] \u001A = new int[]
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

		// Token: 0x0400072E RID: 1838
		private static int[] \u001B = new int[]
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

		// Token: 0x0400072F RID: 1839
		private int \u001C;

		// Token: 0x04000730 RID: 1840
		private int \u001D;

		// Token: 0x04000731 RID: 1841
		private int \u001E;

		// Token: 0x04000732 RID: 1842
		private int \u001F;

		// Token: 0x04000733 RID: 1843
		private int[] \u007F;

		// Token: 0x04000734 RID: 1844
		private int[] \u0080 = new int[1];

		// Token: 0x04000735 RID: 1845
		private int[] \u0081 = new int[1];

		// Token: 0x04000736 RID: 1846
		private \u0092\u0083\u0002 \u0082;

		// Token: 0x04000737 RID: 1847
		private int \u0083;

		// Token: 0x04000738 RID: 1848
		private int[] \u0084;

		// Token: 0x04000739 RID: 1849
		private object \u0086;

		// Token: 0x0400073A RID: 1850
		internal int \u0087;

		// Token: 0x0400073B RID: 1851
		internal int \u0088;

		// Token: 0x0400073C RID: 1852
		internal byte[] \u0089;

		// Token: 0x0400073D RID: 1853
		internal int \u008A;

		// Token: 0x0400073E RID: 1854
		internal int \u008B;

		// Token: 0x0400073F RID: 1855
		internal int \u008C;

		// Token: 0x04000740 RID: 1856
		internal long \u008D;
	}
}
