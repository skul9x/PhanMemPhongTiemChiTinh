using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS028
{
	// Token: 0x020002EE RID: 750
	internal class c0000e0
	{
		// Token: 0x06001AA1 RID: 6817 RVA: 0x0007E2D0 File Offset: 0x0007C4D0
		static c0000e0()
		{
			c0001b7.m0005ff(new object[]
			{
				"none",
				ZoomType.Custom,
				"full-page",
				ZoomType.FullPage,
				"best-fit",
				ZoomType.PageWidth,
				"text-fit",
				ZoomType.TextFit
			}, c0000e0.f000534, c0000e0.f000535);
			c0001b7.m0005ff(new object[]
			{
				"letter",
				enum0001d0.f000990,
				"e-mail",
				enum0001d0.f000991
			}, c0000e0.f000536, c0000e0.f000537);
			c0001b7.m0005ff(new object[]
			{
				"catalog",
				enum0001f4.f000aae,
				"email",
				enum0001f4.f000991,
				"envelopes",
				enum0001f4.f000aad,
				"fax",
				enum0001f4.f000a85,
				"form-letters",
				enum0001f4.f000aab,
				"mailing-labels",
				enum0001f4.f000aac
			}, c0000e0.f000538, c0000e0.f000539);
			c0001b7.m0005ff(new object[]
			{
				"file",
				enum0001ed.f000090,
				"Access",
				enum0001ed.f000a8c,
				"Excel",
				enum0001ed.f000a8d,
				"QT",
				enum0001ed.f000a8e,
				"ODBC",
				enum0001ed.f000a8f,
				"ODSO",
				enum0001ed.f000a90
			}, c0000e0.f000532, c0000e0.f000533);
			c0001b7.m0005ff(new object[]
			{
				"new-document",
				enum0001ea.f000a83,
				"printer",
				enum0001ea.f000a84,
				"email",
				enum0001ea.f000991,
				"fax",
				enum0001ea.f000a85
			}, c0000e0.f000530, c0000e0.f000531);
			c0001b7.m0005ff(new object[]
			{
				"CompressPunctuation",
				enum00007c.f000196,
				"CompressPunctuationAndJapaneseKana",
				enum00007c.f000197,
				"DontCompress",
				enum00007c.f000195
			}, c0000e0.f00052e, c0000e0.f00052f);
			c0001b7.m0005ff(new object[]
			{
				"tracked-changes",
				ProtectionType.AllowOnlyRevisions,
				"comments",
				ProtectionType.AllowOnlyComments,
				"forms",
				ProtectionType.AllowOnlyFormFields,
				"read-only",
				ProtectionType.ReadOnly,
				"none",
				ProtectionType.NoProtection
			}, c0000e0.f00052c, c0000e0.f00052d);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x0007E638 File Offset: 0x0007C838
		internal static ProtectionType m000269(string p0)
		{
			return (ProtectionType)c0001b7.m000600(c0000e0.f00052c, p0, ProtectionType.NoProtection);
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x0007E650 File Offset: 0x0007C850
		internal static string m00026a(ProtectionType p0)
		{
			return (string)c0001b7.m000600(c0000e0.f00052d, p0, "none");
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0007E66C File Offset: 0x0007C86C
		internal static enum00007c m00026b(string p0)
		{
			return (enum00007c)c0001b7.m000600(c0000e0.f00052e, p0, enum00007c.f000195);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0007E684 File Offset: 0x0007C884
		internal static string m00026c(enum00007c p0)
		{
			return (string)c0001b7.m000600(c0000e0.f00052f, p0, "DontCompress");
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0007E6A0 File Offset: 0x0007C8A0
		internal static enum0001d3 m00026d(string p0)
		{
			if (p0 != null && p0 == "clean")
			{
				return enum0001d3.f000a08;
			}
			return enum0001d3.f0000e3;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x0007E6C4 File Offset: 0x0007C8C4
		internal static string m00026e(enum0001d3 p0)
		{
			if (p0 == enum0001d3.f000a08)
			{
				return "clean";
			}
			return "";
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0007E6E4 File Offset: 0x0007C8E4
		internal static ViewType m00026f(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "normal")
				{
					return ViewType.Normal;
				}
				if (p0 == "print")
				{
					return ViewType.PageLayout;
				}
				if (p0 == "outline")
				{
					return ViewType.Outline;
				}
				if (p0 == "master-pages")
				{
					return ViewType.Outline;
				}
				if (p0 == "web")
				{
					return ViewType.Web;
				}
			}
			return ViewType.PageLayout;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0007E744 File Offset: 0x0007C944
		internal static string m000270(ViewType p0)
		{
			switch (p0)
			{
			case ViewType.PageLayout:
				return "print";
			case ViewType.Outline:
				return "master-pages";
			case ViewType.Normal:
				return "normal";
			case ViewType.Web:
				return "web";
			}
			return "print";
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x0007E790 File Offset: 0x0007C990
		internal static ZoomType m000271(string p0)
		{
			return (ZoomType)c0001b7.m000600(c0000e0.f000534, p0, ZoomType.Custom);
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0007E7A8 File Offset: 0x0007C9A8
		internal static string m000272(ZoomType p0)
		{
			return (string)c0001b7.m000600(c0000e0.f000535, p0, "none");
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0007E7C4 File Offset: 0x0007C9C4
		internal static enum0001d0 m000273(string p0)
		{
			return (enum0001d0)c0001b7.m000600(c0000e0.f000536, p0, enum0001d0.f00035f);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0007E7DC File Offset: 0x0007C9DC
		internal static string m000274(enum0001d0 p0)
		{
			return (string)c0001b7.m000600(c0000e0.f000537, p0, "");
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0007E7F8 File Offset: 0x0007C9F8
		internal static enum0001f4 m000275(string p0)
		{
			return (enum0001f4)c0001b7.m000600(c0000e0.f000538, p0, enum0001f4.f000aaa);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x0007E810 File Offset: 0x0007CA10
		internal static string m000276(enum0001f4 p0)
		{
			return (string)c0001b7.m000600(c0000e0.f000539, p0, "");
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x0007E82C File Offset: 0x0007CA2C
		internal static enum0001ea m000277(string p0)
		{
			return (enum0001ea)c0001b7.m000600(c0000e0.f000530, p0, enum0001ea.f000a83);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x0007E844 File Offset: 0x0007CA44
		internal static string m000278(enum0001ea p0)
		{
			return (string)c0001b7.m000600(c0000e0.f000531, p0, "");
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x0007E860 File Offset: 0x0007CA60
		internal static enum0001ed m000279(string p0)
		{
			return (enum0001ed)c0001b7.m000600(c0000e0.f000532, p0, enum0001ed.f000a8b);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x0007E878 File Offset: 0x0007CA78
		internal static string m00027a(enum0001ed p0)
		{
			return (string)c0001b7.m000600(c0000e0.f000533, p0, "");
		}

		// Token: 0x04001833 RID: 6195
		private static Hashtable f00052c = new Hashtable();

		// Token: 0x04001834 RID: 6196
		private static Hashtable f00052d = new Hashtable();

		// Token: 0x04001835 RID: 6197
		private static Hashtable f00052e = new Hashtable();

		// Token: 0x04001836 RID: 6198
		private static Hashtable f00052f = new Hashtable();

		// Token: 0x04001837 RID: 6199
		private static Hashtable f000530 = new Hashtable();

		// Token: 0x04001838 RID: 6200
		private static Hashtable f000531 = new Hashtable();

		// Token: 0x04001839 RID: 6201
		private static Hashtable f000532 = new Hashtable();

		// Token: 0x0400183A RID: 6202
		private static Hashtable f000533 = new Hashtable();

		// Token: 0x0400183B RID: 6203
		private static Hashtable f000534 = new Hashtable();

		// Token: 0x0400183C RID: 6204
		private static Hashtable f000535 = new Hashtable();

		// Token: 0x0400183D RID: 6205
		private static Hashtable f000536 = new Hashtable();

		// Token: 0x0400183E RID: 6206
		private static Hashtable f000537 = new Hashtable();

		// Token: 0x0400183F RID: 6207
		private static Hashtable f000538 = new Hashtable();

		// Token: 0x04001840 RID: 6208
		private static Hashtable f000539 = new Hashtable();
	}
}
