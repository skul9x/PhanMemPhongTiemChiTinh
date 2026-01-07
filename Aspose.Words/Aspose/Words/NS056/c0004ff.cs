using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS056
{
	// Token: 0x02000488 RID: 1160
	internal class c0004ff
	{
		// Token: 0x060029AF RID: 10671 RVA: 0x000EA0A0 File Offset: 0x000E82A0
		internal static void m000006(c0004e6 p0, string p1, c00007d p2)
		{
			if (p2.p00003f)
			{
				return;
			}
			p0.m000cc7(p1);
			p0.m000cd0(1);
			int p3 = 40 + p2.f00019a.Length + p2.f000016.Length;
			p0.m000cd0(p3);
			p0.m000cd0(1);
			p0.m000cd0(p2.f00019b + 32768);
			p0.m000cd0(p2.f00019c);
			p0.m000cd0(p2.f00019a.Length);
			p0.m000cd0(p2.f000016.Length);
			p0.m000cce(new byte[12]);
			p0.m000cce(p2.f00019a);
			p0.m000cce(p2.f000016);
			p0.m000cc8();
		}
	}
}
