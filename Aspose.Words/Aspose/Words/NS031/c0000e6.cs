using System;
using Aspose.Words.NS013;
using Aspose.Words.Properties;

namespace Aspose.Words.NS031
{
	// Token: 0x0200031C RID: 796
	internal class c0000e6
	{
		// Token: 0x06001C1A RID: 7194 RVA: 0x0008FE4C File Offset: 0x0008E04C
		private c0000e6()
		{
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0008FE54 File Offset: 0x0008E054
		internal static void m00001a(c0000e9 p0)
		{
			c000109 c = p0.m0002a8("http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
			if (c == null)
			{
				return;
			}
			CustomDocumentProperties customDocumentProperties = p0.p00001f.CustomDocumentProperties;
			while (c.m000238("Properties"))
			{
				string p0001e;
				if ((p0001e = c.p0001e3) != null && p0001e == "property")
				{
					c0000e6.m0002a2(customDocumentProperties, c);
				}
				else
				{
					c.m00087d();
				}
			}
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x0008FEB4 File Offset: 0x0008E0B4
		private static void m0002a2(CustomDocumentProperties p0, c000109 p1)
		{
			string text = null;
			string text2 = null;
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null && !(p0001e == "fmtid") && !(p0001e == "pid"))
				{
					if (!(p0001e == "name"))
					{
						if (p0001e == "linkTarget")
						{
							text2 = p1.p000158;
						}
					}
					else
					{
						text = p1.p000158;
					}
				}
			}
			if (!c0001c3.m00064e(text))
			{
				return;
			}
			while (p1.m000238("property"))
			{
				string p0001e2;
				if ((p0001e2 = p1.p0001e3) != null)
				{
					if (p0001e2 == "bool")
					{
						p0.Add(text, p1.m000c96(false));
						continue;
					}
					if (p0001e2 == "i4")
					{
						p0.Add(text, c000239.m00076c(p1.m000545()));
						continue;
					}
					if (p0001e2 == "r8")
					{
						p0.Add(text, c000239.m00076f(p1.m000545()));
						continue;
					}
					if (!(p0001e2 == "lpwstr"))
					{
						if (p0001e2 == "filetime")
						{
							p0.Add(text, c000239.m00076a(p1.m000545()));
							continue;
						}
					}
					else
					{
						DocumentProperty documentProperty = p0.Add(text, p1.m000545());
						if (c0001c3.m00064e(text2))
						{
							documentProperty.p00032c = text2;
							continue;
						}
						continue;
					}
				}
				p1.m00087d();
			}
		}
	}
}
