using System;
using Aspose.Words.NS013;
using Aspose.Words.NS037;

namespace Aspose.Words.NS054
{
	// Token: 0x0200044D RID: 1101
	internal class c0004c4
	{
		// Token: 0x0600278F RID: 10127 RVA: 0x000DCFB0 File Offset: 0x000DB1B0
		private c0004c4()
		{
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000DCFB8 File Offset: 0x000DB1B8
		internal static void m000c8e(string p0, StyleCollection p1, bool p2, Style p3)
		{
			c0001c3.m000651(p0, "name");
			c0001c3.m000650(p1, "styles");
			c0001c3.m000650(p3, "style");
			StyleIdentifier styleIdentifier = p2 ? StyleIdentifier.User : c0001b3.m0005e2(p0);
			if (styleIdentifier != StyleIdentifier.User)
			{
				p0 = c0001b3.m0005e4(p0);
			}
			if (p1.m000066(styleIdentifier))
			{
				styleIdentifier = StyleIdentifier.User;
			}
			int num = c0004c4.m000c8f(styleIdentifier);
			if (num == 4095)
			{
				num = p1.m000c67();
			}
			p3.m000c5b(styleIdentifier);
			p3.m000c0d(p0);
			p3.m000c5a(num);
			p3.p00033d = num;
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x000DD048 File Offset: 0x000DB248
		private static int m000c8f(StyleIdentifier p0)
		{
			switch (p0)
			{
			case StyleIdentifier.Normal:
				return 0;
			case StyleIdentifier.Heading1:
				return 1;
			case StyleIdentifier.Heading2:
				return 2;
			case StyleIdentifier.Heading3:
				return 3;
			case StyleIdentifier.Heading4:
				return 4;
			case StyleIdentifier.Heading5:
				return 5;
			case StyleIdentifier.Heading6:
				return 6;
			case StyleIdentifier.Heading7:
				return 7;
			case StyleIdentifier.Heading8:
				return 8;
			case StyleIdentifier.Heading9:
				return 9;
			default:
				if (p0 != StyleIdentifier.DefaultParagraphFont)
				{
					switch (p0)
					{
					case StyleIdentifier.TableNormal:
						return 11;
					case StyleIdentifier.NoList:
						return 12;
					}
					return 4095;
				}
				return 10;
			}
		}
	}
}
