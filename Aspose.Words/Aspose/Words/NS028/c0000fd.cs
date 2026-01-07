using System;
using System.Collections;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS026;

namespace Aspose.Words.NS028
{
	// Token: 0x020002F0 RID: 752
	internal class c0000fd
	{
		// Token: 0x06001ACD RID: 6861 RVA: 0x0007EF80 File Offset: 0x0007D180
		static c0000fd()
		{
			c0001b7.m0005ff(new object[]
			{
				"SingleLevel",
				enum0001cf.f00098d,
				"Multilevel",
				enum0001cf.f00098e,
				"HybridMultilevel",
				enum0001cf.f00098f
			}, c0000fd.f00052a, c0000fd.f00052b);
			c0001b7.m0005ff(new object[]
			{
				"Tab",
				ListTrailingCharacter.Tab,
				"Space",
				ListTrailingCharacter.Space,
				"Nothing",
				ListTrailingCharacter.Nothing
			}, c0000fd.f000528, c0000fd.f000529);
			c0001b7.m0005ff(new object[]
			{
				"left",
				ListLevelAlignment.Left,
				"center",
				ListLevelAlignment.Center,
				"right",
				ListLevelAlignment.Right
			}, c0000fd.f000526, c0000fd.f000527);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0007F0B0 File Offset: 0x0007D2B0
		internal static ListLevelAlignment m000332(string p0)
		{
			return (ListLevelAlignment)c0001b7.m000600(c0000fd.f000526, p0, ListLevelAlignment.Left);
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x0007F0C8 File Offset: 0x0007D2C8
		internal static string m000333(ListLevelAlignment p0)
		{
			return (string)c0001b7.m000600(c0000fd.f000527, p0, "");
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0007F0E4 File Offset: 0x0007D2E4
		internal static ListTrailingCharacter m000334(string p0)
		{
			return (ListTrailingCharacter)c0001b7.m000600(c0000fd.f000528, p0, ListTrailingCharacter.Tab);
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0007F0FC File Offset: 0x0007D2FC
		internal static string m000335(ListTrailingCharacter p0)
		{
			return (string)c0001b7.m000600(c0000fd.f000529, p0, "");
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0007F118 File Offset: 0x0007D318
		internal static enum0001cf m000336(string p0)
		{
			return (enum0001cf)c0001b7.m000600(c0000fd.f00052a, p0, enum0001cf.f00098d);
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0007F130 File Offset: 0x0007D330
		internal static string m000337(enum0001cf p0)
		{
			return (string)c0001b7.m000600(c0000fd.f00052b, p0, "");
		}

		// Token: 0x04001855 RID: 6229
		private static Hashtable f000526 = new Hashtable();

		// Token: 0x04001856 RID: 6230
		private static Hashtable f000527 = new Hashtable();

		// Token: 0x04001857 RID: 6231
		private static Hashtable f000528 = new Hashtable();

		// Token: 0x04001858 RID: 6232
		private static Hashtable f000529 = new Hashtable();

		// Token: 0x04001859 RID: 6233
		private static Hashtable f00052a = new Hashtable();

		// Token: 0x0400185A RID: 6234
		private static Hashtable f00052b = new Hashtable();
	}
}
