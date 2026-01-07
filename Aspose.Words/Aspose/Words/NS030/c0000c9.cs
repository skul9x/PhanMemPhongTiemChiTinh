using System;
using System.Collections;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS026;

namespace Aspose.Words.NS030
{
	// Token: 0x0200030E RID: 782
	internal class c0000c9
	{
		// Token: 0x06001B8A RID: 7050 RVA: 0x00088AB0 File Offset: 0x00086CB0
		static c0000c9()
		{
			c0001b7.m0005ff(new object[]
			{
				"singleLevel",
				enum0001cf.f00098d,
				"multilevel",
				enum0001cf.f00098e,
				"hybridMultilevel",
				enum0001cf.f00098f
			}, c0000c9.f00052a, c0000c9.f00052b);
			c0001b7.m0005ff(new object[]
			{
				"tab",
				ListTrailingCharacter.Tab,
				"space",
				ListTrailingCharacter.Space,
				"nothing",
				ListTrailingCharacter.Nothing
			}, c0000c9.f000528, c0000c9.f000529);
			c0001b7.m0005ff(new object[]
			{
				"left",
				ListLevelAlignment.Left,
				"center",
				ListLevelAlignment.Center,
				"right",
				ListLevelAlignment.Right
			}, c0000c9.f000526, c0000c9.f000527);
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x00088BE0 File Offset: 0x00086DE0
		internal static ListLevelAlignment m000213(string p0)
		{
			return (ListLevelAlignment)c0001b7.m000600(c0000c9.f000526, p0, ListLevelAlignment.Left);
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x00088BF8 File Offset: 0x00086DF8
		internal static string m000214(ListLevelAlignment p0)
		{
			return (string)c0001b7.m000600(c0000c9.f000527, p0, "");
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x00088C14 File Offset: 0x00086E14
		internal static ListTrailingCharacter m000215(string p0)
		{
			return (ListTrailingCharacter)c0001b7.m000600(c0000c9.f000528, p0, ListTrailingCharacter.Tab);
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x00088C2C File Offset: 0x00086E2C
		internal static string m000216(ListTrailingCharacter p0)
		{
			return (string)c0001b7.m000600(c0000c9.f000529, p0, "");
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x00088C48 File Offset: 0x00086E48
		internal static enum0001cf m000217(string p0)
		{
			return (enum0001cf)c0001b7.m000600(c0000c9.f00052a, p0, enum0001cf.f00098d);
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x00088C60 File Offset: 0x00086E60
		internal static string m000218(enum0001cf p0)
		{
			return (string)c0001b7.m000600(c0000c9.f00052b, p0, "");
		}

		// Token: 0x0400187D RID: 6269
		private static readonly Hashtable f000526 = new Hashtable();

		// Token: 0x0400187E RID: 6270
		private static readonly Hashtable f000527 = new Hashtable();

		// Token: 0x0400187F RID: 6271
		private static readonly Hashtable f000528 = new Hashtable();

		// Token: 0x04001880 RID: 6272
		private static readonly Hashtable f000529 = new Hashtable();

		// Token: 0x04001881 RID: 6273
		private static readonly Hashtable f00052a = new Hashtable();

		// Token: 0x04001882 RID: 6274
		private static readonly Hashtable f00052b = new Hashtable();
	}
}
