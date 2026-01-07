using System;
using Aspose.Words.NS012;
using Aspose.Words.Tables;

namespace Aspose.Words.NS019
{
	// Token: 0x0200027A RID: 634
	internal class c000068 : c00009f, i0001ab
	{
		// Token: 0x06001592 RID: 5522 RVA: 0x0005E308 File Offset: 0x0005C508
		static c000068()
		{
			c000068.f00173f.m000063(3010, 0);
			c000068.f00173f.m000063(3020, new c0001b8());
			c000068.f00173f.m000063(3030, CellMerge.None);
			c000068.f00173f.m000063(3040, CellMerge.None);
			c000068.f00173f.m000063(3050, TextOrientation.Horizontal);
			c000068.f00173f.m000063(3060, CellVerticalAlignment.Top);
			c000068.f00173f.m000063(3070, 0);
			c000068.f00173f.m000063(3080, 0);
			c000068.f00173f.m000063(3090, 0);
			c000068.f00173f.m000063(3100, 0);
			c000068.f00173f.m000063(3180, true);
			c000068.f00173f.m000063(3190, false);
			c000068.f00173f.m000063(3110, new Border());
			c000068.f00173f.m000063(3120, new Border());
			c000068.f00173f.m000063(3130, new Border());
			c000068.f00173f.m000063(3140, new Border());
			c000068.f00173f.m000063(3150, new Border());
			c000068.f00173f.m000063(3160, new Border());
			c000068.f00173f.m000063(3170, new Shading());
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0005E4B8 File Offset: 0x0005C6B8
		internal int m0013fa()
		{
			int num = this.p0000e9;
			if (num == 0 && !this.p0006b2)
			{
				c0001b8 p = this.p000030;
				if (p.p000105 && p.p0004a3 > 0)
				{
					num = p.p0004a3;
				}
				else
				{
					num = 1440;
				}
				this.p0000e9 = num;
			}
			return num;
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001595 RID: 5525 RVA: 0x0005E508 File Offset: 0x0005C708
		// (set) Token: 0x06001596 RID: 5526 RVA: 0x0005E51C File Offset: 0x0005C71C
		internal int p0000e9
		{
			get
			{
				return (int)base.m0006a1(3010);
			}
			set
			{
				this.SetAttr(3010, value);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x0005E530 File Offset: 0x0005C730
		// (set) Token: 0x06001598 RID: 5528 RVA: 0x0005E544 File Offset: 0x0005C744
		internal c0001b8 p000030
		{
			get
			{
				return (c0001b8)base.m0006a1(3020);
			}
			set
			{
				this.SetAttr(3020, value);
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x0005E554 File Offset: 0x0005C754
		// (set) Token: 0x0600159A RID: 5530 RVA: 0x0005E568 File Offset: 0x0005C768
		internal CellMerge p0000b7
		{
			get
			{
				return (CellMerge)base.m0006a1(3040);
			}
			set
			{
				this.SetAttr(3040, value);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x0005E57C File Offset: 0x0005C77C
		// (set) Token: 0x0600159C RID: 5532 RVA: 0x0005E590 File Offset: 0x0005C790
		internal CellMerge p0000b8
		{
			get
			{
				return (CellMerge)base.m0006a1(3030);
			}
			set
			{
				this.SetAttr(3030, value);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x0005E5A4 File Offset: 0x0005C7A4
		internal bool p0006b2
		{
			get
			{
				return this.p0000b7 == CellMerge.Previous || this.p0000b8 == CellMerge.Previous;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x0005E5BC File Offset: 0x0005C7BC
		internal TextOrientation p00058a
		{
			get
			{
				return (TextOrientation)base.m0006a1(3050);
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x0005E5D0 File Offset: 0x0005C7D0
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x0005E5E4 File Offset: 0x0005C7E4
		internal CellVerticalAlignment p0002ef
		{
			get
			{
				return (CellVerticalAlignment)base.m0006a1(3060);
			}
			set
			{
				this.SetAttr(3060, value);
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0005E5F8 File Offset: 0x0005C7F8
		internal bool p0006b3
		{
			get
			{
				return (bool)base.m0006a1(3180);
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x0005E60C File Offset: 0x0005C80C
		internal bool p0006b4
		{
			get
			{
				return (bool)base.m0006a1(3190);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x0005E620 File Offset: 0x0005C820
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x0005E634 File Offset: 0x0005C834
		internal int p00066e
		{
			get
			{
				return (int)base.m0006a1(3070);
			}
			set
			{
				this.SetAttr(3070, value);
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x0005E648 File Offset: 0x0005C848
		// (set) Token: 0x060015A6 RID: 5542 RVA: 0x0005E65C File Offset: 0x0005C85C
		internal int p000670
		{
			get
			{
				return (int)base.m0006a1(3080);
			}
			set
			{
				this.SetAttr(3080, value);
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0005E670 File Offset: 0x0005C870
		// (set) Token: 0x060015A8 RID: 5544 RVA: 0x0005E684 File Offset: 0x0005C884
		internal int p00066d
		{
			get
			{
				return (int)base.m0006a1(3090);
			}
			set
			{
				this.SetAttr(3090, value);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x0005E698 File Offset: 0x0005C898
		// (set) Token: 0x060015AA RID: 5546 RVA: 0x0005E6AC File Offset: 0x0005C8AC
		internal int p00066f
		{
			get
			{
				return (int)base.m0006a1(3100);
			}
			set
			{
				this.SetAttr(3100, value);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x0005E6C0 File Offset: 0x0005C8C0
		// (set) Token: 0x060015AC RID: 5548 RVA: 0x0005E6D4 File Offset: 0x0005C8D4
		internal Border p0000c4
		{
			get
			{
				return (Border)base.m0006ed(3110);
			}
			set
			{
				this.SetAttr(3110, value);
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x0005E6E4 File Offset: 0x0005C8E4
		// (set) Token: 0x060015AE RID: 5550 RVA: 0x0005E6F8 File Offset: 0x0005C8F8
		internal Border p0000c5
		{
			get
			{
				return (Border)base.m0006ed(3130);
			}
			set
			{
				this.SetAttr(3130, value);
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x0005E708 File Offset: 0x0005C908
		// (set) Token: 0x060015B0 RID: 5552 RVA: 0x0005E71C File Offset: 0x0005C91C
		internal Border p0000c6
		{
			get
			{
				return (Border)base.m0006ed(3120);
			}
			set
			{
				this.SetAttr(3120, value);
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060015B1 RID: 5553 RVA: 0x0005E72C File Offset: 0x0005C92C
		// (set) Token: 0x060015B2 RID: 5554 RVA: 0x0005E740 File Offset: 0x0005C940
		internal Border p0000c7
		{
			get
			{
				return (Border)base.m0006ed(3140);
			}
			set
			{
				this.SetAttr(3140, value);
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x0005E750 File Offset: 0x0005C950
		// (set) Token: 0x060015B4 RID: 5556 RVA: 0x0005E764 File Offset: 0x0005C964
		internal Border p0006b5
		{
			get
			{
				return (Border)base.m0006ed(3150);
			}
			set
			{
				this.SetAttr(3150, value);
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0005E774 File Offset: 0x0005C974
		// (set) Token: 0x060015B6 RID: 5558 RVA: 0x0005E788 File Offset: 0x0005C988
		internal Border p0006b6
		{
			get
			{
				return (Border)base.m0006ed(3160);
			}
			set
			{
				this.SetAttr(3160, value);
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0005E798 File Offset: 0x0005C998
		internal Shading p000218
		{
			get
			{
				return (Shading)base.m0006ed(3170);
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x0005E7AC File Offset: 0x0005C9AC
		protected override c000212 GetDefaults()
		{
			return c000068.f00173f;
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x0005E7B4 File Offset: 0x0005C9B4
		internal static object m0012dd(int p0)
		{
			return c000068.f00173f.m0006a1(p0);
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x0005E7C4 File Offset: 0x0005C9C4
		public object m0005b5(int p0)
		{
			return base.m0006ed(p0);
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x0005E7D0 File Offset: 0x0005C9D0
		public object m0005b6(int p0)
		{
			return base.m0006ee(p0);
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x0005E7DC File Offset: 0x0005C9DC
		public void m0005b7(int p0, object p1)
		{
			base.SetAttr(p0, p1);
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x0005E7E8 File Offset: 0x0005C9E8
		public void m0005b8()
		{
			base.ClearAttrs();
		}

		// Token: 0x04001577 RID: 5495
		internal int f001f97 = 1;

		// Token: 0x04001578 RID: 5496
		private static readonly c000068 f00173f = new c000068();
	}
}
