using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS030
{
	// Token: 0x02000312 RID: 786
	internal class c00010e
	{
		// Token: 0x06001BD4 RID: 7124 RVA: 0x0008BA90 File Offset: 0x00089C90
		static c00010e()
		{
			c0001b7.m0005ff(new object[]
			{
				"continue",
				CellMerge.Previous,
				"restart",
				CellMerge.First
			}, c00010e.f000510, c00010e.f000511);
			c0001b7.m0005ff(new object[]
			{
				"top",
				CellVerticalAlignment.Top,
				"center",
				CellVerticalAlignment.Center,
				"bottom",
				CellVerticalAlignment.Bottom
			}, c00010e.f00050e, c00010e.f00050f);
			c0001b7.m0005ff(new object[]
			{
				"left",
				RowAlignment.Left,
				"center",
				RowAlignment.Center,
				"right",
				RowAlignment.Right
			}, c00010e.f00050c, c00010e.f00050d);
			c0001b7.m0005ff(new object[]
			{
				"auto",
				HeightRule.Auto,
				"exact",
				HeightRule.Exactly,
				"atLeast",
				HeightRule.AtLeast
			}, c00010e.f00050a, c00010e.f00050b);
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x0008BC0C File Offset: 0x00089E0C
		internal static HeightRule m000368(string p0)
		{
			return (HeightRule)c0001b7.m000600(c00010e.f00050a, p0, HeightRule.Auto);
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0008BC24 File Offset: 0x00089E24
		internal static string m000369(HeightRule p0)
		{
			return (string)c0001b7.m000600(c00010e.f00050b, p0, "");
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x0008BC40 File Offset: 0x00089E40
		internal static RowAlignment m00036a(string p0)
		{
			return (RowAlignment)c0001b7.m000600(c00010e.f00050c, p0, RowAlignment.Left);
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x0008BC58 File Offset: 0x00089E58
		internal static string m00036b(RowAlignment p0)
		{
			return (string)c0001b7.m000600(c00010e.f00050d, p0, "");
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0008BC74 File Offset: 0x00089E74
		internal static CellVerticalAlignment m00036c(string p0)
		{
			return (CellVerticalAlignment)c0001b7.m000600(c00010e.f00050e, p0, CellVerticalAlignment.Top);
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x0008BC8C File Offset: 0x00089E8C
		internal static string m00036d(CellVerticalAlignment p0)
		{
			return (string)c0001b7.m000600(c00010e.f00050f, p0, "");
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0008BCA8 File Offset: 0x00089EA8
		internal static CellMerge m00036e(string p0)
		{
			return (CellMerge)c0001b7.m000600(c00010e.f000510, p0, CellMerge.None);
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0008BCC0 File Offset: 0x00089EC0
		internal static string m00036f(CellMerge p0)
		{
			return (string)c0001b7.m000600(c00010e.f000511, p0, "");
		}

		// Token: 0x040018BB RID: 6331
		private static readonly Hashtable f00050a = new Hashtable();

		// Token: 0x040018BC RID: 6332
		private static readonly Hashtable f00050b = new Hashtable();

		// Token: 0x040018BD RID: 6333
		private static readonly Hashtable f00050c = new Hashtable();

		// Token: 0x040018BE RID: 6334
		private static readonly Hashtable f00050d = new Hashtable();

		// Token: 0x040018BF RID: 6335
		private static readonly Hashtable f00050e = new Hashtable();

		// Token: 0x040018C0 RID: 6336
		private static readonly Hashtable f00050f = new Hashtable();

		// Token: 0x040018C1 RID: 6337
		private static readonly Hashtable f000510 = new Hashtable();

		// Token: 0x040018C2 RID: 6338
		private static readonly Hashtable f000511 = new Hashtable();
	}
}
