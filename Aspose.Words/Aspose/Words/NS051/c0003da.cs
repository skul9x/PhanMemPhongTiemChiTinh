using System;

namespace Aspose.Words.NS051
{
	// Token: 0x02000430 RID: 1072
	internal class c0003da : IComparable
	{
		// Token: 0x060026B3 RID: 9907 RVA: 0x000D8A68 File Offset: 0x000D6C68
		internal c0003da(c0003d4 ownerdocument)
		{
			this.f0014d8 = ownerdocument;
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x000D8A78 File Offset: 0x000D6C78
		internal c0003da m0000f3()
		{
			return new c0003da(this.f0014d8)
			{
				p0000a1 = this.p0000a1,
				p000158 = this.p000158
			};
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x000D8AAC File Offset: 0x000D6CAC
		public int CompareTo(object obj)
		{
			c0003da c0003da = obj as c0003da;
			if (c0003da == null)
			{
				throw new ArgumentException("obj");
			}
			return this.p0000a1.CompareTo(c0003da.p0000a1);
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000D8AE0 File Offset: 0x000D6CE0
		internal string p0002be
		{
			get
			{
				return c0003d4.m000b97(this.p0000a1);
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x000D8AF0 File Offset: 0x000D6CF0
		internal string p0002bf
		{
			get
			{
				return this.p000158;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x000D8AF8 File Offset: 0x000D6CF8
		// (set) Token: 0x060026B9 RID: 9913 RVA: 0x000D8B30 File Offset: 0x000D6D30
		internal string p0000a1
		{
			get
			{
				if (this.f0014e5 == null)
				{
					this.f0014e5 = this.f0014d8.f0014f2.Substring(this.f0014e2, this.f0014e3).ToLower();
				}
				return this.f0014e5;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f0014e5 = value.ToLower();
				if (this.f001524 != null)
				{
					this.f001524.f0014e8 = true;
					this.f001524.f0014e9 = true;
				}
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x000D8B6C File Offset: 0x000D6D6C
		// (set) Token: 0x060026BB RID: 9915 RVA: 0x000D8BA0 File Offset: 0x000D6DA0
		internal string p000158
		{
			get
			{
				if (this.f001525 == null)
				{
					this.f001525 = this.f0014d8.f0014f2.Substring(this.f001522, this.f001523);
				}
				return this.f001525;
			}
			set
			{
				this.f001525 = value;
				if (this.f001524 != null)
				{
					this.f001524.f0014e8 = true;
					this.f001524.f0014e9 = true;
				}
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x000D8BCC File Offset: 0x000D6DCC
		internal int p00022d
		{
			get
			{
				return this.f0014db;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x000D8BD4 File Offset: 0x000D6DD4
		internal int p0002a2
		{
			get
			{
				return this.f0014dc;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060026BE RID: 9918 RVA: 0x000D8BDC File Offset: 0x000D6DDC
		internal int p0002a3
		{
			get
			{
				return this.f0014dd;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x000D8BE4 File Offset: 0x000D6DE4
		internal c0003d3 p0002c0
		{
			get
			{
				return this.f001524;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x000D8BEC File Offset: 0x000D6DEC
		internal c0003d4 p0002ad
		{
			get
			{
				return this.f0014d8;
			}
		}

		// Token: 0x04002019 RID: 8217
		internal int f0014db;

		// Token: 0x0400201A RID: 8218
		internal int f0014dc;

		// Token: 0x0400201B RID: 8219
		internal int f0014dd;

		// Token: 0x0400201C RID: 8220
		internal int f0014e2;

		// Token: 0x0400201D RID: 8221
		internal int f0014e3;

		// Token: 0x0400201E RID: 8222
		internal int f001522;

		// Token: 0x0400201F RID: 8223
		internal int f001523;

		// Token: 0x04002020 RID: 8224
		internal c0003d4 f0014d8;

		// Token: 0x04002021 RID: 8225
		internal c0003d3 f001524;

		// Token: 0x04002022 RID: 8226
		internal string f0014e5;

		// Token: 0x04002023 RID: 8227
		internal string f001525;
	}
}
