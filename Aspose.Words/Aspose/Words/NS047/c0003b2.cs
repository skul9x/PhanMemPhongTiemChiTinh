using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS042;

namespace Aspose.Words.NS047
{
	// Token: 0x02000401 RID: 1025
	internal class c0003b2
	{
		// Token: 0x0600249F RID: 9375 RVA: 0x000C7AB4 File Offset: 0x000C5CB4
		private c0003b2()
		{
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000C7ABC File Offset: 0x000C5CBC
		internal static void m000af2(string p0, c0002c3 p1, Shading p2)
		{
			if (c0001c3.m000666(p0, "background"))
			{
				c0003b2.m000af3(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "background-color"))
			{
				c0003b2.m000af4(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "background-image"))
			{
				return;
			}
			if (c0001c3.m000666(p0, "background-repeat"))
			{
				return;
			}
			if (c0001c3.m000666(p0, "background-attachment"))
			{
				return;
			}
			c0001c3.m000666(p0, "background-position");
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000C7B2C File Offset: 0x000C5D2C
		private static void m000af3(c0002c3 p0, Shading p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000b62)
			{
				c0002c2 c0002c = p0.m0008dc();
				using (IEnumerator enumerator = c0002c.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						c0002c3 p2 = (c0002c3)obj;
						c0003b2.m000af3(p2, p1);
					}
					return;
				}
			}
			if (c0003b2.m000af4(p0, p1))
			{
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000C7BA0 File Offset: 0x000C5DA0
		private static bool m000af4(c0002c3 p0, Shading p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f0008dd)
			{
				p1.Texture = TextureIndex.TextureSolid;
				p1.ForegroundPatternColor = p0.m0008de();
				return true;
			}
			return false;
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000C7BD0 File Offset: 0x000C5DD0
		internal static void m000af5(Shading p0, c0002a7 p1)
		{
			if (p0 == null)
			{
				return;
			}
			if (p0.Texture == TextureIndex.TextureSolid)
			{
				p1.m0008a8("background-color", p0.ForegroundPatternColor);
				return;
			}
			if (p0.BackgroundPatternColor.ToArgb() != c00019b.f00009e.ToArgb())
			{
				p1.m0008a8("background-color", p0.BackgroundPatternColor);
			}
		}
	}
}
