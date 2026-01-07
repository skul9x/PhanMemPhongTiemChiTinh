using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x02000090 RID: 144
	internal class c00004b
	{
		// Token: 0x06000733 RID: 1843 RVA: 0x00011E04 File Offset: 0x00010004
		private c00004b()
		{
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00011E0C File Offset: 0x0001000C
		static c00004b()
		{
			c0001b7.m0005ff(new object[]
			{
				0,
				RelativeHorizontalPosition.Column,
				1,
				RelativeHorizontalPosition.Margin,
				2,
				RelativeHorizontalPosition.Page
			}, c00004b.f0000b5, c00004b.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				0,
				RelativeVerticalPosition.Margin,
				2,
				RelativeVerticalPosition.Paragraph,
				1,
				RelativeVerticalPosition.Page
			}, c00004b.f0000b7, c00004b.f0000b8);
			c0001b7.m0005ff(new object[]
			{
				-1,
				HorizontalAlignment.None,
				0,
				HorizontalAlignment.Left,
				-4,
				HorizontalAlignment.Center,
				-8,
				HorizontalAlignment.Right,
				-12,
				HorizontalAlignment.Inside,
				-16,
				HorizontalAlignment.Outside
			}, c00004b.f0000b9, c00004b.f0000ba);
			c0001b7.m0005ff(new object[]
			{
				-1,
				VerticalAlignment.None,
				0,
				VerticalAlignment.Inline,
				-4,
				VerticalAlignment.Top,
				-8,
				VerticalAlignment.Center,
				-12,
				VerticalAlignment.Bottom,
				-16,
				VerticalAlignment.Inside,
				-20,
				VerticalAlignment.Outside
			}, c00004b.f0000bb, c00004b.f0000bc);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00012030 File Offset: 0x00010230
		internal static RelativeHorizontalPosition m00008f(int p0)
		{
			return (RelativeHorizontalPosition)c0001b7.m000600(c00004b.f0000b5, p0, RelativeHorizontalPosition.Column);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00012050 File Offset: 0x00010250
		internal static int m000090(RelativeHorizontalPosition p0)
		{
			return (int)c0001b7.m000600(c00004b.f0000b6, p0, 0);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00012070 File Offset: 0x00010270
		internal static RelativeVerticalPosition m000091(int p0)
		{
			return (RelativeVerticalPosition)c0001b7.m000600(c00004b.f0000b7, p0, RelativeVerticalPosition.Paragraph);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00012090 File Offset: 0x00010290
		internal static int m000092(RelativeVerticalPosition p0)
		{
			return (int)c0001b7.m000600(c00004b.f0000b8, p0, 2);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000120B0 File Offset: 0x000102B0
		internal static object m000093(int p0)
		{
			return c0001b7.m000601(c00004b.f0000b9, p0);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x000120C4 File Offset: 0x000102C4
		internal static int m000094(HorizontalAlignment p0)
		{
			return (int)c0001b7.m000600(c00004b.f0000ba, p0, -1);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x000120E4 File Offset: 0x000102E4
		internal static object m000095(int p0)
		{
			return c0001b7.m000601(c00004b.f0000bb, p0);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000120F8 File Offset: 0x000102F8
		internal static int m000096(VerticalAlignment p0)
		{
			return (int)c0001b7.m000600(c00004b.f0000bc, p0, -1);
		}

		// Token: 0x04000437 RID: 1079
		private const int f0000b1 = 0;

		// Token: 0x04000438 RID: 1080
		private const int f0000b2 = 2;

		// Token: 0x04000439 RID: 1081
		private const int f0000b3 = -1;

		// Token: 0x0400043A RID: 1082
		private const int f0000b4 = -1;

		// Token: 0x0400043B RID: 1083
		private static readonly Hashtable f0000b5 = new Hashtable();

		// Token: 0x0400043C RID: 1084
		private static readonly Hashtable f0000b6 = new Hashtable();

		// Token: 0x0400043D RID: 1085
		private static readonly Hashtable f0000b7 = new Hashtable();

		// Token: 0x0400043E RID: 1086
		private static readonly Hashtable f0000b8 = new Hashtable();

		// Token: 0x0400043F RID: 1087
		private static readonly Hashtable f0000b9 = new Hashtable();

		// Token: 0x04000440 RID: 1088
		private static readonly Hashtable f0000ba = new Hashtable();

		// Token: 0x04000441 RID: 1089
		private static readonly Hashtable f0000bb = new Hashtable();

		// Token: 0x04000442 RID: 1090
		private static readonly Hashtable f0000bc = new Hashtable();
	}
}
