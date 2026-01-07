using System;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D0 RID: 976
	internal class c000377
	{
		// Token: 0x060022CB RID: 8907 RVA: 0x000BBB04 File Offset: 0x000B9D04
		private c000377()
		{
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x000BBB0C File Offset: 0x000B9D0C
		internal static Shading m000a61(c000212 p0, int p1)
		{
			Shading shading = (Shading)p0.m0006ed(p1);
			if (shading == null)
			{
				shading = new Shading();
				p0.SetAttr(p1, shading);
			}
			return shading;
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x000BBB38 File Offset: 0x000B9D38
		internal static void m000a62(Shading p0, c000389 p1)
		{
			p0.Texture = c00007f.m000149(c0003a8.m000ad8(p1.m000a81()));
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x000BBB50 File Offset: 0x000B9D50
		internal static void m000a63(c000395 p0, Shading p1, c000389 p2)
		{
			p1.BackgroundPatternColor = p0.p00038c.get_p000013(p2.m000a81());
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x000BBB6C File Offset: 0x000B9D6C
		internal static void m000a64(c000395 p0, Shading p1, c000389 p2)
		{
			p1.ForegroundPatternColor = p0.p00038c.get_p000013(p2.m000a81());
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x000BBB88 File Offset: 0x000B9D88
		internal static void m000a65(Shading p0, TextureIndex p1)
		{
			p0.Texture = p1;
		}
	}
}
