using System;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000473 RID: 1139
	internal class c0004ea
	{
		// Token: 0x060028ED RID: 10477 RVA: 0x000E3DA4 File Offset: 0x000E1FA4
		private c0004ea()
		{
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x000E3DAC File Offset: 0x000E1FAC
		internal static void m000006(c0004f0 p0, Shading p1, string p2, string p3, string p4, string p5)
		{
			if (!p1.p000235)
			{
				return;
			}
			c0004e6 p6 = p0.p000277;
			switch (p1.Texture)
			{
			case TextureIndex.TextureNone:
				p6.m000cc3(p4, p0.m000b2b(p1.ForegroundPatternColor), 0);
				p6.m000cc3(p3, p0.m000b2b(p1.BackgroundPatternColor));
				return;
			case TextureIndex.TextureSolid:
				p6.m000cc3(p2, 10000);
				p6.m000cc3(p3, p0.m000b2b(p1.BackgroundPatternColor), 0);
				p6.m000cc3(p4, p0.m000b2b(p1.ForegroundPatternColor));
				return;
			default:
			{
				double num = c00007f.m000148(p1.Texture);
				if (num < 1.0)
				{
					p6.m000cc3(p2, c0003a8.m000ad7(num));
				}
				else
				{
					p6.m000cc3(p5);
				}
				p6.m000cc3(p3, p0.m000b2b(p1.BackgroundPatternColor));
				p6.m000cc3(p4, p0.m000b2b(p1.ForegroundPatternColor));
				return;
			}
			}
		}
	}
}
