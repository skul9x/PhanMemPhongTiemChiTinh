using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS032;
using Aspose.Words.NS049;

namespace Aspose.Words.NS063
{
	// Token: 0x020004E7 RID: 1255
	internal class c00055e : i000218
	{
		// Token: 0x06002D6A RID: 11626 RVA: 0x001078C8 File Offset: 0x00105AC8
		void i000218.m0006fa(c000216 p0)
		{
			this.f001788 = p0;
			this.f000c89 = p0.f000ade;
			this.f000542 = new c0000d4();
			this.m000e8a();
			this.m000e8e();
			this.m000e8b();
			this.m000e8c();
			this.m000e8d();
			this.f000542.m00024e(this.f001788.f000a71, "application/epub+zip", 749429103L);
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x00107934 File Offset: 0x00105B34
		private void m000e8a()
		{
			if (c0001c3.m00064e(this.f001788.f000adf))
			{
				this.f0019e0 = Path.GetFileNameWithoutExtension(this.f001788.f000adf);
			}
			else
			{
				string title = this.f000c89.BuiltInDocumentProperties.Title;
				string text = c00055e.f0019e3.Replace(title, string.Empty);
				this.f0019e0 = (c0001c3.m00064e(text) ? text : "document");
			}
			this.f0019e0 = this.f0019e0.Replace(' ', '_');
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x001079B8 File Offset: 0x00105BB8
		private void m000e8b()
		{
			c000560 c = new c000560(this.f0019e0, this.f000c89);
			c.m000e97();
			this.f000542.p000089.m000063(c.p0003da);
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x001079F4 File Offset: 0x00105BF4
		private void m000e8c()
		{
			c000561 c = new c000561(this.f0019e0, this.f000c89, this.f0019e1);
			c.m000e97();
			this.f000542.p000089.m000063(c.p0003da);
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x00107A38 File Offset: 0x00105C38
		private void m000e8d()
		{
			c000562 c = new c000562(this.f0019e0, this.f000c89, this.f0019e2);
			c.m000e97();
			this.f000542.p000089.m000063(c.p0003da);
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x00107A7C File Offset: 0x00105C7C
		private void m000e8e()
		{
			SaveOptions saveOptions = this.f000c89.SaveOptions.m0000f3();
			try
			{
				this.f000c89.SaveOptions.HtmlExportXhtmlTransitional = true;
				this.f000c89.SaveOptions.p000335 = "application/xhtml+xml";
				this.f000c89.SaveOptions.HtmlExportTextInputFormFieldAsText = true;
				this.f000c89.SaveOptions.p000336 = true;
				this.f000c89.SaveOptions.p000337 = true;
				c0000de c0000de = new c0000de(c00055f.m000e95(this.f0019e0, false));
				c0003c0 c0003c = new c0003c0();
				c0003c.p000611 = this.f000c89.SaveOptions.EpubExportNavigationMapLevel;
				c0003c.m0006fa(this.f000c89, c0000de.p0000a4, null, true);
				this.f0019e1 = c0003c.p00060f;
				this.f0019e2 = c0003c.p000612;
				this.m000e8f();
				this.f000542.p000089.m000063(c0000de);
			}
			finally
			{
				this.f000c89.SaveOptions = saveOptions;
			}
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x00107B84 File Offset: 0x00105D84
		private void m000e8f()
		{
			if (this.f0019e1 != null)
			{
				foreach (object obj in this.f0019e1)
				{
					c00021b c00021b = (c00021b)obj;
					c0000de p = new c0000de("OEBPS/" + c00021b.p000184, c00021b.m000705());
					this.f000542.p000089.m000063(p);
				}
			}
		}

		// Token: 0x040024D1 RID: 9425
		private c000216 f001788;

		// Token: 0x040024D2 RID: 9426
		private Document f000c89;

		// Token: 0x040024D3 RID: 9427
		private c0000d4 f000542;

		// Token: 0x040024D4 RID: 9428
		private string f0019e0;

		// Token: 0x040024D5 RID: 9429
		private ArrayList f0019e1;

		// Token: 0x040024D6 RID: 9430
		private ArrayList f0019e2;

		// Token: 0x040024D7 RID: 9431
		private static readonly Regex f0019e3 = new Regex("[^_-a-zA-Z0-9 ]*", RegexOptions.Singleline);
	}
}
