using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS068;
using Aspose.Words.NS070;

namespace Aspose.Words.NS067
{
	// Token: 0x0200054B RID: 1355
	internal class c0005cd : c000584
	{
		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060033F6 RID: 13302 RVA: 0x0011E79C File Offset: 0x0011C99C
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f000f2e;
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060033F7 RID: 13303 RVA: 0x0011E7A0 File Offset: 0x0011C9A0
		// (set) Token: 0x060033F8 RID: 13304 RVA: 0x0011E7B0 File Offset: 0x0011C9B0
		internal c0005c1 p000212
		{
			get
			{
				return this.f000a35 as c0005c1;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060033F9 RID: 13305 RVA: 0x0011E7BC File Offset: 0x0011C9BC
		// (set) Token: 0x060033FA RID: 13306 RVA: 0x0011E7CC File Offset: 0x0011C9CC
		internal new c0005cd p0003e8
		{
			get
			{
				return base.p0003e8 as c0005cd;
			}
			set
			{
				base.p0003e8 = value;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060033FB RID: 13307 RVA: 0x0011E7D8 File Offset: 0x0011C9D8
		// (set) Token: 0x060033FC RID: 13308 RVA: 0x0011E7E8 File Offset: 0x0011C9E8
		internal new c0005cd p00020b
		{
			get
			{
				return base.p00020b as c0005cd;
			}
			set
			{
				base.p00020b = value;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060033FD RID: 13309 RVA: 0x0011E7F4 File Offset: 0x0011C9F4
		// (set) Token: 0x060033FE RID: 13310 RVA: 0x0011E804 File Offset: 0x0011CA04
		internal c0005ce p000288
		{
			get
			{
				return this.f001a2f as c0005ce;
			}
			set
			{
				this.f001a2f = value;
			}
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x0011E810 File Offset: 0x0011CA10
		internal override c00057e m000f29()
		{
			if (this.p0003e8 != null && this.p0003e8.p000288 == this.p000288)
			{
				return this.p0003e8;
			}
			if (this.p000212.p0003e8 != null)
			{
				c000581[] array = this.p000212.p000212.m000f4f(this.p000212.p0003e8, null);
				for (int i = 0; i < array.Length; i++)
				{
					c00057e[] array2 = array[i].m0008dc(null, null);
					for (int j = 0; j < array2.Length; j++)
					{
						if (array2[j].f001a2f == this.p000288)
						{
							return array2[j];
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x0011E8A8 File Offset: 0x0011CAA8
		internal override c00057e m000f2a()
		{
			if (this.p00020b != null && this.p00020b.p000288 == this.p000288)
			{
				return this.p00020b;
			}
			if (this.p000212.p00020b != null)
			{
				c000581[] array = this.p000212.p000212.m000f4f(null, this.p000212);
				for (int i = array.Length - 1; i >= 0; i--)
				{
					c00057e[] array2 = array[i].m0008dc(null, null);
					for (int j = array2.Length - 1; j >= 0; j--)
					{
						if (array2[j].f001a2f == this.p000288)
						{
							return array2[j];
						}
					}
				}
			}
			return null;
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06003401 RID: 13313 RVA: 0x0011E93C File Offset: 0x0011CB3C
		internal override int p000193
		{
			get
			{
				c0005a0 c0005a = this.f001a3f as c0005a0;
				if (c0005a != null)
				{
					return c0005a.p000193;
				}
				if (base.p0003eb)
				{
					return this.f001a3f.p000193;
				}
				c00057e[] array = this.p000212.m0008dc(null, null);
				int num = Array.IndexOf(array, this);
				c00059f c00059f = this.p000212.f001a3e as c00059f;
				c0005a = c00059f.p00041e;
				for (;;)
				{
					c000584 f001a2f = c0005a.f001a2f;
					while (f001a2f.f000a35 != this.p000212)
					{
						f001a2f = f001a2f.f001a2f;
					}
					int num2 = Array.IndexOf(array, f001a2f);
					if (num2 < num)
					{
						break;
					}
					c0005a = c0005a.m000f7d();
				}
				return c0005a.m000f7e();
			}
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x0011E9E4 File Offset: 0x0011CBE4
		internal override void m000071()
		{
			if (this.p000288 != null && this.p000288.p000471)
			{
				c000584 p = this.p000288;
				c00057e[] array = p.m0008dc(null, null);
				foreach (c00057e c00057e in array)
				{
					p.m000f3e(c00057e);
					c00057e.f000a35.m000f3e(c00057e);
				}
			}
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x0011EA44 File Offset: 0x0011CC44
		internal override void m000f52(int p0)
		{
			if (this.p0003f7)
			{
				c0005d0.m000f52(this, p0);
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06003404 RID: 13316 RVA: 0x0011EA58 File Offset: 0x0011CC58
		internal override int p0003ff
		{
			get
			{
				return c0005d2.m00100b(this.p000212);
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x0011EA68 File Offset: 0x0011CC68
		internal override int p000400
		{
			get
			{
				return c0005d2.m00100c(this.p000212);
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06003406 RID: 13318 RVA: 0x0011EA78 File Offset: 0x0011CC78
		internal override int p000401
		{
			get
			{
				return c0005d2.m00100d(this.p000212);
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x0011EA88 File Offset: 0x0011CC88
		internal override int p0003ed
		{
			get
			{
				return this.p000212.p0003ed;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06003408 RID: 13320 RVA: 0x0011EA98 File Offset: 0x0011CC98
		internal override int p0003ee
		{
			get
			{
				return this.p000288.p000400;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06003409 RID: 13321 RVA: 0x0011EAA8 File Offset: 0x0011CCA8
		internal override int p0000e9
		{
			get
			{
				return this.p000212.p0000e9;
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x0600340A RID: 13322 RVA: 0x0011EAB8 File Offset: 0x0011CCB8
		internal override int p0000b3
		{
			get
			{
				if (this.p000212.p00045f != enum0005c2.f001ac2)
				{
					return this.p000288.p0000b3;
				}
				if (-2147483648 == base.p0000b3)
				{
					base.p0000b3 = c0005d2.m001014(this);
				}
				return base.p0000b3;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x0600340B RID: 13323 RVA: 0x0011EAF4 File Offset: 0x0011CCF4
		internal override int p000308
		{
			get
			{
				if (this.p00046c)
				{
					return 0;
				}
				if (this.p000212.p00045d != null)
				{
					return 0;
				}
				return c0005d2.m00100f(this, false);
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x0600340C RID: 13324 RVA: 0x0011EB18 File Offset: 0x0011CD18
		internal override int p0003ef
		{
			get
			{
				if (this.p000212.p00045f != enum0005c2.f001ac2)
				{
					return this.p000288.p0003ef;
				}
				return c0005d2.m001015(this);
			}
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x0011EB3C File Offset: 0x0011CD3C
		internal c000584 m000ff6()
		{
			c0005cd c0005cd = this;
			while (c0005cd != null && c0005cd.f001a3f == null)
			{
				c0005cd = c0005cd.p0003e8;
			}
			if (c0005cd != null)
			{
				return c0005cd.f001a3f as c000584;
			}
			return null;
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x0600340E RID: 13326 RVA: 0x0011EB70 File Offset: 0x0011CD70
		internal bool p00046c
		{
			get
			{
				return this.p000212.p0003ec;
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x0011EB80 File Offset: 0x0011CD80
		internal bool p00046d
		{
			get
			{
				return enum0005c2.f001ac2 == this.p000212.p00045f && (this.p000288.p000212 != this.p000212.p000212 || !this.p000288.p0003ea);
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x0011EBBC File Offset: 0x0011CDBC
		internal bool p00046e
		{
			get
			{
				return null != this.p000212.p00045d;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06003411 RID: 13329 RVA: 0x0011EBD0 File Offset: 0x0011CDD0
		internal bool p00046f
		{
			get
			{
				return this.p00046e && this.p000288.p0003e9;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06003412 RID: 13330 RVA: 0x0011EBE8 File Offset: 0x0011CDE8
		internal bool p0001bf
		{
			get
			{
				return this.p000212.p00045f != enum0005c2.f0000e3 && (this.p00046f || (this.p00046d && !this.p000288.p0003ea));
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x0011EC1C File Offset: 0x0011CE1C
		internal bool p000470
		{
			get
			{
				return this.p00046e && (this.p000212.p00045f == enum0005c2.f001ac3 || c0005d3.m001020(this.p000288));
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06003414 RID: 13332 RVA: 0x0011EC44 File Offset: 0x0011CE44
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					if (this.p00046c)
					{
						return null;
					}
					c0005f9 c0005f = c0005a8.m000fb4(this, false);
					if (!this.p00046c)
					{
						RectangleF p = c0005d2.m000f80(this);
						c0005f.p00048a = c0005f1.m001076(p);
						c00060a p2 = new c00060a(c0005f, this.p0003f9.p000434.p00043a);
						c00060c.m0010c9(p, c0005a8.m000fb3(this.p000212.p00022b.p000218), p2);
					}
					ArrayList c = c0005a8.m000fa8(this);
					ArrayList c2;
					ArrayList arrayList;
					c0005a8.m000fa9(this, out c2, out arrayList);
					arrayList.AddRange(c);
					arrayList.AddRange(c2);
					c0005f.m001073(arrayList.ToArray(typeof(c0005eb)) as c0005eb[]);
					base.p0003f6 = c0005f;
				}
				return base.p0003f6;
			}
		}
	}
}
