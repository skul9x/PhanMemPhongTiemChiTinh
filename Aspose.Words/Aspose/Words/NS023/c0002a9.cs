using System;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B2 RID: 690
	internal class c0002a9
	{
		// Token: 0x06001838 RID: 6200 RVA: 0x0006DF48 File Offset: 0x0006C148
		internal c0002a9(c000367 builder)
		{
			this.f00012d = builder;
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0006DF58 File Offset: 0x0006C158
		internal void m000131(int p0, object p1)
		{
			switch (p0)
			{
			case 119:
				this.f000e90 = c0002a1.m00088c(p1, false);
				return;
			case 120:
				if ((bool)p1)
				{
					this.f000e91 = c0002a1.m00088c(p1);
					this.f000173++;
					return;
				}
				break;
			case 121:
				this.f000e92 = c0002a1.m00088c(p1, false);
				return;
			case 122:
				this.f000e93 = c0002a1.m00088c(p1, false);
				return;
			case 123:
				this.f000e94 = c0002a1.m00088c(p1, false);
				return;
			case 124:
				if ((bool)p1)
				{
					this.f000e95 = c0002a1.m00088c(p1, false);
					this.f000173++;
				}
				break;
			case 125:
				if ((bool)p1)
				{
					this.f000e96 = c0002a1.m00088c(p1, false);
					this.f000173++;
					return;
				}
				break;
			case 126:
				this.f000e97 = c0002a1.m00088c(p1, false);
				return;
			case 127:
				this.f000e98 = c0002a1.m00088c(p1, false);
				return;
			default:
				if (p0 != 828)
				{
					return;
				}
				if ((bool)p1)
				{
					this.f000e99 = c0002a1.m00088c(p1, false);
					this.f000173++;
					return;
				}
				break;
			}
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x0006E084 File Offset: 0x0006C284
		internal void m000006()
		{
			if (this.f000173 <= 0)
			{
				return;
			}
			this.f00012d.m000708("o:lock");
			this.f00012d.m000a3a("v:ext", "edit");
			this.f00012d.m000a3a("aspectratio", this.f000e91);
			this.f00012d.m000a3a("verticies", this.f000e95);
			this.f00012d.m000a3a("text", this.f000e96);
			this.f00012d.m000a3a("shapetype", this.f000e99);
			this.f00012d.m000709();
		}

		// Token: 0x040016DD RID: 5853
		private c000367 f00012d;

		// Token: 0x040016DE RID: 5854
		private int f000173;

		// Token: 0x040016DF RID: 5855
		private string f000e90;

		// Token: 0x040016E0 RID: 5856
		private string f000e91;

		// Token: 0x040016E1 RID: 5857
		private string f000e92;

		// Token: 0x040016E2 RID: 5858
		private string f000e93;

		// Token: 0x040016E3 RID: 5859
		private string f000e94;

		// Token: 0x040016E4 RID: 5860
		private string f000e95;

		// Token: 0x040016E5 RID: 5861
		private string f000e96;

		// Token: 0x040016E6 RID: 5862
		private string f000e97;

		// Token: 0x040016E7 RID: 5863
		private string f000e98;

		// Token: 0x040016E8 RID: 5864
		private string f000e99;
	}
}
