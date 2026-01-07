using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS045;

namespace Aspose.Words.NS049
{
	// Token: 0x0200041D RID: 1053
	internal class c0003bd : c000367
	{
		// Token: 0x060025AC RID: 9644 RVA: 0x000CEFA0 File Offset: 0x000CD1A0
		internal c0003bd(Stream stream, Encoding encoding, bool isPrettyFormat) : base(stream, encoding, isPrettyFormat)
		{
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x000CEFAC File Offset: 0x000CD1AC
		internal void m000b2c(string p0, int p1)
		{
			base.m000710(p0, p1.ToString());
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000CEFBC File Offset: 0x000CD1BC
		internal void m000b2d(string p0, c0001b8 p1)
		{
			if (p1.p000105)
			{
				this.m000b2c(p0, c00026e.m0007f7(p1.p0004a2));
				return;
			}
			if (p1.p000106)
			{
				base.m000710(p0, string.Format("{0}%", c0001c3.m00065d(p1.p0004a4)));
			}
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x000CF008 File Offset: 0x000CD208
		internal void m000b2e(string p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			base.m000708("meta");
			base.m000710("name", p0);
			base.m000710("content", p1);
			base.m000709();
		}
	}
}
