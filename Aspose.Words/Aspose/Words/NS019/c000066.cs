using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.Tables;

namespace Aspose.Words.NS019
{
	// Token: 0x02000279 RID: 633
	internal class c000066 : c00009f, i00019f
	{
		// Token: 0x0600154A RID: 5450 RVA: 0x0005D954 File Offset: 0x0005BB54
		static c000066()
		{
			c000066.f00173f.m000063(4050, new Border());
			c000066.f00173f.m000063(4060, new Border());
			c000066.f00173f.m000063(4070, new Border());
			c000066.f00173f.m000063(4080, new Border());
			c000066.f00173f.m000063(4090, new Border());
			c000066.f00173f.m000063(4100, new Border());
			c000066.f00173f.m000063(4330, new Shading());
			c000066.f00173f.m000063(4005, 11);
			c000066.f00173f.m000063(4140, enum000067.f0000e3);
			c000066.f00173f.m000063(4230, new c0001b8());
			c000066.f00173f.m000063(4240, true);
			c000066.f00173f.m000063(4340, 0);
			c000066.f00173f.m000063(4999, 0);
			c000066.f00173f.m000063(4010, RowAlignment.Left);
			c000066.f00173f.m000063(4380, false);
			c000066.f00173f.m000063(4300, 0);
			c000066.f00173f.m000063(4310, 0);
			c000066.f00173f.m000063(4020, 0);
			c000066.f00173f.m000063(4320, 0);
			c000066.f00173f.m000063(4290, 0);
			c000066.f00173f.m000063(4110, HeightRule.Auto);
			c000066.f00173f.m000063(4120, 0);
			c000066.f00173f.m000063(4360, true);
			c000066.f00173f.m000063(4040, false);
			c000066.f00173f.m000063(4350, true);
			c000066.f00173f.m000063(4220, 0);
			c000066.f00173f.m000063(4280, 0);
			c000066.f00173f.m000063(4210, 0);
			c000066.f00173f.m000063(4270, 0);
			c000066.f00173f.m000063(4150, RelativeHorizontalPosition.Column);
			c000066.f00173f.m000063(4160, RelativeVerticalPosition.Paragraph);
			c000066.f00173f.m000063(4170, 0);
			c000066.f00173f.m000063(4190, 0);
			c000066.f00173f.m000063(4180, HorizontalAlignment.None);
			c000066.f00173f.m000063(4200, VerticalAlignment.None);
			c000066.f00173f.m000063(4500, 0);
			c000066.f00173f.m000063(4510, 0);
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x0005DC78 File Offset: 0x0005BE78
		// (set) Token: 0x0600154D RID: 5453 RVA: 0x0005DC8C File Offset: 0x0005BE8C
		internal int p0002ee
		{
			get
			{
				return (int)base.m0006a1(4005);
			}
			set
			{
				this.SetAttr(4005, value);
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x0005DCA0 File Offset: 0x0005BEA0
		internal int p0006a2
		{
			get
			{
				return (int)base.m0006a1(4500);
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x0005DCB4 File Offset: 0x0005BEB4
		internal int p0006a3
		{
			get
			{
				return (int)base.m0006a1(4510);
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x0005DCC8 File Offset: 0x0005BEC8
		internal static RowAlignment m0012ff(RowAlignment p0)
		{
			switch (p0)
			{
			case RowAlignment.Left:
				return RowAlignment.Right;
			case RowAlignment.Right:
				return RowAlignment.Left;
			}
			return p0;
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x0005DCF0 File Offset: 0x0005BEF0
		internal bool m0012fd(c000066 p0)
		{
			bool p0005e = this.p0005e7;
			bool p0005e2 = p0.p0005e7;
			return (!p0005e && !p0005e2) || (p0005e == p0005e2 && this.p0006ab == p0.p0006ab && this.p000324 == p0.p000324 && this.p000325 == p0.p000325 && this.p00031f == p0.p00031f && this.p000320 == p0.p000320 && this.p000322 == p0.p000322 && this.p0002ef == p0.p0002ef && this.p0006af == p0.p0006af && this.p0006ac == p0.p0006ac && this.p0006ae == p0.p0006ae && this.p0006ad == p0.p0006ad);
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0005DDCC File Offset: 0x0005BFCC
		internal bool p0006a4
		{
			get
			{
				return base.m000067(4050) || base.m000067(4060) || base.m000067(4070) || base.m000067(4080) || base.m000067(4090) || base.m000067(4100);
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0005DE28 File Offset: 0x0005C028
		internal Border p0000c4
		{
			get
			{
				return (Border)base.m0006ed(4050);
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0005DE3C File Offset: 0x0005C03C
		internal Border p0000c6
		{
			get
			{
				return (Border)base.m0006ed(4060);
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x0005DE50 File Offset: 0x0005C050
		internal Border p0000c5
		{
			get
			{
				return (Border)base.m0006ed(4070);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x0005DE64 File Offset: 0x0005C064
		internal Border p0000c7
		{
			get
			{
				return (Border)base.m0006ed(4080);
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x0005DE78 File Offset: 0x0005C078
		internal Border p0006a5
		{
			get
			{
				return (Border)base.m0006ed(4090);
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x0005DE8C File Offset: 0x0005C08C
		internal Border p0006a6
		{
			get
			{
				return (Border)base.m0006ed(4100);
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x0005DEA0 File Offset: 0x0005C0A0
		internal Shading p000218
		{
			get
			{
				return (Shading)base.m0006ed(4330);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x0005DEB4 File Offset: 0x0005C0B4
		internal enum000067 p0006a7
		{
			get
			{
				return (enum000067)base.m0006a1(4140);
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x0005DEC8 File Offset: 0x0005C0C8
		// (set) Token: 0x0600155C RID: 5468 RVA: 0x0005DEDC File Offset: 0x0005C0DC
		internal c0001b8 p000030
		{
			get
			{
				return (c0001b8)base.m0006a1(4230);
			}
			set
			{
				this.SetAttr(4230, value);
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x0005DEEC File Offset: 0x0005C0EC
		// (set) Token: 0x0600155E RID: 5470 RVA: 0x0005DF00 File Offset: 0x0005C100
		internal bool p0006a8
		{
			get
			{
				return (bool)base.m0006a1(4240);
			}
			set
			{
				this.SetAttr(4240, value);
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x0005DF14 File Offset: 0x0005C114
		internal RowAlignment p0005cb
		{
			get
			{
				return (RowAlignment)base.m0006a1(4010);
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x0005DF28 File Offset: 0x0005C128
		internal bool p000590
		{
			get
			{
				return (bool)base.m0006a1(4380);
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x0005DF3C File Offset: 0x0005C13C
		// (set) Token: 0x06001562 RID: 5474 RVA: 0x0005DF50 File Offset: 0x0005C150
		internal int p00066e
		{
			get
			{
				return (int)base.m0006a1(4300);
			}
			set
			{
				this.SetAttr(4300, value);
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x0005DF64 File Offset: 0x0005C164
		// (set) Token: 0x06001564 RID: 5476 RVA: 0x0005DF78 File Offset: 0x0005C178
		internal int p000670
		{
			get
			{
				return (int)base.m0006a1(4310);
			}
			set
			{
				this.SetAttr(4310, value);
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x0005DF8C File Offset: 0x0005C18C
		// (set) Token: 0x06001566 RID: 5478 RVA: 0x0005DFA0 File Offset: 0x0005C1A0
		internal int p00066d
		{
			get
			{
				return (int)base.m0006a1(4020);
			}
			set
			{
				this.SetAttr(4020, value);
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x0005DFB4 File Offset: 0x0005C1B4
		// (set) Token: 0x06001568 RID: 5480 RVA: 0x0005DFC8 File Offset: 0x0005C1C8
		internal int p00066f
		{
			get
			{
				return (int)base.m0006a1(4320);
			}
			set
			{
				this.SetAttr(4320, value);
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0005DFDC File Offset: 0x0005C1DC
		internal int p000268
		{
			get
			{
				return (int)base.m0006a1(4290);
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x0005DFF0 File Offset: 0x0005C1F0
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x0005E004 File Offset: 0x0005C204
		internal HeightRule p000674
		{
			get
			{
				return (HeightRule)base.m0006a1(4110);
			}
			set
			{
				this.SetAttr(4110, value);
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x0005E018 File Offset: 0x0005C218
		// (set) Token: 0x0600156D RID: 5485 RVA: 0x0005E02C File Offset: 0x0005C22C
		internal int p0000b3
		{
			get
			{
				return (int)base.m0006a1(4120);
			}
			set
			{
				this.SetAttr(4120, value);
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x0005E040 File Offset: 0x0005C240
		internal bool p0006a9
		{
			get
			{
				return (bool)base.m0006a1(4360);
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x0005E054 File Offset: 0x0005C254
		internal bool p0006aa
		{
			get
			{
				return (bool)base.m0006a1(4040);
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x0005E068 File Offset: 0x0005C268
		internal bool p0006ab
		{
			get
			{
				return (bool)base.m0006a1(4350);
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x0005E07C File Offset: 0x0005C27C
		internal int p0006ac
		{
			get
			{
				return (int)base.m0006a1(4220);
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x0005E090 File Offset: 0x0005C290
		internal int p0006ad
		{
			get
			{
				return (int)base.m0006a1(4280);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0005E0A4 File Offset: 0x0005C2A4
		internal int p0006ae
		{
			get
			{
				return (int)base.m0006a1(4270);
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x0005E0B8 File Offset: 0x0005C2B8
		internal int p0006af
		{
			get
			{
				return (int)base.m0006a1(4210);
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x0005E0CC File Offset: 0x0005C2CC
		internal bool p0005e1
		{
			get
			{
				return base.m000067(4150);
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x0005E0DC File Offset: 0x0005C2DC
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x0005E0F0 File Offset: 0x0005C2F0
		internal RelativeHorizontalPosition p000324
		{
			get
			{
				return (RelativeHorizontalPosition)base.m0006a1(4150);
			}
			set
			{
				this.SetAttr(4150, value);
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x0005E104 File Offset: 0x0005C304
		internal bool p0005e2
		{
			get
			{
				return base.m000067(4160);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0005E114 File Offset: 0x0005C314
		// (set) Token: 0x0600157A RID: 5498 RVA: 0x0005E128 File Offset: 0x0005C328
		internal RelativeVerticalPosition p000325
		{
			get
			{
				return (RelativeVerticalPosition)base.m0006a1(4160);
			}
			set
			{
				this.SetAttr(4160, value);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x0005E13C File Offset: 0x0005C33C
		internal bool p0005dc
		{
			get
			{
				return base.m000067(4170);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x0005E14C File Offset: 0x0005C34C
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x0005E160 File Offset: 0x0005C360
		internal int p00031f
		{
			get
			{
				return (int)base.m0006a1(4170);
			}
			set
			{
				this.SetAttr(4170, value);
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x0005E174 File Offset: 0x0005C374
		internal bool p0005dd
		{
			get
			{
				return base.m000067(4190);
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x0005E184 File Offset: 0x0005C384
		// (set) Token: 0x06001580 RID: 5504 RVA: 0x0005E198 File Offset: 0x0005C398
		internal int p000320
		{
			get
			{
				return (int)base.m0006a1(4190);
			}
			set
			{
				this.SetAttr(4190, value);
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x0005E1AC File Offset: 0x0005C3AC
		internal HorizontalAlignment p000322
		{
			get
			{
				return (HorizontalAlignment)base.m0006a1(4180);
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x0005E1C0 File Offset: 0x0005C3C0
		internal VerticalAlignment p0002ef
		{
			get
			{
				return (VerticalAlignment)base.m0006a1(4200);
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x0005E1D4 File Offset: 0x0005C3D4
		internal bool p0005e7
		{
			get
			{
				return (this.p0005e1 || this.p0005e2) && this.p0002ef != VerticalAlignment.Inline;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x0005E1F4 File Offset: 0x0005C3F4
		// (set) Token: 0x06001585 RID: 5509 RVA: 0x0005E208 File Offset: 0x0005C408
		internal int p0005d3
		{
			get
			{
				return (int)base.m0006a1(4340);
			}
			set
			{
				this.SetAttr(4340, value);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0005E21C File Offset: 0x0005C41C
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x0005E230 File Offset: 0x0005C430
		internal int p0006b0
		{
			get
			{
				return (int)base.m0006a1(4999);
			}
			set
			{
				this.SetAttr(4999, value);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x0005E244 File Offset: 0x0005C444
		internal c000069 p0006b1
		{
			get
			{
				return (c000069)base.m0006ed(4122);
			}
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0005E258 File Offset: 0x0005C458
		internal void m0013f7()
		{
			base.m000071(4122);
			c00026c p = base.p000577;
			if (p != null)
			{
				p.p0005ca.m000071(4122);
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0005E28C File Offset: 0x0005C48C
		internal static int m0013f8(c000066 p0, c000068 p1)
		{
			if (p1 != null && p1.m000067(3090))
			{
				return p1.p00066d;
			}
			return p0.p00066d;
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0005E2AC File Offset: 0x0005C4AC
		internal static int m0013f9(c000066 p0, c000068 p1)
		{
			return p0.p0005d3 + p0.p0006b0 - c000066.m0013f8(p0, p1);
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0005E2C4 File Offset: 0x0005C4C4
		protected override c000212 GetDefaults()
		{
			return c000066.f00173f;
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0005E2CC File Offset: 0x0005C4CC
		internal static object m0012dd(int p0)
		{
			return c000066.f00173f.m0006a1(p0);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0005E2DC File Offset: 0x0005C4DC
		public object m0005a7(int p0)
		{
			return base.m0006ed(p0);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0005E2E8 File Offset: 0x0005C4E8
		public object m0005a8(int p0)
		{
			return base.m0006ee(p0);
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0005E2F4 File Offset: 0x0005C4F4
		public void m0005a9(int p0, object p1)
		{
			base.SetAttr(p0, p1);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0005E300 File Offset: 0x0005C500
		public void m0005aa()
		{
			base.ClearAttrs();
		}

		// Token: 0x04001574 RID: 5492
		internal const int f001f95 = 108;

		// Token: 0x04001575 RID: 5493
		internal const int f001f96 = 1440;

		// Token: 0x04001576 RID: 5494
		private static readonly c000066 f00173f = new c000066();
	}
}
