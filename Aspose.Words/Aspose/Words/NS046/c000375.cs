using System;
using System.Text;

namespace Aspose.Words.NS046
{
	// Token: 0x020003CE RID: 974
	internal class c000375 : c00037c
	{
		// Token: 0x060022C2 RID: 8898 RVA: 0x000BB934 File Offset: 0x000B9B34
		internal c000375(c000395 context) : base(context)
		{
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000BB950 File Offset: 0x000B9B50
		internal override void m000a49(c000389 p0)
		{
			base.p000277.m0005c8();
			base.p000277.m0005c5("tc ");
			base.m000a49(p0);
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000BB974 File Offset: 0x000B9B74
		internal override void m000a4a()
		{
			base.p000277.m0005c5("\"");
			base.p000277.m0005c5(this.f001ec1.ToString());
			base.p000277.m0005c5("\"");
			if (this.f000af6 != -1)
			{
				base.p000277.m0005c5(string.Format(" \\l {0}", this.f000af6));
			}
			base.p000277.m0005ca();
			base.m000a4a();
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000BB9F4 File Offset: 0x000B9BF4
		internal override void m000a4d(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null && a == "\\tcl")
			{
				this.f000af6 = p0.m000a81();
				return;
			}
			base.m000a4d(p0);
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000BBA2C File Offset: 0x000B9C2C
		internal override void m000a4e(c000389 p0)
		{
			this.f001ec1.Append(p0.m000a80());
		}

		// Token: 0x04001DB4 RID: 7604
		private StringBuilder f001ec1 = new StringBuilder();

		// Token: 0x04001DB5 RID: 7605
		private int f000af6 = -1;
	}
}
