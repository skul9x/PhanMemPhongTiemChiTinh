using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS030
{
	// Token: 0x0200030F RID: 783
	internal class c0000ce
	{
		// Token: 0x06001B92 RID: 7058 RVA: 0x00088C7C File Offset: 0x00086E7C
		static c0000ce()
		{
			c0001b7.m0005ff(new object[]
			{
				"none",
				ZoomType.Custom,
				"fullPage",
				ZoomType.FullPage,
				"bestFit",
				ZoomType.PageWidth,
				"textFit",
				ZoomType.TextFit
			}, c0000ce.f000534, c0000ce.f000535);
			c0001b7.m0005ff(new object[]
			{
				"letter",
				enum0001d0.f000990,
				"eMail",
				enum0001d0.f000991
			}, c0000ce.f000536, c0000ce.f000537);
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
				"formLetters",
				enum0001f4.f000aab,
				"mailingLabels",
				enum0001f4.f000aac
			}, c0000ce.f000538, c0000ce.f000539);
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
			}, c0000ce.f000532, c0000ce.f000533);
			c0001b7.m0005ff(new object[]
			{
				"newDocument",
				enum0001ea.f000a83,
				"printer",
				enum0001ea.f000a84,
				"email",
				enum0001ea.f000991,
				"fax",
				enum0001ea.f000a85
			}, c0000ce.f000530, c0000ce.f000531);
			c0001b7.m0005ff(new object[]
			{
				"compressPunctuation",
				enum00007c.f000196,
				"compressPunctuationAndJapaneseKana",
				enum00007c.f000197,
				"doNotCompress",
				enum00007c.f000195
			}, c0000ce.f00052e, c0000ce.f00052f);
			c0001b7.m0005ff(new object[]
			{
				"trackedChanges",
				ProtectionType.AllowOnlyRevisions,
				"comments",
				ProtectionType.AllowOnlyComments,
				"forms",
				ProtectionType.AllowOnlyFormFields,
				"readOnly",
				ProtectionType.ReadOnly,
				"none",
				ProtectionType.NoProtection
			}, c0000ce.f00052c, c0000ce.f00052d);
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x00088FE4 File Offset: 0x000871E4
		internal static ProtectionType m000226(string p0)
		{
			return (ProtectionType)c0001b7.m000600(c0000ce.f00052c, p0, ProtectionType.NoProtection);
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x00088FFC File Offset: 0x000871FC
		internal static string m000227(ProtectionType p0)
		{
			return (string)c0001b7.m000600(c0000ce.f00052d, p0, "none");
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x00089018 File Offset: 0x00087218
		internal static enum00007c m000228(string p0)
		{
			return (enum00007c)c0001b7.m000600(c0000ce.f00052e, p0, enum00007c.f000195);
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x00089030 File Offset: 0x00087230
		internal static string m000229(enum00007c p0)
		{
			return (string)c0001b7.m000600(c0000ce.f00052f, p0, "DontCompress");
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x0008904C File Offset: 0x0008724C
		internal static enum0001d3 m00022a(string p0)
		{
			if (p0 != null && p0 == "clean")
			{
				return enum0001d3.f000a08;
			}
			return enum0001d3.f0000e3;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x00089070 File Offset: 0x00087270
		internal static string m00022b(enum0001d3 p0)
		{
			if (p0 == enum0001d3.f000a08)
			{
				return "clean";
			}
			return "";
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00089090 File Offset: 0x00087290
		internal static ViewType m00022c(string p0)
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
				if (p0 == "masterPages")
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

		// Token: 0x06001B9B RID: 7067 RVA: 0x000890F0 File Offset: 0x000872F0
		internal static string m00022d(ViewType p0)
		{
			switch (p0)
			{
			case ViewType.Outline:
				return "masterPages";
			case ViewType.Normal:
				return "normal";
			case ViewType.Web:
				return "web";
			default:
				return "";
			}
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x0008912C File Offset: 0x0008732C
		internal static ZoomType m00022e(string p0)
		{
			return (ZoomType)c0001b7.m000600(c0000ce.f000534, p0, ZoomType.Custom);
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x00089144 File Offset: 0x00087344
		internal static string m00022f(ZoomType p0)
		{
			return (string)c0001b7.m000600(c0000ce.f000535, p0, "none");
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x00089160 File Offset: 0x00087360
		internal static enum0001d0 m000230(string p0)
		{
			return (enum0001d0)c0001b7.m000600(c0000ce.f000536, p0, enum0001d0.f00035f);
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x00089178 File Offset: 0x00087378
		internal static string m000231(enum0001d0 p0)
		{
			return (string)c0001b7.m000600(c0000ce.f000537, p0, "");
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x00089194 File Offset: 0x00087394
		internal static enum0001f4 m000232(string p0)
		{
			return (enum0001f4)c0001b7.m000600(c0000ce.f000538, p0, enum0001f4.f000aaa);
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000891AC File Offset: 0x000873AC
		internal static string m000233(enum0001f4 p0)
		{
			return (string)c0001b7.m000600(c0000ce.f000539, p0, "");
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x000891C8 File Offset: 0x000873C8
		internal static enum0001ea m000234(string p0)
		{
			return (enum0001ea)c0001b7.m000600(c0000ce.f000530, p0, enum0001ea.f000a83);
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x000891E0 File Offset: 0x000873E0
		internal static string m000235(enum0001ea p0)
		{
			return (string)c0001b7.m000600(c0000ce.f000531, p0, "");
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000891FC File Offset: 0x000873FC
		internal static enum0001ed m000236(string p0)
		{
			return (enum0001ed)c0001b7.m000600(c0000ce.f000532, p0, enum0001ed.f000a8b);
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x00089214 File Offset: 0x00087414
		internal static string m000237(enum0001ed p0)
		{
			return (string)c0001b7.m000600(c0000ce.f000533, p0, "");
		}

		// Token: 0x04001883 RID: 6275
		private static readonly Hashtable f00052c = new Hashtable();

		// Token: 0x04001884 RID: 6276
		private static readonly Hashtable f00052d = new Hashtable();

		// Token: 0x04001885 RID: 6277
		private static readonly Hashtable f00052e = new Hashtable();

		// Token: 0x04001886 RID: 6278
		private static readonly Hashtable f00052f = new Hashtable();

		// Token: 0x04001887 RID: 6279
		private static readonly Hashtable f000530 = new Hashtable();

		// Token: 0x04001888 RID: 6280
		private static readonly Hashtable f000531 = new Hashtable();

		// Token: 0x04001889 RID: 6281
		private static readonly Hashtable f000532 = new Hashtable();

		// Token: 0x0400188A RID: 6282
		private static readonly Hashtable f000533 = new Hashtable();

		// Token: 0x0400188B RID: 6283
		private static readonly Hashtable f000534 = new Hashtable();

		// Token: 0x0400188C RID: 6284
		private static readonly Hashtable f000535 = new Hashtable();

		// Token: 0x0400188D RID: 6285
		private static readonly Hashtable f000536 = new Hashtable();

		// Token: 0x0400188E RID: 6286
		private static readonly Hashtable f000537 = new Hashtable();

		// Token: 0x0400188F RID: 6287
		private static readonly Hashtable f000538 = new Hashtable();

		// Token: 0x04001890 RID: 6288
		private static readonly Hashtable f000539 = new Hashtable();
	}
}
