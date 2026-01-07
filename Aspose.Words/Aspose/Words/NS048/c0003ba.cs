using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS048
{
	// Token: 0x0200040B RID: 1035
	internal class c0003ba
	{
		// Token: 0x06002513 RID: 9491 RVA: 0x000CAC28 File Offset: 0x000C8E28
		private c0003ba()
		{
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x000CAC30 File Offset: 0x000C8E30
		static c0003ba()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\trqc",
				RowAlignment.Center,
				"\\trql",
				RowAlignment.Left,
				"\\trqr",
				RowAlignment.Right
			}, c0003ba.f00050c, c0003ba.f00050d);
			c0001b7.m0005ff(new object[]
			{
				"\\tphcol",
				RelativeHorizontalPosition.Column,
				"\\tphmrg",
				RelativeHorizontalPosition.Margin,
				"\\tphpg",
				RelativeHorizontalPosition.Page
			}, c0003ba.f0000b5, c0003ba.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				"\\tpvmrg",
				RelativeVerticalPosition.Margin,
				"\\tpvpara",
				RelativeVerticalPosition.Paragraph,
				"\\tpvpg",
				RelativeVerticalPosition.Page
			}, c0003ba.f0000b7, c0003ba.f0000b8);
			c0001b7.m0005ff(new object[]
			{
				"\\tposxc",
				HorizontalAlignment.Center,
				"\\tposxi",
				HorizontalAlignment.Inside,
				"\\tposxl",
				HorizontalAlignment.Left,
				"\\tposxo",
				HorizontalAlignment.Outside,
				"\\tposxr",
				HorizontalAlignment.Right
			}, c0003ba.f0000b9, c0003ba.f0000ba);
			c0001b7.m0005ff(new object[]
			{
				"\\tposyb",
				VerticalAlignment.Bottom,
				"\\tposyc",
				VerticalAlignment.Center,
				"\\tposyil",
				VerticalAlignment.Inline,
				"\\tposyin",
				VerticalAlignment.Inside,
				"\\tposyout",
				VerticalAlignment.Outside,
				"\\tposyt",
				VerticalAlignment.Top
			}, c0003ba.f0000bb, c0003ba.f0000bc);
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x000CAE7C File Offset: 0x000C907C
		internal static object m000b21(string p0)
		{
			return c0001b7.m000601(c0003ba.f00050c, p0);
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000CAE8C File Offset: 0x000C908C
		internal static string m000b22(RowAlignment p0)
		{
			return (string)c0001b7.m000601(c0003ba.f00050d, p0);
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x000CAEA4 File Offset: 0x000C90A4
		internal static object m000add(string p0)
		{
			return c0001b7.m000601(c0003ba.f0000b5, p0);
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x000CAEB4 File Offset: 0x000C90B4
		internal static string m000ade(RelativeHorizontalPosition p0)
		{
			return (string)c0001b7.m000600(c0003ba.f0000b6, p0, "\\tphcol");
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x000CAED0 File Offset: 0x000C90D0
		internal static object m000adf(string p0)
		{
			return c0001b7.m000601(c0003ba.f0000b7, p0);
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000CAEE0 File Offset: 0x000C90E0
		internal static string m000ae0(RelativeVerticalPosition p0)
		{
			return (string)c0001b7.m000600(c0003ba.f0000b8, p0, "\\tpvmrg");
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000CAEFC File Offset: 0x000C90FC
		internal static object m000b23(string p0)
		{
			return c0001b7.m000601(c0003ba.f0000b9, p0);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000CAF0C File Offset: 0x000C910C
		internal static string m000b24(HorizontalAlignment p0)
		{
			return (string)c0001b7.m000601(c0003ba.f0000ba, p0);
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x000CAF24 File Offset: 0x000C9124
		internal static object m000b25(string p0)
		{
			return c0001b7.m000601(c0003ba.f0000bb, p0);
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000CAF34 File Offset: 0x000C9134
		internal static string m000b26(VerticalAlignment p0)
		{
			return (string)c0001b7.m000601(c0003ba.f0000bc, p0);
		}

		// Token: 0x04001F0E RID: 7950
		private static Hashtable f00050c = new Hashtable();

		// Token: 0x04001F0F RID: 7951
		private static Hashtable f00050d = new Hashtable();

		// Token: 0x04001F10 RID: 7952
		private static Hashtable f0000b5 = new Hashtable();

		// Token: 0x04001F11 RID: 7953
		private static Hashtable f0000b6 = new Hashtable();

		// Token: 0x04001F12 RID: 7954
		private static Hashtable f0000b7 = new Hashtable();

		// Token: 0x04001F13 RID: 7955
		private static Hashtable f0000b8 = new Hashtable();

		// Token: 0x04001F14 RID: 7956
		private static Hashtable f0000b9 = new Hashtable();

		// Token: 0x04001F15 RID: 7957
		private static Hashtable f0000ba = new Hashtable();

		// Token: 0x04001F16 RID: 7958
		private static Hashtable f0000bb = new Hashtable();

		// Token: 0x04001F17 RID: 7959
		private static Hashtable f0000bc = new Hashtable();
	}
}
