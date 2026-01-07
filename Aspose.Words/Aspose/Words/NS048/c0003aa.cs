using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words.NS048
{
	// Token: 0x0200040A RID: 1034
	internal class c0003aa
	{
		// Token: 0x0600250D RID: 9485 RVA: 0x000CA92C File Offset: 0x000C8B2C
		private c0003aa()
		{
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x000CA934 File Offset: 0x000C8B34
		static c0003aa()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\ulnone",
				Underline.None,
				"\\ul",
				Underline.Single,
				"\\ulw",
				Underline.Words,
				"\\uld",
				Underline.Dotted,
				"\\uldash",
				Underline.Dash,
				"\\uldashd",
				Underline.DotDash,
				"\\uldashdd",
				Underline.DotDotDash,
				"\\uldb",
				Underline.Double,
				"\\ulhwave",
				Underline.WavyHeavy,
				"\\ulldash",
				Underline.DashLong,
				"\\ulth",
				Underline.Thick,
				"\\ulthd",
				Underline.DottedHeavy,
				"\\ulthdash",
				Underline.DashHeavy,
				"\\ulthdashd",
				Underline.DotDashHeavy,
				"\\ulthdashdd",
				Underline.DotDotDashHeavy,
				"\\ulthldash",
				Underline.DashLongHeavy,
				"\\ululdbwave",
				Underline.WavyDouble,
				"\\ulwave",
				Underline.Wavy
			}, c0003aa.f00051e, c0003aa.f00051f);
			c0001b7.m0005ff(new object[]
			{
				"\\chbghoriz",
				TextureIndex.TextureHorizontal,
				"\\chbgvert",
				TextureIndex.TextureVertical,
				"\\chbgfdiag",
				TextureIndex.TextureDiagonalDown,
				"\\chbgbdiag",
				TextureIndex.TextureDiagonalUp,
				"\\chbgcross",
				TextureIndex.TextureCross,
				"\\chbgdcross",
				TextureIndex.TextureDiagonalCross,
				"\\chbgdkhoriz",
				TextureIndex.TextureDarkHorizontal,
				"\\chbgdkvert",
				TextureIndex.TextureDarkVertical,
				"\\chbgdkfdiag",
				TextureIndex.TextureDarkDiagonalDown,
				"\\chbgdkbdiag",
				TextureIndex.TextureDarkDiagonalUp,
				"\\chbgdkcross",
				TextureIndex.TextureDarkCross,
				"\\chbgdkdcross",
				TextureIndex.TextureDarkDiagonalCross
			}, c0003aa.f00145d, c0003aa.f00145e);
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x000CABD8 File Offset: 0x000C8DD8
		internal static object m000ae1(string p0)
		{
			return c0001b7.m000601(c0003aa.f00051e, p0);
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x000CABE8 File Offset: 0x000C8DE8
		internal static string m000ae2(Underline p0)
		{
			return (string)c0001b7.m000601(c0003aa.f00051f, p0);
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x000CAC00 File Offset: 0x000C8E00
		internal static object m000ae3(string p0)
		{
			return c0001b7.m000601(c0003aa.f00145d, p0);
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x000CAC10 File Offset: 0x000C8E10
		internal static string m000ae4(TextureIndex p0)
		{
			return (string)c0001b7.m000601(c0003aa.f00145e, p0);
		}

		// Token: 0x04001F0A RID: 7946
		private static Hashtable f00051e = new Hashtable();

		// Token: 0x04001F0B RID: 7947
		private static Hashtable f00051f = new Hashtable();

		// Token: 0x04001F0C RID: 7948
		private static Hashtable f00145d = new Hashtable();

		// Token: 0x04001F0D RID: 7949
		private static Hashtable f00145e = new Hashtable();
	}
}
