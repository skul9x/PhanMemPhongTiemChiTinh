using System;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS032;
using Aspose.Words.NS034;
using Aspose.Words.NS045;

namespace Aspose.Words.NS063
{
	// Token: 0x020004E8 RID: 1256
	internal abstract class c00055f : c000367
	{
		// Token: 0x06002D71 RID: 11633 RVA: 0x00107C0C File Offset: 0x00105E0C
		protected c00055f(string partName, string documentBaseName, Document srcDoc) : this(new c0000de(partName), documentBaseName, srcDoc)
		{
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x00107C1C File Offset: 0x00105E1C
		protected c00055f(c0000de part, string documentBaseName, Document srcDoc) : base(part.p0000a4, c00055f.f0019e6, srcDoc.SaveOptions.ExportPrettyFormat)
		{
			this.f000f20 = part;
			this.f0019e5 = documentBaseName;
			this.f000c89 = srcDoc;
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x00107C60 File Offset: 0x00105E60
		protected void m000e90(string p0, string p1, string p2, string p3)
		{
			if (c0001c3.m00064e(p3))
			{
				base.m000708(p0);
				base.m000710(p1, p2);
				base.m00070f(p3);
				base.m000709();
			}
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x00107C88 File Offset: 0x00105E88
		protected void m000e91(string p0, string p1)
		{
			base.m000708("meta");
			base.m000710("name", p0);
			base.m000710("content", p1);
			base.m000709();
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x00107CB4 File Offset: 0x00105EB4
		protected static string m000e92(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return "Untitled";
			}
			return p0;
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x00107CC8 File Offset: 0x00105EC8
		protected string m000e93()
		{
			string result = "en-US";
			Style style = this.f000c89.Styles[StyleIdentifier.Normal];
			if (style != null)
			{
				int localeId = style.Font.LocaleId;
				string text = c000159.m00046f(localeId);
				if (c0001c3.m00064e(text))
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x00107D10 File Offset: 0x00105F10
		internal c0000de p0003da
		{
			get
			{
				return this.f000f20;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x00107D18 File Offset: 0x00105F18
		internal Document p0001d6
		{
			get
			{
				return this.f000c89;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x00107D20 File Offset: 0x00105F20
		internal string p0003db
		{
			get
			{
				return c00055f.m000e94(this.f0019e5);
			}
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x00107D30 File Offset: 0x00105F30
		internal static string m000e94(string p0)
		{
			return string.Format("OEBPS/{0}_opf.opf", p0);
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002D7C RID: 11644 RVA: 0x00107D40 File Offset: 0x00105F40
		internal string p0003dc
		{
			get
			{
				return c00055f.m000e95(this.f0019e5, false);
			}
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x00107D50 File Offset: 0x00105F50
		internal static string m000e95(string p0, bool p1)
		{
			string format = p1 ? "{0}_body.html" : "OEBPS/{0}_body.html";
			return string.Format(format, p0);
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x00107D74 File Offset: 0x00105F74
		internal string p0003dd
		{
			get
			{
				return c00055f.m000e96(this.f0019e5, false);
			}
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x00107D84 File Offset: 0x00105F84
		internal static string m000e96(string p0, bool p1)
		{
			string format = p1 ? "{0}.ncx" : "OEBPS/{0}.ncx";
			return string.Format(format, p0);
		}

		// Token: 0x040024D8 RID: 9432
		protected const string f0019e4 = "uid";

		// Token: 0x040024D9 RID: 9433
		protected readonly c0000de f000f20;

		// Token: 0x040024DA RID: 9434
		protected readonly string f0019e5;

		// Token: 0x040024DB RID: 9435
		protected readonly Document f000c89;

		// Token: 0x040024DC RID: 9436
		private static readonly Encoding f0019e6 = new UTF8Encoding(false);
	}
}
