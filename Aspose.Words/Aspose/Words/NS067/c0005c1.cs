using System;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000540 RID: 1344
	internal class c0005c1 : c000583
	{
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06003348 RID: 13128 RVA: 0x0011B534 File Offset: 0x00119734
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000f2e;
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x0011B538 File Offset: 0x00119738
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x0011B540 File Offset: 0x00119740
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001a48;
			}
			set
			{
				this.f001a48 = value;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x0600334B RID: 13131 RVA: 0x0011B54C File Offset: 0x0011974C
		// (set) Token: 0x0600334C RID: 13132 RVA: 0x0011B554 File Offset: 0x00119754
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001a49;
			}
			set
			{
				this.f001a49 = value;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600334D RID: 13133 RVA: 0x0011B560 File Offset: 0x00119760
		// (set) Token: 0x0600334E RID: 13134 RVA: 0x0011B570 File Offset: 0x00119770
		internal c0005c3 p000212
		{
			get
			{
				return this.f000a35 as c0005c3;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x0600334F RID: 13135 RVA: 0x0011B57C File Offset: 0x0011977C
		// (set) Token: 0x06003350 RID: 13136 RVA: 0x0011B58C File Offset: 0x0011978C
		internal c0005c1 p0003e8
		{
			get
			{
				return this.f001725 as c0005c1;
			}
			set
			{
				this.f001725 = value;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06003351 RID: 13137 RVA: 0x0011B598 File Offset: 0x00119798
		// (set) Token: 0x06003352 RID: 13138 RVA: 0x0011B5A8 File Offset: 0x001197A8
		internal c0005c1 p00020b
		{
			get
			{
				return this.f001a3b as c0005c1;
			}
			set
			{
				this.f001a3b = value;
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06003353 RID: 13139 RVA: 0x0011B5B4 File Offset: 0x001197B4
		// (set) Token: 0x06003354 RID: 13140 RVA: 0x0011B5C4 File Offset: 0x001197C4
		internal new c00057b p00022b
		{
			get
			{
				return (c00057b)base.p00022b;
			}
			set
			{
				if (this.p000212 != null)
				{
					this.p000212.m000fd1();
					this.m000f7a();
				}
				base.p00022b = value;
			}
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x0011B5E8 File Offset: 0x001197E8
		internal override c000584 m000f32(c00057e p0)
		{
			if (enum000580.f000f2e == p0.p0003e7)
			{
				return this.p000212.m000f32(p0);
			}
			if (this.p0003fb == null)
			{
				this.m000f41(null, null, new c0005cd(), true);
				return this.p0003fb as c000584;
			}
			if (this.p0003fb == this.p0003fc)
			{
				return this.p0003fb as c000584;
			}
			do
			{
				p0 = p0.m000f2c();
				if (p0 == null || !c000581.m000f4b(this, p0))
				{
					goto IL_75;
				}
			}
			while (p0.f001a2f == null);
			return p0.f001a2f;
			IL_75:
			return this.p0003fb as c000584;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x0011B678 File Offset: 0x00119878
		internal override void m000071()
		{
			while (this.p0003fb != null)
			{
				this.p0003fb.f001a2f.m000f3e(this.p0003fb);
				this.m000f3e(this.p0003fb);
			}
			base.m000071();
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x0011B6AC File Offset: 0x001198AC
		internal override c000581 m0000f3()
		{
			return new c0005c1
			{
				p00022b = this.p00022b
			};
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x0011B6CC File Offset: 0x001198CC
		// (set) Token: 0x06003359 RID: 13145 RVA: 0x0011B6D4 File Offset: 0x001198D4
		internal c0005c1 p00045d
		{
			get
			{
				return this.f001ac6;
			}
			set
			{
				this.f001ac6 = value;
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x0011B6E0 File Offset: 0x001198E0
		// (set) Token: 0x0600335B RID: 13147 RVA: 0x0011B6E8 File Offset: 0x001198E8
		internal c0005c1 p00045e
		{
			get
			{
				return this.f001ac7;
			}
			set
			{
				this.f001ac7 = value;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x0011B6F4 File Offset: 0x001198F4
		internal enum0005c2 p00045f
		{
			get
			{
				if (this.p00045d != null)
				{
					if (this.p00045e != null)
					{
						return enum0005c2.f0008d2;
					}
					return enum0005c2.f001ac3;
				}
				else
				{
					if (this.p00045e != null)
					{
						return enum0005c2.f001ac2;
					}
					return enum0005c2.f0000e3;
				}
			}
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x0011B718 File Offset: 0x00119918
		internal c0005c1 m000fcc()
		{
			c0005c1 c0005c = this;
			while (c0005c.p00045d != null)
			{
				c0005c = c0005c.p00045d;
			}
			return c0005c;
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x0600335E RID: 13150 RVA: 0x0011B73C File Offset: 0x0011993C
		internal int p0003ed
		{
			get
			{
				return c0005d2.m000fed(this);
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x0600335F RID: 13151 RVA: 0x0011B744 File Offset: 0x00119944
		// (set) Token: 0x06003360 RID: 13152 RVA: 0x0011B768 File Offset: 0x00119968
		internal int p0000e9
		{
			get
			{
				if (-2147483648 == this.f00072f)
				{
					this.f00072f = c0005d2.m000f63(this);
				}
				return this.f00072f;
			}
			set
			{
				this.f00072f = value;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x0011B774 File Offset: 0x00119974
		internal int p000173
		{
			get
			{
				return this.p0003ed + this.p0000e9;
			}
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x0011B784 File Offset: 0x00119984
		internal int m000fcd()
		{
			if (base.p0003eb)
			{
				return 0;
			}
			int num = this.p000212.p00022b.p000045;
			c000581 c = this.p000212.p000438;
			while (c != null && this != c)
			{
				num += ((c0005c1)c).p00022b.p00034e;
				c = c.f001725;
			}
			return num;
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x0011B7DC File Offset: 0x001199DC
		internal c0005c1 m000fce()
		{
			if (this.p000212.p00020b != null)
			{
				return this.p000212.p00020b.m000fd0(this.m000fcd());
			}
			return null;
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x0011B804 File Offset: 0x00119A04
		internal c0005c1 m000fcf()
		{
			if (this.p000212.p0003e8 != null)
			{
				return this.p000212.p0003e8.m000fd0(this.m000fcd());
			}
			return null;
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06003365 RID: 13157 RVA: 0x0011B82C File Offset: 0x00119A2C
		// (set) Token: 0x06003366 RID: 13158 RVA: 0x0011B848 File Offset: 0x00119A48
		internal int p000422
		{
			get
			{
				if (-2147483648 == this.f001a8b)
				{
					this.m000f79();
				}
				return this.f001a8b;
			}
			set
			{
				this.f001a8b = value;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06003367 RID: 13159 RVA: 0x0011B854 File Offset: 0x00119A54
		// (set) Token: 0x06003368 RID: 13160 RVA: 0x0011B870 File Offset: 0x00119A70
		internal int p000423
		{
			get
			{
				if (-2147483648 == this.f001a8c)
				{
					this.m000f79();
				}
				return this.f001a8c;
			}
			set
			{
				this.f001a8c = value;
			}
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x0011B87C File Offset: 0x00119A7C
		private void m000f79()
		{
			this.f001a8b = (this.f001a8c = 0);
			c0005c4 p = this.p000212.p000212;
			if (p.p00022b.f001f35 || this.p00022b.p000671.p0004a0)
			{
				for (c000581 c = this.f001a3d; c != null; c = c.f001725)
				{
					if (c.p0003fa == enum000582.f000a31)
					{
						c00059f c00059f = (c00059f)c;
						if (this.p00022b.p000673)
						{
							this.f001a8b = (this.f001a8c = Math.Max(this.f001a8b, c00059f.p000422));
						}
						else
						{
							this.f001a8b = (this.f001a8c = Math.Max(this.f001a8b, c00059f.p000423));
						}
					}
					else if (c.p0003fa == enum000582.f000f2c)
					{
						c0005c4 c0005c = c as c0005c4;
						this.f001a8b = Math.Max(this.f001a8b, c0005c.p000422);
						this.f001a8c = Math.Max(this.f001a8c, c0005c.p000423);
					}
				}
			}
			this.f001a8c = Math.Max(this.f001a8c, this.f001a8b);
			int num = (int)c000603.m00109d(Math.Max(this.p00022b.p000452.get_p000013(BorderType.Left).p0000e9 / 2, this.p00022b.p00066d) + Math.Max(this.p00022b.p000452.get_p000013(BorderType.Right).p0000e9 / 2, this.p00022b.p00066f));
			this.f001a8c += num;
			this.f001a8b += num;
			if (this.p00022b.p000671.p000105 && 0 < this.p00022b.p000671.p0004a5)
			{
				this.f001a8c = Math.Max(this.f001a8b, this.p00022b.p000671.p0004a3);
			}
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x0011BA6C File Offset: 0x00119C6C
		internal void m000f7a()
		{
			if (this.p000212 != null && this.p000212.p000212 != null)
			{
				this.p000422 = (this.p000423 = int.MinValue);
				this.p000212.p000212.m000f7a(this);
			}
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x0011BAB4 File Offset: 0x00119CB4
		internal override void m000f4d(c000581 p0, c000581 p1, c000581 p2)
		{
			this.m000f7a();
			base.m000f4d(p0, p1, p2);
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x0011BAC8 File Offset: 0x00119CC8
		internal override void m000f4e(c000581 p0)
		{
			this.m000f7a();
			base.m000f4e(p0);
		}

		// Token: 0x040026A3 RID: 9891
		private c00057e f001a48;

		// Token: 0x040026A4 RID: 9892
		private c00057e f001a49;

		// Token: 0x040026A5 RID: 9893
		private int f00072f = int.MinValue;

		// Token: 0x040026A6 RID: 9894
		private int f001a8c = int.MinValue;

		// Token: 0x040026A7 RID: 9895
		private int f001a8b = int.MinValue;

		// Token: 0x040026A8 RID: 9896
		private c0005c1 f001ac6;

		// Token: 0x040026A9 RID: 9897
		private c0005c1 f001ac7;
	}
}
