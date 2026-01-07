using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000514 RID: 1300
	internal class c00058f : c000592
	{
		// Token: 0x060030C2 RID: 12482 RVA: 0x001133F0 File Offset: 0x001115F0
		internal c00058f(c000589 context) : base(context)
		{
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060030C3 RID: 12483 RVA: 0x00113408 File Offset: 0x00111608
		// (set) Token: 0x060030C4 RID: 12484 RVA: 0x00113410 File Offset: 0x00111610
		internal bool p000684
		{
			get
			{
				return this.f001f59;
			}
			set
			{
				base.m000f60();
				this.f001f59 = value;
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x00113420 File Offset: 0x00111620
		// (set) Token: 0x060030C6 RID: 12486 RVA: 0x00113428 File Offset: 0x00111628
		internal bool p000685
		{
			get
			{
				return this.f001f5a;
			}
			set
			{
				base.m000f60();
				this.f001f5a = value;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060030C7 RID: 12487 RVA: 0x00113438 File Offset: 0x00111638
		// (set) Token: 0x060030C8 RID: 12488 RVA: 0x00113440 File Offset: 0x00111640
		internal bool p000686
		{
			get
			{
				return this.f001f5b;
			}
			set
			{
				base.m000f60();
				this.f001f5b = value;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060030C9 RID: 12489 RVA: 0x00113450 File Offset: 0x00111650
		// (set) Token: 0x060030CA RID: 12490 RVA: 0x00113458 File Offset: 0x00111658
		internal bool p000687
		{
			get
			{
				return this.f001f5c;
			}
			set
			{
				base.m000f60();
				this.f001f5c = value;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060030CB RID: 12491 RVA: 0x00113468 File Offset: 0x00111668
		// (set) Token: 0x060030CC RID: 12492 RVA: 0x00113470 File Offset: 0x00111670
		internal int p000688
		{
			get
			{
				return this.f001f5d;
			}
			set
			{
				base.m000f60();
				this.f001f5d = value;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060030CD RID: 12493 RVA: 0x00113480 File Offset: 0x00111680
		// (set) Token: 0x060030CE RID: 12494 RVA: 0x00113488 File Offset: 0x00111688
		internal bool p000689
		{
			get
			{
				return this.f001f5e;
			}
			set
			{
				base.m000f60();
				this.f001f5e = value;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x00113498 File Offset: 0x00111698
		// (set) Token: 0x060030D0 RID: 12496 RVA: 0x001134A0 File Offset: 0x001116A0
		internal bool p000301
		{
			get
			{
				return this.f001f5f;
			}
			set
			{
				base.m000f60();
				this.f001f5f = value;
			}
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x001134B0 File Offset: 0x001116B0
		internal static bool m0013d2(c000581 p0)
		{
			return p0.p0003f9.p000434.p00022b.p000684;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x001134C8 File Offset: 0x001116C8
		internal static bool m0013d3(c000581 p0)
		{
			return p0.p0003f9.p000434.p00022b.p000685;
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x001134E0 File Offset: 0x001116E0
		internal static int m0013d4(c000581 p0)
		{
			return p0.p0003f9.p000434.p00022b.p000688;
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x001134F8 File Offset: 0x001116F8
		internal static bool m0013d5(c000581 p0)
		{
			return p0.p0003f9.p000434.p00022b.p000686;
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x00113510 File Offset: 0x00111710
		internal static bool m0013d6(c000581 p0)
		{
			return p0.p0003f9.p000434.p00022b.p000687;
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x00113528 File Offset: 0x00111728
		internal static c00058f m000f62(c00058f p0)
		{
			if (p0 == null)
			{
				p0 = new c00058f(null);
			}
			if (p0.p000412)
			{
				p0.Key = new c000593(new object[0]);
			}
			return p0;
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060030D7 RID: 12503 RVA: 0x00113550 File Offset: 0x00111750
		protected internal override c000593 Key
		{
			get
			{
				if (base.Key == null)
				{
					base.Key = new c000593(new object[]
					{
						this.p000684,
						this.p000685,
						this.p000686,
						this.p000688,
						this.p000689,
						this.p000301,
						this.p000687
					});
				}
				return base.Key;
			}
		}

		// Token: 0x040025F9 RID: 9721
		private bool f001f59;

		// Token: 0x040025FA RID: 9722
		private bool f001f5a;

		// Token: 0x040025FB RID: 9723
		private bool f001f5b = true;

		// Token: 0x040025FC RID: 9724
		private bool f001f5c = true;

		// Token: 0x040025FD RID: 9725
		private int f001f5d;

		// Token: 0x040025FE RID: 9726
		private bool f001f5e;

		// Token: 0x040025FF RID: 9727
		private bool f001f5f;
	}
}
