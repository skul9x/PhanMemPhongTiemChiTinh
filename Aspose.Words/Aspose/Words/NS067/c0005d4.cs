using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using Aspose.Words.NS068;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000552 RID: 1362
	internal class c0005d4 : c000584
	{
		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x0600346E RID: 13422 RVA: 0x0012081C File Offset: 0x0011EA1C
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f000f31;
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x0600346F RID: 13423 RVA: 0x00120820 File Offset: 0x0011EA20
		// (set) Token: 0x06003470 RID: 13424 RVA: 0x00120830 File Offset: 0x0011EA30
		internal new c0005d4 p0003e8
		{
			get
			{
				return base.p0003e8 as c0005d4;
			}
			set
			{
				base.p0003e8 = value;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06003471 RID: 13425 RVA: 0x0012083C File Offset: 0x0011EA3C
		// (set) Token: 0x06003472 RID: 13426 RVA: 0x0012084C File Offset: 0x0011EA4C
		internal new c0005d4 p00020b
		{
			get
			{
				return base.p00020b as c0005d4;
			}
			set
			{
				base.p00020b = value;
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06003473 RID: 13427 RVA: 0x00120858 File Offset: 0x0011EA58
		// (set) Token: 0x06003474 RID: 13428 RVA: 0x00120868 File Offset: 0x0011EA68
		internal c000585 p000212
		{
			get
			{
				return this.f000a35 as c000585;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06003475 RID: 13429 RVA: 0x00120874 File Offset: 0x0011EA74
		// (set) Token: 0x06003476 RID: 13430 RVA: 0x00120884 File Offset: 0x0011EA84
		internal c0005a6 p000288
		{
			get
			{
				return this.f001a2f as c0005a6;
			}
			set
			{
				this.f001a2f = value;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06003477 RID: 13431 RVA: 0x00120890 File Offset: 0x0011EA90
		// (set) Token: 0x06003478 RID: 13432 RVA: 0x001208A0 File Offset: 0x0011EAA0
		internal c000584 p0003fb
		{
			get
			{
				return this.f001a3f as c000584;
			}
			set
			{
				this.f001a3f = value;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06003479 RID: 13433 RVA: 0x001208AC File Offset: 0x0011EAAC
		// (set) Token: 0x0600347A RID: 13434 RVA: 0x001208BC File Offset: 0x0011EABC
		internal c000584 p0003fc
		{
			get
			{
				return this.f001a40 as c000584;
			}
			set
			{
				this.f001a40 = value;
			}
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x001208C8 File Offset: 0x0011EAC8
		internal c0005d4 m001021(bool p0)
		{
			c0005d4 c0005d = this;
			while (c0005d != null && c0005d.f000a2e == this.f000a2e)
			{
				c0005d = c0005d.p0003e8;
			}
			if (c0005d == null && p0)
			{
				c000585 p0003e = this.p000212.p0003e8;
				while (p0003e != null && p0003e.p000614 == null)
				{
					p0003e = p0003e.p0003e8;
				}
				if (p0003e != null)
				{
					c0005d = p0003e.p000614;
				}
			}
			if (c0005d != null && c0005d.p000288 == null)
			{
				return c0005d.m001021(p0);
			}
			return c0005d;
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x00120938 File Offset: 0x0011EB38
		internal c0005d4 m001022(bool p0)
		{
			c0005d4 p00020b = this.f000a2e.p00020b;
			while (p00020b != null && p00020b != p00020b.f000a2e)
			{
				p00020b = p00020b.p00020b;
			}
			if (p00020b == null && p0 && this.p000212.p00020b != null)
			{
				c000585 p00020b2 = this.p000212.p00020b;
				while (p00020b2 != null && p00020b2.p000615 == null)
				{
					p00020b2 = p00020b2.p00020b;
				}
				if (p00020b2 != null)
				{
					p00020b = p00020b2.p000615.f000a2e;
				}
			}
			if (p00020b != null && p00020b.p000288 == null)
			{
				return p00020b.m001022(p0);
			}
			return p00020b;
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x001209BC File Offset: 0x0011EBBC
		internal override c00057e m000f29()
		{
			if (this.p0003e8 != null)
			{
				if (this.p0003e8.p000288 != this.p000288)
				{
					return null;
				}
				return this.p0003e8;
			}
			else
			{
				c0005d4 c0005d = this.m001021(true);
				if (c0005d != null && c0005d.p000288 == this.p000288)
				{
					return c0005d;
				}
				return null;
			}
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x00120A0C File Offset: 0x0011EC0C
		internal override c00057e m000f2a()
		{
			if (this.p00020b != null)
			{
				if (this.p00020b.p000288 != this.p000288)
				{
					return null;
				}
				return this.p00020b;
			}
			else
			{
				c0005d4 c0005d = this.m001022(true);
				if (c0005d != null && c0005d.p000288 == this.p000288)
				{
					return c0005d.m001024();
				}
				return null;
			}
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x00120A60 File Offset: 0x0011EC60
		internal override void m000f36()
		{
			if (!this.p000482 && !this.p0003f7 && this.p00020b != null && this.p00020b.p000478)
			{
				this.p00020b.m000f36();
			}
			base.m000f36();
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x00120A98 File Offset: 0x0011EC98
		internal bool p000474
		{
			get
			{
				return this.p0003e8 == null || this.p0003e8.f000a2e != this.f000a2e;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06003481 RID: 13441 RVA: 0x00120ABC File Offset: 0x0011ECBC
		internal bool p000475
		{
			get
			{
				return this.p00020b == null || this.p00020b.f000a2e != this.f000a2e;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06003482 RID: 13442 RVA: 0x00120AE0 File Offset: 0x0011ECE0
		internal bool p000476
		{
			get
			{
				return this.f000a2e == this;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06003483 RID: 13443 RVA: 0x00120AEC File Offset: 0x0011ECEC
		internal bool p000477
		{
			get
			{
				return this == this.p000288.p0003fb;
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x00120AFC File Offset: 0x0011ECFC
		// (set) Token: 0x06003485 RID: 13445 RVA: 0x00120B4C File Offset: 0x0011ED4C
		internal override int p0000b3
		{
			get
			{
				if (base.p0000b3 == -2147483648)
				{
					base.p0000b3 = (this.p000476 ? (this.p000288.p000307 - this.p0003ee) : this.f000a2e.p0000b3);
				}
				return base.p0000b3;
			}
			set
			{
				if (this.p000476)
				{
					c0005d4 p0003e = this.p0003e8;
					while (p0003e != null && p0003e.f000a2e == this)
					{
						p0003e.p0000b3 = value;
						p0003e = p0003e.p0003e8;
					}
				}
				base.p0000b3 = value;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x00120B8C File Offset: 0x0011ED8C
		// (set) Token: 0x06003487 RID: 13447 RVA: 0x00120BEC File Offset: 0x0011EDEC
		internal override int p0003ee
		{
			get
			{
				if (base.p0003ee == -2147483648)
				{
					if (this.f000a2e == this.f000a2e.p000288.p00043e)
					{
						base.p0003ee = this.p000288.p000306;
					}
					else
					{
						c0005d4 c0005d = this.m001022(true);
						base.p0003ee = c0005d.p000174;
					}
				}
				return base.p0003ee;
			}
			set
			{
				if (this.p000476)
				{
					c0005d4 p0003e = this.p0003e8;
					while (p0003e != null && p0003e.f000a2e == this)
					{
						p0003e.p0003ee = value;
						p0003e = p0003e.p0003e8;
					}
				}
				base.p0003ee = value;
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06003488 RID: 13448 RVA: 0x00120C2C File Offset: 0x0011EE2C
		// (set) Token: 0x06003489 RID: 13449 RVA: 0x00120C80 File Offset: 0x0011EE80
		internal override int p0003ed
		{
			get
			{
				if (-2147483648 == base.p0003ed)
				{
					base.p0003ed = (this.p000476 ? this.p000212.p000304 : (this.p00020b.p000173 + this.p00020b.m000eeb()));
				}
				return base.p0003ed;
			}
			set
			{
				base.p0003ed = value;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x0600348A RID: 13450 RVA: 0x00120C8C File Offset: 0x0011EE8C
		// (set) Token: 0x0600348B RID: 13451 RVA: 0x00120CC0 File Offset: 0x0011EEC0
		internal override int p0000e9
		{
			get
			{
				if (-2147483648 == base.p0000e9)
				{
					base.p0000e9 = this.p000212.p00022b.p00044f[this.m000fcd()];
				}
				return base.p0000e9;
			}
			set
			{
				base.p0000e9 = value;
			}
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x00120CCC File Offset: 0x0011EECC
		internal int m000fcd()
		{
			c0005d4 p0003e = this.f000a2e;
			int num = 0;
			while (this != p0003e)
			{
				p0003e = p0003e.p0003e8;
				num++;
			}
			return num;
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x00120CF4 File Offset: 0x0011EEF4
		internal int m000eeb()
		{
			if (this.p0003e8 != null && !this.p0003e8.p000476)
			{
				return this.p000212.p00022b.p00044e[this.m000fcd()];
			}
			return 0;
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x00120D24 File Offset: 0x0011EF24
		// (set) Token: 0x0600348F RID: 13455 RVA: 0x00120D2C File Offset: 0x0011EF2C
		internal bool p000478
		{
			get
			{
				return this.f001aea;
			}
			set
			{
				this.f001aea = value;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06003490 RID: 13456 RVA: 0x00120D38 File Offset: 0x0011EF38
		internal bool p000479
		{
			get
			{
				return this.p000212.p000615.f000a2e == this.f000a2e;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x00120D54 File Offset: 0x0011EF54
		internal bool p00047a
		{
			get
			{
				return this.p000212.p000614.f000a2e == this.f000a2e;
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x00120D70 File Offset: 0x0011EF70
		internal bool p00047b
		{
			get
			{
				return this.p000212.p0003e8 != null && this.p000212.p0003e8.p000679 && this.p000479;
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x00120D9C File Offset: 0x0011EF9C
		internal bool p00047c
		{
			get
			{
				if (this.p00047b)
				{
					c0005d4 p0003e = this.f000a2e;
					while (p0003e != null && p0003e.f000a2e == this.f000a2e)
					{
						if (!p0003e.p00003f)
						{
							c0005a0 c0005a = p0003e.p0003fc as c0005a0;
							if (c0005a != null)
							{
								c00057a p00042f = c0005a.p00042f;
								if (p00042f.p000238.p0001f3)
								{
									return true;
								}
								if (p00042f.p000238.p00040b)
								{
									return false;
								}
							}
						}
						p0003e = p0003e.p0003e8;
					}
				}
				return false;
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x00120E18 File Offset: 0x0011F018
		internal bool p00047d
		{
			get
			{
				return this.p000288.p00043e == this.f000a2e;
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x00120E30 File Offset: 0x0011F030
		internal bool p00047e
		{
			get
			{
				return this.p000288.p00043f == this.f000a2e;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x00120E48 File Offset: 0x0011F048
		internal bool p00047f
		{
			get
			{
				c0005d4 p0003e = this.f000a2e;
				while (p0003e != null && p0003e.f000a2e == this.f000a2e)
				{
					if (p0003e.p0003fb != null || p0003e.p0003fc != null)
					{
						return false;
					}
					p0003e = p0003e.p0003e8;
				}
				return true;
			}
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x00120E8C File Offset: 0x0011F08C
		internal c0005d4[] m001023()
		{
			ArrayList arrayList = new ArrayList();
			c0005d4 p0003e = this.f000a2e;
			while (p0003e != null && p0003e.f000a2e == this.f000a2e)
			{
				arrayList.Add(p0003e);
				p0003e = p0003e.p0003e8;
			}
			return arrayList.ToArray(typeof(c0005d4)) as c0005d4[];
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06003498 RID: 13464 RVA: 0x00120EE0 File Offset: 0x0011F0E0
		internal bool p000480
		{
			get
			{
				c0005d4 p0003e = this.f000a2e;
				while (p0003e != null && p0003e.f000a2e == this.f000a2e)
				{
					if (p0003e.p0003f7)
					{
						return true;
					}
					p0003e = p0003e.p0003e8;
				}
				return false;
			}
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x00120F1C File Offset: 0x0011F11C
		internal c0005d4 m001024()
		{
			c0005d4 c0005d = this;
			while (c0005d != null && !c0005d.p000474)
			{
				c0005d = c0005d.p0003e8;
			}
			return c0005d;
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x00120F40 File Offset: 0x0011F140
		internal override void m000f53(c00057e p0, c000584 p1)
		{
			c0005d4 c0005d = p1 as c0005d4;
			this.f001ae8 = (c0005d.f000a2e == this.f000a2e);
			base.m000f53(p0, p1);
			this.f001ae8 = false;
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x00120F78 File Offset: 0x0011F178
		internal override void m000071()
		{
			if (!this.f001ae8)
			{
				base.m000071();
			}
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x00120F88 File Offset: 0x0011F188
		internal c0005a0 m001025()
		{
			c000584 c = this.p0003fb;
			while (c != null && enum000580.f000f32 != c.p0003e7)
			{
				c = (c.f001a3f as c000584);
			}
			return c as c0005a0;
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x00120FBC File Offset: 0x0011F1BC
		internal c0005a0 m001026()
		{
			c000584 c = this.p0003fc;
			while (c != null && enum000580.f000f32 != c.p0003e7)
			{
				c = (c.f001a3f as c000584);
				c = (c.f001a40 as c000584);
				if (c == null)
				{
					break;
				}
			}
			return c as c0005a0;
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x0600349E RID: 13470 RVA: 0x00121000 File Offset: 0x0011F200
		internal bool p000481
		{
			get
			{
				return this.p000474 || null == this.p0003e8.p0003fb;
			}
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x0012101C File Offset: 0x0011F21C
		internal c000584 m000ff6()
		{
			c0005d4 c0005d = this;
			while (c0005d != null && c0005d.p0003fb == null)
			{
				c0005d = c0005d.p0003e8;
			}
			if (c0005d != null)
			{
				return c0005d.p0003fb;
			}
			return null;
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x0012104C File Offset: 0x0011F24C
		internal static int m001027(c0005d4 p0, c0005a0 p1)
		{
			if (p0.p0003fb == null)
			{
				return 0;
			}
			if (p1 != null)
			{
				if (p1.p00028b)
				{
					return -1;
				}
				if (p1.f001a2f != p0)
				{
					p1 = null;
				}
			}
			int num = 0;
			for (c00057e c00057e = p0.p0003fb; c00057e != null; c00057e = c00057e.m000f29())
			{
				if (enum000580.f000f2d != c00057e.p0003e7)
				{
					num++;
				}
				if (c00057e == p1)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060034A1 RID: 13473 RVA: 0x001210A4 File Offset: 0x0011F2A4
		internal override int p000193
		{
			get
			{
				if (!this.p00003f)
				{
					return this.p0003fb.p000193;
				}
				if (this.p0003e8 != null)
				{
					return this.p0003e8.p000193;
				}
				c0005d4 c0005d = this.m001021(true);
				if (c0005d != null)
				{
					return c0005d.p000193;
				}
				return this.p000212.p000212.p00001b;
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060034A2 RID: 13474 RVA: 0x001210FC File Offset: 0x0011F2FC
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					c0005f9 c0005f = new c0005f9();
					ArrayList c = c0005a8.m000fa8(this);
					ArrayList c2;
					ArrayList arrayList;
					c0005a8.m000fa9(this, out c2, out arrayList);
					arrayList.AddRange(c);
					arrayList.AddRange(c2);
					int num = c0005d4.m001029(this);
					c0005eb c0005eb = c0005d4.m001028(this, num);
					if (c0005eb != null)
					{
						arrayList.Add(c0005eb);
						num += c000603.m00109a(2f);
					}
					Rectangle p = new Rectangle(-num, 0, this.p0000e9 + num + c0005d4.m00102a(this), this.p0000b3);
					c0005a8.m000fad(c0005f, p);
					c0005a8.m000600(c0005f, this.p0003ed, this.p0003ee);
					foreach (object obj in arrayList)
					{
						c0005eb c0005eb2 = (c0005eb)obj;
						c0005eb2.p000212 = null;
					}
					c0005f.m001073(arrayList.ToArray(typeof(c0005eb)) as c0005eb[]);
					base.p0003f6 = c0005f;
				}
				return base.p0003f6;
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060034A3 RID: 13475 RVA: 0x0012121C File Offset: 0x0011F41C
		// (set) Token: 0x060034A4 RID: 13476 RVA: 0x00121224 File Offset: 0x0011F424
		internal bool p000482
		{
			get
			{
				return this.f001ae9;
			}
			set
			{
				this.f001ae9 = value;
				if (this.p000476)
				{
					c0005d4 p0003e = this.p0003e8;
					while (p0003e != null && !p0003e.p000476)
					{
						p0003e.f001ae9 = value;
						p0003e = p0003e.p0003e8;
					}
				}
			}
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x00121264 File Offset: 0x0011F464
		internal static c0005f1 m001028(c0005d4 p0, int p1)
		{
			if (p0.p00003f || p0.p000475 || !p0.p000212.p00022b.p00044d)
			{
				return null;
			}
			int x = -p1;
			int num = 0;
			int num2 = c0005d4.m00102b(p0.f000a2e);
			c0005f1 c0005f = c0005f1.m001077(c000603.m00109b(new Point(x, num)), c000603.m00109b(new Point(x, num + num2)));
			c0005f.p000111 = Pens.Black;
			return c0005f;
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x001212D4 File Offset: 0x0011F4D4
		internal static int m001029(c0005d4 p0)
		{
			if (!p0.p000475)
			{
				return p0.p000212.p00022b.p00044e[p0.p00020b.m000fcd()] / 2;
			}
			return p0.p0003ed;
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x00121304 File Offset: 0x0011F504
		internal static int m00102a(c0005d4 p0)
		{
			if (!p0.p000474)
			{
				return p0.p000212.p00022b.p00044e[p0.m000fcd()] / 2;
			}
			return p0.p000288.p0000e9 - p0.p000173;
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x0012133C File Offset: 0x0011F53C
		internal static int m00102b(c0005d4 p0)
		{
			int num = 0;
			c0005d4[] array = p0.m001023();
			foreach (c0005d4 c0005d in array)
			{
				if (!c0005d.p00003f)
				{
					c000584 c = c0005d.p0003fc;
					c0005a0 c0005a = c as c0005a0;
					if (c0005a != null && c0005a1.m000f90(c0005a.p0003fb.p000238))
					{
						c = (c000584)c.m000f2a();
					}
					if (c != null)
					{
						num = Math.Max(num, c.p0003ee + c.p0003ef);
					}
				}
			}
			return num;
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x001213C4 File Offset: 0x0011F5C4
		[Conditional("TEST")]
		internal static void m00102c(c0005d4 p0)
		{
			if (p0 != null && p0.p000212 != null)
			{
				c0005d4 c0005d = p0;
				while (c0005d != null && c0005d.f000a2e == p0)
				{
					c0005d = c0005d.p0003e8;
				}
			}
		}

		// Token: 0x040026E8 RID: 9960
		internal c0005d4 f000a2e;

		// Token: 0x040026E9 RID: 9961
		internal bool f001ae8;

		// Token: 0x040026EA RID: 9962
		private bool f001ae9;

		// Token: 0x040026EB RID: 9963
		private bool f001aea;
	}
}
