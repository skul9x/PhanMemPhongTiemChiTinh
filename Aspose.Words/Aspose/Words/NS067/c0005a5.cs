using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS027;

namespace Aspose.Words.NS067
{
	// Token: 0x02000525 RID: 1317
	internal class c0005a5 : c000588
	{
		// Token: 0x06003208 RID: 12808 RVA: 0x00117B74 File Offset: 0x00115D74
		internal c0005a5(c0005ab storyMaster) : base(storyMaster)
		{
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06003209 RID: 12809 RVA: 0x00117B88 File Offset: 0x00115D88
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000f2a;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x0600320A RID: 12810 RVA: 0x00117B8C File Offset: 0x00115D8C
		// (set) Token: 0x0600320B RID: 12811 RVA: 0x00117B9C File Offset: 0x00115D9C
		internal c0005a6 p000436
		{
			get
			{
				return (c0005a6)this.p0003fb;
			}
			set
			{
				this.p0003fb = value;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x00117BA8 File Offset: 0x00115DA8
		// (set) Token: 0x0600320D RID: 12813 RVA: 0x00117BB8 File Offset: 0x00115DB8
		internal c0005a6 p000437
		{
			get
			{
				return (c0005a6)this.p0003fc;
			}
			set
			{
				this.p0003fc = value;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x0600320E RID: 12814 RVA: 0x00117BC4 File Offset: 0x00115DC4
		// (set) Token: 0x0600320F RID: 12815 RVA: 0x00117BCC File Offset: 0x00115DCC
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001a48;
			}
			set
			{
				this.f001a48 = (value as c0005a6);
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x00117BDC File Offset: 0x00115DDC
		// (set) Token: 0x06003211 RID: 12817 RVA: 0x00117BE4 File Offset: 0x00115DE4
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001a49;
			}
			set
			{
				this.f001a49 = (value as c0005a6);
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x00117BF4 File Offset: 0x00115DF4
		// (set) Token: 0x06003213 RID: 12819 RVA: 0x00117C04 File Offset: 0x00115E04
		internal c000585 p000438
		{
			get
			{
				return this.f001a3d as c000585;
			}
			set
			{
				this.f001a3d = value;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x00117C10 File Offset: 0x00115E10
		// (set) Token: 0x06003215 RID: 12821 RVA: 0x00117C20 File Offset: 0x00115E20
		internal c000585 p000439
		{
			get
			{
				return this.f001a3e as c000585;
			}
			set
			{
				this.f001a3e = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x00117C2C File Offset: 0x00115E2C
		// (set) Token: 0x06003217 RID: 12823 RVA: 0x00117C3C File Offset: 0x00115E3C
		internal new c00058f p00022b
		{
			get
			{
				return base.p00022b as c00058f;
			}
			set
			{
				base.p00022b = value;
				this.m000f48();
			}
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x00117C4C File Offset: 0x00115E4C
		internal override c000584 m000f32(c00057e p0)
		{
			return null;
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x00117C50 File Offset: 0x00115E50
		internal override void m000f41(c00057e p0, c00057e p1, c00057e p2, bool p3)
		{
			c0005a6 c0005a = p2 as c0005a6;
			if (this.p000436 == null || c0005a.p0003e8 == this.p000436)
			{
				this.p000436 = c0005a;
			}
			if (this.p000437 == null || c0005a.p00020b == this.p000437)
			{
				this.p000437 = c0005a;
			}
			if (c0005a.p0003e8 != null)
			{
				this.f001a98.m0008f8(c0005a.p0003e8);
				this.f001a98.Insert(c0005a, 1);
			}
			else
			{
				if (c0005a.p00020b != null)
				{
					this.f001a98.m0008f8(c0005a.p00020b);
				}
				this.f001a98.m0001d8(c0005a, 1);
			}
			base.m000f45();
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x00117CF8 File Offset: 0x00115EF8
		internal override void m000f3e(c00057e p0)
		{
			if (this.p000436 == p0)
			{
				this.p000436 = this.p000436.p0003e8;
			}
			if (this.p000437 == p0)
			{
				this.p000437 = this.p000437.p00020b;
			}
			if (this.f001a98.m0008f8(p0))
			{
				this.f001a98.Remove();
			}
			base.m000f45();
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x00117D5C File Offset: 0x00115F5C
		internal override void m000f4e(c000581 p0)
		{
			c000585 c = p0 as c000585;
			if (c.p0003e8 != null)
			{
				c.p0003e8.m000f45();
				if (c.p0003e8.p000436 != null)
				{
					c.p0003e8.p000436.m000f36();
				}
			}
			if (c.p000436 != null)
			{
				if (c.p000436.p00003f)
				{
					c.p000436.m000071();
				}
				else
				{
					this.p000436.p000212 = c.p0003e8;
				}
			}
			base.m000f4e(p0);
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x00117DDC File Offset: 0x00115FDC
		internal virtual c0005a6[] m000f9f(c0005a6 p0, c0005a6 p1)
		{
			if (p0 == null)
			{
				p0 = this.p000436;
			}
			ArrayList arrayList = new ArrayList();
			while (p0 != null)
			{
				arrayList.Add(p0);
				if (p0 == p1)
				{
					break;
				}
				p0 = p0.p0003e8;
			}
			return arrayList.ToArray(typeof(c0005a6)) as c0005a6[];
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x00117E28 File Offset: 0x00116028
		internal override c00057e[] m0008dc(c00057e p0, c00057e p1)
		{
			throw new InvalidOperationException("Use GetPages instead.");
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x00117E34 File Offset: 0x00116034
		internal c00057e m000fa0(int p0, enum000580 p1)
		{
			if (0 > p0 || p0 >= base.p00001b)
			{
				return null;
			}
			if (!base.p000407.m0008fa(p0))
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"GetPartAtOffset(",
					p0,
					") failed for ",
					p1,
					"."
				}));
			}
			c00057e c00057e = base.p000407.Current as c00057e;
			while (c00057e != null && c00057e.p0003e7 != p1)
			{
				c00057e = c00057e.f001a2f;
			}
			return c00057e;
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x00117EC4 File Offset: 0x001160C4
		internal c0005d4 m000fa1(int p0)
		{
			return this.m000fa0(p0, enum000580.f000f31) as c0005d4;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x00117ED4 File Offset: 0x001160D4
		internal c0005a6 m000fa2(int p0)
		{
			return this.m000fa0(p0, enum000580.f000f30) as c0005a6;
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x00117EE4 File Offset: 0x001160E4
		internal c0005a0 m000fa3(int p0)
		{
			return this.m000fa0(p0, enum000580.f000f32) as c0005a0;
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x00117EF4 File Offset: 0x001160F4
		internal c00057a m000fa4(int p0)
		{
			return this.m000fa0(p0, enum000580.f001a37) as c00057a;
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x00117F04 File Offset: 0x00116104
		internal void m000fa5()
		{
			for (c0005a6 c0005a = this.p000436; c0005a != null; c0005a = c0005a.p0003e8)
			{
				c0005a.p000440 = null;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x00117F2C File Offset: 0x0011612C
		// (set) Token: 0x06003225 RID: 12837 RVA: 0x00117F34 File Offset: 0x00116134
		internal override c0005a6 p000231
		{
			get
			{
				throw new InvalidOperationException();
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x00117F3C File Offset: 0x0011613C
		internal override bool p000406
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x00117F40 File Offset: 0x00116140
		// (set) Token: 0x06003228 RID: 12840 RVA: 0x00117FA4 File Offset: 0x001161A4
		public c0000ba p00043a
		{
			get
			{
				if (this.f001a99 == null)
				{
					this.f001a99 = new c0000ba();
					this.f001a99.p00007f = true;
					this.f001a99.p000080 = true;
					this.f001a99.p00007e = true;
					this.f001a99.p000083 = false;
					this.f001a99.p000085 = false;
				}
				return this.f001a99;
			}
			set
			{
				this.f001a99 = value;
			}
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x00117FB0 File Offset: 0x001161B0
		internal void m000f3c()
		{
			foreach (object obj in ((IEnumerable)this.f001a98))
			{
				c0005a6 p = (c0005a6)obj;
				c00057e.m000f3c(p);
			}
		}

		// Token: 0x04002656 RID: 9814
		private c0005a6 f001a48;

		// Token: 0x04002657 RID: 9815
		private c0005a6 f001a49;

		// Token: 0x04002658 RID: 9816
		internal readonly c0002ca f001a98 = new c0002ca();

		// Token: 0x04002659 RID: 9817
		private c0000ba f001a99;
	}
}
