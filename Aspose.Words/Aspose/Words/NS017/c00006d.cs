using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS040;
using Aspose.Words.Properties;

namespace Aspose.Words.NS017
{
	// Token: 0x02000264 RID: 612
	internal class c00006d : i000218, i0001a7
	{
		// Token: 0x060014C3 RID: 5315 RVA: 0x00056B44 File Offset: 0x00054D44
		void i000218.m0006fa(c000216 p0)
		{
			if (p0.f000ade.HasMacros && p0.f000ae0 == SaveFormat.Docx)
			{
				throw new InvalidOperationException(string.Intern("This document contains macros (VBA project) and you are attempting to save it in a Macro-Free format (.DOCX or .DOTX). Such document will be invalid if created. You need to either save it in a Macro-Enabled format (.DOCM or .DOTM) or remove macros before saving using the Document.RemoveMacros method."));
			}
			this.f001788 = p0;
			this.f000542 = new c0001c8();
			this.m000dac();
			c0002b5.m000006(this);
			this.m001292();
			c0002af.m000006(this);
			c0002ad.m000006(this.f000542, this.p0003be);
			c0002b3.m000006(this.f000542, this.p0003be);
			this.f000542.m00024e(p0.f000a71);
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x00056BD8 File Offset: 0x00054DD8
		private void m000dac()
		{
			this.f001788.m0006f8();
			c000062 c = new c000062(this.f000542, this.f001788, this);
			c.m000006();
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x00056C0C File Offset: 0x00054E0C
		private void m001292()
		{
			c00005f p = this.m000de7("/docProps/core.xml", "application/vnd.openxmlformats-package.core-properties+xml", "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties");
			BuiltInDocumentProperties builtInDocumentProperties = this.p00001f.BuiltInDocumentProperties;
			c0002b6.m000006(p, builtInDocumentProperties.Title, builtInDocumentProperties.Subject, builtInDocumentProperties.Author, builtInDocumentProperties.Keywords, builtInDocumentProperties.Comments, builtInDocumentProperties.LastSavedBy, builtInDocumentProperties.RevisionNumber.ToString(), builtInDocumentProperties.LastPrinted, builtInDocumentProperties.CreatedTime, builtInDocumentProperties.LastSavedTime, builtInDocumentProperties.Category);
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x00056C8C File Offset: 0x00054E8C
		internal c00005f m000de7(string p0, string p1, string p2)
		{
			c0001f2 part = this.f000542.m00068d(null, p0, p1, p2);
			return new c00005f(part, this.p0003be);
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x00056CB8 File Offset: 0x00054EB8
		internal c0001c8 p00008a
		{
			get
			{
				return this.f000542;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x00056CC0 File Offset: 0x00054EC0
		internal Document p00001f
		{
			get
			{
				return this.f001788.f000ade;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00056CD0 File Offset: 0x00054ED0
		private bool p0003be
		{
			get
			{
				return this.f001788.f000ade.SaveOptions.ExportPrettyFormat;
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x00056CE8 File Offset: 0x00054EE8
		int i0001a7.m0005b1()
		{
			this.f001e30++;
			return this.f001e30;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x00056D00 File Offset: 0x00054F00
		int i0001a7.m0005b2()
		{
			this.f001e2f++;
			return this.f001e2f;
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x00056D18 File Offset: 0x00054F18
		string i0001a7.m0005b3(byte[] p0)
		{
			return (string)this.f000f87[p0];
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x00056D2C File Offset: 0x00054F2C
		void i0001a7.m0005b4(byte[] p0, string p1)
		{
			this.f000f87.Add(p0, p1);
		}

		// Token: 0x0400155D RID: 5469
		private c000216 f001788;

		// Token: 0x0400155E RID: 5470
		private c0001c8 f000542 = new c0001c8();

		// Token: 0x0400155F RID: 5471
		private int f001e2f;

		// Token: 0x04001560 RID: 5472
		private int f001e30;

		// Token: 0x04001561 RID: 5473
		private readonly Hashtable f000f87 = new Hashtable();
	}
}
