using System;
using Aspose.Words.NS014;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B4 RID: 692
	internal class c0002ab
	{
		// Token: 0x0600183F RID: 6207 RVA: 0x0006E434 File Offset: 0x0006C634
		internal c0002ab(c000367 builder)
		{
			this.f00012d = builder;
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0006E444 File Offset: 0x0006C644
		internal void m000131(int p0, object p1)
		{
			if (p1 is bool)
			{
				switch (p0)
				{
				case 889:
				case 891:
					if (!(bool)p1)
					{
						this.f000173++;
						goto IL_62;
					}
					goto IL_62;
				}
				if ((bool)p1)
				{
					this.f000173++;
				}
			}
			else
			{
				this.f000173++;
			}
			IL_62:
			switch (p0)
			{
			case 832:
				this.f000ea1 = c000185.m000520((enum00029d)p1);
				return;
			case 833:
				this.f000ea2 = c0002a1.m000886(p1);
				return;
			case 834:
				this.f000ea3 = c000185.m000508((enum00029e)p1);
				return;
			case 835:
				this.f000ea4 = c000185.m000506((enum0001bf)p1);
				return;
			case 836:
				this.f000ea5 = c0002a1.m000886(p1);
				return;
			case 837:
				this.f000ea6 = c0002a1.m000887(p1);
				return;
			default:
				switch (p0)
				{
				case 889:
					this.f000ea7 = c0002a1.m00088c(p1, true);
					return;
				case 890:
					this.f000ea8 = c0002a1.m00088c(p1, false);
					return;
				case 891:
					this.f000ea9 = c0002a1.m00088c(p1, true);
					return;
				case 892:
					this.f000eaa = c0002a1.m00088c(p1, false);
					return;
				case 893:
					this.f000eab = c0002a1.m00088c(p1, false);
					return;
				case 894:
					this.f000eac = c0002a1.m00088c(p1, false);
					return;
				case 895:
					this.f000ead = c0002a1.m00088c(p1, false);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x0006E5C0 File Offset: 0x0006C7C0
		internal void m000006()
		{
			if (this.f000173 <= 0)
			{
				return;
			}
			this.f00012d.m000708("o:callout");
			this.f00012d.m000a3a("v:ext", "edit");
			this.f00012d.m000a3a("type", this.f000ea1);
			this.f00012d.m000a3a("gap", this.f000ea2);
			this.f00012d.m000a3a("angle", this.f000ea3);
			this.f00012d.m000a3a("drop", this.f000ea4);
			this.f00012d.m000a3a("distance", this.f000ea5);
			this.f00012d.m000a3a("length", this.f000ea6);
			this.f00012d.m000a3a("on", this.f000ea7);
			this.f00012d.m000a3a("accentbar", this.f000ea8);
			this.f00012d.m000a3a("textborder", this.f000ea9);
			this.f00012d.m000a3a("minusx", this.f000eaa);
			this.f00012d.m000a3a("minusy", this.f000eab);
			this.f00012d.m000a3a("dropauto", this.f000eac);
			this.f00012d.m000a3a("lengthspecified", this.f000ead);
			this.f00012d.m000709();
		}

		// Token: 0x040016F5 RID: 5877
		private c000367 f00012d;

		// Token: 0x040016F6 RID: 5878
		private int f000173;

		// Token: 0x040016F7 RID: 5879
		private string f000ea1;

		// Token: 0x040016F8 RID: 5880
		private string f000ea2;

		// Token: 0x040016F9 RID: 5881
		private string f000ea3;

		// Token: 0x040016FA RID: 5882
		private string f000ea4;

		// Token: 0x040016FB RID: 5883
		private string f000ea5;

		// Token: 0x040016FC RID: 5884
		private string f000ea6;

		// Token: 0x040016FD RID: 5885
		private string f000ea7;

		// Token: 0x040016FE RID: 5886
		private string f000ea8;

		// Token: 0x040016FF RID: 5887
		private string f000ea9;

		// Token: 0x04001700 RID: 5888
		private string f000eaa;

		// Token: 0x04001701 RID: 5889
		private string f000eab;

		// Token: 0x04001702 RID: 5890
		private string f000eac;

		// Token: 0x04001703 RID: 5891
		private string f000ead;
	}
}
