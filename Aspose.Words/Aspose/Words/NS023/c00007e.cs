using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS042;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002A5 RID: 677
	internal class c00007e
	{
		// Token: 0x06001742 RID: 5954 RVA: 0x000655D8 File Offset: 0x000637D8
		internal c00007e(c000367 builder)
		{
			this.f00012d = builder;
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x000655E8 File Offset: 0x000637E8
		internal void m000131(int p0, object p1)
		{
			this.f000173++;
			switch (p0)
			{
			case 192:
				this.f0001a3 = (string)p1;
				return;
			case 193:
				break;
			case 194:
				this.f0001a9 = c000185.m000500((TextPathAlignment)p1);
				return;
			case 195:
				this.f0001a5 = c0002a1.m00088b((int)p1) + "pt";
				return;
			case 196:
				this.f0001aa = c0002a1.m00088b((int)p1);
				return;
			case 197:
				this.f0001a4 = (string)p1;
				return;
			default:
				switch (p0)
				{
				case 240:
					this.f0001ab = c0002a1.m00088c(p1);
					return;
				case 241:
					this.f00019e = c0002a1.m00088c(p1);
					return;
				case 242:
					this.f0001ac = c0002a1.m00088c(p1);
					break;
				case 243:
					this.f0001ad = c0002a1.m00088c(p1);
					return;
				case 244:
					if ((bool)p1)
					{
						this.f0001ae = "tightening";
						return;
					}
					break;
				case 245:
					this.f00019f = c0002a1.m00088c(p1);
					return;
				case 246:
					this.f0001a0 = c0002a1.m00088c(p1);
					return;
				case 247:
					this.f0001a1 = c0002a1.m00088c(p1);
					return;
				case 248:
					this.f0001af = c0002a1.m00088c(p1);
					return;
				case 249:
					this.f0001a2 = c0002a1.m00088c(p1);
					return;
				case 250:
					if ((bool)p1)
					{
						this.f0001a6 = "bold";
						return;
					}
					break;
				case 251:
					if ((bool)p1)
					{
						this.f0001a7 = "italic";
						return;
					}
					break;
				case 252:
					if ((bool)p1)
					{
						this.f0001b1 = "underline";
						return;
					}
					break;
				case 253:
					if ((bool)p1)
					{
						this.f0001b0 = "auto";
						return;
					}
					break;
				case 254:
					if ((bool)p1)
					{
						this.f0001a8 = "small-caps";
						return;
					}
					break;
				case 255:
					if ((bool)p1)
					{
						this.f0001b1 = "line-through";
						return;
					}
					break;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x000657E0 File Offset: 0x000639E0
		internal void m000006()
		{
			if (this.f000173 > 0)
			{
				this.f00012d.m000708("v:textpath");
				this.f00012d.m000a39("on", this.f00019e, "t");
				c0002a7 c0002a = new c0002a7();
				c0002a.m0008a2("font-family", "\"" + this.f0001a4 + "\"");
				c0002a.m0008a2("font-size", this.f0001a5);
				c0002a.m0008a2("font-weight", this.f0001a6);
				c0002a.m0008a2("font-style", this.f0001a7);
				c0002a.m0008a2("font-variant", this.f0001a8);
				c0002a.m0008a2("v-text-align", this.f0001a9);
				c0002a.m0008a2("v-text-spacing", this.f0001aa);
				c0002a.m0008a2("v-text-reverse", this.f0001ab);
				c0002a.m0008a2("v-rotate-letters", this.f0001ac);
				c0002a.m0008a2("v-text-kern", this.f0001ad);
				c0002a.m0008a2("v-text-spacing-mode", this.f0001ae);
				c0002a.m0008a2("v-same-letter-heights", this.f0001af);
				c0002a.m0008a2("mso-text-shadow", this.f0001b0);
				c0002a.m0008a2("text-decoration", this.f0001b1);
				this.f00012d.m000a3a("style", c0002a1.m000888(c0002a));
				this.f00012d.m000a39("fitshape", this.f00019f, "t");
				this.f00012d.m000a39("trim", this.f0001a0);
				this.f00012d.m000a39("fitpath", this.f0001a1);
				this.f00012d.m000a39("xscale", this.f0001a2);
				this.f00012d.m000a39("string", this.f0001a3);
				this.f00012d.m000709();
			}
		}

		// Token: 0x04001657 RID: 5719
		private c000367 f00012d;

		// Token: 0x04001658 RID: 5720
		private int f000173;

		// Token: 0x04001659 RID: 5721
		private object f00019e;

		// Token: 0x0400165A RID: 5722
		private string f00019f;

		// Token: 0x0400165B RID: 5723
		private string f0001a0;

		// Token: 0x0400165C RID: 5724
		private string f0001a1;

		// Token: 0x0400165D RID: 5725
		private string f0001a2;

		// Token: 0x0400165E RID: 5726
		private string f0001a3;

		// Token: 0x0400165F RID: 5727
		private string f0001a4;

		// Token: 0x04001660 RID: 5728
		private string f0001a5;

		// Token: 0x04001661 RID: 5729
		private string f0001a6;

		// Token: 0x04001662 RID: 5730
		private string f0001a7;

		// Token: 0x04001663 RID: 5731
		private string f0001a8;

		// Token: 0x04001664 RID: 5732
		private string f0001a9;

		// Token: 0x04001665 RID: 5733
		private string f0001aa;

		// Token: 0x04001666 RID: 5734
		private string f0001ab;

		// Token: 0x04001667 RID: 5735
		private string f0001ac;

		// Token: 0x04001668 RID: 5736
		private string f0001ad;

		// Token: 0x04001669 RID: 5737
		private string f0001ae;

		// Token: 0x0400166A RID: 5738
		private string f0001af;

		// Token: 0x0400166B RID: 5739
		private string f0001b0;

		// Token: 0x0400166C RID: 5740
		private string f0001b1;
	}
}
