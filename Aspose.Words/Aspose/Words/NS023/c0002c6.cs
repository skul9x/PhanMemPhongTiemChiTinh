using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B9 RID: 697
	internal class c0002c6
	{
		// Token: 0x06001862 RID: 6242 RVA: 0x000717B4 File Offset: 0x0006F9B4
		internal c0002c6(c000367 builder, i0001a4 context)
		{
			this.f00012d = builder;
			this.f000129 = context;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000717CC File Offset: 0x0006F9CC
		internal void m000131(int p0, object p1)
		{
			this.f000173++;
			switch (p0)
			{
			case 448:
				this.f000f0f = c000183.m0004ec((Color)p1);
				this.f000173--;
				return;
			case 449:
				this.f000f10 = c0002a1.m00088b(p1);
				return;
			case 450:
				this.f000f11 = c000183.m0004ec((Color)p1);
				return;
			case 451:
			case 473:
			case 474:
			case 475:
			case 481:
				this.f000173--;
				return;
			case 452:
				this.f000f12 = c000185.m000518((enum000295)p1);
				return;
			case 453:
			case 472:
			case 476:
			case 480:
			case 483:
			case 484:
			case 485:
			case 486:
			case 487:
			case 488:
			case 489:
			case 490:
			case 491:
			case 492:
			case 493:
			case 494:
			case 495:
			case 496:
			case 497:
			case 498:
			case 499:
			case 500:
			case 501:
			case 502:
				return;
			case 454:
				this.f000f13 = (string)p1;
				return;
			case 455:
			case 457:
			case 458:
			case 510:
				break;
			case 456:
			case 509:
				this.f000173--;
				return;
			case 459:
				if ((int)p1 > 0)
				{
					this.f000f14 = c0002a1.m000884(p1, enum0002a6.f000ce3);
				}
				this.f000173--;
				return;
			case 460:
			case 511:
				this.f000173--;
				return;
			case 461:
				this.f00072e = c000185.m00050e((ShapeLineStyle)p1);
				return;
			case 462:
				this.f000f15 = c000185.m00050a((DashStyle)p1);
				return;
			case 463:
				this.f000173--;
				return;
			case 464:
				this.f000f16 = c000185.m000516((ArrowType)p1);
				return;
			case 465:
				this.f000f17 = c000185.m000516((ArrowType)p1);
				return;
			case 466:
				this.f000f18 = c000185.m000512((ArrowWidth)p1);
				return;
			case 467:
				this.f000f19 = c000185.m000514((ArrowLength)p1);
				return;
			case 468:
				this.f000f1a = c000185.m000512((ArrowWidth)p1);
				return;
			case 469:
				this.f000f1b = c000185.m000514((ArrowLength)p1);
				return;
			case 470:
				this.f000f1c = c000185.m00050c((JoinStyle)p1);
				return;
			case 471:
				this.f000f1d = c000185.m000510((EndCap)p1);
				return;
			case 477:
			case 478:
			case 479:
			case 482:
				this.f000173--;
				return;
			case 503:
				this.f000173--;
				return;
			case 504:
			case 506:
				this.f000173--;
				return;
			case 505:
				this.f000f1e = c0002a1.m00088c(p1);
				this.f000173--;
				return;
			case 507:
				this.f000173--;
				return;
			case 508:
				this.f000f1f = c0002a1.m00088c(p1);
				this.f000173--;
				return;
			default:
				if (p0 == 4110)
				{
					this.f000174 = (byte[])p1;
					return;
				}
				if (p0 != 4121)
				{
					return;
				}
				break;
			}
			this.f000173--;
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x00071B0C File Offset: 0x0006FD0C
		internal void m000132()
		{
			this.f00012d.m000a3a("stroked", this.f000f1f);
			this.f00012d.m000a3a("strokecolor", this.f000f0f);
			this.f00012d.m000a3a("strokeweight", this.f000f14);
			this.f00012d.m000a3a("insetpen", this.f000f1e);
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x00071B74 File Offset: 0x0006FD74
		internal void m000006()
		{
			if (this.f000173 <= 0)
			{
				return;
			}
			this.f00012d.m000708("v:stroke");
			this.f00012d.m000a3a(this.f000129.p00012d, this.f000175);
			if (this.f000f13 != null || c0001c3.m00064e(this.f000175))
			{
				this.f00012d.m000710("o:title", this.f000f13);
			}
			this.f00012d.m000a3a("joinstyle", this.f000f1c);
			this.f00012d.m000a3a("dashstyle", this.f000f15);
			this.f00012d.m000a3a("linestyle", this.f00072e);
			this.f00012d.m000a3a("endcap", this.f000f1d);
			this.f00012d.m000a3a("startarrow", this.f000f16);
			this.f00012d.m000a3a("startarrowwidth", this.f000f18);
			this.f00012d.m000a3a("startarrowlength", this.f000f19);
			this.f00012d.m000a3a("endarrow", this.f000f17);
			this.f00012d.m000a3a("endarrowwidth", this.f000f1a);
			this.f00012d.m000a3a("endarrowlength", this.f000f1b);
			this.f00012d.m000a3a("opacity", this.f000f10);
			this.f00012d.m000a3a("color2", this.f000f11);
			this.f00012d.m000a3a("filltype", this.f000f12);
			this.f00012d.m000709();
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x00071D0C File Offset: 0x0006FF0C
		internal byte[] p00003d
		{
			get
			{
				return this.f000174;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x00071D14 File Offset: 0x0006FF14
		// (set) Token: 0x06001868 RID: 6248 RVA: 0x00071D1C File Offset: 0x0006FF1C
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

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x00071D28 File Offset: 0x0006FF28
		// (set) Token: 0x0600186A RID: 6250 RVA: 0x00071D30 File Offset: 0x0006FF30
		internal string p0001ec
		{
			get
			{
				return this.f000f1c;
			}
			set
			{
				if (!c0001c3.m00064e(this.f000f1c) && c0001c3.m00064e(value))
				{
					this.f000173++;
				}
				this.f000f1c = value;
			}
		}

		// Token: 0x0400175B RID: 5979
		private readonly c000367 f00012d;

		// Token: 0x0400175C RID: 5980
		private readonly i0001a4 f000129;

		// Token: 0x0400175D RID: 5981
		private int f000173;

		// Token: 0x0400175E RID: 5982
		private byte[] f000174;

		// Token: 0x0400175F RID: 5983
		private string f000175;

		// Token: 0x04001760 RID: 5984
		private string f000f0f;

		// Token: 0x04001761 RID: 5985
		private string f000f10;

		// Token: 0x04001762 RID: 5986
		private string f000f11;

		// Token: 0x04001763 RID: 5987
		private string f000f12;

		// Token: 0x04001764 RID: 5988
		private string f000f13;

		// Token: 0x04001765 RID: 5989
		private string f000f14;

		// Token: 0x04001766 RID: 5990
		private string f00072e;

		// Token: 0x04001767 RID: 5991
		private string f000f15;

		// Token: 0x04001768 RID: 5992
		private string f000f16;

		// Token: 0x04001769 RID: 5993
		private string f000f17;

		// Token: 0x0400176A RID: 5994
		private string f000f18;

		// Token: 0x0400176B RID: 5995
		private string f000f19;

		// Token: 0x0400176C RID: 5996
		private string f000f1a;

		// Token: 0x0400176D RID: 5997
		private string f000f1b;

		// Token: 0x0400176E RID: 5998
		private string f000f1c;

		// Token: 0x0400176F RID: 5999
		private string f000f1d;

		// Token: 0x04001770 RID: 6000
		private string f000f1e;

		// Token: 0x04001771 RID: 6001
		private string f000f1f;
	}
}
