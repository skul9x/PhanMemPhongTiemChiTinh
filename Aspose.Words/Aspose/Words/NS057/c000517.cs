using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200049D RID: 1181
	internal class c000517
	{
		// Token: 0x06002AAE RID: 10926 RVA: 0x000F0160 File Offset: 0x000EE360
		public c000517() : this(false)
		{
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000F016C File Offset: 0x000EE36C
		public c000517(bool nowrap)
		{
			this.f001881 = nowrap;
			this.f0017ea = new c000502();
			this.f001882 = new c000518();
			this.f001883 = new c000513();
			this.f00187a = (nowrap ? 2 : 0);
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000F0218 File Offset: 0x000EE418
		public void m0000c3()
		{
			this.f00187a = (this.f001881 ? 2 : 0);
			this.f0017e5 = (this.f0017fd = 0);
			this.f001882.m0000c3();
			this.f001883.m0000c3();
			this.f001884 = null;
			this.f001885 = null;
			this.f001858 = null;
			this.f001880 = false;
			this.f0017ea.m0000c3();
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000F0284 File Offset: 0x000EE484
		private bool m000d87()
		{
			int num = this.f001882.m000d8c(16);
			if (num < 0)
			{
				return false;
			}
			this.f001882.m000d8d(16);
			num = ((num << 8 | num >> 8) & 65535);
			if (num % 31 != 0)
			{
				throw new InvalidOperationException(string.Intern("Header checksum illegal"));
			}
			if ((num & 3840) != c000509.f0017ef << 8)
			{
				throw new InvalidOperationException(string.Intern("Compression Method unknown"));
			}
			if ((num & 32) == 0)
			{
				this.f00187a = 2;
			}
			else
			{
				this.f00187a = 1;
				this.f00187c = 32;
			}
			return true;
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000F031C File Offset: 0x000EE51C
		private bool m000d88()
		{
			while (this.f00187c > 0)
			{
				int num = this.f001882.m000d8c(8);
				if (num < 0)
				{
					return false;
				}
				this.f001882.m000d8d(8);
				this.f00187b = (this.f00187b << 8 | num);
				this.f00187c -= 8;
			}
			return false;
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000F0374 File Offset: 0x000EE574
		private bool m000d89()
		{
			int i = this.f001883.m000d70();
			while (i >= 258)
			{
				int num;
				switch (this.f00187a)
				{
				case 7:
					while (((num = this.f001885.m000d74(this.f001882)) & -256) == 0)
					{
						this.f001883.m000006(num);
						if (--i < 258)
						{
							return true;
						}
					}
					if (num >= 257)
					{
						try
						{
							this.f00187d = c000517.f001876[num - 257];
							this.f00187c = c000517.f001877[num - 257];
						}
						catch (Exception)
						{
							throw new InvalidOperationException("Illegal rep length code");
						}
						goto IL_C3;
					}
					if (num < 0)
					{
						return false;
					}
					this.f001858 = null;
					this.f001885 = null;
					this.f00187a = 2;
					return true;
				case 8:
					goto IL_C3;
				case 9:
					goto IL_112;
				case 10:
					break;
				default:
					throw new FormatException();
				}
				IL_152:
				if (this.f00187c > 0)
				{
					this.f00187a = 10;
					int num2 = this.f001882.m000d8c(this.f00187c);
					if (num2 < 0)
					{
						return false;
					}
					this.f001882.m000d8d(this.f00187c);
					this.f00187e += num2;
				}
				this.f001883.m000d6d(this.f00187d, this.f00187e);
				i -= this.f00187d;
				this.f00187a = 7;
				continue;
				IL_112:
				num = this.f001858.m000d74(this.f001882);
				if (num < 0)
				{
					return false;
				}
				try
				{
					this.f00187e = c000517.f001878[num];
					this.f00187c = c000517.f001879[num];
				}
				catch (Exception)
				{
					throw new InvalidOperationException("Illegal rep dist code");
				}
				goto IL_152;
				IL_C3:
				if (this.f00187c > 0)
				{
					this.f00187a = 8;
					int num3 = this.f001882.m000d8c(this.f00187c);
					if (num3 < 0)
					{
						return false;
					}
					this.f001882.m000d8d(this.f00187c);
					this.f00187d += num3;
				}
				this.f00187a = 9;
				goto IL_112;
			}
			return true;
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000F0578 File Offset: 0x000EE778
		private bool m000d8a()
		{
			while (this.f00187c > 0)
			{
				int num = this.f001882.m000d8c(8);
				if (num < 0)
				{
					return false;
				}
				this.f001882.m000d8d(8);
				this.f00187b = (this.f00187b << 8 | num);
				this.f00187c -= 8;
			}
			int num2 = (int)this.f0017ea.p000158;
			int num3 = this.f00187b;
			this.f00187a = 12;
			return false;
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000F05EC File Offset: 0x000EE7EC
		private bool m000d8b()
		{
			switch (this.f00187a)
			{
			case 0:
				return this.m000d87();
			case 1:
				return this.m000d88();
			case 2:
				if (this.f001880)
				{
					if (this.f001881)
					{
						this.f00187a = 12;
						return false;
					}
					this.f001882.m000d8f();
					this.f00187c = 32;
					this.f00187a = 11;
					return true;
				}
				else
				{
					int num = this.f001882.m000d8c(3);
					if (num < 0)
					{
						return false;
					}
					this.f001882.m000d8d(3);
					if ((num & 1) != 0)
					{
						this.f001880 = true;
					}
					switch (num >> 1)
					{
					case 0:
						this.f001882.m000d8f();
						this.f00187a = 3;
						break;
					case 1:
						this.f001885 = c000514.f00184b;
						this.f001858 = c000514.f00184c;
						this.f00187a = 7;
						break;
					case 2:
						this.f001884 = new c000519();
						this.f00187a = 6;
						break;
					default:
						throw new InvalidOperationException(string.Intern("Unknown block type ") + num);
					}
					return true;
				}
				break;
			case 3:
				if ((this.f00187f = this.f001882.m000d8c(16)) < 0)
				{
					return false;
				}
				this.f001882.m000d8d(16);
				this.f00187a = 4;
				break;
			case 4:
				break;
			case 5:
				goto IL_1B6;
			case 6:
				if (!this.f001884.m000d8b(this.f001882))
				{
					return false;
				}
				this.f001885 = this.f001884.m000d91();
				this.f001858 = this.f001884.m000d92();
				this.f00187a = 7;
				goto IL_23C;
			case 7:
			case 8:
			case 9:
			case 10:
				goto IL_23C;
			case 11:
				return this.m000d8a();
			case 12:
				return false;
			default:
				throw new FormatException();
			}
			int num2 = this.f001882.m000d8c(16);
			if (num2 < 0)
			{
				return false;
			}
			this.f001882.m000d8d(16);
			if (num2 != (this.f00187f ^ 65535))
			{
				throw new InvalidOperationException(string.Intern("broken uncompressed block"));
			}
			this.f00187a = 5;
			IL_1B6:
			int num3 = this.f001883.m000d6e(this.f001882, this.f00187f);
			this.f00187f -= num3;
			if (this.f00187f == 0)
			{
				this.f00187a = 2;
				return true;
			}
			return !this.f001882.p00039d;
			IL_23C:
			return this.m000d89();
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000F0844 File Offset: 0x000EEA44
		public void m000d56(byte[] p0)
		{
			this.m000d56(p0, 0, p0.Length);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000F0854 File Offset: 0x000EEA54
		public void m000d56(byte[] p0, int p1, int p2)
		{
			if (!this.p0003a9)
			{
				throw new InvalidOperationException();
			}
			this.f0017ea.m000024(p0, p1, p2);
			if ((int)this.f0017ea.p000158 != this.f00187b)
			{
				throw new ArgumentException(string.Intern("Wrong adler checksum"));
			}
			this.f0017ea.m0000c3();
			this.f001883.m000d6f(p0, p1, p2);
			this.f00187a = 2;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000F08C4 File Offset: 0x000EEAC4
		public void m000d5a(byte[] p0)
		{
			this.m000d5a(p0, 0, p0.Length);
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000F08D4 File Offset: 0x000EEAD4
		public void m000d5a(byte[] p0, int p1, int p2)
		{
			this.f001882.m000d5a(p0, p1, p2);
			this.f0017e5 += p2;
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000F08F4 File Offset: 0x000EEAF4
		public int m0008c6(byte[] p0)
		{
			return this.m0008c6(p0, 0, p0.Length);
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000F0904 File Offset: 0x000EEB04
		public int m0008c6(byte[] p0, int p1, int p2)
		{
			if (p2 < 0)
			{
				throw new ArgumentOutOfRangeException("len < 0");
			}
			if (p2 == 0)
			{
				if (!this.p00039c)
				{
					this.m000d8b();
				}
				return 0;
			}
			int num = 0;
			for (;;)
			{
				if (this.f00187a != 11)
				{
					int num2 = this.f001883.m000d72(p0, p1, p2);
					this.f0017ea.m000024(p0, p1, num2);
					p1 += num2;
					num += num2;
					this.f0017fd += num2;
					p2 -= num2;
					if (p2 == 0)
					{
						break;
					}
				}
				if (!this.m000d8b() && (this.f001883.m000d71() <= 0 || this.f00187a == 11))
				{
					return num;
				}
			}
			return num;
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06002ABD RID: 10941 RVA: 0x000F09A0 File Offset: 0x000EEBA0
		public bool p00039d
		{
			get
			{
				return this.f001882.p00039d;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06002ABE RID: 10942 RVA: 0x000F09B0 File Offset: 0x000EEBB0
		public bool p0003a9
		{
			get
			{
				return this.f00187a == 1 && this.f00187c == 0;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x000F09C8 File Offset: 0x000EEBC8
		public bool p00039c
		{
			get
			{
				return this.f00187a == 12 && this.f001883.m000d71() == 0;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06002AC0 RID: 10944 RVA: 0x000F09E4 File Offset: 0x000EEBE4
		public int p000398
		{
			get
			{
				if (!this.p0003a9)
				{
					return (int)this.f0017ea.p000158;
				}
				return this.f00187b;
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x000F0A04 File Offset: 0x000EEC04
		public int p00039b
		{
			get
			{
				return this.f0017fd;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06002AC2 RID: 10946 RVA: 0x000F0A0C File Offset: 0x000EEC0C
		public int p000399
		{
			get
			{
				return this.f0017e5 - this.p0003aa;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x000F0A1C File Offset: 0x000EEC1C
		public int p0003aa
		{
			get
			{
				return this.f001882.p0003ac;
			}
		}

		// Token: 0x0400225B RID: 8795
		private const int f001869 = 0;

		// Token: 0x0400225C RID: 8796
		private const int f00186a = 1;

		// Token: 0x0400225D RID: 8797
		private const int f00186b = 2;

		// Token: 0x0400225E RID: 8798
		private const int f00186c = 3;

		// Token: 0x0400225F RID: 8799
		private const int f00186d = 4;

		// Token: 0x04002260 RID: 8800
		private const int f00186e = 5;

		// Token: 0x04002261 RID: 8801
		private const int f00186f = 6;

		// Token: 0x04002262 RID: 8802
		private const int f001870 = 7;

		// Token: 0x04002263 RID: 8803
		private const int f001871 = 8;

		// Token: 0x04002264 RID: 8804
		private const int f001872 = 9;

		// Token: 0x04002265 RID: 8805
		private const int f001873 = 10;

		// Token: 0x04002266 RID: 8806
		private const int f001874 = 11;

		// Token: 0x04002267 RID: 8807
		private const int f001875 = 12;

		// Token: 0x04002268 RID: 8808
		private static int[] f001876 = new int[]
		{
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			13,
			15,
			17,
			19,
			23,
			27,
			31,
			35,
			43,
			51,
			59,
			67,
			83,
			99,
			115,
			131,
			163,
			195,
			227,
			258
		};

		// Token: 0x04002269 RID: 8809
		private static int[] f001877 = new int[]
		{
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			1,
			1,
			1,
			1,
			2,
			2,
			2,
			2,
			3,
			3,
			3,
			3,
			4,
			4,
			4,
			4,
			5,
			5,
			5,
			5,
			0
		};

		// Token: 0x0400226A RID: 8810
		private static int[] f001878 = new int[]
		{
			1,
			2,
			3,
			4,
			5,
			7,
			9,
			13,
			17,
			25,
			33,
			49,
			65,
			97,
			129,
			193,
			257,
			385,
			513,
			769,
			1025,
			1537,
			2049,
			3073,
			4097,
			6145,
			8193,
			12289,
			16385,
			24577
		};

		// Token: 0x0400226B RID: 8811
		private static int[] f001879 = new int[]
		{
			0,
			0,
			0,
			0,
			1,
			1,
			2,
			2,
			3,
			3,
			4,
			4,
			5,
			5,
			6,
			6,
			7,
			7,
			8,
			8,
			9,
			9,
			10,
			10,
			11,
			11,
			12,
			12,
			13,
			13
		};

		// Token: 0x0400226C RID: 8812
		private int f00187a;

		// Token: 0x0400226D RID: 8813
		private int f00187b;

		// Token: 0x0400226E RID: 8814
		private int f00187c;

		// Token: 0x0400226F RID: 8815
		private int f00187d;

		// Token: 0x04002270 RID: 8816
		private int f00187e;

		// Token: 0x04002271 RID: 8817
		private int f00187f;

		// Token: 0x04002272 RID: 8818
		private bool f001880;

		// Token: 0x04002273 RID: 8819
		private int f0017fd;

		// Token: 0x04002274 RID: 8820
		private int f0017e5;

		// Token: 0x04002275 RID: 8821
		private bool f001881;

		// Token: 0x04002276 RID: 8822
		private c000518 f001882;

		// Token: 0x04002277 RID: 8823
		private c000513 f001883;

		// Token: 0x04002278 RID: 8824
		private c000519 f001884;

		// Token: 0x04002279 RID: 8825
		private c000514 f001885;

		// Token: 0x0400227A RID: 8826
		private c000514 f001858;

		// Token: 0x0400227B RID: 8827
		private c000502 f0017ea;
	}
}
