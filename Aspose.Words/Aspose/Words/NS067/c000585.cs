using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200050C RID: 1292
	internal class c000585 : c000587
	{
		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x00111864 File Offset: 0x0010FA64
		// (set) Token: 0x06003019 RID: 12313 RVA: 0x00111874 File Offset: 0x0010FA74
		internal c0005a6 p000436
		{
			get
			{
				return this.f001f49 as c0005a6;
			}
			set
			{
				this.f001f49 = value;
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x00111880 File Offset: 0x0010FA80
		// (set) Token: 0x0600301B RID: 12315 RVA: 0x00111890 File Offset: 0x0010FA90
		internal c0005a6 p000437
		{
			get
			{
				return this.f001f4a as c0005a6;
			}
			set
			{
				this.f001f4a = value;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x0011189C File Offset: 0x0010FA9C
		// (set) Token: 0x0600301D RID: 12317 RVA: 0x001118AC File Offset: 0x0010FAAC
		internal c0005d4 p000614
		{
			get
			{
				return this.f001f4b as c0005d4;
			}
			set
			{
				this.f001f4b = value;
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x001118B8 File Offset: 0x0010FAB8
		// (set) Token: 0x0600301F RID: 12319 RVA: 0x001118C8 File Offset: 0x0010FAC8
		internal c0005d4 p000615
		{
			get
			{
				return this.f001f4c as c0005d4;
			}
			set
			{
				this.f001f4c = value;
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x001118D4 File Offset: 0x0010FAD4
		// (set) Token: 0x06003021 RID: 12321 RVA: 0x001118DC File Offset: 0x0010FADC
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001f4b;
			}
			set
			{
				this.f001f4b = value;
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x001118E8 File Offset: 0x0010FAE8
		// (set) Token: 0x06003023 RID: 12323 RVA: 0x001118F0 File Offset: 0x0010FAF0
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001f4c;
			}
			set
			{
				this.f001f4c = value;
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x001118FC File Offset: 0x0010FAFC
		// (set) Token: 0x06003025 RID: 12325 RVA: 0x0011190C File Offset: 0x0010FB0C
		internal c000585 p0003e8
		{
			get
			{
				return this.f001725 as c000585;
			}
			set
			{
				this.f001725 = value;
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x00111918 File Offset: 0x0010FB18
		// (set) Token: 0x06003027 RID: 12327 RVA: 0x00111928 File Offset: 0x0010FB28
		internal c000585 p00020b
		{
			get
			{
				return this.f001a3b as c000585;
			}
			set
			{
				this.f001a3b = value;
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06003028 RID: 12328 RVA: 0x00111934 File Offset: 0x0010FB34
		// (set) Token: 0x06003029 RID: 12329 RVA: 0x00111944 File Offset: 0x0010FB44
		internal new c0005a5 p000212
		{
			get
			{
				return base.p000212 as c0005a5;
			}
			set
			{
				base.p000212 = value;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x00111950 File Offset: 0x0010FB50
		// (set) Token: 0x0600302B RID: 12331 RVA: 0x00111960 File Offset: 0x0010FB60
		internal new c0005aa p00022b
		{
			get
			{
				return base.p00022b as c0005aa;
			}
			set
			{
				if (this.p000436 != null && this.p000436.p00003f)
				{
					this.p000436.m000071();
				}
				if (value != null && this.p00022b != null && value.p000443 == SectionStart.Continuous && value.p000443 != this.p00022b.p000443 && this.p00020b != null && this.p00020b.p000615 != null)
				{
					this.p00020b.p000615.m000f36();
				}
				base.p00022b = value;
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x001119E0 File Offset: 0x0010FBE0
		internal int p000304
		{
			get
			{
				return this.p00022b.p000446 + (this.p000212.p00022b.p000301 ? this.p00022b.p000454 : 0);
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x00111A10 File Offset: 0x0010FC10
		internal int p000306
		{
			get
			{
				return this.p00022b.p000448 + (this.p000212.p00022b.p000301 ? 0 : this.p00022b.p000454);
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x00111A40 File Offset: 0x0010FC40
		internal int p000677
		{
			get
			{
				return Math.Max(0, this.p000305 - this.p000304);
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x00111A58 File Offset: 0x0010FC58
		internal int p000307
		{
			get
			{
				return this.p00022b.p000445 - this.p00022b.p000449;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x00111A74 File Offset: 0x0010FC74
		internal int p000305
		{
			get
			{
				return this.p00022b.p000444 - this.p00022b.p000447;
			}
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x00111A90 File Offset: 0x0010FC90
		internal override void m000f41(c00057e p0, c00057e p1, c00057e p2, bool p3)
		{
			if (p2.p0003e7 == enum000580.f000f31)
			{
				base.m000f41(p0, p1, p2, p3);
				return;
			}
			if (p2.p0003e7 == enum000580.f000f30)
			{
				if (p1 == null && p0 == null)
				{
					p1 = this.m0013cc();
				}
				if (p1 == null && p0 == null)
				{
					p0 = this.m0013cb();
				}
				base.m000f42(p0, p1, p2, ref this.f001f49, ref this.f001f4a);
				this.p000212.m000f41(p0, p1, p2, p3);
			}
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x00111AFC File Offset: 0x0010FCFC
		internal override void m000f3e(c00057e p0)
		{
			if (p0.p0003e7 == enum000580.f000f30)
			{
				this.p000212.m000f3e(p0);
				if (p0.p0003e8 != null)
				{
					p0.p0003e8.p00020b = p0.p00020b;
				}
				if (p0.p00020b != null)
				{
					p0.p00020b.p0003e8 = p0.p0003e8;
				}
				if (p0 == this.p000436)
				{
					this.p000436 = this.p000436.p0003e8;
					if (this.p000436 != null && this != this.p000436.p000212)
					{
						this.p000436 = null;
					}
				}
				if (p0 == this.p000437)
				{
					this.p000437 = this.p000437.p00020b;
					if (this.p000437 != null && this != this.p000437.p000212)
					{
						this.p000437 = null;
					}
				}
				p0.f000a35 = null;
				return;
			}
			if (p0.p0003e7 == enum000580.f000f31)
			{
				c0005d4 c0005d = p0 as c0005d4;
				if (c0005d.p00047f)
				{
					c0005d4[] array = c0005d.m001023();
					if (this.p000614 == array[0])
					{
						this.p000614 = array[array.Length - 1].p0003e8;
					}
					if (this.p000615 == array[array.Length - 1])
					{
						this.p000615 = array[0].p00020b;
					}
					if (array[0].p00020b != null)
					{
						array[0].p00020b.p0003e8 = array[array.Length - 1].p0003e8;
					}
					if (array[array.Length - 1].p0003e8 != null)
					{
						array[array.Length - 1].p0003e8.p00020b = array[0].p00020b;
					}
					foreach (c0005d4 c0005d2 in array)
					{
						c0005d2.p000212 = null;
						c0005d2.p0003e8 = null;
						c0005d2.p00020b = null;
						c0005d2.f000a2e = null;
					}
				}
			}
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x00111CA8 File Offset: 0x0010FEA8
		internal override c000584 m000f32(c00057e p0)
		{
			if (p0.p0003e7 == enum000580.f000f30)
			{
				return null;
			}
			if (p0.p0003e7 == enum000580.f000f31)
			{
				return this.m0013c6(p0 as c0005d4);
			}
			return this.m0013c8(p0 as c000584);
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x00111CD8 File Offset: 0x0010FED8
		internal c000584 m0013c6(c0005d4 p0)
		{
			if (!p0.p000476)
			{
				return p0.f000a2e.p000288;
			}
			if (this.p000436 != null && this.p000436 == this.p000437 && this.p000436.p00003f)
			{
				return this.p000436;
			}
			c0005d4 c0005d = p0.m001022(true);
			c0005d4 c0005d2 = p0.m001021(true);
			c0005a6 c0005a = null;
			if (c0005d == null && c0005d2 == null)
			{
				c0005a = new c0005a6();
				this.m000f41(null, null, c0005a, true);
				return c0005a;
			}
			c000585.enum000586 @enum = this.m0013c7(c0005d, c0005d2);
			bool flag = (@enum & c000585.enum000586.f001a47) == c000585.enum000586.f001a3b;
			c000585.enum000586 enum2 = @enum & (c000585.enum000586)(-4);
			if (enum2 != c000585.enum000586.f001a44)
			{
				if (enum2 != c000585.enum000586.f000a1f)
				{
					if (enum2 == c000585.enum000586.f001a45)
					{
						c0005d.p000288.m000634(c0005d);
						c0005a = (flag ? c0005d.p000288 : c0005d2.p000288);
					}
				}
				else
				{
					c0005a = new c0005a6();
					if (!flag && c0005d2.p000288 != c0005d2.p000212.p000436)
					{
						this.m000f41(null, c0005d2.p000212.p000436, c0005a, true);
					}
					else
					{
						this.m000f41(flag ? c0005d.p000288 : null, flag ? null : c0005d2.p000288, c0005a, true);
					}
				}
			}
			else
			{
				c0005a = (flag ? c0005d.p000288 : c0005d2.p000288);
			}
			if (this.p000436 == null || this.p000436.p00020b == c0005a)
			{
				this.p000436 = c0005a;
			}
			if (this.p000437 == null || this.p000437.p0003e8 == c0005a)
			{
				this.p000437 = c0005a;
			}
			return c0005a;
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x00111E48 File Offset: 0x00110048
		private c000585.enum000586 m0013c7(c0005d4 p0, c0005d4 p1)
		{
			if (p0 == null && p1 == null)
			{
				throw new InvalidOperationException();
			}
			if (p1 == null)
			{
				if (this == p0.p000212 || !this.p000679)
				{
					return (c000585.enum000586)34;
				}
				return (c000585.enum000586)18;
			}
			else if (p0 == null)
			{
				if (this == p1.p000212 || !p1.p000212.p000679)
				{
					return (c000585.enum000586)33;
				}
				return (c000585.enum000586)17;
			}
			else
			{
				if (this == p0.p000212 && this == p1.p000212)
				{
					return (c000585.enum000586)34;
				}
				if (this != p0.p000212 && this != p1.p000212)
				{
					if (p0.p000288 == p1.p000288)
					{
						if (this.p000679)
						{
							return (c000585.enum000586)18;
						}
						return (c000585.enum000586)49;
					}
					else
					{
						if (this.p000679)
						{
							return (c000585.enum000586)18;
						}
						if (p1.p000212.p000679)
						{
							return (c000585.enum000586)17;
						}
						return (c000585.enum000586)34;
					}
				}
				else if (this != p0.p000212)
				{
					if (p0.p000288 == p1.p000288)
					{
						return (c000585.enum000586)50;
					}
					if (this.p000679)
					{
						return (c000585.enum000586)18;
					}
					return (c000585.enum000586)34;
				}
				else
				{
					if (p0.p000288 == p1.p000288)
					{
						return (c000585.enum000586)49;
					}
					if (p1.p000212.p000679)
					{
						return (c000585.enum000586)17;
					}
					return (c000585.enum000586)34;
				}
			}
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x00111F48 File Offset: 0x00110148
		internal c000584 m0013c8(c000584 p0)
		{
			if (this.p000614 == null)
			{
				return this.m0013c9();
			}
			return this.m0013ca(p0);
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x00111F60 File Offset: 0x00110160
		internal c000584 m0013c9()
		{
			int p00034e = this.p00022b.p00034e;
			c0005d4 c0005d = null;
			while (0 < p00034e--)
			{
				c0005d4 c0005d2 = new c0005d4();
				c0005d2.f000a2e = ((c0005d == null) ? c0005d2 : c0005d.f000a2e);
				this.m000f41(c0005d, null, c0005d2, true);
				c0005d = c0005d2;
			}
			return this.p000614;
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x00111FB0 File Offset: 0x001101B0
		internal c000584 m0013ca(c000584 p0)
		{
			c000584 c = this.m0013ce(p0);
			if (c == null)
			{
				c = this.m0013cd(p0);
			}
			if (c != null)
			{
				return c.f001a2f;
			}
			return this.p000614;
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x00111FE0 File Offset: 0x001101E0
		internal c0005a6 m0013cb()
		{
			c000585 p00020b = this.p00020b;
			while (p00020b != null && (p00020b.p000437 == null || this.p000436 == p00020b.p000437))
			{
				p00020b = p00020b.p00020b;
			}
			if (p00020b != null)
			{
				return p00020b.p000437;
			}
			return null;
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x00112024 File Offset: 0x00110224
		internal c0005a6 m0013cc()
		{
			c000585 p0003e = this.p0003e8;
			while (p0003e != null && (p0003e.p000436 == null || this.p000437 == p0003e.p000436))
			{
				p0003e = p0003e.p0003e8;
			}
			if (p0003e != null)
			{
				return p0003e.p000436;
			}
			return null;
		}

		// Token: 0x0600303B RID: 12347 RVA: 0x00112068 File Offset: 0x00110268
		internal c000584 m0013cd(c000584 p0)
		{
			c000584 c = p0;
			while (c != null)
			{
				c = (c.m000f2b() as c000584);
				if (c != null && c.f001a2f != null)
				{
					break;
				}
			}
			return c;
		}

		// Token: 0x0600303C RID: 12348 RVA: 0x00112094 File Offset: 0x00110294
		internal c000584 m0013ce(c000584 p0)
		{
			c000584 c = p0;
			while (c != null)
			{
				c = (c.m000f2c() as c000584);
				if (c != null && c.f001a2f != null)
				{
					break;
				}
			}
			return c;
		}

		// Token: 0x0600303D RID: 12349 RVA: 0x001120C0 File Offset: 0x001102C0
		internal c0005ad m0013cf(c0005a6 p0, bool p1)
		{
			StoryType p2 = p1 ? StoryType.PrimaryHeader : StoryType.PrimaryFooter;
			if (this.p00022b.p000455 && p0.p0003eb)
			{
				p2 = (p1 ? StoryType.FirstPageHeader : StoryType.FirstPageFooter);
			}
			else if (this.p000212.p00022b.p000689)
			{
				this.p000212.f001a98.m0008f8(p0);
				if (1 == (this.p000212.f001a98.p0001fe & 1))
				{
					p2 = (p1 ? StoryType.EvenPagesHeader : StoryType.EvenPagesFooter);
				}
			}
			return this.m0013cf(p2);
		}

		// Token: 0x0600303E RID: 12350 RVA: 0x00112140 File Offset: 0x00110340
		internal void m0013d0()
		{
			this.f001f4d = new c0005ad[4];
		}

		// Token: 0x0600303F RID: 12351 RVA: 0x00112150 File Offset: 0x00110350
		private c0005ad m0013cf(StoryType p0)
		{
			int num = p0 - StoryType.EvenPagesHeader;
			if (this.p000678[num] != null)
			{
				return this.p000678[num];
			}
			c0005ad c0005ad = null;
			c00057a p = ((c00059f)this.f001a3e).p000420;
			if (p.p00065f.m000f57(p0))
			{
				c0005ad = (this.p000678[num] = (c0005ad)p.p00065f.get_p000013(p0));
			}
			else if (!base.p0003eb)
			{
				c0005ad = this.p00020b.m0013cf(p0);
			}
			return this.p000678[num] = c0005ad;
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x001121D8 File Offset: 0x001103D8
		// (set) Token: 0x06003041 RID: 12353 RVA: 0x001121F4 File Offset: 0x001103F4
		internal c0005ad[] p000678
		{
			get
			{
				if (this.f001f4d == null)
				{
					this.f001f4d = new c0005ad[6];
				}
				return this.f001f4d;
			}
			set
			{
				this.f001f4d = value;
			}
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x00112200 File Offset: 0x00110400
		internal override c000581 m0000f3()
		{
			return new c000585
			{
				p00022b = this.p00022b
			};
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x00112220 File Offset: 0x00110420
		internal override bool p00003f
		{
			get
			{
				return this.p000614 == null && null == this.p000436;
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x00112238 File Offset: 0x00110438
		internal bool p000679
		{
			get
			{
				return !base.p0003eb && this.p00020b.p00022b.p000444 == this.p00022b.p000444 && this.p00020b.p00022b.p000445 == this.p00022b.p000445 && SectionStart.Continuous == this.p00022b.p000443;
			}
		}

		// Token: 0x06003045 RID: 12357 RVA: 0x0011229C File Offset: 0x0011049C
		internal override bool m000f46()
		{
			if (base.m000f46())
			{
				c0005dc.m000f46(this);
			}
			return false;
		}

		// Token: 0x04002590 RID: 9616
		private c00057e f001f49;

		// Token: 0x04002591 RID: 9617
		private c00057e f001f4a;

		// Token: 0x04002592 RID: 9618
		private c00057e f001f4b;

		// Token: 0x04002593 RID: 9619
		private c00057e f001f4c;

		// Token: 0x04002594 RID: 9620
		private c0005ad[] f001f4d;

		// Token: 0x0200050D RID: 1293
		private enum enum000586
		{
			// Token: 0x04002596 RID: 9622
			f0000e3,
			// Token: 0x04002597 RID: 9623
			f001a44 = 16,
			// Token: 0x04002598 RID: 9624
			f000a1f = 32,
			// Token: 0x04002599 RID: 9625
			f001a45 = 48,
			// Token: 0x0400259A RID: 9626
			f001a46 = 64,
			// Token: 0x0400259B RID: 9627
			f001725 = 1,
			// Token: 0x0400259C RID: 9628
			f001a3b,
			// Token: 0x0400259D RID: 9629
			f001a47
		}
	}
}
