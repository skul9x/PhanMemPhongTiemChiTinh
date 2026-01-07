using System;
using System.Drawing;
using Aspose.Words.NS068;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x0200053D RID: 1341
	internal class c0005be : c000584
	{
		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x0600332F RID: 13103 RVA: 0x0011B138 File Offset: 0x00119338
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f001a39;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06003330 RID: 13104 RVA: 0x0011B13C File Offset: 0x0011933C
		internal override int p000193
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06003331 RID: 13105 RVA: 0x0011B144 File Offset: 0x00119344
		// (set) Token: 0x06003332 RID: 13106 RVA: 0x0011B154 File Offset: 0x00119354
		internal c000584 p0003fb
		{
			get
			{
				return (c000584)this.f001a3f;
			}
			set
			{
				this.f001a3f = value;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06003333 RID: 13107 RVA: 0x0011B160 File Offset: 0x00119360
		// (set) Token: 0x06003334 RID: 13108 RVA: 0x0011B170 File Offset: 0x00119370
		internal c000584 p0003fc
		{
			get
			{
				return (c000584)this.f001a40;
			}
			set
			{
				this.f001a40 = value;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x0011B17C File Offset: 0x0011937C
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x0011B18C File Offset: 0x0011938C
		internal c0005bd p000212
		{
			get
			{
				return (c0005bd)this.f000a35;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06003337 RID: 13111 RVA: 0x0011B198 File Offset: 0x00119398
		internal override int p0000b3
		{
			get
			{
				if (-2147483648 == base.p0000b3)
				{
					int num = Math.Max(0, this.p0003fc.p0003ee + this.p0003fc.p0003f0);
					if (num > this.p00045b)
					{
						c00057e c00057e = this.p0003fc;
						while (!c00057e.p0003e9)
						{
							c00057e = c00057e.m000f2a();
							num = Math.Max(0, c00057e.p0003ee + c00057e.p0003f0);
							if (num <= this.p00045b)
							{
								break;
							}
						}
					}
					base.p0000b3 = Math.Min(this.p00045b, num);
				}
				return base.p0000b3;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06003338 RID: 13112 RVA: 0x0011B228 File Offset: 0x00119428
		internal override int p0000e9
		{
			get
			{
				if (-2147483648 == base.p0000e9)
				{
					c000585 c = this.m000fca();
					base.p0000e9 = c.p000677;
				}
				return base.p0000e9;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x0011B25C File Offset: 0x0011945C
		internal override int p0003ed
		{
			get
			{
				if (-2147483648 == base.p0003ed)
				{
					c000585 c = this.m000fca();
					base.p0003ed = c.p000304;
				}
				return base.p0003ed;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x0600333A RID: 13114 RVA: 0x0011B290 File Offset: 0x00119490
		internal override int p0003ee
		{
			get
			{
				if (-2147483648 == base.p0003ee)
				{
					c000585 c = this.m000fca();
					base.p0003ee = (this.p000459 ? Math.Min(this.p00045c, c.p00022b.p00044a) : (c.p00022b.p000445 - Math.Min(this.p00045c, this.p0000b3 + c.p00022b.p00044b)));
				}
				return base.p0003ee;
			}
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0011B308 File Offset: 0x00119508
		private c000585 m000fca()
		{
			return (c000585)this.p000212.p000212.p000405.p000212.m000f4c(enum000582.f000f2b);
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x0011B32C File Offset: 0x0011952C
		// (set) Token: 0x0600333D RID: 13117 RVA: 0x0011B348 File Offset: 0x00119548
		internal int p00045b
		{
			get
			{
				if (-2147483648 == this.f001ac4)
				{
					this.m000fcb();
				}
				return this.f001ac4;
			}
			set
			{
				this.f001ac4 = value;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x0011B354 File Offset: 0x00119554
		// (set) Token: 0x0600333F RID: 13119 RVA: 0x0011B370 File Offset: 0x00119570
		internal int p00045c
		{
			get
			{
				if (-2147483648 == this.f001ac5)
				{
					this.m000fcb();
				}
				return this.f001ac5;
			}
			set
			{
				this.f001ac5 = value;
			}
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x0011B37C File Offset: 0x0011957C
		private void m000fcb()
		{
			c000585 c = this.m000fca();
			this.f001ac5 = (int)((float)c.p00022b.p000445 * 0.57f);
			this.f001ac4 = this.f001ac5 - Math.Max(0, this.p000459 ? c.p00022b.p00044a : c.p00022b.p00044b);
			this.f001ac4 = Math.Max(0, this.f001ac4);
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x0011B3F0 File Offset: 0x001195F0
		internal bool p000459
		{
			get
			{
				return this.p000212.p000212.p000459;
			}
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x0011B404 File Offset: 0x00119604
		internal override void m000f52(int p0)
		{
			if (!this.p0003f7)
			{
				return;
			}
			this.p0000b3 = int.MaxValue;
			for (c000584 c = this.p0003fb; c != null; c = (c000584)c.m000f29())
			{
				c.m000f52(p0);
			}
			this.p0000b3 = int.MinValue;
			this.p0003f7 = false;
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x0011B458 File Offset: 0x00119658
		internal override void m000f36()
		{
			base.m000f36();
			if (this.p0003f8.p000231 != null)
			{
				this.p0003f8.p000231.m000f36();
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x0011B480 File Offset: 0x00119680
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					c0005f9 c0005f = c0005a8.m000fb2(this, false);
					c0005f.p00048a = c0005f1.m001076(c000603.m00109b(this.p000459 ? new Rectangle(-c000584.f001a41, 0, 3 * c000584.f001a41, this.p0000b3) : new Rectangle(-c000584.f001a41, 0, 3 * c000584.f001a41, this.p0000b3)));
					base.p0003f6 = c0005f;
				}
				return base.p0003f6;
			}
		}

		// Token: 0x040026A1 RID: 9889
		private int f001ac4 = int.MinValue;

		// Token: 0x040026A2 RID: 9890
		private int f001ac5 = int.MinValue;
	}
}
