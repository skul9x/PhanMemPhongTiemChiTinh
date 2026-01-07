using System;
using Aspose.Words.Markup;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002FE RID: 766
	internal class c0000d0
	{
		// Token: 0x06001B13 RID: 6931 RVA: 0x000831F0 File Offset: 0x000813F0
		private c0000d0()
		{
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x000831F8 File Offset: 0x000813F8
		internal static void m0001ea(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				c0000d0.m000238(p0);
			}
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x0008322C File Offset: 0x0008142C
		internal static void m000238(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			string p0001e;
			if ((p0001e = p0000a.p0001e3) != null)
			{
				if (p0001e == "annotation")
				{
					c0000d2.m00001a(p0);
					return;
				}
				if (p0001e == "subDoc")
				{
					p0000a.m00087d();
					return;
				}
				if (p0001e == "r")
				{
					c0000d3.m00001a(p0);
					return;
				}
				if (p0001e == "fldSimple")
				{
					c0000c8.m00001a(p0);
					return;
				}
				if (p0001e == "hlink")
				{
					c0000c0.m00001a(p0);
					return;
				}
			}
			if (p0.m0013a8(p0000a.p0001e5, p0000a.p0001e3))
			{
				c0000d0.m000239(p0);
				return;
			}
			c0000d0.m0001ea(p0);
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x000832D4 File Offset: 0x000814D4
		private static void m000239(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			SmartTag smartTag = new SmartTag(p0.p00001f);
			smartTag.Uri = p0000a.p0001e5;
			smartTag.Element = p0000a.p0001e3;
			p0.m000abb(smartTag);
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) == null || !(p0001e == "st"))
				{
					CustomXmlProperty p = new CustomXmlProperty(p0000a.p0001e3, p0000a.p0001e5, p0000a.p000158);
					smartTag.Properties.m000c2f(p);
				}
			}
			c0000d0.m0001ea(p0);
			p0.m000abd(NodeType.SmartTag);
		}
	}
}
