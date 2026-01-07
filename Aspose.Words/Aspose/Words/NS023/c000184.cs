using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS023
{
	// Token: 0x020002AB RID: 683
	internal class c000184
	{
		// Token: 0x06001770 RID: 6000 RVA: 0x00066A74 File Offset: 0x00064C74
		static c000184()
		{
			c0001b7.m0005ff(new object[]
			{
				"none",
				16777215,
				"maroon",
				c000184.m0004f4(KnownColor.Maroon),
				"red",
				c000184.m0004f4(KnownColor.Red),
				"orange",
				c000184.m0004f4(KnownColor.Orange),
				"yellow",
				c000184.m0004f4(KnownColor.Yellow),
				"olive",
				c000184.m0004f4(KnownColor.Olive),
				"purple",
				c000184.m0004f4(KnownColor.Purple),
				"fuchsia",
				c000184.m0004f4(KnownColor.Fuchsia),
				"white",
				c000184.m0004f4(KnownColor.White),
				"lime",
				c000184.m0004f4(KnownColor.Lime),
				"green",
				c000184.m0004f4(KnownColor.Green),
				"navy",
				c000184.m0004f4(KnownColor.Navy),
				"blue",
				c000184.m0004f4(KnownColor.Blue),
				"aqua",
				c000184.m0004f4(KnownColor.Aqua),
				"teal",
				c000184.m0004f4(KnownColor.Teal),
				"black",
				c000184.m0004f4(KnownColor.Black),
				"silver",
				c000184.m0004f4(KnownColor.Silver),
				"gray",
				c000184.m0004f4(KnownColor.Gray)
			}, c000184.f000761, c000184.f000762);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x00066C80 File Offset: 0x00064E80
		internal static int m0004f2(string p0)
		{
			return (int)c0001b7.m000600(c000184.f000761, p0, Color.Empty.ToArgb());
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00066CB0 File Offset: 0x00064EB0
		internal static string m0004f3(int p0)
		{
			return (string)c0001b7.m000600(c000184.f000762, p0, "");
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00066CCC File Offset: 0x00064ECC
		private static int m0004f4(KnownColor p0)
		{
			return Color.FromKnownColor(p0).ToArgb();
		}

		// Token: 0x04001695 RID: 5781
		private static readonly Hashtable f000761 = new Hashtable();

		// Token: 0x04001696 RID: 5782
		private static readonly Hashtable f000762 = new Hashtable();
	}
}
