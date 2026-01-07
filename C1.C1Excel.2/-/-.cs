using System;

namespace \u008C\u0083\u0002
{
	// Token: 0x020000C1 RID: 193
	internal class \u0092\u0083\u0002
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x0003D698 File Offset: 0x00039E98
		internal \u0092\u0083\u0002(int bl, int bd, int[] tl, int tl_index, int[] td, int td_index, \u0096\u0083\u0002 z)
		{
			this.\u001A = 0;
			this.\u0081 = (byte)bl;
			this.\u0082 = (byte)bd;
			this.\u0083 = tl;
			this.\u0084 = tl_index;
			this.\u0086 = td;
			this.\u0087 = td_index;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0003D6D8 File Offset: 0x00039ED8
		internal \u0092\u0083\u0002(int bl, int bd, int[] tl, int[] td, \u0096\u0083\u0002 z)
		{
			this.\u001A = 0;
			this.\u0081 = (byte)bl;
			this.\u0082 = (byte)bd;
			this.\u0083 = tl;
			this.\u0084 = 0;
			this.\u0086 = td;
			this.\u0087 = 0;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0003D714 File Offset: 0x00039F14
		internal int \u001D\u0094\u0002(\u0091\u0083\u0002 s, \u0096\u0083\u0002 z, int r)
		{
			int num = z.\u0082;
			int num2 = z.\u0083;
			int num3 = s.\u0088;
			int i = s.\u0087;
			int num4 = s.\u008C;
			int num5 = (num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4);
			for (;;)
			{
				int num6;
				switch (this.\u001A)
				{
				case 0:
					if (num5 >= 258 && num2 >= 10)
					{
						s.\u0088 = num3;
						s.\u0087 = i;
						z.\u0083 = num2;
						z.\u0084 += (long)(num - z.\u0082);
						z.\u0082 = num;
						s.\u008C = num4;
						r = \u0092\u0083\u0002.\u0080\u0094\u0002((int)this.\u0081, (int)this.\u0082, this.\u0083, this.\u0084, this.\u0086, this.\u0087, s, z);
						num = z.\u0082;
						num2 = z.\u0083;
						num3 = s.\u0088;
						i = s.\u0087;
						num4 = s.\u008C;
						num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
						if (r != 0)
						{
							this.\u001A = ((r == 1) ? 7 : 9);
							continue;
						}
					}
					this.\u001E = (int)this.\u0081;
					this.\u001C = this.\u0083;
					this.\u001D = this.\u0084;
					this.\u001A = 1;
					goto IL_198;
				case 1:
					goto IL_198;
				case 2:
					num6 = this.\u007F;
					while (i < num6)
					{
						if (num2 == 0)
						{
							goto IL_34D;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					this.\u001B += (num3 & \u0092\u0083\u0002.\u0019[num6]);
					num3 >>= num6;
					i -= num6;
					this.\u001E = (int)this.\u0082;
					this.\u001C = this.\u0086;
					this.\u001D = this.\u0087;
					this.\u001A = 3;
					goto IL_410;
				case 3:
					goto IL_410;
				case 4:
					num6 = this.\u007F;
					while (i < num6)
					{
						if (num2 == 0)
						{
							goto IL_594;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						i += 8;
					}
					this.\u0080 += (num3 & \u0092\u0083\u0002.\u0019[num6]);
					num3 >>= num6;
					i -= num6;
					this.\u001A = 5;
					goto IL_633;
				case 5:
					goto IL_633;
				case 6:
					if (num5 == 0)
					{
						if (num4 == s.\u008A && s.\u008B != 0)
						{
							num4 = 0;
							num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
						}
						if (num5 == 0)
						{
							s.\u008C = num4;
							r = s.\u007F\u0094\u0002(z, r);
							num4 = s.\u008C;
							num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
							if (num4 == s.\u008A && s.\u008B != 0)
							{
								num4 = 0;
								num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
							}
							if (num5 == 0)
							{
								goto Block_44;
							}
						}
					}
					r = 0;
					s.\u0089[num4++] = (byte)this.\u001F;
					num5--;
					this.\u001A = 0;
					continue;
				case 7:
					goto IL_8E3;
				case 8:
					goto IL_992;
				case 9:
					goto IL_9DC;
				}
				break;
				IL_198:
				num6 = this.\u001E;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_1AA;
					}
					r = 0;
					num2--;
					num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
					i += 8;
				}
				int num7 = (this.\u001D + (num3 & \u0092\u0083\u0002.\u0019[num6])) * 3;
				num3 >>= this.\u001C[num7 + 1];
				i -= this.\u001C[num7 + 1];
				int num8 = this.\u001C[num7];
				if (num8 == 0)
				{
					this.\u001F = this.\u001C[num7 + 2];
					this.\u001A = 6;
					continue;
				}
				if ((num8 & 16) != 0)
				{
					this.\u007F = (num8 & 15);
					this.\u001B = this.\u001C[num7 + 2];
					this.\u001A = 2;
					continue;
				}
				if ((num8 & 64) == 0)
				{
					this.\u001E = num8;
					this.\u001D = num7 / 3 + this.\u001C[num7 + 2];
					continue;
				}
				if ((num8 & 32) != 0)
				{
					this.\u001A = 7;
					continue;
				}
				goto IL_2DD;
				IL_410:
				num6 = this.\u001E;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_422;
					}
					r = 0;
					num2--;
					num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
					i += 8;
				}
				num7 = (this.\u001D + (num3 & \u0092\u0083\u0002.\u0019[num6])) * 3;
				num3 >>= this.\u001C[num7 + 1];
				i -= this.\u001C[num7 + 1];
				num8 = this.\u001C[num7];
				if ((num8 & 16) != 0)
				{
					this.\u007F = (num8 & 15);
					this.\u0080 = this.\u001C[num7 + 2];
					this.\u001A = 4;
					continue;
				}
				if ((num8 & 64) == 0)
				{
					this.\u001E = num8;
					this.\u001D = num7 / 3 + this.\u001C[num7 + 2];
					continue;
				}
				goto IL_524;
				IL_633:
				int num9 = (num4 < this.\u0080) ? (s.\u008A - (this.\u0080 - num4)) : (num4 - this.\u0080);
				while (this.\u001B != 0)
				{
					if (num5 == 0)
					{
						if (num4 == s.\u008A && s.\u008B != 0)
						{
							num4 = 0;
							num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
						}
						if (num5 == 0)
						{
							s.\u008C = num4;
							r = s.\u007F\u0094\u0002(z, r);
							num4 = s.\u008C;
							num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
							if (num4 == s.\u008A && s.\u008B != 0)
							{
								num4 = 0;
								num5 = ((num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4));
							}
							if (num5 == 0)
							{
								goto Block_32;
							}
						}
					}
					s.\u0089[num4++] = s.\u0089[num9++];
					num5--;
					if (num9 == s.\u008A)
					{
						num9 = 0;
					}
					this.\u001B--;
				}
				this.\u001A = 0;
			}
			r = -2;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_1AA:
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_2DD:
			this.\u001A = 9;
			z.\u008A = "invalid literal/length code";
			r = -3;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_34D:
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_422:
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_524:
			this.\u001A = 9;
			z.\u008A = "invalid distance code";
			r = -3;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_594:
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			Block_32:
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			Block_44:
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_8E3:
			if (i > 7)
			{
				i -= 8;
				num2++;
				num--;
			}
			s.\u008C = num4;
			r = s.\u007F\u0094\u0002(z, r);
			num4 = s.\u008C;
			int num10 = (num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4);
			if (s.\u008B != s.\u008C)
			{
				s.\u0088 = num3;
				s.\u0087 = i;
				z.\u0083 = num2;
				z.\u0084 += (long)(num - z.\u0082);
				z.\u0082 = num;
				s.\u008C = num4;
				return s.\u007F\u0094\u0002(z, r);
			}
			this.\u001A = 8;
			IL_992:
			r = 1;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
			IL_9DC:
			r = -3;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return s.\u007F\u0094\u0002(z, r);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0003E194 File Offset: 0x0003A994
		private static int \u0080\u0094\u0002(int bl, int bd, int[] tl, int tl_index, int[] td, int td_index, \u0091\u0083\u0002 s, \u0096\u0083\u0002 z)
		{
			int num = z.\u0082;
			int num2 = z.\u0083;
			int num3 = s.\u0088;
			int i = s.\u0087;
			int num4 = s.\u008C;
			int num5 = (num4 < s.\u008B) ? (s.\u008B - num4 - 1) : (s.\u008A - num4);
			int num6 = \u0092\u0083\u0002.\u0019[bl];
			int num7 = \u0092\u0083\u0002.\u0019[bd];
			int num9;
			int num10;
			for (;;)
			{
				if (i >= 20)
				{
					int num8 = num3 & num6;
					if ((num9 = tl[(tl_index + num8) * 3]) == 0)
					{
						num3 >>= tl[(tl_index + num8) * 3 + 1];
						i -= tl[(tl_index + num8) * 3 + 1];
						s.\u0089[num4++] = (byte)tl[(tl_index + num8) * 3 + 2];
						num5--;
					}
					else
					{
						for (;;)
						{
							num3 >>= tl[(tl_index + num8) * 3 + 1];
							i -= tl[(tl_index + num8) * 3 + 1];
							if ((num9 & 16) != 0)
							{
								break;
							}
							if ((num9 & 64) != 0)
							{
								goto IL_4BD;
							}
							num8 += tl[(tl_index + num8) * 3 + 2];
							num8 += (num3 & \u0092\u0083\u0002.\u0019[num9]);
							if ((num9 = tl[(tl_index + num8) * 3]) == 0)
							{
								goto Block_19;
							}
						}
						num9 &= 15;
						num10 = tl[(tl_index + num8) * 3 + 2] + (num3 & \u0092\u0083\u0002.\u0019[num9]);
						num3 >>= num9;
						for (i -= num9; i < 15; i += 8)
						{
							num2--;
							num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
						}
						num8 = (num3 & num7);
						num9 = td[(td_index + num8) * 3];
						for (;;)
						{
							num3 >>= td[(td_index + num8) * 3 + 1];
							i -= td[(td_index + num8) * 3 + 1];
							if ((num9 & 16) != 0)
							{
								break;
							}
							if ((num9 & 64) != 0)
							{
								goto IL_3C3;
							}
							num8 += td[(td_index + num8) * 3 + 2];
							num8 += (num3 & \u0092\u0083\u0002.\u0019[num9]);
							num9 = td[(td_index + num8) * 3];
						}
						num9 &= 15;
						while (i < num9)
						{
							num2--;
							num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
							i += 8;
						}
						int num11 = td[(td_index + num8) * 3 + 2] + (num3 & \u0092\u0083\u0002.\u0019[num9]);
						num3 >>= num9;
						i -= num9;
						num5 -= num10;
						int num12;
						if (num4 >= num11)
						{
							num12 = num4 - num11;
							if (num4 - num12 > 0 && 2 > num4 - num12)
							{
								s.\u0089[num4++] = s.\u0089[num12++];
								num10--;
								s.\u0089[num4++] = s.\u0089[num12++];
								num10--;
							}
							else
							{
								Array.Copy(s.\u0089, num12, s.\u0089, num4, 2);
								num4 += 2;
								num12 += 2;
								num10 -= 2;
							}
						}
						else
						{
							num9 = num11 - num4;
							num12 = s.\u008A - num9;
							if (num10 > num9)
							{
								num10 -= num9;
								if (num4 - num12 > 0 && num9 > num4 - num12)
								{
									do
									{
										s.\u0089[num4++] = s.\u0089[num12++];
									}
									while (--num9 != 0);
								}
								else
								{
									Array.Copy(s.\u0089, num12, s.\u0089, num4, num9);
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
								s.\u0089[num4++] = s.\u0089[num12++];
							}
							while (--num10 != 0);
							goto IL_5CA;
						}
						Array.Copy(s.\u0089, num12, s.\u0089, num4, num10);
						num4 += num10;
						num12 += num10;
						goto IL_5CA;
						Block_19:
						num3 >>= tl[(tl_index + num8) * 3 + 1];
						i -= tl[(tl_index + num8) * 3 + 1];
						s.\u0089[num4++] = (byte)tl[(tl_index + num8) * 3 + 2];
						num5--;
					}
					IL_5CA:
					if (num5 < 258 || num2 < 10)
					{
						goto IL_5DC;
					}
				}
				else
				{
					num2--;
					num3 |= (int)(z.\u0081[num++] & byte.MaxValue) << i;
					i += 8;
				}
			}
			IL_3C3:
			z.\u008A = "invalid distance code";
			num10 = z.\u0083 - num2;
			num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
			num2 += num10;
			num -= num10;
			i -= num10 << 3;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return -3;
			IL_4BD:
			if ((num9 & 32) != 0)
			{
				num10 = z.\u0083 - num2;
				num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
				num2 += num10;
				num -= num10;
				i -= num10 << 3;
				s.\u0088 = num3;
				s.\u0087 = i;
				z.\u0083 = num2;
				z.\u0084 += (long)(num - z.\u0082);
				z.\u0082 = num;
				s.\u008C = num4;
				return 1;
			}
			z.\u008A = "invalid literal/length code";
			num10 = z.\u0083 - num2;
			num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
			num2 += num10;
			num -= num10;
			i -= num10 << 3;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return -3;
			IL_5DC:
			num10 = z.\u0083 - num2;
			num10 = ((i >> 3 < num10) ? (i >> 3) : num10);
			num2 += num10;
			num -= num10;
			i -= num10 << 3;
			s.\u0088 = num3;
			s.\u0087 = i;
			z.\u0083 = num2;
			z.\u0084 += (long)(num - z.\u0082);
			z.\u0082 = num;
			s.\u008C = num4;
			return 0;
		}

		// Token: 0x04000741 RID: 1857
		private const int \u0001 = 0;

		// Token: 0x04000742 RID: 1858
		private const int \u0002 = 1;

		// Token: 0x04000743 RID: 1859
		private const int \u0003 = 2;

		// Token: 0x04000744 RID: 1860
		private const int \u0004 = -1;

		// Token: 0x04000745 RID: 1861
		private const int \u0005 = -2;

		// Token: 0x04000746 RID: 1862
		private const int \u0006 = -3;

		// Token: 0x04000747 RID: 1863
		private const int \u0007 = -4;

		// Token: 0x04000748 RID: 1864
		private const int \u0008 = -5;

		// Token: 0x04000749 RID: 1865
		private const int \u000E = -6;

		// Token: 0x0400074A RID: 1866
		private const int \u000F = 0;

		// Token: 0x0400074B RID: 1867
		private const int \u0010 = 1;

		// Token: 0x0400074C RID: 1868
		private const int \u0011 = 2;

		// Token: 0x0400074D RID: 1869
		private const int \u0012 = 3;

		// Token: 0x0400074E RID: 1870
		private const int \u0013 = 4;

		// Token: 0x0400074F RID: 1871
		private const int \u0014 = 5;

		// Token: 0x04000750 RID: 1872
		private const int \u0015 = 6;

		// Token: 0x04000751 RID: 1873
		private const int \u0016 = 7;

		// Token: 0x04000752 RID: 1874
		private const int \u0017 = 8;

		// Token: 0x04000753 RID: 1875
		private const int \u0018 = 9;

		// Token: 0x04000754 RID: 1876
		private static int[] \u0019 = new int[]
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

		// Token: 0x04000755 RID: 1877
		private int \u001A;

		// Token: 0x04000756 RID: 1878
		private int \u001B;

		// Token: 0x04000757 RID: 1879
		private int[] \u001C;

		// Token: 0x04000758 RID: 1880
		private int \u001D;

		// Token: 0x04000759 RID: 1881
		private int \u001E;

		// Token: 0x0400075A RID: 1882
		private int \u001F;

		// Token: 0x0400075B RID: 1883
		private int \u007F;

		// Token: 0x0400075C RID: 1884
		private int \u0080;

		// Token: 0x0400075D RID: 1885
		private byte \u0081;

		// Token: 0x0400075E RID: 1886
		private byte \u0082;

		// Token: 0x0400075F RID: 1887
		private int[] \u0083;

		// Token: 0x04000760 RID: 1888
		private int \u0084;

		// Token: 0x04000761 RID: 1889
		private int[] \u0086;

		// Token: 0x04000762 RID: 1890
		private int \u0087;
	}
}
