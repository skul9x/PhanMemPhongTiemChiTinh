using System;
using System.Drawing;
using Aspose.Words.NS014;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B7 RID: 695
	internal class c0002c4
	{
		// Token: 0x0600184D RID: 6221 RVA: 0x00070218 File Offset: 0x0006E418
		internal c0002c4(c000367 builder)
		{
			this.f00012d = builder;
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x00070228 File Offset: 0x0006E428
		internal void m000131(int p0, object p1)
		{
			if (p1 is bool)
			{
				if (p0 != 703)
				{
					switch (p0)
					{
					case 763:
					case 765:
					case 766:
						goto IL_30;
					}
					if ((bool)p1)
					{
						this.f000173++;
						goto IL_6E;
					}
					goto IL_6E;
				}
				IL_30:
				if (!(bool)p1)
				{
					this.f000173++;
				}
			}
			else
			{
				this.f000173++;
			}
			IL_6E:
			switch (p0)
			{
			case 640:
				this.f000ed2 = c0002a1.m00088b(p1);
				return;
			case 641:
				this.f000ed3 = c0002a1.m00088b(p1);
				return;
			case 642:
				this.f000ed4 = c0002a1.m000885(p1);
				return;
			case 643:
				this.f000ed5 = c0002a1.m000886(p1);
				return;
			case 644:
				this.f000ed6 = c0002a1.m000886(p1);
				return;
			case 645:
				this.f000ed7 = c0002a1.m000886(p1);
				return;
			case 646:
				this.f000ed8 = c000185.m00051a((enum000298)p1);
				return;
			case 647:
				this.f000ed9 = c000183.m0004ec((Color)p1);
				return;
			case 648:
			case 649:
			case 650:
			case 651:
			case 652:
			case 653:
				break;
			default:
				switch (p0)
				{
				case 700:
					this.f000eda = c0002a1.m00088c(p1, false);
					return;
				case 701:
					this.f000edb = c0002a1.m00088c(p1, false);
					return;
				case 702:
					this.f000edc = c0002a1.m00088c(p1);
					return;
				case 703:
					this.f000edd = c0002a1.m00088c(p1, true);
					return;
				case 704:
					this.f000ede = c0002a1.m00088b(p1);
					return;
				case 705:
					this.f000edf = c0002a1.m00088b(p1);
					return;
				case 706:
					this.f000ee0 = c0002a1.m000885(p1);
					return;
				case 707:
					this.f000ee1 = c0002a1.m000885(p1);
					return;
				case 708:
					this.f000ee2 = c0002a1.m000885(p1);
					return;
				case 709:
					this.f000ee3 = c0002a1.m00088b(p1);
					return;
				case 710:
					this.f000ee4 = c0002a1.m00088b(p1);
					return;
				case 711:
					this.f000ee5 = c0002a1.m00088b(p1);
					return;
				case 712:
					this.f000ee6 = c0002a1.m000887(p1);
					return;
				case 713:
					this.f000ee7 = c000185.m00051c((enum000299)p1);
					return;
				case 714:
					this.f000ee8 = c0002a1.m00088b(p1);
					return;
				case 715:
					this.f000ee9 = c0002a1.m000887(p1);
					return;
				case 716:
					this.f000eea = c0002a1.m000887(p1);
					return;
				case 717:
					this.f000eeb = c0002a1.m000887(p1);
					break;
				case 718:
					this.f000eec = c0002a1.m00088b(p1);
					return;
				case 719:
					this.f000eed = c0002a1.m00088b(p1);
					return;
				case 720:
					this.f000eee = c0002a1.m00088b(p1);
					return;
				case 721:
					this.f000eef = c0002a1.m000892(p1);
					return;
				case 722:
					this.f000ef0 = c0002a1.m00088b(p1);
					return;
				case 723:
					this.f000ef1 = c0002a1.m000885(p1);
					return;
				case 724:
					this.f000ef2 = c0002a1.m000885(p1);
					return;
				case 725:
					this.f000ef3 = c0002a1.m000885(p1);
					return;
				case 726:
					this.f000ef4 = c0002a1.m00088b(p1);
					return;
				case 727:
					this.f000ef5 = c0002a1.m000885(p1);
					return;
				case 728:
					this.f000ef6 = c0002a1.m000885(p1);
					return;
				case 729:
					this.f000ef7 = c0002a1.m000885(p1);
					return;
				case 730:
					this.f000ef8 = c0002a1.m00088b(p1);
					return;
				case 731:
				case 732:
				case 733:
				case 734:
				case 735:
				case 736:
				case 737:
				case 738:
				case 739:
				case 740:
				case 741:
				case 742:
				case 743:
				case 744:
				case 745:
				case 746:
				case 747:
				case 748:
				case 749:
				case 750:
				case 751:
				case 752:
				case 753:
				case 754:
				case 755:
				case 756:
				case 757:
				case 758:
				case 759:
				case 760:
				case 761:
				case 762:
					break;
				case 763:
					this.f000ef9 = c0002a1.m00088c(p1, true);
					return;
				case 764:
					this.f000efa = c0002a1.m00088c(p1, false);
					return;
				case 765:
					if (!(bool)p1)
					{
						this.f000efb = "perspective";
						return;
					}
					break;
				case 766:
					this.f000efc = c0002a1.m00088c(p1, true);
					return;
				case 767:
					this.f000efd = c0002a1.m00088c(p1, false);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x00070664 File Offset: 0x0006E864
		internal void m000006()
		{
			if (this.f000173 <= 0)
			{
				return;
			}
			this.f00012d.m000708("o:extrusion");
			this.f00012d.m000a3a("v:ext", "view");
			this.f00012d.m000a3a("specularity", this.f000ed2);
			this.f00012d.m000a3a("diffusity", this.f000ed3);
			this.f00012d.m000a3a("shininess", this.f000ed4);
			this.f00012d.m000a3a("edge", this.f000ed5);
			this.f00012d.m000a3a("foredepth", this.f000ed6);
			this.f00012d.m000a3a("backdepth", this.f000ed7);
			this.f00012d.m000a3a("plane", this.f000ed8);
			this.f00012d.m000a3a("color", this.f000ed9);
			this.f00012d.m000a3a("on", this.f000eda);
			this.f00012d.m000a3a("metal", this.f000edb);
			this.f00012d.m000a3a("lightface", this.f000edd);
			this.f00012d.m000a43("rotationangle", this.f000edf, this.f000ede);
			this.f00012d.m000a43("orientation", this.f000ee0, this.f000ee1, this.f000ee2);
			this.f00012d.m000a3a("orientationangle", this.f000ee3);
			this.f00012d.m000a43("rotationcenter", this.f000ee4, this.f000ee5, this.f000ee6);
			this.f00012d.m000a3a("render", this.f000ee7);
			this.f00012d.m000a3a("facet", this.f000ee8);
			this.f00012d.m000a43("viewpoint", this.f000ee9, this.f000eea, this.f000eeb);
			this.f00012d.m000a43("viewpointorigin", this.f000eec, this.f000eed);
			this.f00012d.m000a3a("skewangle", this.f000eee);
			this.f00012d.m000a3a("skewamt", this.f000eef);
			this.f00012d.m000a3a("brightness", this.f000ef0);
			this.f00012d.m000a43("lightposition", this.f000ef1, this.f000ef2, this.f000ef3);
			this.f00012d.m000a3a("lightlevel", this.f000ef4);
			this.f00012d.m000a43("lightposition2", this.f000ef5, this.f000ef6, this.f000ef7);
			this.f00012d.m000a3a("lightlevel2", this.f000ef8);
			this.f00012d.m000a3a("lockrotationcenter", this.f000ef9);
			this.f00012d.m000a3a("autorotationcenter", this.f000efa);
			this.f00012d.m000a3a("type", this.f000efb);
			this.f00012d.m000a3a("lightharsh", this.f000efc);
			this.f00012d.m000a3a("lightharsh2", this.f000efd);
			this.f00012d.m000709();
		}

		// Token: 0x04001718 RID: 5912
		private c000367 f00012d;

		// Token: 0x04001719 RID: 5913
		private int f000173;

		// Token: 0x0400171A RID: 5914
		private string f000ed2;

		// Token: 0x0400171B RID: 5915
		private string f000ed3;

		// Token: 0x0400171C RID: 5916
		private string f000ed4;

		// Token: 0x0400171D RID: 5917
		private string f000ed5;

		// Token: 0x0400171E RID: 5918
		private string f000ed6;

		// Token: 0x0400171F RID: 5919
		private string f000ed7;

		// Token: 0x04001720 RID: 5920
		private string f000ed8;

		// Token: 0x04001721 RID: 5921
		private string f000ed9;

		// Token: 0x04001722 RID: 5922
		private string f000eda;

		// Token: 0x04001723 RID: 5923
		private string f000edb;

		// Token: 0x04001724 RID: 5924
		private string f000edc;

		// Token: 0x04001725 RID: 5925
		private string f000edd;

		// Token: 0x04001726 RID: 5926
		private string f000ede;

		// Token: 0x04001727 RID: 5927
		private string f000edf;

		// Token: 0x04001728 RID: 5928
		private string f000ee0;

		// Token: 0x04001729 RID: 5929
		private string f000ee1;

		// Token: 0x0400172A RID: 5930
		private string f000ee2;

		// Token: 0x0400172B RID: 5931
		private string f000ee3;

		// Token: 0x0400172C RID: 5932
		private string f000ee4;

		// Token: 0x0400172D RID: 5933
		private string f000ee5;

		// Token: 0x0400172E RID: 5934
		private string f000ee6;

		// Token: 0x0400172F RID: 5935
		private string f000ee7;

		// Token: 0x04001730 RID: 5936
		private string f000ee8;

		// Token: 0x04001731 RID: 5937
		private string f000ee9;

		// Token: 0x04001732 RID: 5938
		private string f000eea;

		// Token: 0x04001733 RID: 5939
		private string f000eeb;

		// Token: 0x04001734 RID: 5940
		private string f000eec;

		// Token: 0x04001735 RID: 5941
		private string f000eed;

		// Token: 0x04001736 RID: 5942
		private string f000eee;

		// Token: 0x04001737 RID: 5943
		private string f000eef;

		// Token: 0x04001738 RID: 5944
		private string f000ef0;

		// Token: 0x04001739 RID: 5945
		private string f000ef1;

		// Token: 0x0400173A RID: 5946
		private string f000ef2;

		// Token: 0x0400173B RID: 5947
		private string f000ef3;

		// Token: 0x0400173C RID: 5948
		private string f000ef4;

		// Token: 0x0400173D RID: 5949
		private string f000ef5;

		// Token: 0x0400173E RID: 5950
		private string f000ef6;

		// Token: 0x0400173F RID: 5951
		private string f000ef7;

		// Token: 0x04001740 RID: 5952
		private string f000ef8;

		// Token: 0x04001741 RID: 5953
		private string f000ef9;

		// Token: 0x04001742 RID: 5954
		private string f000efa;

		// Token: 0x04001743 RID: 5955
		private string f000efb;

		// Token: 0x04001744 RID: 5956
		private string f000efc;

		// Token: 0x04001745 RID: 5957
		private string f000efd;
	}
}
