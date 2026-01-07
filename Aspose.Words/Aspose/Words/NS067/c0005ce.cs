using System;
using Aspose.Words.NS068;

namespace Aspose.Words.NS067
{
	// Token: 0x0200054C RID: 1356
	internal class c0005ce : c000584
	{
		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06003416 RID: 13334 RVA: 0x0011ED34 File Offset: 0x0011CF34
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f000f2d;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06003417 RID: 13335 RVA: 0x0011ED38 File Offset: 0x0011CF38
		internal c0005c3 p000212
		{
			get
			{
				return this.f000a35 as c0005c3;
			}
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x0011ED48 File Offset: 0x0011CF48
		internal override c00057e m000f2b()
		{
			if (this.p0003e8 != null)
			{
				return this.p0003e8;
			}
			if (this.p000212.p0003e8 != null)
			{
				return this.p000212.p0003e8.p0003fb;
			}
			c000581 f = this.p000212.p000212.f001725;
			if (f != null)
			{
				if (enum000582.f000a31 == f.p0003fa)
				{
					return f.p0003fb;
				}
				if (enum000582.f000f2c == f.p0003fa)
				{
					c0005c4 c0005c = (c0005c4)f;
					if (c0005c.p000438 != null)
					{
						return c0005c.p000438.p0003fb;
					}
					return null;
				}
			}
			return null;
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x0011EDD0 File Offset: 0x0011CFD0
		internal override c00057e m000f2c()
		{
			if (this.p00020b != null)
			{
				return this.p00020b;
			}
			if (this.p000212.p00020b != null)
			{
				return this.p000212.p00020b.p0003fc;
			}
			c000581 f001a3b = this.p000212.p000212.f001a3b;
			if (f001a3b != null)
			{
				if (f001a3b.p0003fa == enum000582.f000a31)
				{
					return f001a3b.p0003fc;
				}
				if (f001a3b.p0003fa == enum000582.f000f2c)
				{
					c0005c4 c0005c = (c0005c4)f001a3b;
					if (c0005c.p000439 != null)
					{
						return c0005c.p000439.p0003fc;
					}
					return null;
				}
			}
			return null;
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x0011EE58 File Offset: 0x0011D058
		internal override void m000f52(int p0)
		{
			if (this.p0003f7)
			{
				c0005cf.m000f52(this, p0);
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600341B RID: 13339 RVA: 0x0011EE6C File Offset: 0x0011D06C
		internal c0005cd p0003fb
		{
			get
			{
				return this.f001a3f as c0005cd;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600341C RID: 13340 RVA: 0x0011EE7C File Offset: 0x0011D07C
		// (set) Token: 0x0600341D RID: 13341 RVA: 0x0011EE8C File Offset: 0x0011D08C
		internal c0005cd p0003fc
		{
			get
			{
				return this.f001a40 as c0005cd;
			}
			set
			{
				this.f001a40 = value;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600341E RID: 13342 RVA: 0x0011EE98 File Offset: 0x0011D098
		internal new c0005ce p0003e8
		{
			get
			{
				return base.p0003e8 as c0005ce;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600341F RID: 13343 RVA: 0x0011EEA8 File Offset: 0x0011D0A8
		internal new c0005ce p00020b
		{
			get
			{
				return base.p00020b as c0005ce;
			}
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x0011EEB8 File Offset: 0x0011D0B8
		internal c00059f m000ff7()
		{
			c000581 c = this.p000212;
			while (c != null && c.p0003fa != enum000582.f000a31)
			{
				c = ((c000583)c).f001a3d;
			}
			return c as c00059f;
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06003421 RID: 13345 RVA: 0x0011EEEC File Offset: 0x0011D0EC
		internal bool p000471
		{
			get
			{
				for (c0005cd c0005cd = this.p0003fb; c0005cd != null; c0005cd = (c0005cd)c0005cd.m000f29())
				{
					if (!c0005cd.p00003f)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06003422 RID: 13346 RVA: 0x0011EF1C File Offset: 0x0011D11C
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					base.p0003f6 = c0005a8.m000fb2(this, false);
				}
				return base.p0003f6;
			}
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x0011EF3C File Offset: 0x0011D13C
		internal override void m000f35(c00057e.enum00057f p0)
		{
			base.m000f35(p0);
			this.m000fd1(false);
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06003424 RID: 13348 RVA: 0x0011EF4C File Offset: 0x0011D14C
		internal override int p0003ed
		{
			get
			{
				if (-2147483648 == base.p0003ed)
				{
					base.p0003ed = c0005d3.m000fed(this);
				}
				return base.p0003ed;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x0011EF70 File Offset: 0x0011D170
		internal override int p0003ee
		{
			get
			{
				if (-2147483648 == base.p0003ee)
				{
					base.p0003ee = c0005d3.m001019(this);
				}
				return base.p0003ee;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06003426 RID: 13350 RVA: 0x0011EF94 File Offset: 0x0011D194
		internal override int p0000e9
		{
			get
			{
				if (-2147483648 == base.p0000e9)
				{
					base.p0000e9 = c0005d3.m000f63(this.p000212);
				}
				return base.p0000e9;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06003427 RID: 13351 RVA: 0x0011EFBC File Offset: 0x0011D1BC
		internal override int p0000b3
		{
			get
			{
				if (-2147483648 == base.p0000b3)
				{
					base.p0000b3 = c0005d3.m00101a(this);
				}
				return base.p0000b3;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06003428 RID: 13352 RVA: 0x0011EFE0 File Offset: 0x0011D1E0
		// (set) Token: 0x06003429 RID: 13353 RVA: 0x0011F004 File Offset: 0x0011D204
		internal override int p000308
		{
			get
			{
				if (-2147483648 == this.f001ae5)
				{
					this.f001ae5 = c0005d3.m00100f(this, false);
				}
				return this.f001ae5;
			}
			set
			{
				this.f001ae5 = value;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600342A RID: 13354 RVA: 0x0011F010 File Offset: 0x0011D210
		internal override int p0003f0
		{
			get
			{
				return c0005d3.m00101c(this);
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600342B RID: 13355 RVA: 0x0011F018 File Offset: 0x0011D218
		internal override int p0003ef
		{
			get
			{
				return c0005d3.m001015(this, true);
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x0600342C RID: 13356 RVA: 0x0011F024 File Offset: 0x0011D224
		// (set) Token: 0x0600342D RID: 13357 RVA: 0x0011F048 File Offset: 0x0011D248
		internal int p000472
		{
			get
			{
				if (-2147483648 == this.f001ae4)
				{
					this.f001ae4 = c0005d3.m001010(this, false);
				}
				return this.f001ae4;
			}
			set
			{
				this.f001ae4 = value;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600342E RID: 13358 RVA: 0x0011F054 File Offset: 0x0011D254
		// (set) Token: 0x0600342F RID: 13359 RVA: 0x0011F078 File Offset: 0x0011D278
		internal int p000473
		{
			get
			{
				if (-2147483648 == this.f001ae3)
				{
					this.f001ae3 = c0005d3.m001010(this, true);
				}
				return this.f001ae3;
			}
			set
			{
				this.f001ae3 = value;
			}
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x0011F084 File Offset: 0x0011D284
		internal void m000fd1(bool p0)
		{
			this.p000308 = int.MinValue;
			this.p0000b3 = int.MinValue;
			if (!p0)
			{
				this.p000472 = int.MinValue;
				this.p000473 = int.MinValue;
			}
		}

		// Token: 0x040026E2 RID: 9954
		private int f001ae3 = int.MinValue;

		// Token: 0x040026E3 RID: 9955
		private int f001ae4 = int.MinValue;

		// Token: 0x040026E4 RID: 9956
		private int f001ae5 = int.MinValue;
	}
}
