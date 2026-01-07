using System;
using System.Drawing;
using System.Text;
using Aspose.Words.NS014;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B5 RID: 693
	internal class c0002b9
	{
		// Token: 0x06001842 RID: 6210 RVA: 0x0006E728 File Offset: 0x0006C928
		internal c0002b9(c000367 builder)
		{
			this.f00012d = builder;
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0006E738 File Offset: 0x0006C938
		internal void m000131(int p0, object p1)
		{
			if (!(p1 is bool) || (bool)p1)
			{
				this.f000173++;
			}
			switch (p0)
			{
			case 512:
				this.f000eb0 = c000185.m00051e((enum000296)p1);
				break;
			case 513:
				this.f000eb1 = c000183.m0004ec((Color)p1);
				return;
			case 514:
				this.f000eb2 = c000183.m0004ec((Color)p1);
				return;
			case 515:
			case 527:
			case 530:
			case 531:
			case 532:
			case 533:
			case 534:
			case 535:
			case 536:
			case 537:
			case 538:
			case 539:
				break;
			case 516:
				this.f000eb3 = c0002a1.m00088b(p1);
				return;
			case 517:
				this.f000eb4 = c0002a1.m000886(p1);
				return;
			case 518:
				this.f000eb5 = c0002a1.m000886(p1);
				return;
			case 519:
				this.f000eb6 = c0002a1.m000886(p1);
				return;
			case 520:
				this.f000eb7 = c0002a1.m000886(p1);
				return;
			case 521:
				this.f000eb8 = c0002a1.m00088b(p1);
				return;
			case 522:
				this.f000eb9 = c0002a1.m00088b(p1);
				return;
			case 523:
				this.f000eba = c0002a1.m00088b(p1);
				return;
			case 524:
				this.f000ebb = c0002a1.m00088b(p1);
				return;
			case 525:
				this.f000ebc = c0002a1.m000894((int)p1);
				return;
			case 526:
				this.f000ebd = c0002a1.m000894((int)p1);
				return;
			case 528:
				this.f000ebe = c0002a1.m00088b(p1);
				return;
			case 529:
				this.f000ebf = c0002a1.m00088b(p1);
				return;
			default:
				switch (p0)
				{
				case 574:
					this.f000ec0 = c0002a1.m00088c(p1, false);
					return;
				case 575:
					this.f000ec1 = c0002a1.m00088c(p1, false);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0006E8FC File Offset: 0x0006CAFC
		internal void m000006()
		{
			if (this.f000173 <= 0)
			{
				return;
			}
			this.f00012d.m000708("v:shadow");
			this.f00012d.m000a3a("on", this.f000ec0);
			this.f00012d.m000a3a("type", this.f000eb0);
			this.f00012d.m000a3a("color", this.f000eb1);
			this.f00012d.m000a3a("color2", this.f000eb2);
			this.f00012d.m000a3a("opacity", this.f000eb3);
			this.f00012d.m000a43("origin", this.f000ebe, this.f000ebf);
			this.f00012d.m000a43("offset", this.f000eb4, this.f000eb5);
			this.f00012d.m000a43("offset2", this.f000eb6, this.f000eb7);
			this.f00012d.m000a3a("matrix", this.m0008bb());
			this.f00012d.m000a3a("obscured", this.f000ec1);
			this.f00012d.m000709();
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0006EA1C File Offset: 0x0006CC1C
		internal string m0008bb()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.f000eb8);
			stringBuilder.Append(',');
			stringBuilder.Append(this.f000eb9);
			stringBuilder.Append(',');
			stringBuilder.Append(this.f000eba);
			stringBuilder.Append(',');
			stringBuilder.Append(this.f000ebb);
			stringBuilder.Append(',');
			stringBuilder.Append(this.f000ebc);
			stringBuilder.Append(',');
			stringBuilder.Append(this.f000ebd);
			return stringBuilder.ToString().TrimEnd(new char[]
			{
				','
			});
		}

		// Token: 0x04001704 RID: 5892
		private readonly c000367 f00012d;

		// Token: 0x04001705 RID: 5893
		private int f000173;

		// Token: 0x04001706 RID: 5894
		private string f000eb0;

		// Token: 0x04001707 RID: 5895
		private string f000eb1;

		// Token: 0x04001708 RID: 5896
		private string f000eb2;

		// Token: 0x04001709 RID: 5897
		private string f000eb3;

		// Token: 0x0400170A RID: 5898
		private string f000eb4;

		// Token: 0x0400170B RID: 5899
		private string f000eb5;

		// Token: 0x0400170C RID: 5900
		private string f000eb6;

		// Token: 0x0400170D RID: 5901
		private string f000eb7;

		// Token: 0x0400170E RID: 5902
		private string f000eb8;

		// Token: 0x0400170F RID: 5903
		private string f000eb9;

		// Token: 0x04001710 RID: 5904
		private string f000eba;

		// Token: 0x04001711 RID: 5905
		private string f000ebb;

		// Token: 0x04001712 RID: 5906
		private string f000ebc;

		// Token: 0x04001713 RID: 5907
		private string f000ebd;

		// Token: 0x04001714 RID: 5908
		private string f000ebe;

		// Token: 0x04001715 RID: 5909
		private string f000ebf;

		// Token: 0x04001716 RID: 5910
		private string f000ec0;

		// Token: 0x04001717 RID: 5911
		private string f000ec1;
	}
}
