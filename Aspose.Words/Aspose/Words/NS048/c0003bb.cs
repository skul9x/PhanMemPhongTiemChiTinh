using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS048
{
	// Token: 0x0200040C RID: 1036
	internal class c0003bb
	{
		// Token: 0x0600251F RID: 9503 RVA: 0x000CAF4C File Offset: 0x000C914C
		private c0003bb()
		{
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x000CAF54 File Offset: 0x000C9154
		static c0003bb()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\clvertalt",
				CellVerticalAlignment.Top,
				"\\clvertalc",
				CellVerticalAlignment.Center,
				"\\clvertalb",
				CellVerticalAlignment.Bottom
			}, c0003bb.f00050e, c0003bb.f00050f);
			c0001b7.m0005ff(new object[]
			{
				"\\cltxlrtb",
				TextOrientation.Horizontal,
				"\\cltxbtlr",
				TextOrientation.Upward,
				"\\cltxtbrl",
				TextOrientation.Downward,
				"\\cltxlrtbv",
				TextOrientation.HorizontalRotatedFarEast,
				"\\cltxtbrlv",
				TextOrientation.VerticalFarEast
			}, c0003bb.f001479, c0003bb.f00147a);
			c0001b7.m0005ff(new object[]
			{
				"\\clbghoriz",
				TextureIndex.TextureHorizontal,
				"\\clbgvert",
				TextureIndex.TextureVertical,
				"\\clbgfdiag",
				TextureIndex.TextureDiagonalDown,
				"\\clbgbdiag",
				TextureIndex.TextureDiagonalUp,
				"\\clbgcross",
				TextureIndex.TextureCross,
				"\\clbgdcross",
				TextureIndex.TextureDiagonalCross,
				"\\clbgdkhoriz",
				TextureIndex.TextureDarkHorizontal,
				"\\clbgdkvert",
				TextureIndex.TextureDarkVertical,
				"\\clbgdkfdiag",
				TextureIndex.TextureDarkDiagonalDown,
				"\\clbgdkbdiag",
				TextureIndex.TextureDarkDiagonalUp,
				"\\clbgdkcross",
				TextureIndex.TextureDarkCross,
				"\\clbgdkdcross",
				TextureIndex.TextureDarkDiagonalCross
			}, c0003bb.f00145d, c0003bb.f00145e);
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000CB154 File Offset: 0x000C9354
		internal static object m000b27(string p0)
		{
			return c0001b7.m000601(c0003bb.f00050e, p0);
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x000CB164 File Offset: 0x000C9364
		internal static string m000b28(CellVerticalAlignment p0)
		{
			return (string)c0001b7.m000601(c0003bb.f00050f, p0);
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x000CB17C File Offset: 0x000C937C
		internal static object m000b29(string p0)
		{
			return c0001b7.m000601(c0003bb.f001479, p0);
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000CB18C File Offset: 0x000C938C
		internal static string m000b2a(TextOrientation p0)
		{
			return (string)c0001b7.m000601(c0003bb.f00147a, p0);
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000CB1A4 File Offset: 0x000C93A4
		internal static object m000ae3(string p0)
		{
			return c0001b7.m000601(c0003bb.f00145d, p0);
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x000CB1B4 File Offset: 0x000C93B4
		internal static string m000ae4(TextureIndex p0)
		{
			return (string)c0001b7.m000601(c0003bb.f00145e, p0);
		}

		// Token: 0x04001F18 RID: 7960
		private static readonly Hashtable f00050e = new Hashtable();

		// Token: 0x04001F19 RID: 7961
		private static readonly Hashtable f00050f = new Hashtable();

		// Token: 0x04001F1A RID: 7962
		private static readonly Hashtable f001479 = new Hashtable();

		// Token: 0x04001F1B RID: 7963
		private static readonly Hashtable f00147a = new Hashtable();

		// Token: 0x04001F1C RID: 7964
		private static readonly Hashtable f00145d = new Hashtable();

		// Token: 0x04001F1D RID: 7965
		private static readonly Hashtable f00145e = new Hashtable();
	}
}
