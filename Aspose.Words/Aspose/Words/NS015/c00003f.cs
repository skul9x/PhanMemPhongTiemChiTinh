using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000200 RID: 512
	internal class c00003f
	{
		// Token: 0x06001217 RID: 4631 RVA: 0x00047290 File Offset: 0x00045490
		private c00003f()
		{
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x00047298 File Offset: 0x00045498
		internal static void m00001a(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("font-face-decls"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "font-face")
				{
					c00003f.m000077(p0);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x000472E0 File Offset: 0x000454E0
		private static void m000077(c0000d6 p0)
		{
			FontInfo fontInfo = new FontInfo();
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "name"))
					{
						if (!(p0001e == "font-family-generic"))
						{
							if (!(p0001e == "font-pitch"))
							{
								if (p0001e == "font-charset")
								{
									if (p00008b.p000158 == "x-symbol")
									{
										fontInfo.Charset = 2;
									}
								}
							}
							else
							{
								fontInfo.Pitch = c000159.m00043b(p00008b.p000158);
							}
						}
						else
						{
							fontInfo.Family = c000159.m000439(p00008b.p000158);
						}
					}
					else
					{
						fontInfo.m000c0d(p00008b.p000158);
					}
				}
			}
			p0.p00001f.FontInfos.m000063(fontInfo);
		}
	}
}
