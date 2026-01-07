using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS040;
using Aspose.Words.NS068;

namespace Aspose.Words.NS074
{
	// Token: 0x0200060A RID: 1546
	internal class c000681
	{
		// Token: 0x06003B08 RID: 15112 RVA: 0x0013BAC4 File Offset: 0x00139CC4
		public c000681(c0001c8 xpsPackage)
		{
			this.f001d82 = xpsPackage;
			this.m001204();
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x0013BAF8 File Offset: 0x00139CF8
		public void m001202()
		{
			this.f001d83.m000707();
			this.m001206();
			this.f001d85.m001210();
			c0002ad.m000006(this.f001d82, false);
			c0002b3.m000006(this.f001d82, false);
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x0013BB30 File Offset: 0x00139D30
		public void m001132(float p0, float p1)
		{
			this.f001d83.m000708("PageContent");
			this.f001d83.m000710("Source", string.Format("Pages/{0}.fpage", this.f001d81));
			this.f001d84 = new c000682(this.f001d85, this.f001d81, p0, p1);
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x0013BB8C File Offset: 0x00139D8C
		public void m001133()
		{
			if (this.f001d86 != null && this.f001d86.Count > 0)
			{
				this.f001d83.m000708("PageContent.LinkTargets");
				foreach (object obj in this.f001d86)
				{
					string p = (string)obj;
					this.f001d83.m000708("LinkTarget");
					this.f001d83.m000710("Name", p);
					this.f001d83.m000709();
				}
				this.f001d86.Clear();
				this.f001d83.m000709();
			}
			this.f001d83.m000709();
			this.f001d84.m001133();
			this.f001d81++;
		}

		// Token: 0x06003B0C RID: 15116 RVA: 0x0013BC70 File Offset: 0x00139E70
		public void m001203(c0005fb p0)
		{
			if (!this.f001d87.Contains(p0.p0000a1))
			{
				string value = this.f001d85.m0011ae(p0.p0000a1);
				this.f001d84.m001203(p0);
				this.f001d86.Add(value);
				this.f001d87.Add(p0.p0000a1);
			}
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x0013BCD0 File Offset: 0x00139ED0
		private void m001204()
		{
			this.f001d85 = new c000683(this.f001d82);
			c0001f2 c0001f = new c0001f2("/Documents/1/FixedDocument.fdoc", "application/vnd.ms-package.xps-fixeddocument+xml");
			this.f001d82.p000089.m000063(c0001f);
			this.f001d83 = new c00021c(c0001f.p0000a4, false);
			this.f001d83.m000706("FixedDocument");
			this.f001d83.m000710("xmlns", "http://schemas.microsoft.com/xps/2005/06");
			this.m001205();
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x0013BD4C File Offset: 0x00139F4C
		private void m001205()
		{
			c0001f2 c0001f = new c0001f2("/FixedDocumentSequence.fdseq", "application/vnd.ms-package.xps-fixeddocumentsequence+xml");
			this.f001d82.p000089.m000063(c0001f);
			c00021c c00021c = new c00021c(c0001f.p0000a4, false);
			c00021c.m000706("FixedDocumentSequence");
			c00021c.m000710("xmlns", "http://schemas.microsoft.com/xps/2005/06");
			c00021c.m000708("DocumentReference");
			c00021c.m000710("Source", "Documents/1/FixedDocument.fdoc");
			c00021c.m000709();
			c00021c.m000707();
			this.f001d82.p000137.m000063("http://schemas.microsoft.com/xps/2005/06/fixedrepresentation", "/FixedDocumentSequence.fdseq", false);
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x0013BDE8 File Offset: 0x00139FE8
		private void m001206()
		{
			c0001f2 c0001f = new c0001f2("/docProps/core.xml", "application/vnd.openxmlformats-package.core-properties+xml");
			this.f001d82.p000089.m000063(c0001f);
			c00021c p = new c00021c(c0001f.p0000a4, false);
			c0002b6.m000006(p, this.f001d85.p000264.p000230, this.f001d85.p000264.p00051a, this.f001d85.p000264.p00051c, this.f001d85.p000264.p00051b, this.f001d85.p000264.p00054c, this.f001d85.p000264.p00054d, this.f001d85.p000264.p00054e, this.f001d85.p000264.p00054f, this.f001d85.p000264.p000550, this.f001d85.p000264.p000551, this.f001d85.p000264.p00023d);
			this.f001d82.p000137.m000063("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties", "/docProps/core.xml", false);
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003B10 RID: 15120 RVA: 0x0013BEF8 File Offset: 0x0013A0F8
		public c000682 p000547
		{
			get
			{
				return this.f001d84;
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003B11 RID: 15121 RVA: 0x0013BF00 File Offset: 0x0013A100
		public c000684 p000264
		{
			get
			{
				return this.f001d85.p000264;
			}
		}

		// Token: 0x04002AFD RID: 11005
		private int f001d81 = 1;

		// Token: 0x04002AFE RID: 11006
		private readonly c0001c8 f001d82;

		// Token: 0x04002AFF RID: 11007
		private c00021c f001d83;

		// Token: 0x04002B00 RID: 11008
		private c000682 f001d84;

		// Token: 0x04002B01 RID: 11009
		private c000683 f001d85;

		// Token: 0x04002B02 RID: 11010
		private readonly ArrayList f001d86 = new ArrayList();

		// Token: 0x04002B03 RID: 11011
		private readonly ArrayList f001d87 = new ArrayList();
	}
}
