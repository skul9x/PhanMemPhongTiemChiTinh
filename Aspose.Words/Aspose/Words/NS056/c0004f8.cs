using System;
using System.IO;

namespace Aspose.Words.NS056
{
	// Token: 0x02000481 RID: 1153
	internal class c0004f8
	{
		// Token: 0x0600298A RID: 10634 RVA: 0x000E8C38 File Offset: 0x000E6E38
		internal static void m000006(c0004f0 p0)
		{
			c0004e6 p = p0.p000277;
			p.m000cc3("\\rtf1");
			p.m000cc3("\\ansi");
			p.m000cc3("\\ansicpg1252");
			p.m000cc3("\\uc0");
			StyleCollection styles = p0.p00001f.Styles;
			p.m000cc3("\\stshfdbch", p0.m000d0a(styles.p000348.p0005a7));
			p.m000cc3("\\stshfloch", p0.m000d0a(styles.p000348.p0005a6));
			p.m000cc3("\\stshfhich", p0.m000d0a(styles.p000348.p0005a8));
			p.m000cc3("\\stshfbi", p0.m000d0a(styles.p000348.p0005a9));
			p.m000cc3("\\deff", p0.m000d0a(styles.p000348.p0005a6));
			p.m000cc3("\\adeff0");
			MemoryStream p2 = c0004f8.m000d28(p0);
			c0004fb.m000006(p0);
			c0004fc.m000006(p0);
			p.m00019d();
			p.p000138.m000d09(p2);
			c0004fd.m000d32(p0);
			c0004fd.m000d33(p0);
			if (p0.p00001f.SaveOptions.p000333)
			{
				p.m0007c7();
				p.m000cca("\\*\\generator", "Aspose.Words for .NET 6.5.0.0");
				p.m0007c7();
			}
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000E8D7C File Offset: 0x000E6F7C
		private static MemoryStream m000d28(c0004f0 p0)
		{
			c0004e6 p = p0.p000277;
			p.m00019d();
			c0004ee p2 = p.p000138;
			MemoryStream memoryStream = new MemoryStream();
			p.p000138 = new c0004ef(memoryStream);
			c0004f9 c0004f = new c0004f9();
			c0004f.m000006(p0);
			c0004fa c0004fa = new c0004fa();
			c0004fa.m000006(p0);
			p.m00019d();
			p.p000138 = p2;
			return memoryStream;
		}
	}
}
