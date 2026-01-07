using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS012
{
	// Token: 0x02000158 RID: 344
	internal class c0001e4
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x00035160 File Offset: 0x00033360
		internal c0001e4 m0000f3()
		{
			c0001e4 c0001e = (c0001e4)base.MemberwiseClone();
			c0001e.f000a6d = this.f000a6d.m0000f3();
			return c0001e;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003518C File Offset: 0x0003338C
		internal void m0006ae()
		{
			if (this.f000a6c != 0 && this.f000a6d.p00003f)
			{
				this.f000a6d.m000133(this.f000a6c);
			}
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000351B4 File Offset: 0x000333B4
		internal void m0006af(ProtectionType p0, string p1)
		{
			this.p000152 = p0;
			this.f000a6c = c0001e4.m0006b2(p1);
			this.f000a6d.f00019a = null;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x000351D8 File Offset: 0x000333D8
		internal void m0006b0(ProtectionType p0)
		{
			this.p000152 = p0;
			if (this.f000a67 != ProtectionType.NoProtection && this.f000a6c == 0 && this.f000a6d.p00003f)
			{
				this.f000a6c = 1454256641;
				this.f000a6d.f00019a = null;
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00035218 File Offset: 0x00033418
		internal void m0006b1()
		{
			this.p000152 = ProtectionType.NoProtection;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00035224 File Offset: 0x00033424
		internal static int m0006b2(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return 0;
			}
			if (p0.Length > 15)
			{
				p0 = p0.Substring(0, 15);
			}
			int length = p0.Length;
			byte[] array = new byte[length];
			for (int i = 0; i < length; i++)
			{
				ushort num = (ushort)p0[i];
				byte b = (byte)num;
				if (b == 0)
				{
					b = (byte)(num >> 16);
				}
				array[i] = b;
			}
			ushort num2 = c0001e4.f000a6e[length - 1];
			for (int j = 0; j < length; j++)
			{
				ushort[] array2 = c0001e4.f000a6f[15 - length + j];
				byte b2 = array[j];
				for (int k = 0; k < 7; k++)
				{
					if ((b2 & 1) != 0)
					{
						num2 ^= array2[k];
					}
					b2 = (byte)(b2 >> 1);
				}
			}
			ushort num3 = 0;
			for (int l = length - 1; l >= 0; l--)
			{
				num3 = c0001e4.m0006b3(num3, (int)array[l]);
			}
			num3 = (c0001e4.m0006b3(num3, length) ^ 52811);
			return (int)num2 << 16 | (int)num3;
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003531C File Offset: 0x0003351C
		private static ushort m0006b3(ushort p0, int p1)
		{
			return (ushort)(((p0 >> 14 & 1) | ((int)p0 << 1 & 32767)) ^ p1);
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00035334 File Offset: 0x00033534
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x0003533C File Offset: 0x0003353C
		internal ProtectionType p000150
		{
			get
			{
				return this.f000a67;
			}
			set
			{
				this.f000a67 = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00035348 File Offset: 0x00033548
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00035350 File Offset: 0x00033550
		internal bool p000151
		{
			get
			{
				return this.f000a68;
			}
			set
			{
				this.f000a68 = value;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0003535C File Offset: 0x0003355C
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x00035370 File Offset: 0x00033570
		internal ProtectionType p000152
		{
			get
			{
				if (!this.f000a68)
				{
					return ProtectionType.NoProtection;
				}
				return this.f000a67;
			}
			set
			{
				this.f000a67 = value;
				this.f000a68 = true;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00035380 File Offset: 0x00033580
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x00035388 File Offset: 0x00033588
		internal bool p000153
		{
			get
			{
				return this.f000a69;
			}
			set
			{
				this.f000a69 = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00035394 File Offset: 0x00033594
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x0003539C File Offset: 0x0003359C
		internal bool p000154
		{
			get
			{
				return this.f000a6a;
			}
			set
			{
				this.f000a6a = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x000353A8 File Offset: 0x000335A8
		// (set) Token: 0x06000CE4 RID: 3300 RVA: 0x000353B0 File Offset: 0x000335B0
		internal bool p000155
		{
			get
			{
				return this.f000a6b;
			}
			set
			{
				this.f000a6b = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x000353BC File Offset: 0x000335BC
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x000353C4 File Offset: 0x000335C4
		internal int p000156
		{
			get
			{
				return this.f000a6c;
			}
			set
			{
				this.f000a6c = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x000353D0 File Offset: 0x000335D0
		internal c00007d p000157
		{
			get
			{
				return this.f000a6d;
			}
		}

		// Token: 0x04000ADD RID: 2781
		private const int f000a66 = 15;

		// Token: 0x04000ADE RID: 2782
		private ProtectionType f000a67 = ProtectionType.NoProtection;

		// Token: 0x04000ADF RID: 2783
		private bool f000a68;

		// Token: 0x04000AE0 RID: 2784
		private bool f000a69;

		// Token: 0x04000AE1 RID: 2785
		private bool f000a6a;

		// Token: 0x04000AE2 RID: 2786
		private bool f000a6b;

		// Token: 0x04000AE3 RID: 2787
		private int f000a6c;

		// Token: 0x04000AE4 RID: 2788
		private c00007d f000a6d = new c00007d();

		// Token: 0x04000AE5 RID: 2789
		private static readonly ushort[] f000a6e = new ushort[]
		{
			57840,
			7439,
			52380,
			33984,
			4364,
			3600,
			61902,
			12606,
			6258,
			57657,
			54287,
			34041,
			10252,
			43370,
			20163
		};

		// Token: 0x04000AE6 RID: 2790
		private static readonly ushort[][] f000a6f = new ushort[][]
		{
			new ushort[]
			{
				44796,
				19929,
				39858,
				10053,
				20106,
				40212,
				10761
			},
			new ushort[]
			{
				31585,
				63170,
				64933,
				60267,
				50935,
				40399,
				11199
			},
			new ushort[]
			{
				17763,
				35526,
				1453,
				2906,
				5812,
				11624,
				23248
			},
			new ushort[]
			{
				885,
				1770,
				3540,
				7080,
				14160,
				28320,
				56640
			},
			new ushort[]
			{
				55369,
				41139,
				20807,
				41614,
				21821,
				43642,
				17621
			},
			new ushort[]
			{
				28485,
				56970,
				44341,
				19019,
				38038,
				14605,
				29210
			},
			new ushort[]
			{
				60195,
				50791,
				40175,
				10751,
				21502,
				43004,
				24537
			},
			new ushort[]
			{
				18387,
				36774,
				3949,
				7898,
				15796,
				31592,
				63184
			},
			new ushort[]
			{
				47201,
				24803,
				49606,
				37805,
				14203,
				28406,
				56812
			},
			new ushort[]
			{
				17824,
				35648,
				1697,
				3394,
				6788,
				13576,
				27152
			},
			new ushort[]
			{
				43601,
				17539,
				35078,
				557,
				1114,
				2228,
				4456
			},
			new ushort[]
			{
				30388,
				60776,
				51953,
				34243,
				7079,
				14158,
				28316
			},
			new ushort[]
			{
				14128,
				28256,
				56512,
				43425,
				17251,
				34502,
				7597
			},
			new ushort[]
			{
				13105,
				26210,
				52420,
				35241,
				883,
				1766,
				3532
			},
			new ushort[]
			{
				4129,
				8258,
				16516,
				33032,
				4657,
				9314,
				18628
			}
		};
	}
}
