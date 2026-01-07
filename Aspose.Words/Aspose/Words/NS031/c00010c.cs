using System;
using Aspose.Words.NS030;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000331 RID: 817
	internal class c00010c
	{
		// Token: 0x06001C9F RID: 7327 RVA: 0x00094124 File Offset: 0x00092324
		private c00010c()
		{
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x0009412C File Offset: 0x0009232C
		internal static void m00001a(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			bool p = p0000a.p0001e3 == "headerReference";
			string p2 = null;
			string p3 = null;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (p0001e == "id")
						{
							p3 = p0000a.p000158;
						}
					}
					else
					{
						p2 = p0000a.p000158;
					}
				}
			}
			HeaderFooterType headerFooterType = c000108.m000350(p2, p);
			HeaderFooter headerFooter = new HeaderFooter(p0.p00001f, headerFooterType);
			p0.m0013ab(p3);
			p0.p00012b = true;
			c000119.m00001a(p0, headerFooter);
			p0.p00012b = false;
			p0.m0013ac();
			Paragraph paragraph = p0.p000653 as Paragraph;
			Body body = (paragraph != null) ? ((Body)paragraph.ParentStory) : ((Body)p0.p000653);
			Section parentSection = body.ParentSection;
			if (parentSection.HeadersFooters[headerFooter.HeaderFooterType] == null)
			{
				p0.m0013a5(parentSection, headerFooter, body);
			}
		}
	}
}
