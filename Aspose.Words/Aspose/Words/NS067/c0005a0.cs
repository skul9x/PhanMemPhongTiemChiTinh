using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS027;
using Aspose.Words.NS068;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000520 RID: 1312
	internal class c0005a0 : c000584
	{
		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06003194 RID: 12692 RVA: 0x001160AC File Offset: 0x001142AC
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f000f32;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x001160B0 File Offset: 0x001142B0
		internal c00059f p000212
		{
			get
			{
				return this.f000a35 as c00059f;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06003196 RID: 12694 RVA: 0x001160C0 File Offset: 0x001142C0
		// (set) Token: 0x06003197 RID: 12695 RVA: 0x001160D0 File Offset: 0x001142D0
		internal c00057a p0003fb
		{
			get
			{
				return this.f001a3f as c00057a;
			}
			set
			{
				this.f001a3f = value;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06003198 RID: 12696 RVA: 0x001160DC File Offset: 0x001142DC
		// (set) Token: 0x06003199 RID: 12697 RVA: 0x001160EC File Offset: 0x001142EC
		internal c00057a p0003fc
		{
			get
			{
				return this.f001a40 as c00057a;
			}
			set
			{
				this.f001a40 = value;
			}
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x001160F8 File Offset: 0x001142F8
		internal override c00057e m000f2b()
		{
			if (this.p0003e8 != null)
			{
				return this.p0003e8;
			}
			c000581 f = this.p000212.f001725;
			if (f != null)
			{
				if (enum000582.f000a31 == f.p0003fa)
				{
					return f.p0003fb;
				}
				if (enum000582.f000f2c == f.p0003fa)
				{
					if (((c000583)f).f001a3d != null)
					{
						return ((c000583)f).f001a3d.p0003fb;
					}
					return null;
				}
			}
			return null;
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x00116160 File Offset: 0x00114360
		internal override c00057e m000f2c()
		{
			if (this.p00020b != null)
			{
				return this.p00020b;
			}
			c000581 f001a3b = this.p000212.f001a3b;
			if (f001a3b != null)
			{
				if (enum000582.f000a31 == f001a3b.p0003fa)
				{
					return f001a3b.p0003fc;
				}
				if (enum000582.f000f2c == f001a3b.p0003fa)
				{
					if ((f001a3b as c000583).f001a3e != null)
					{
						return (f001a3b as c000583).f001a3e.p0003fc;
					}
					return null;
				}
			}
			return null;
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x0600319C RID: 12700 RVA: 0x001161C8 File Offset: 0x001143C8
		// (set) Token: 0x0600319D RID: 12701 RVA: 0x001161D8 File Offset: 0x001143D8
		internal new c0005a0 p0003e8
		{
			get
			{
				return base.p0003e8 as c0005a0;
			}
			set
			{
				base.p0003e8 = value;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x0600319E RID: 12702 RVA: 0x001161E4 File Offset: 0x001143E4
		// (set) Token: 0x0600319F RID: 12703 RVA: 0x001161F4 File Offset: 0x001143F4
		internal new c0005a0 p00020b
		{
			get
			{
				return base.p00020b as c0005a0;
			}
			set
			{
				base.p00020b = value;
			}
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x00116200 File Offset: 0x00114400
		internal c00057a[] m000f7b(c00057a p0, c00057a p1)
		{
			if (p0 == null)
			{
				p0 = this.p0003fb;
			}
			ArrayList arrayList = new ArrayList();
			while (p0 != null && p1 != p0 && this == p0.p000288)
			{
				arrayList.Add(p0);
				p0 = p0.p0003e8;
			}
			return arrayList.ToArray(typeof(c00057a)) as c00057a[];
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060031A1 RID: 12705 RVA: 0x00116258 File Offset: 0x00114458
		// (set) Token: 0x060031A2 RID: 12706 RVA: 0x00116260 File Offset: 0x00114460
		internal int p000428
		{
			get
			{
				return this.f001a8d;
			}
			set
			{
				this.f001a8d = value;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x0011626C File Offset: 0x0011446C
		// (set) Token: 0x060031A4 RID: 12708 RVA: 0x00116274 File Offset: 0x00114474
		internal int p000429
		{
			get
			{
				return this.f001a8e;
			}
			set
			{
				this.f001a8e = value;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x00116280 File Offset: 0x00114480
		// (set) Token: 0x060031A6 RID: 12710 RVA: 0x00116288 File Offset: 0x00114488
		internal int p00042a
		{
			get
			{
				return this.f001a8f;
			}
			set
			{
				this.f001a8f = value;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x00116294 File Offset: 0x00114494
		// (set) Token: 0x060031A8 RID: 12712 RVA: 0x0011629C File Offset: 0x0011449C
		internal int p00023e
		{
			get
			{
				return this.f001a90;
			}
			set
			{
				this.f001a90 = value;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060031A9 RID: 12713 RVA: 0x001162A8 File Offset: 0x001144A8
		// (set) Token: 0x060031AA RID: 12714 RVA: 0x001162B0 File Offset: 0x001144B0
		internal bool p00042b
		{
			get
			{
				return this.f001a91;
			}
			set
			{
				this.f001a91 = value;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060031AB RID: 12715 RVA: 0x001162BC File Offset: 0x001144BC
		internal override int p000308
		{
			get
			{
				return this.p000428 + this.p000429;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060031AC RID: 12716 RVA: 0x001162CC File Offset: 0x001144CC
		// (set) Token: 0x060031AD RID: 12717 RVA: 0x001162D4 File Offset: 0x001144D4
		internal override int p0003ef
		{
			get
			{
				return this.f001a92;
			}
			set
			{
				this.f001a92 = value;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060031AE RID: 12718 RVA: 0x001162E0 File Offset: 0x001144E0
		internal override int p0003f0
		{
			get
			{
				return this.p0000b3;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060031AF RID: 12719 RVA: 0x001162E8 File Offset: 0x001144E8
		internal c000598 p00021f
		{
			get
			{
				if (!this.p000432 || this.p000426)
				{
					return c000598.f0014c8;
				}
				if (base.p0003e9 || !this.p000212.p000424)
				{
					return this.p000212.p00022b.p000452.get_p000013(BorderType.Top);
				}
				return this.p000212.p00022b.p000452.get_p000013(BorderType.Horizontal);
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x060031B0 RID: 12720 RVA: 0x00116350 File Offset: 0x00114550
		internal c000598 p000220
		{
			get
			{
				if (!base.p0003ec || this.p000212.p000426)
				{
					return c000598.f0014c8;
				}
				return this.p000212.p00022b.p000452.get_p000013(BorderType.Bottom);
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x060031B1 RID: 12721 RVA: 0x00116384 File Offset: 0x00114584
		internal int p00042c
		{
			get
			{
				if (this.p000212.p000425)
				{
					return c000603.m00109a(this.p000212.p00022b.p000452.get_p000013(BorderType.Horizontal).p0000d3);
				}
				return this.p000220.p0000e9;
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x060031B2 RID: 12722 RVA: 0x001163C0 File Offset: 0x001145C0
		// (set) Token: 0x060031B3 RID: 12723 RVA: 0x001163DC File Offset: 0x001145DC
		internal override int p0003ed
		{
			get
			{
				if (-2147483648 == base.p0003ed)
				{
					c0005a1.m000f8d(this);
				}
				return base.p0003ed;
			}
			set
			{
				base.p0003ed = value;
				if (this.p0003fc != null && -2147483648 != value && -2147483648 != this.p0003fc.p000666 && c0005a1.m000f90(this.p0003fc.p000238))
				{
					this.p0003fc.p000239 = this.p0000e9 - this.p0003fc.p0003ed;
					this.p0003fc.p0000e9 = int.MinValue;
				}
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x060031B4 RID: 12724 RVA: 0x00116454 File Offset: 0x00114654
		internal override int p0003ee
		{
			get
			{
				if (-2147483648 == base.p0003ee)
				{
					c0005a1.m000f8c(this);
				}
				return base.p0003ee;
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x00116470 File Offset: 0x00114670
		internal override int p0000e9
		{
			get
			{
				int num = this.f001a2f.p0000e9 - this.f001a2f.p000401 - this.p000212.p00022b.p0005d5;
				return base.p0000e9 = Math.Max(0, num - this.p0003ed);
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x060031B6 RID: 12726 RVA: 0x001164C0 File Offset: 0x001146C0
		internal int p000239
		{
			get
			{
				return this.p0003fc.p0003ed + this.p0003fc.p0000e9;
			}
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x001164DC File Offset: 0x001146DC
		internal void m00090b()
		{
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x001164E0 File Offset: 0x001146E0
		internal override void m000f35(c00057e.enum00057f p0)
		{
			this.m00090b();
			if (p0 == c00057e.enum00057f.f001a36 && c0005a1.m000f85(this))
			{
				p0 = c00057e.enum00057f.f001a35;
			}
			base.m000f35(p0);
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x00116500 File Offset: 0x00114700
		internal override void m000f52(int p0)
		{
			if (!this.p0003f7)
			{
				return;
			}
			c0005d9 c0005d = new c0005d9(this);
			c0005d.m000f52();
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x00116524 File Offset: 0x00114724
		internal override void m000f2e(c000584 p0)
		{
			if (this.f001a2f == null || this.f001a2f.p0000e9 != p0.p0000e9)
			{
				this.m000f36();
			}
			base.m000f2e(p0);
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x00116550 File Offset: 0x00114750
		internal override bool p0003f4
		{
			get
			{
				return null == this.p0003fc.p0003e8;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x00116560 File Offset: 0x00114760
		internal override bool p0003f5
		{
			get
			{
				return null == this.p0003fb.p00020b;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x00116570 File Offset: 0x00114770
		internal bool p00028b
		{
			get
			{
				return this.f001a2f.p0003e7 == enum000580.f000f2e;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x00116580 File Offset: 0x00114780
		internal bool p00042d
		{
			get
			{
				if (!this.p00028b)
				{
					return base.p0003ea;
				}
				c000584 f001a2f = this.f001a2f;
				for (;;)
				{
					if (enum000580.f000f2d == f001a2f.p0003e7)
					{
						if (enum000580.f000f31 == f001a2f.f001a2f.p0003e7)
						{
							break;
						}
						if (!f001a2f.p0003ea)
						{
							return false;
						}
					}
					f001a2f = f001a2f.f001a2f;
				}
				return f001a2f.p0003ea;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x001165D4 File Offset: 0x001147D4
		internal bool p00042e
		{
			get
			{
				if (!this.p00028b)
				{
					return base.p0003e9;
				}
				c000584 f001a2f = this.f001a2f;
				for (;;)
				{
					if (enum000580.f000f2d == f001a2f.p0003e7)
					{
						if (enum000580.f000f31 == f001a2f.f001a2f.p0003e7)
						{
							break;
						}
						if (!f001a2f.p0003e9)
						{
							return false;
						}
					}
					f001a2f = f001a2f.f001a2f;
				}
				return f001a2f.p0003e9;
			}
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x00116628 File Offset: 0x00114828
		internal c0005a0 m000f7c()
		{
			if (this.p0003fc.p0003e8 == null)
			{
				return null;
			}
			return this.p0003fc.p0003e8.p000288;
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x0011664C File Offset: 0x0011484C
		internal c0005a0 m000f7d()
		{
			if (this.p0003fb.p00020b == null)
			{
				return null;
			}
			return this.p0003fb.p00020b.p000288;
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x00116670 File Offset: 0x00114870
		internal int m000f7e()
		{
			if (!this.p0003fc.p0003f4)
			{
				return this.p0003fc.p0003e8.m000c31();
			}
			return this.p0003f8.p00001b;
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x0011669C File Offset: 0x0011489C
		internal override void m000f36()
		{
			base.m000f36();
			this.m000f7f();
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x001166AC File Offset: 0x001148AC
		internal void m000f7f()
		{
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x060031C5 RID: 12741 RVA: 0x001166B0 File Offset: 0x001148B0
		internal bool p000426
		{
			get
			{
				c00057a p = this.p000430;
				return p.p000238.p00040a;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x060031C6 RID: 12742 RVA: 0x001166D8 File Offset: 0x001148D8
		internal c00057a p00042f
		{
			get
			{
				return c0005a1.m000f92(this.p0003fc, this.p0003fb, this.p0003fc.p0003e8, false, false);
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060031C7 RID: 12743 RVA: 0x001166F8 File Offset: 0x001148F8
		internal c00057a p000430
		{
			get
			{
				return c0005a1.m000f92(this.p0003fb, this.p0003fb, this.p0003fc.p0003e8, true, false);
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060031C8 RID: 12744 RVA: 0x00116718 File Offset: 0x00114918
		internal bool p000431
		{
			get
			{
				c00057a c00057a = this.p0003fb;
				while (!(0 != c00057a.p000238) || !(21779 != c00057a.p000238) || !(21788 != c00057a.p000238))
				{
					if (c00057a == this.p0003fc)
					{
						return true;
					}
					c00057a = c00057a.p0003e8;
				}
				return false;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x00116784 File Offset: 0x00114984
		internal bool p000432
		{
			get
			{
				if (this.p000431)
				{
					return false;
				}
				c0005a0 p00020b = this.p00020b;
				while (p00020b != null && p00020b.p000431)
				{
					p00020b = p00020b.p00020b;
				}
				return null == p00020b;
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060031CA RID: 12746 RVA: 0x001167BC File Offset: 0x001149BC
		internal bool p00040b
		{
			get
			{
				return this.p0003fc.p000238.p00040b;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x001167DC File Offset: 0x001149DC
		internal bool p0001f9
		{
			get
			{
				return this.p00042f.p000238.p0001f9;
			}
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x001167FC File Offset: 0x001149FC
		internal RectangleF m000f80()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x00116804 File Offset: 0x00114A04
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null && (21577 != this.p000430.p000238 || this.p0003fb.p00020b == null || 21595 != this.p0003fb.p00020b.p000288.p00042f.p000238))
				{
					c0005db c0005db = new c0005db(this);
					new c0002d5(this, Point.Empty).m0005dd(c0005db);
					base.p0003f6 = c0005db.p0003f6;
				}
				return base.p0003f6;
			}
		}

		// Token: 0x060031CE RID: 12750 RVA: 0x0011689C File Offset: 0x00114A9C
		internal static c0005a0 m000f81(c0005a0 p0)
		{
			c0005a0 c0005a = p0;
			while (c0005a != null && !c0005a.p0003ea && !c0005a.p0003ec)
			{
				c0005a = c0005a.p0003e8;
			}
			return c0005a;
		}

		// Token: 0x04002647 RID: 9799
		private int f001a8d;

		// Token: 0x04002648 RID: 9800
		private int f001a8e;

		// Token: 0x04002649 RID: 9801
		private int f001a8f;

		// Token: 0x0400264A RID: 9802
		private int f001a90;

		// Token: 0x0400264B RID: 9803
		private bool f001a91;

		// Token: 0x0400264C RID: 9804
		private int f001a92 = int.MinValue;
	}
}
