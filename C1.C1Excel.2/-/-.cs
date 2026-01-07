using System;

namespace \u008C\u0083\u0002
{
	// Token: 0x020000C2 RID: 194
	internal class \u0093\u0083\u0002
	{
		// Token: 0x060007F2 RID: 2034 RVA: 0x0003E818 File Offset: 0x0003B018
		private static int \u0081\u0094\u0002(\u0096\u0083\u0002 z)
		{
			if (z == null || z.\u001E == null)
			{
				return -2;
			}
			z.\u0084 = (z.\u0089 = 0L);
			z.\u008A = null;
			z.\u001E.\u0084 = ((z.\u001E.\u008A != 0) ? 7 : 0);
			z.\u001E.\u008C.\u0015\u0010\u0002(z, null);
			return 0;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0003E87C File Offset: 0x0003B07C
		internal int \u0082\u0094\u0002(\u0096\u0083\u0002 z)
		{
			if (this.\u008C != null)
			{
				this.\u008C.\u001E\u0094\u0002(z);
			}
			this.\u008C = null;
			return 0;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0003E89C File Offset: 0x0003B09C
		internal int \u0083\u0094\u0002(\u0096\u0083\u0002 z, int w)
		{
			z.\u008A = null;
			this.\u008C = null;
			this.\u008A = 0;
			if (w < 0)
			{
				w = -w;
				this.\u008A = 1;
			}
			if (w < 8 || w > 15)
			{
				this.\u0082\u0094\u0002(z);
				return -2;
			}
			this.\u008B = w;
			z.\u001E.\u008C = new \u0091\u0083\u0002(z, (z.\u001E.\u008A != 0) ? null : this, 1 << w);
			\u008C\u0083\u0002.\u0093\u0083\u0002.\u0081\u0094\u0002(z);
			return 0;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0003E918 File Offset: 0x0003B118
		internal static int \u0093\u0083\u0002(\u0096\u0083\u0002 z, int f)
		{
			if (z == null || z.\u001E == null || z.\u0081 == null)
			{
				return -2;
			}
			f = ((f == 4) ? -5 : 0);
			int num = -5;
			for (;;)
			{
				switch (z.\u001E.\u0084)
				{
				case 0:
					if (z.\u0083 == 0)
					{
						return num;
					}
					num = f;
					z.\u0083--;
					z.\u0084 += 1L;
					z.\u001E.\u0086 = (int)z.\u0081[z.\u0082++];
					if ((z.\u001E.\u0086 & 15) != 8)
					{
						z.\u001E.\u0084 = 13;
						z.\u008A = "unknown compression method";
						z.\u001E.\u0089 = 5;
						continue;
					}
					if ((z.\u001E.\u0086 >> 4) + 8 > z.\u001E.\u008B)
					{
						z.\u001E.\u0084 = 13;
						z.\u008A = "invalid window size";
						z.\u001E.\u0089 = 5;
						continue;
					}
					z.\u001E.\u0084 = 1;
					goto IL_14A;
				case 1:
					goto IL_14A;
				case 2:
					goto IL_1F4;
				case 3:
					goto IL_258;
				case 4:
					goto IL_2C3;
				case 5:
					goto IL_32D;
				case 6:
					goto IL_3A8;
				case 7:
					num = z.\u001E.\u008C.\u001D\u0094\u0002(z, num);
					if (num == -3)
					{
						z.\u001E.\u0084 = 13;
						z.\u001E.\u0089 = 0;
						continue;
					}
					if (num == 0)
					{
						num = f;
					}
					if (num != 1)
					{
						return num;
					}
					num = f;
					z.\u001E.\u008C.\u0015\u0010\u0002(z, z.\u001E.\u0087);
					if (z.\u001E.\u008A != 0)
					{
						z.\u001E.\u0084 = 12;
						continue;
					}
					z.\u001E.\u0084 = 8;
					goto IL_459;
				case 8:
					goto IL_459;
				case 9:
					goto IL_4BE;
				case 10:
					goto IL_52A;
				case 11:
					goto IL_595;
				case 12:
					return 1;
				case 13:
					return -3;
				}
				break;
				IL_14A:
				if (z.\u0083 == 0)
				{
					return num;
				}
				num = f;
				z.\u0083--;
				z.\u0084 += 1L;
				int num2 = (int)(z.\u0081[z.\u0082++] & byte.MaxValue);
				if (((z.\u001E.\u0086 << 8) + num2) % 31 != 0)
				{
					z.\u001E.\u0084 = 13;
					z.\u008A = "incorrect header check";
					z.\u001E.\u0089 = 5;
					continue;
				}
				if ((num2 & 32) == 0)
				{
					z.\u001E.\u0084 = 7;
					continue;
				}
				goto IL_1E8;
				IL_595:
				if (z.\u0083 == 0)
				{
					return num;
				}
				num = f;
				z.\u0083--;
				z.\u0084 += 1L;
				z.\u001E.\u0088 += (long)(z.\u0081[z.\u0082++] & byte.MaxValue);
				if ((int)z.\u001E.\u0087[0] != (int)z.\u001E.\u0088)
				{
					z.\u001E.\u0084 = 13;
					z.\u008A = "incorrect data check";
					z.\u001E.\u0089 = 5;
					continue;
				}
				goto IL_636;
				IL_52A:
				if (z.\u0083 == 0)
				{
					return num;
				}
				num = f;
				z.\u0083--;
				z.\u0084 += 1L;
				z.\u001E.\u0088 += (long)((long)(z.\u0081[z.\u0082++] & byte.MaxValue) << 8);
				z.\u001E.\u0084 = 11;
				goto IL_595;
				IL_4BE:
				if (z.\u0083 == 0)
				{
					return num;
				}
				num = f;
				z.\u0083--;
				z.\u0084 += 1L;
				z.\u001E.\u0088 += (long)((long)(z.\u0081[z.\u0082++] & byte.MaxValue) << 16);
				z.\u001E.\u0084 = 10;
				goto IL_52A;
				IL_459:
				if (z.\u0083 == 0)
				{
					return num;
				}
				num = f;
				z.\u0083--;
				z.\u0084 += 1L;
				z.\u001E.\u0088 = (long)((long)(z.\u0081[z.\u0082++] & byte.MaxValue) << 24);
				z.\u001E.\u0084 = 9;
				goto IL_4BE;
			}
			return -2;
			IL_1E8:
			z.\u001E.\u0084 = 2;
			IL_1F4:
			if (z.\u0083 == 0)
			{
				return num;
			}
			num = f;
			z.\u0083--;
			z.\u0084 += 1L;
			z.\u001E.\u0088 = (long)((long)(z.\u0081[z.\u0082++] & byte.MaxValue) << 24);
			z.\u001E.\u0084 = 3;
			IL_258:
			if (z.\u0083 == 0)
			{
				return num;
			}
			num = f;
			z.\u0083--;
			z.\u0084 += 1L;
			z.\u001E.\u0088 += (long)((long)(z.\u0081[z.\u0082++] & byte.MaxValue) << 16);
			z.\u001E.\u0084 = 4;
			IL_2C3:
			if (z.\u0083 == 0)
			{
				return num;
			}
			num = f;
			z.\u0083--;
			z.\u0084 += 1L;
			z.\u001E.\u0088 += (long)((long)(z.\u0081[z.\u0082++] & byte.MaxValue) << 8);
			z.\u001E.\u0084 = 5;
			IL_32D:
			if (z.\u0083 == 0)
			{
				return num;
			}
			z.\u0083--;
			z.\u0084 += 1L;
			z.\u001E.\u0088 += (long)(z.\u0081[z.\u0082++] & byte.MaxValue);
			z.\u008B = z.\u001E.\u0088;
			z.\u001E.\u0084 = 6;
			return 2;
			IL_3A8:
			z.\u001E.\u0084 = 13;
			z.\u008A = "need dictionary";
			z.\u001E.\u0089 = 0;
			return -2;
			IL_636:
			z.\u001E.\u0084 = 12;
			return 1;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0003EF70 File Offset: 0x0003B770
		internal static int \u0084\u0094\u0002(\u0096\u0083\u0002 z, byte[] dictionary, int dictLength)
		{
			int start = 0;
			int num = dictLength;
			if (z == null || z.\u001E == null || z.\u001E.\u0084 != 6)
			{
				return -2;
			}
			if (z.\u007F.\u0092\u0093\u0002(1L, dictionary, 0, dictLength) != z.\u008B)
			{
				return -3;
			}
			z.\u008B = z.\u007F.\u0092\u0093\u0002(0L, null, 0, 0);
			if (num >= 1 << z.\u001E.\u008B)
			{
				num = (1 << z.\u001E.\u008B) - 1;
				start = dictLength - num;
			}
			z.\u001E.\u008C.\u001F\u0094\u0002(dictionary, start, num);
			z.\u001E.\u0084 = 7;
			return 0;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0003F018 File Offset: 0x0003B818
		internal int \u0086\u0094\u0002(\u0096\u0083\u0002 z)
		{
			if (z == null || z.\u001E == null)
			{
				return -2;
			}
			if (z.\u001E.\u0084 != 13)
			{
				z.\u001E.\u0084 = 13;
				z.\u001E.\u0089 = 0;
			}
			int num;
			if ((num = z.\u0083) == 0)
			{
				return -5;
			}
			int num2 = z.\u0082;
			int num3 = z.\u001E.\u0089;
			while (num != 0 && num3 < 4)
			{
				if (z.\u0081[num2] == \u008C\u0083\u0002.\u0093\u0083\u0002.\u008D[num3])
				{
					num3++;
				}
				else if (z.\u0081[num2] != 0)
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
			z.\u0084 += (long)(num2 - z.\u0082);
			z.\u0082 = num2;
			z.\u0083 = num;
			z.\u001E.\u0089 = num3;
			if (num3 != 4)
			{
				return -3;
			}
			long u = z.\u0084;
			long u2 = z.\u0089;
			\u008C\u0083\u0002.\u0093\u0083\u0002.\u0081\u0094\u0002(z);
			z.\u0084 = u;
			z.\u0089 = u2;
			z.\u001E.\u0084 = 7;
			return 0;
		}

		// Token: 0x04000763 RID: 1891
		private const int \u0001 = 15;

		// Token: 0x04000764 RID: 1892
		private const int \u0002 = 32;

		// Token: 0x04000765 RID: 1893
		private const int \u0003 = 0;

		// Token: 0x04000766 RID: 1894
		private const int \u0004 = 1;

		// Token: 0x04000767 RID: 1895
		private const int \u0005 = 2;

		// Token: 0x04000768 RID: 1896
		private const int \u0006 = 3;

		// Token: 0x04000769 RID: 1897
		private const int \u0007 = 4;

		// Token: 0x0400076A RID: 1898
		private const int \u0008 = 8;

		// Token: 0x0400076B RID: 1899
		private const int \u000E = 0;

		// Token: 0x0400076C RID: 1900
		private const int \u000F = 1;

		// Token: 0x0400076D RID: 1901
		private const int \u0010 = 2;

		// Token: 0x0400076E RID: 1902
		private const int \u0011 = -1;

		// Token: 0x0400076F RID: 1903
		private const int \u0012 = -2;

		// Token: 0x04000770 RID: 1904
		private const int \u0013 = -3;

		// Token: 0x04000771 RID: 1905
		private const int \u0014 = -4;

		// Token: 0x04000772 RID: 1906
		private const int \u0015 = -5;

		// Token: 0x04000773 RID: 1907
		private const int \u0016 = -6;

		// Token: 0x04000774 RID: 1908
		private const int \u0017 = 0;

		// Token: 0x04000775 RID: 1909
		private const int \u0018 = 1;

		// Token: 0x04000776 RID: 1910
		private const int \u0019 = 2;

		// Token: 0x04000777 RID: 1911
		private const int \u001A = 3;

		// Token: 0x04000778 RID: 1912
		private const int \u001B = 4;

		// Token: 0x04000779 RID: 1913
		private const int \u001C = 5;

		// Token: 0x0400077A RID: 1914
		private const int \u001D = 6;

		// Token: 0x0400077B RID: 1915
		private const int \u001E = 7;

		// Token: 0x0400077C RID: 1916
		private const int \u001F = 8;

		// Token: 0x0400077D RID: 1917
		private const int \u007F = 9;

		// Token: 0x0400077E RID: 1918
		private const int \u0080 = 10;

		// Token: 0x0400077F RID: 1919
		private const int \u0081 = 11;

		// Token: 0x04000780 RID: 1920
		private const int \u0082 = 12;

		// Token: 0x04000781 RID: 1921
		private const int \u0083 = 13;

		// Token: 0x04000782 RID: 1922
		private int \u0084;

		// Token: 0x04000783 RID: 1923
		private int \u0086;

		// Token: 0x04000784 RID: 1924
		private long[] \u0087 = new long[1];

		// Token: 0x04000785 RID: 1925
		private long \u0088;

		// Token: 0x04000786 RID: 1926
		private int \u0089;

		// Token: 0x04000787 RID: 1927
		private int \u008A;

		// Token: 0x04000788 RID: 1928
		private int \u008B;

		// Token: 0x04000789 RID: 1929
		private \u0091\u0083\u0002 \u008C;

		// Token: 0x0400078A RID: 1930
		private static byte[] \u008D = new byte[]
		{
			0,
			0,
			byte.MaxValue,
			byte.MaxValue
		};
	}
}
