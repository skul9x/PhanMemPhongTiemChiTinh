using System;
using Aspose.Words.NS012;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000306 RID: 774
	internal class c0000e5
	{
		// Token: 0x06001B5C RID: 7004 RVA: 0x000870B0 File Offset: 0x000852B0
		private c0000e5()
		{
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000870B8 File Offset: 0x000852B8
		internal static void m00001a(c0004c1 p0)
		{
			Document document = (Document)p0.p00001f;
			p0.m000abb(new Section(document));
			p0.m000abb(new Body(document));
			c0000e5.m0001ea(p0);
			p0.m000abd(NodeType.Body);
			p0.m000abd(NodeType.Section);
			c00007f.m000146(document);
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00087104 File Offset: 0x00085304
		private static void m0001ea(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "sect")
					{
						c0000e5.m0001ea(p0);
						continue;
					}
					if (p0001e2 == "sectPr")
					{
						Body body = (Body)p0.p000653;
						c0000e3.m00001a(p0, body.ParentSection);
						continue;
					}
				}
				bool flag = c0000d1.m000238(p0);
				if (flag)
				{
					p0.m000abd(NodeType.Body);
					p0.m000abd(NodeType.Section);
					Document doc = (Document)p0.p00001f;
					p0.m000abb(new Section(doc));
					p0.m000abb(new Body(doc));
				}
			}
		}
	}
}
