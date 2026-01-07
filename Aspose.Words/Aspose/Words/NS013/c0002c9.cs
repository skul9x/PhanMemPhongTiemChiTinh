using System;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C5 RID: 453
	internal struct c0002c9
	{
		// Token: 0x060010A7 RID: 4263 RVA: 0x0003E998 File Offset: 0x0003CB98
		public c0002c9(int value)
		{
			this.f000a82 = value;
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0003EAB8 File Offset: 0x0003CCB8
		public bool p0001ee
		{
			get
			{
				return 8192 == (this.f000a82 & 57344);
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
		public bool p0001ef
		{
			get
			{
				return this.p0001ee && (this.f000a82 & 255) >= 16;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0003EAF0 File Offset: 0x0003CCF0
		public bool p0001f0
		{
			get
			{
				return (this.f000a82 & 57344) == 16384;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0003EB08 File Offset: 0x0003CD08
		public bool p0001f1
		{
			get
			{
				return this.p0001f0 && (this.f000a82 & 224) == 0;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0003EB24 File Offset: 0x0003CD24
		public bool p0001f2
		{
			get
			{
				return this.p0001f0 && (this.f000a82 & 224) == 128;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0003EB44 File Offset: 0x0003CD44
		public bool p0001f3
		{
			get
			{
				return this.p0001f0 && (this.f000a82 & 224) == 96;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0003EB60 File Offset: 0x0003CD60
		public bool p0001f4
		{
			get
			{
				return this.p0001f0 && (this.f000a82 & 224) == 64;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0003EB7C File Offset: 0x0003CD7C
		public bool p0001f5
		{
			get
			{
				return this.p0001f0 && (this.f000a82 & 224) == 32;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0003EB98 File Offset: 0x0003CD98
		public bool p0001f6
		{
			get
			{
				return this.p0001fc < 16417.p0001fc;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0003EBC0 File Offset: 0x0003CDC0
		public bool p0001f7
		{
			get
			{
				return this.p0001fc >= 16481.p0001fc;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0003EBEC File Offset: 0x0003CDEC
		public bool p0001f8
		{
			get
			{
				return this.p0001fc >= 16417.p0001fc;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x0003EC18 File Offset: 0x0003CE18
		public bool p0001f9
		{
			get
			{
				return this.p0001fc >= 16457.p0001fc;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0003EC44 File Offset: 0x0003CE44
		public bool p0001fa
		{
			get
			{
				return this.p0001fc >= 16466.p0001fc;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x0003EC70 File Offset: 0x0003CE70
		public bool p0001fb
		{
			get
			{
				return this.p0001fc >= 16475.p0001fc;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0003EC9C File Offset: 0x0003CE9C
		public int p0001fc
		{
			get
			{
				if (!this.p0001f0)
				{
					return 0;
				}
				return this.f000a82 & 248;
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0003ECB4 File Offset: 0x0003CEB4
		public static implicit operator int(c0002c9 runType)
		{
			return runType.f000a82;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0003ECC0 File Offset: 0x0003CEC0
		public static implicit operator c0002c9(int value)
		{
			return new c0002c9(value);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0003ECC8 File Offset: 0x0003CEC8
		public static implicit operator string(c0002c9 runType)
		{
			return runType.ToString();
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0003ECD8 File Offset: 0x0003CED8
		public static implicit operator c0002c9(string value)
		{
			return c0002c9.m0006b4(value);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0003ECE0 File Offset: 0x0003CEE0
		public static bool m0008f3(string p0)
		{
			p0 = p0.ToLower().Trim(new char[]
			{
				' ',
				'\t'
			});
			for (int i = 0; i < c0002c9.f000f44.Length; i++)
			{
				if (c0002c9.f000f44[i].ToLower() == p0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0003ED38 File Offset: 0x0003CF38
		public override string ToString()
		{
			int num = Array.IndexOf<int>(c0002c9.f000f45, this);
			if (0 > num)
			{
				throw new InvalidOperationException(string.Intern("Invalid value for RunType."));
			}
			return c0002c9.f000f44[num];
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0003ED78 File Offset: 0x0003CF78
		public static c0002c9 m0006b4(string p0)
		{
			p0 = p0.ToLower().Trim(new char[]
			{
				' ',
				'\t'
			});
			for (int i = 0; i < c0002c9.f000f44.Length; i++)
			{
				if (c0002c9.f000f44[i].ToLower() == p0)
				{
					return c0002c9.f000f45[i];
				}
			}
			throw new ArgumentException("Value " + p0 + " cannot be converted to RunType.");
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0003EDEC File Offset: 0x0003CFEC
		public bool m0008f4(c0002c9 p0)
		{
			return p0.p0001fc >= this.p0001fc;
		}

		// Token: 0x04000F02 RID: 3842
		public const int f0000e3 = 0;

		// Token: 0x04000F03 RID: 3843
		public const int f000f21 = 8192;

		// Token: 0x04000F04 RID: 3844
		public const int f000aba = 8193;

		// Token: 0x04000F05 RID: 3845
		public const int f000f22 = 8208;

		// Token: 0x04000F06 RID: 3846
		public const int f000f23 = 8209;

		// Token: 0x04000F07 RID: 3847
		public const int f000f24 = 8210;

		// Token: 0x04000F08 RID: 3848
		public const int f000f25 = 8211;

		// Token: 0x04000F09 RID: 3849
		public const int f000a15 = 8212;

		// Token: 0x04000F0A RID: 3850
		public const int f000a16 = 8213;

		// Token: 0x04000F0B RID: 3851
		public const int f000f26 = 8214;

		// Token: 0x04000F0C RID: 3852
		public const int f000f27 = 8215;

		// Token: 0x04000F0D RID: 3853
		public const int f000f28 = 8216;

		// Token: 0x04000F0E RID: 3854
		public const int f000f29 = 8217;

		// Token: 0x04000F0F RID: 3855
		public const int f000f2a = 16519;

		// Token: 0x04000F10 RID: 3856
		public const int f000f2b = 16481;

		// Token: 0x04000F11 RID: 3857
		public const int f000f2c = 16475;

		// Token: 0x04000F12 RID: 3858
		public const int f000f2d = 16466;

		// Token: 0x04000F13 RID: 3859
		public const int f000f2e = 16457;

		// Token: 0x04000F14 RID: 3860
		public const int f000f2f = 16416;

		// Token: 0x04000F15 RID: 3861
		public const int f000a31 = 16417;

		// Token: 0x04000F16 RID: 3862
		public const int f000f30 = 16412;

		// Token: 0x04000F17 RID: 3863
		public const int f000f31 = 16403;

		// Token: 0x04000F18 RID: 3864
		public const int f000f32 = 16394;

		// Token: 0x04000F19 RID: 3865
		public const int f000f33 = 16393;

		// Token: 0x04000F1A RID: 3866
		public const int f000f34 = 24576;

		// Token: 0x04000F1B RID: 3867
		public const int f00008f = 24577;

		// Token: 0x04000F1C RID: 3868
		public const int f0004d5 = 24578;

		// Token: 0x04000F1D RID: 3869
		public const int f0004d6 = 24579;

		// Token: 0x04000F1E RID: 3870
		public const int f00006d = 24580;

		// Token: 0x04000F1F RID: 3871
		public const int f000f35 = 57344;

		// Token: 0x04000F20 RID: 3872
		public const int f000f36 = 0;

		// Token: 0x04000F21 RID: 3873
		public const int f000f37 = 8192;

		// Token: 0x04000F22 RID: 3874
		public const int f000f38 = 16384;

		// Token: 0x04000F23 RID: 3875
		public const int f000f39 = 24576;

		// Token: 0x04000F24 RID: 3876
		public const int f000f3a = 224;

		// Token: 0x04000F25 RID: 3877
		public const int f000f3b = 128;

		// Token: 0x04000F26 RID: 3878
		public const int f000f3c = 96;

		// Token: 0x04000F27 RID: 3879
		public const int f000f3d = 64;

		// Token: 0x04000F28 RID: 3880
		public const int f000f3e = 32;

		// Token: 0x04000F29 RID: 3881
		public const int f000f3f = 0;

		// Token: 0x04000F2A RID: 3882
		public const int f000f40 = 248;

		// Token: 0x04000F2B RID: 3883
		public const int f000f41 = 255;

		// Token: 0x04000F2C RID: 3884
		public const int f000f42 = 24580;

		// Token: 0x04000F2D RID: 3885
		public const int f000f43 = 24580;

		// Token: 0x04000F2E RID: 3886
		public const int f0008eb = 24580;

		// Token: 0x04000F2F RID: 3887
		public const int f000ade = 16519;

		// Token: 0x04000F30 RID: 3888
		public readonly int f000a82;

		// Token: 0x04000F31 RID: 3889
		public static readonly string[] f000f44 = new string[]
		{
			"None",
			"TextUnknown",
			"Text",
			"EmSpace",
			"EnSpace",
			"Em14Space",
			"NonBreakingSpace",
			"EmDash",
			"EnDash",
			"NonBreakingHyphen",
			"OptionalHyphen",
			"NoWidthOptionalBreak",
			"NoWidthNonBreak",
			"Story",
			"Document",
			"Section",
			"Table",
			"Row",
			"Cell",
			"ParagraphUnknown",
			"Paragraph",
			"Page",
			"Column",
			"Line",
			"Wrap",
			"Shape"
		};

		// Token: 0x04000F32 RID: 3890
		public static readonly int[] f000f45 = new int[]
		{
			0,
			8192,
			8193,
			8208,
			8209,
			8210,
			8211,
			8212,
			8213,
			8214,
			8215,
			8216,
			8217,
			16519,
			16519,
			16481,
			16475,
			16466,
			16457,
			16416,
			16417,
			16412,
			16403,
			16394,
			16393,
			24580
		};
	}
}
