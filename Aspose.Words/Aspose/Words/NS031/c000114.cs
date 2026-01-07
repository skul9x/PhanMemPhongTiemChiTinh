using System;
using Aspose.Words.Markup;
using Aspose.Words.NS013;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000336 RID: 822
	internal class c000114
	{
		// Token: 0x06001CB6 RID: 7350 RVA: 0x00096854 File Offset: 0x00094A54
		private c000114()
		{
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x0009685C File Offset: 0x00094A5C
		internal static void m00001a(c0004c1 p0)
		{
			SmartTag smartTag = new SmartTag(p0.p00001f);
			p0.m000abb(smartTag);
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "element"))
					{
						if (p0001e == "uri")
						{
							smartTag.Uri = p0000a.p000158;
						}
					}
					else
					{
						smartTag.Element = p0000a.p000158;
					}
				}
			}
			p0000a.m000880();
			while (p0000a.m000238("smartTag"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "smartTagPr")
				{
					c000114.m000383(p0000a, smartTag);
				}
				else
				{
					c0000fb.m000238(p0);
				}
			}
			p0.m000abd(NodeType.SmartTag);
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00096914 File Offset: 0x00094B14
		private static void m000383(c00029c p0, SmartTag p1)
		{
			while (p0.m000238("smartTagPr"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "attr")
				{
					c000114.m000384(p0, p1);
				}
				else
				{
					p0.m00087d();
				}
			}
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00096958 File Offset: 0x00094B58
		private static void m000384(c00029c p0, SmartTag p1)
		{
			string text = "";
			string uri = "";
			string value = "";
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "name"))
					{
						if (!(p0001e == "uri"))
						{
							if (p0001e == "val")
							{
								value = p0.p000158;
							}
						}
						else
						{
							uri = p0.p000158;
						}
					}
					else
					{
						text = p0.p000158;
					}
				}
			}
			if (c0001c3.m00064e(text))
			{
				p1.Properties.m000c2f(new CustomXmlProperty(text, uri, value));
			}
		}
	}
}
