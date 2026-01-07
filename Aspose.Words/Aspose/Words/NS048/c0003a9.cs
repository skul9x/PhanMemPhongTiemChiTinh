using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS048
{
	// Token: 0x02000409 RID: 1033
	internal class c0003a9
	{
		// Token: 0x06002507 RID: 9479 RVA: 0x000CA800 File Offset: 0x000C8A00
		private c0003a9()
		{
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000CA808 File Offset: 0x000C8A08
		static c0003a9()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\shpbxcolumn",
				RelativeHorizontalPosition.Column,
				"\\shpbxmargin",
				RelativeHorizontalPosition.Margin,
				"\\shpbxpage",
				RelativeHorizontalPosition.Page
			}, c0003a9.f0000b5, c0003a9.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				"\\shpbymargin",
				RelativeVerticalPosition.Margin,
				"\\shpbypara",
				RelativeVerticalPosition.Paragraph,
				"\\shpbypage",
				RelativeVerticalPosition.Page
			}, c0003a9.f0000b7, c0003a9.f0000b8);
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000CA8D4 File Offset: 0x000C8AD4
		internal static object m000add(string p0)
		{
			return c0001b7.m000601(c0003a9.f0000b5, p0);
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000CA8E4 File Offset: 0x000C8AE4
		internal static string m000ade(RelativeHorizontalPosition p0)
		{
			return (string)c0001b7.m000600(c0003a9.f0000b6, p0, "\\shpbxcolumn");
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000CA900 File Offset: 0x000C8B00
		internal static object m000adf(string p0)
		{
			return c0001b7.m000601(c0003a9.f0000b7, p0);
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000CA910 File Offset: 0x000C8B10
		internal static string m000ae0(RelativeVerticalPosition p0)
		{
			return (string)c0001b7.m000600(c0003a9.f0000b8, p0, "\\shpbypara");
		}

		// Token: 0x04001F06 RID: 7942
		private static Hashtable f0000b5 = new Hashtable();

		// Token: 0x04001F07 RID: 7943
		private static Hashtable f0000b6 = new Hashtable();

		// Token: 0x04001F08 RID: 7944
		private static Hashtable f0000b7 = new Hashtable();

		// Token: 0x04001F09 RID: 7945
		private static Hashtable f0000b8 = new Hashtable();
	}
}
