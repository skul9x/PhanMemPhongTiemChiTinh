using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS028
{
	// Token: 0x020002EC RID: 748
	internal class c0000bd
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x0007BC74 File Offset: 0x00079E74
		static c0000bd()
		{
			c0001b7.m0005ff(new object[]
			{
				"pct",
				enum0001bb.f000922,
				"dxa",
				enum0001bb.f000923,
				"auto",
				enum0001bb.f0000e3
			}, c0000bd.f000512, c0000bd.f000513);
			c0001b7.m0005ff(new object[]
			{
				"continue",
				CellMerge.Previous,
				"restart",
				CellMerge.First
			}, c0000bd.f000510, c0000bd.f000511);
			c0001b7.m0005ff(new object[]
			{
				"top",
				CellVerticalAlignment.Top,
				"center",
				CellVerticalAlignment.Center,
				"bottom",
				CellVerticalAlignment.Bottom
			}, c0000bd.f00050e, c0000bd.f00050f);
			c0001b7.m0005ff(new object[]
			{
				"left",
				RowAlignment.Left,
				"center",
				RowAlignment.Center,
				"right",
				RowAlignment.Right
			}, c0000bd.f00050c, c0000bd.f00050d);
			c0001b7.m0005ff(new object[]
			{
				"auto",
				HeightRule.Auto,
				"exact",
				HeightRule.Exactly,
				"at-least",
				HeightRule.AtLeast
			}, c0000bd.f00050a, c0000bd.f00050b);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0007BE58 File Offset: 0x0007A058
		internal static HeightRule m0001e0(string p0)
		{
			return (HeightRule)c0001b7.m000600(c0000bd.f00050a, p0, HeightRule.Auto);
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0007BE70 File Offset: 0x0007A070
		internal static string m0001e1(HeightRule p0)
		{
			return (string)c0001b7.m000600(c0000bd.f00050b, p0, "");
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x0007BE8C File Offset: 0x0007A08C
		internal static RowAlignment m0001e2(string p0)
		{
			return (RowAlignment)c0001b7.m000600(c0000bd.f00050c, p0, RowAlignment.Left);
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x0007BEA4 File Offset: 0x0007A0A4
		internal static string m0001e3(RowAlignment p0)
		{
			return (string)c0001b7.m000600(c0000bd.f00050d, p0, "");
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0007BEC0 File Offset: 0x0007A0C0
		internal static CellVerticalAlignment m0001e4(string p0)
		{
			return (CellVerticalAlignment)c0001b7.m000600(c0000bd.f00050e, p0, CellVerticalAlignment.Top);
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0007BED8 File Offset: 0x0007A0D8
		internal static string m0001e5(CellVerticalAlignment p0)
		{
			return (string)c0001b7.m000600(c0000bd.f00050f, p0, "");
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0007BEF4 File Offset: 0x0007A0F4
		internal static CellMerge m0001e6(string p0)
		{
			return (CellMerge)c0001b7.m000600(c0000bd.f000510, p0, CellMerge.None);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x0007BF0C File Offset: 0x0007A10C
		internal static string m0001e7(CellMerge p0)
		{
			return (string)c0001b7.m000600(c0000bd.f000511, p0, "");
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x0007BF28 File Offset: 0x0007A128
		internal static enum0001bb m0001e8(string p0)
		{
			return (enum0001bb)c0001b7.m000600(c0000bd.f000512, p0, enum0001bb.f0000e3);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x0007BF40 File Offset: 0x0007A140
		internal static string m0001e9(enum0001bb p0)
		{
			return (string)c0001b7.m000600(c0000bd.f000513, p0, "");
		}

		// Token: 0x04001817 RID: 6167
		private static Hashtable f00050a = new Hashtable();

		// Token: 0x04001818 RID: 6168
		private static Hashtable f00050b = new Hashtable();

		// Token: 0x04001819 RID: 6169
		private static Hashtable f00050c = new Hashtable();

		// Token: 0x0400181A RID: 6170
		private static Hashtable f00050d = new Hashtable();

		// Token: 0x0400181B RID: 6171
		private static Hashtable f00050e = new Hashtable();

		// Token: 0x0400181C RID: 6172
		private static Hashtable f00050f = new Hashtable();

		// Token: 0x0400181D RID: 6173
		private static Hashtable f000510 = new Hashtable();

		// Token: 0x0400181E RID: 6174
		private static Hashtable f000511 = new Hashtable();

		// Token: 0x0400181F RID: 6175
		private static Hashtable f000512 = new Hashtable();

		// Token: 0x04001820 RID: 6176
		private static Hashtable f000513 = new Hashtable();
	}
}
