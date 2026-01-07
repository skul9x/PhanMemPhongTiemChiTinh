using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS019
{
	// Token: 0x0200027F RID: 639
	internal class c0002e7 : DocumentVisitor
	{
		// Token: 0x060015E3 RID: 5603 RVA: 0x0005EC78 File Offset: 0x0005CE78
		internal void m000814(Table p0)
		{
			this.f00014e = p0;
			p0.Accept(this);
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x0005EC8C File Offset: 0x0005CE8C
		public override VisitorAction VisitTableStart(Table table)
		{
			if (table != this.f00014e)
			{
				return VisitorAction.SkipThisNode;
			}
			Row firstRow = table.FirstRow;
			if (firstRow == null)
			{
				return VisitorAction.SkipThisNode;
			}
			c000214 c = (c000214)firstRow.Document.Styles.m000c6f(firstRow.p0000ba.p0002ee, 11);
			this.f001e8a = c.m0012e2();
			this.f001e8b = c.m0012e4();
			this.f001e8c = c.m0012e6();
			this.f001e8d = c.m000c26();
			this.f001e8e = c.m000875();
			this.f001e6f = new Hashtable();
			foreach (object obj in c.p0005ba)
			{
				c000215 c2 = (c000215)obj;
				this.f001e6f[c2.p00000a] = c2;
			}
			this.f001e8f = this.f001e8a.p0006a2;
			this.f001e90 = this.f001e8a.p0006a3;
			enum000067 p0006a = firstRow.p0000ba.p0006a7;
			this.f001e91 = ((p0006a & enum000067.f00012e) != enum000067.f0000e3);
			this.f001e92 = ((p0006a & enum000067.f00012f) != enum000067.f0000e3);
			this.f001e93 = ((p0006a & enum000067.f000130) != enum000067.f0000e3);
			this.f001e94 = ((p0006a & enum000067.f000131) != enum000067.f0000e3);
			this.f001e95 = ((p0006a & enum000067.f000132) == enum000067.f0000e3 && this.f001e8f > 0);
			this.f001e96 = ((p0006a & enum000067.f000133) == enum000067.f0000e3 && this.f001e90 > 0);
			this.f0001c6 = 0;
			return VisitorAction.Continue;
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x0005EE34 File Offset: 0x0005D034
		public override VisitorAction VisitRowStart(Row row)
		{
			this.f001e97 = row.IsFirstRow;
			this.f0013ed = row.IsLastRow;
			if (this.f001e95)
			{
				this.f001e98 = c0002e7.m00130c(this.p0005fb, this.f001e8f);
				this.f001e99 = c0002e7.m00130d(this.p0005fb, this.f001e8f);
			}
			this.f0001cc = 0;
			this.f001e9a = false;
			this.f001e9b = false;
			c000066 c = new c000066();
			this.f001e8a.m0006ef(c);
			this.f001e8b.m0006ef(c);
			this.f001e9e.m000814(this, c);
			row.p0000ba.m0006ef(c);
			row.p0000ba = c;
			return VisitorAction.Continue;
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x0005EEE4 File Offset: 0x0005D0E4
		public override VisitorAction VisitRowEnd(Row row)
		{
			this.f0001c6++;
			return VisitorAction.Continue;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x0005EEF8 File Offset: 0x0005D0F8
		public override VisitorAction VisitCellStart(Cell cell)
		{
			this.f001e9a = cell.IsFirstCell;
			this.f001e9b = cell.IsLastCell;
			if (this.f001e96)
			{
				this.f001e9c = c0002e7.m00130c(this.p0005fc, this.f001e90);
				this.f001e9d = c0002e7.m00130d(this.p0005fc, this.f001e90);
			}
			c000068 c = new c000068();
			this.f001e8c.m0006ef(c);
			this.f001e9f.m000814(this, c);
			cell.p000180.m0006ef(c);
			cell.p000180 = c;
			this.f0001cc++;
			return VisitorAction.Continue;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0005EF94 File Offset: 0x0005D194
		private static bool m00130c(int p0, int p1)
		{
			int num = p0 / p1;
			return num * p1 == p0;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x0005EFAC File Offset: 0x0005D1AC
		private static bool m00130d(int p0, int p1)
		{
			int num = p0 / p1;
			return num * p1 + p1 - 1 == p0;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x0005EFC8 File Offset: 0x0005D1C8
		public override VisitorAction VisitParagraphStart(Paragraph paragraph)
		{
			if (paragraph.ParentNode.NodeType != NodeType.Cell)
			{
				return VisitorAction.SkipThisNode;
			}
			c00028a c00028a = new c00028a();
			this.f001e8d.m0006ef(c00028a);
			this.f001ea0.m000814(this, c00028a);
			paragraph.m000c62(c00028a, false);
			paragraph.p00017d = c00028a;
			return VisitorAction.Continue;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x0005F014 File Offset: 0x0005D214
		public override VisitorAction VisitRun(Run run)
		{
			c0001fe c0001fe = new c0001fe();
			this.f001e8e.m0006ef(c0001fe);
			this.f001ea1.m000814(this, c0001fe);
			run.m000876(c0001fe, false);
			run.p00017e = c0001fe;
			return VisitorAction.Continue;
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x0005F050 File Offset: 0x0005D250
		internal bool p0005ec
		{
			get
			{
				return this.f001e93 && this.f001e9a;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x0005F064 File Offset: 0x0005D264
		internal bool p0005ed
		{
			get
			{
				return this.f001e94 && this.f001e9b;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x0005F078 File Offset: 0x0005D278
		internal bool p0005ee
		{
			get
			{
				return this.f001e91 && this.f001e97;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x0005F08C File Offset: 0x0005D28C
		internal bool p0005ef
		{
			get
			{
				return this.f001e92 && this.f0013ed;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x0005F0A0 File Offset: 0x0005D2A0
		internal bool p0005f0
		{
			get
			{
				return this.f001e95 && !this.p0005ee && !this.p0005ef;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x0005F0C0 File Offset: 0x0005D2C0
		internal bool p0005f1
		{
			get
			{
				return this.f001e96 && !this.p0005ec && !this.p0005ed;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x0005F0E0 File Offset: 0x0005D2E0
		internal bool p0005f2
		{
			get
			{
				return this.f001e9a;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x0005F0E8 File Offset: 0x0005D2E8
		internal bool p0005f3
		{
			get
			{
				return this.f001e9b;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060015F4 RID: 5620 RVA: 0x0005F0F0 File Offset: 0x0005D2F0
		internal bool p0005f4
		{
			get
			{
				return this.f001e97;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x0005F0F8 File Offset: 0x0005D2F8
		internal bool p00028e
		{
			get
			{
				return this.f0013ed;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x0005F100 File Offset: 0x0005D300
		internal bool p0005f5
		{
			get
			{
				return this.f001e98;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x0005F108 File Offset: 0x0005D308
		internal bool p0005f6
		{
			get
			{
				return this.f001e99;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x0005F110 File Offset: 0x0005D310
		internal bool p0005f7
		{
			get
			{
				return this.f001e9c;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x0005F118 File Offset: 0x0005D318
		internal bool p0005f8
		{
			get
			{
				return this.f001e9d;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x0005F120 File Offset: 0x0005D320
		internal int p0005f9
		{
			get
			{
				return this.f001e8f;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x0005F128 File Offset: 0x0005D328
		internal int p0005fa
		{
			get
			{
				return this.f001e90;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x0005F130 File Offset: 0x0005D330
		private int p0005fb
		{
			get
			{
				if (!this.f001e91)
				{
					return this.f0001c6;
				}
				return this.f0001c6 - 1;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x0005F14C File Offset: 0x0005D34C
		private int p0005fc
		{
			get
			{
				if (!this.f001e93)
				{
					return this.f0001cc;
				}
				return this.f0001cc - 1;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x0005F168 File Offset: 0x0005D368
		internal enum0001b4 p0005fd
		{
			get
			{
				if (!c0001c3.m00063f((long)(this.p0005fb / this.f001e8f)))
				{
					return enum0001b4.f00090b;
				}
				return enum0001b4.f00090d;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x0005F190 File Offset: 0x0005D390
		internal enum0001b4 p0005fe
		{
			get
			{
				if (!c0001c3.m00063f((long)(this.p0005fc / this.f001e90)))
				{
					return enum0001b4.f00090c;
				}
				return enum0001b4.f00090e;
			}
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x0005F1B8 File Offset: 0x0005D3B8
		internal c000215 m00130e(enum0001b4 p0)
		{
			return (c000215)this.f001e6f[p0];
		}

		// Token: 0x04001585 RID: 5509
		private Table f00014e;

		// Token: 0x04001586 RID: 5510
		private c000066 f001e8a;

		// Token: 0x04001587 RID: 5511
		private c000066 f001e8b;

		// Token: 0x04001588 RID: 5512
		private c000068 f001e8c;

		// Token: 0x04001589 RID: 5513
		private c00028a f001e8d;

		// Token: 0x0400158A RID: 5514
		private c0001fe f001e8e;

		// Token: 0x0400158B RID: 5515
		private Hashtable f001e6f;

		// Token: 0x0400158C RID: 5516
		private int f001e8f;

		// Token: 0x0400158D RID: 5517
		private int f001e90;

		// Token: 0x0400158E RID: 5518
		private bool f001e91;

		// Token: 0x0400158F RID: 5519
		private bool f001e92;

		// Token: 0x04001590 RID: 5520
		private bool f001e93;

		// Token: 0x04001591 RID: 5521
		private bool f001e94;

		// Token: 0x04001592 RID: 5522
		private bool f001e95;

		// Token: 0x04001593 RID: 5523
		private bool f001e96;

		// Token: 0x04001594 RID: 5524
		private int f0001c6;

		// Token: 0x04001595 RID: 5525
		private bool f001e97;

		// Token: 0x04001596 RID: 5526
		private bool f0013ed;

		// Token: 0x04001597 RID: 5527
		private bool f001e98;

		// Token: 0x04001598 RID: 5528
		private bool f001e99;

		// Token: 0x04001599 RID: 5529
		private int f0001cc;

		// Token: 0x0400159A RID: 5530
		private bool f001e9a;

		// Token: 0x0400159B RID: 5531
		private bool f001e9b;

		// Token: 0x0400159C RID: 5532
		private bool f001e9c;

		// Token: 0x0400159D RID: 5533
		private bool f001e9d;

		// Token: 0x0400159E RID: 5534
		private readonly c0002e9 f001e9e = new c0002e9();

		// Token: 0x0400159F RID: 5535
		private readonly c0002eb f001e9f = new c0002eb();

		// Token: 0x040015A0 RID: 5536
		private readonly c0002ec f001ea0 = new c0002ec();

		// Token: 0x040015A1 RID: 5537
		private readonly c0002ed f001ea1 = new c0002ed();
	}
}
