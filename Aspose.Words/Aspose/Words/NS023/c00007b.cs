using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002A4 RID: 676
	internal class c00007b
	{
		// Token: 0x0600173B RID: 5947 RVA: 0x00064F70 File Offset: 0x00063170
		internal c00007b(ShapeBase shape, c000367 builder, i0001a4 context)
		{
			this.f00012d = builder;
			this.f00012c = shape;
			this.f000129 = context;
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x00064F90 File Offset: 0x00063190
		internal void m000131(int p0, object p1)
		{
			this.f000173++;
			switch (p0)
			{
			case 384:
				this.f000177 = c000185.m00052f((enum0001a9)p1);
				if ((enum0001a9)p1 == enum0001a9.f0008ed)
				{
					this.f000176 = true;
					return;
				}
				break;
			case 385:
				this.f000178 = c000183.m0004ec((Color)p1);
				this.f000173--;
				return;
			case 386:
				this.f000179 = c0002a1.m00088b(p1);
				return;
			case 387:
				this.f00017a = c000183.m0004ec((Color)p1);
				return;
			case 388:
				this.f00017b = c0002a1.m00088b(p1);
				return;
			case 389:
			case 390:
			case 392:
			case 393:
			case 394:
			case 406:
			case 413:
			case 416:
			case 417:
			case 418:
			case 419:
			case 420:
			case 421:
			case 423:
			case 424:
			case 425:
			case 426:
			case 427:
			case 428:
			case 429:
			case 430:
			case 431:
			case 432:
			case 433:
			case 434:
			case 435:
			case 436:
			case 437:
			case 438:
			case 439:
			case 440:
				break;
			case 391:
				this.f00017c = (string)p1;
				return;
			case 395:
				this.f00017d = c0002a1.m00088b(p1);
				return;
			case 396:
				this.f00017e = c0002a1.m000892(p1);
				return;
			case 397:
				this.f00017f = c0002a1.m00088b(p1);
				return;
			case 398:
				this.f000180 = c0002a1.m00088b(p1);
				return;
			case 399:
				this.f000181 = c0002a1.m00088b(p1);
				return;
			case 400:
				this.f000182 = c0002a1.m00088b(p1);
				return;
			case 401:
				this.f000183 = c0002a1.m00088b(p1);
				return;
			case 402:
				this.f000184 = c0002a1.m00088b(p1);
				return;
			case 403:
				this.f000185 = c0002a1.m00088b(p1);
				return;
			case 404:
				this.f000186 = c0002a1.m00088b(p1);
				return;
			case 405:
				this.f000187 = c000185.m00052b((enum0001aa)p1);
				return;
			case 407:
				this.f000188 = c0002a1.m00088e((c0002a4[])p1);
				return;
			case 408:
				this.f000189 = c0002a1.m00088b(p1);
				return;
			case 409:
				this.f00018a = c0002a1.m00088b(p1);
				return;
			case 410:
				this.f00018b = c0002a1.m00088b(p1);
				return;
			case 411:
				this.f00018c = c0002a1.m00088b(p1);
				return;
			case 412:
				if ((int)p1 == 1073741835)
				{
					this.f00018d = "linear sigma";
					return;
				}
				this.f00018d = "none";
				return;
			case 414:
				this.f000173--;
				return;
			case 415:
				this.f000173--;
				return;
			case 422:
				this.f000173--;
				return;
			case 441:
				if ((bool)p1)
				{
					this.f00018e = c0002a1.m00088c(p1);
					return;
				}
				this.f000173--;
				return;
			case 442:
				if ((bool)p1)
				{
					this.f00018f = c0002a1.m00088c(p1);
					return;
				}
				this.f000173--;
				break;
			case 443:
				this.f000190 = c0002a1.m00088c(p1);
				this.f000173--;
				return;
			case 444:
				this.f000191 = c0002a1.m00088c(p1);
				this.f000173--;
				return;
			case 445:
				this.f000192 = c0002a1.m00088c((bool)p1);
				this.f000173--;
				return;
			case 446:
				this.f000193 = c0002a1.m00088c(p1);
				this.f000173--;
				return;
			case 447:
				this.f000194 = c0002a1.m00088c(p1);
				return;
			default:
				if (p0 == 4111)
				{
					this.f000174 = (byte[])p1;
					return;
				}
				if (p0 != 4122)
				{
					return;
				}
				break;
			}
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x0006534C File Offset: 0x0006354C
		internal void m000132()
		{
			if (this.f00012c.ShapeType != ShapeType.Line)
			{
				this.f00012d.m000a3a("filled", this.f000190);
			}
			this.f00012d.m000a3a("fillcolor", this.f000178);
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0006538C File Offset: 0x0006358C
		internal void m000006()
		{
			if (this.f000173 <= 0)
			{
				return;
			}
			this.f00012d.m000708("v:fill");
			this.f00012d.m000a3a(this.f000129.p00012d, this.f000175);
			if (this.f000175 != null)
			{
				this.f00012d.m000710("o:title", this.f00017c);
			}
			this.f00012d.m000a3a("opacity", this.f000179);
			this.f00012d.m000a3a("color2", this.f00017a);
			this.f00012d.m000a3a("o:opacity2", this.f00017b);
			this.f00012d.m000a3a("aspect", this.f000187);
			this.f00012d.m000a43("origin", this.f000189, this.f00018a);
			this.f00012d.m000a43("position", this.f00018b, this.f00018c);
			this.f00012d.m000a3a("recolor", this.f00018e);
			this.f00012d.m000a3a("rotate", this.f00018f);
			this.f00012d.m000a3a("angle", this.f00017d);
			this.f00012d.m000a3a("colors", this.f000188);
			if (this.f00017f != null || this.f000180 != null)
			{
				this.f00012d.m000a43("focusposition", this.f00017f, this.f000180);
				this.f00012d.m000710("focussize", "");
			}
			this.f00012d.m000a3a("method", this.f00018d);
			this.f00012d.m000a3a("focus", this.f00017e);
			this.f00012d.m000a3a("type", this.f000177);
			this.f00012d.m000a3a("o:detectmouseclick", this.f000194);
			if (this.f000176)
			{
				this.f00012d.m000a37("o:fill", new object[]
				{
					"v:ext",
					"view",
					"type",
					"gradientCenter"
				});
			}
			this.f00012d.m000709();
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x000655BC File Offset: 0x000637BC
		internal byte[] p00003d
		{
			get
			{
				return this.f000174;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x000655C4 File Offset: 0x000637C4
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x000655CC File Offset: 0x000637CC
		internal string p00003e
		{
			get
			{
				return this.f000175;
			}
			set
			{
				this.f000175 = value;
			}
		}

		// Token: 0x04001632 RID: 5682
		private readonly c000367 f00012d;

		// Token: 0x04001633 RID: 5683
		private readonly ShapeBase f00012c;

		// Token: 0x04001634 RID: 5684
		private readonly i0001a4 f000129;

		// Token: 0x04001635 RID: 5685
		private int f000173;

		// Token: 0x04001636 RID: 5686
		private byte[] f000174;

		// Token: 0x04001637 RID: 5687
		private string f000175;

		// Token: 0x04001638 RID: 5688
		private bool f000176;

		// Token: 0x04001639 RID: 5689
		private string f000177;

		// Token: 0x0400163A RID: 5690
		private string f000178;

		// Token: 0x0400163B RID: 5691
		private string f000179;

		// Token: 0x0400163C RID: 5692
		private string f00017a;

		// Token: 0x0400163D RID: 5693
		private string f00017b;

		// Token: 0x0400163E RID: 5694
		private string f00017c;

		// Token: 0x0400163F RID: 5695
		private string f00017d;

		// Token: 0x04001640 RID: 5696
		private string f00017e;

		// Token: 0x04001641 RID: 5697
		private string f00017f;

		// Token: 0x04001642 RID: 5698
		private string f000180;

		// Token: 0x04001643 RID: 5699
		private string f000181;

		// Token: 0x04001644 RID: 5700
		private string f000182;

		// Token: 0x04001645 RID: 5701
		private string f000183;

		// Token: 0x04001646 RID: 5702
		private string f000184;

		// Token: 0x04001647 RID: 5703
		private string f000185;

		// Token: 0x04001648 RID: 5704
		private string f000186;

		// Token: 0x04001649 RID: 5705
		private string f000187;

		// Token: 0x0400164A RID: 5706
		private string f000188;

		// Token: 0x0400164B RID: 5707
		private string f000189;

		// Token: 0x0400164C RID: 5708
		private string f00018a;

		// Token: 0x0400164D RID: 5709
		private string f00018b;

		// Token: 0x0400164E RID: 5710
		private string f00018c;

		// Token: 0x0400164F RID: 5711
		private string f00018d;

		// Token: 0x04001650 RID: 5712
		private string f00018e;

		// Token: 0x04001651 RID: 5713
		private string f00018f;

		// Token: 0x04001652 RID: 5714
		private string f000190;

		// Token: 0x04001653 RID: 5715
		private string f000191;

		// Token: 0x04001654 RID: 5716
		private string f000192;

		// Token: 0x04001655 RID: 5717
		private string f000193;

		// Token: 0x04001656 RID: 5718
		private string f000194;
	}
}
