using System;

namespace \u008C\u0083\u0002
{
	// Token: 0x020000C6 RID: 198
	internal class \u0096\u0083\u0002
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x0003FE04 File Offset: 0x0003C604
		public \u0096\u0083\u0002()
		{
			this.\u007F = new \u008D\u0083\u0002();
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0003FE18 File Offset: 0x0003C618
		public \u0096\u0083\u0002(bool crc32)
		{
			this.\u0080 = crc32;
			if (crc32)
			{
				this.\u007F = new \u008E\u0083\u0002();
				return;
			}
			this.\u007F = new \u008D\u0083\u0002();
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0003FE44 File Offset: 0x0003C644
		public int \u0083\u0094\u0002()
		{
			this.\u001E = new \u0093\u0083\u0002();
			return this.\u001E.\u0083\u0094\u0002(this, 15);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0003FE60 File Offset: 0x0003C660
		public int \u0083\u0094\u0002(int bits)
		{
			this.\u001E = new \u0093\u0083\u0002();
			return this.\u001E.\u0083\u0094\u0002(this, bits);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0003FE7C File Offset: 0x0003C67C
		public int \u0093\u0083\u0002(int flush)
		{
			if (this.\u001E == null)
			{
				return -2;
			}
			return \u008C\u0083\u0002.\u0093\u0083\u0002.\u0093\u0083\u0002(this, flush);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0003FE90 File Offset: 0x0003C690
		public int \u0082\u0094\u0002()
		{
			if (this.\u001E == null)
			{
				return -2;
			}
			int result = this.\u001E.\u0082\u0094\u0002(this);
			this.\u001E = null;
			return result;
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0003FEC0 File Offset: 0x0003C6C0
		public int \u0086\u0094\u0002()
		{
			if (this.\u001E == null)
			{
				return -2;
			}
			return this.\u001E.\u0086\u0094\u0002(this);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0003FEDC File Offset: 0x0003C6DC
		public int \u0084\u0094\u0002(byte[] dictionary, int dictLength)
		{
			if (this.\u001E == null)
			{
				return -2;
			}
			return \u008C\u0083\u0002.\u0093\u0083\u0002.\u0084\u0094\u0002(this, dictionary, dictLength);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0003FEF4 File Offset: 0x0003C6F4
		public int \u0017\u0094\u0002(int level)
		{
			this.\u001D = new \u008F\u0083\u0002();
			return this.\u001D.\u0017\u0094\u0002(this, level, 15);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0003FF10 File Offset: 0x0003C710
		public int \u0017\u0094\u0002(int level, int bits)
		{
			this.\u001D = new \u008F\u0083\u0002();
			return this.\u001D.\u0017\u0094\u0002(this, level, bits);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0003FF2C File Offset: 0x0003C72C
		public int \u008F\u0083\u0002(int flush)
		{
			if (this.\u001D == null)
			{
				return -2;
			}
			return this.\u001D.\u008F\u0083\u0002(this, flush);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0003FF48 File Offset: 0x0003C748
		public int \u001A\u0094\u0002()
		{
			if (this.\u001D == null)
			{
				return -2;
			}
			int result = this.\u001D.\u001A\u0094\u0002();
			this.\u001D = null;
			return result;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0003FF74 File Offset: 0x0003C774
		public int \u001B\u0094\u0002(int level, int strategy)
		{
			if (this.\u001D == null)
			{
				return -2;
			}
			return this.\u001D.\u001B\u0094\u0002(this, level, strategy);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0003FF90 File Offset: 0x0003C790
		public int \u001C\u0094\u0002(byte[] dictionary, int dictLength)
		{
			if (this.\u001D == null)
			{
				return -2;
			}
			return this.\u001D.\u001C\u0094\u0002(this, dictionary, dictLength);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0003FFAC File Offset: 0x0003C7AC
		internal void \u0090\u0094\u0002()
		{
			int num = this.\u001D.\u0002\u0002;
			if (num > this.\u0088)
			{
				num = this.\u0088;
			}
			if (num == 0)
			{
				return;
			}
			Array.Copy(this.\u001D.\u009F, this.\u001D.\u0001\u0002, this.\u0086, this.\u0087, num);
			this.\u0087 += num;
			this.\u001D.\u0001\u0002 += num;
			this.\u0089 += (long)num;
			this.\u0088 -= num;
			this.\u001D.\u0002\u0002 -= num;
			if (this.\u001D.\u0002\u0002 == 0)
			{
				this.\u001D.\u0001\u0002 = 0;
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0004006C File Offset: 0x0003C86C
		internal int \u0091\u0094\u0002(byte[] buf, int start, int size)
		{
			int num = this.\u0083;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.\u0083 -= num;
			if (this.\u001D.\u0003\u0002 == 0 || this.\u0080)
			{
				this.\u008B = this.\u007F.\u0092\u0093\u0002(this.\u008B, this.\u0081, this.\u0082, num);
			}
			Array.Copy(this.\u0081, this.\u0082, buf, start, num);
			this.\u0082 += num;
			this.\u0084 += (long)num;
			return num;
		}

		// Token: 0x040007C6 RID: 1990
		internal const int \u0001 = 15;

		// Token: 0x040007C7 RID: 1991
		internal const int \u0002 = 15;

		// Token: 0x040007C8 RID: 1992
		internal const int \u0003 = 0;

		// Token: 0x040007C9 RID: 1993
		internal const int \u0004 = 1;

		// Token: 0x040007CA RID: 1994
		internal const int \u0005 = 9;

		// Token: 0x040007CB RID: 1995
		internal const int \u0006 = 6;

		// Token: 0x040007CC RID: 1996
		internal const int \u0007 = 1;

		// Token: 0x040007CD RID: 1997
		internal const int \u0008 = 2;

		// Token: 0x040007CE RID: 1998
		internal const int \u000E = 0;

		// Token: 0x040007CF RID: 1999
		internal const int \u000F = 0;

		// Token: 0x040007D0 RID: 2000
		internal const int \u0010 = 1;

		// Token: 0x040007D1 RID: 2001
		internal const int \u0011 = 2;

		// Token: 0x040007D2 RID: 2002
		internal const int \u0012 = 3;

		// Token: 0x040007D3 RID: 2003
		internal const int \u0013 = 4;

		// Token: 0x040007D4 RID: 2004
		public const int \u0014 = 0;

		// Token: 0x040007D5 RID: 2005
		public const int \u0015 = 1;

		// Token: 0x040007D6 RID: 2006
		public const int \u0016 = 2;

		// Token: 0x040007D7 RID: 2007
		public const int \u0017 = -1;

		// Token: 0x040007D8 RID: 2008
		public const int \u0018 = -2;

		// Token: 0x040007D9 RID: 2009
		public const int \u0019 = -3;

		// Token: 0x040007DA RID: 2010
		public const int \u001A = -4;

		// Token: 0x040007DB RID: 2011
		public const int \u001B = -5;

		// Token: 0x040007DC RID: 2012
		public const int \u001C = -6;

		// Token: 0x040007DD RID: 2013
		internal \u008F\u0083\u0002 \u001D;

		// Token: 0x040007DE RID: 2014
		internal \u0093\u0083\u0002 \u001E;

		// Token: 0x040007DF RID: 2015
		internal int \u001F;

		// Token: 0x040007E0 RID: 2016
		internal \u008B\u0083\u0002 \u007F;

		// Token: 0x040007E1 RID: 2017
		internal bool \u0080;

		// Token: 0x040007E2 RID: 2018
		public byte[] \u0081;

		// Token: 0x040007E3 RID: 2019
		public int \u0082;

		// Token: 0x040007E4 RID: 2020
		public int \u0083;

		// Token: 0x040007E5 RID: 2021
		public long \u0084;

		// Token: 0x040007E6 RID: 2022
		public byte[] \u0086;

		// Token: 0x040007E7 RID: 2023
		public int \u0087;

		// Token: 0x040007E8 RID: 2024
		public int \u0088;

		// Token: 0x040007E9 RID: 2025
		public long \u0089;

		// Token: 0x040007EA RID: 2026
		public string \u008A;

		// Token: 0x040007EB RID: 2027
		public long \u008B;
	}
}
