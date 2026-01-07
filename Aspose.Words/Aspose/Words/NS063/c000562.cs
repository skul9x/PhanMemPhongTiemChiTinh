using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS047;

namespace Aspose.Words.NS063
{
	// Token: 0x020004EB RID: 1259
	internal class c000562 : c00055f
	{
		// Token: 0x06002D86 RID: 11654 RVA: 0x00108190 File Offset: 0x00106390
		internal c000562(string documentBaseName, Document srcDoc, ArrayList navigationPoints) : base(c00055f.m000e96(documentBaseName, false), documentBaseName, srcDoc)
		{
			this.f0019e2 = navigationPoints;
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x001081A8 File Offset: 0x001063A8
		internal void m000e97()
		{
			base.p000185.WriteStartDocument();
			base.p000185.WriteDocType("ncx", "-//NISO//DTD ncx 2005-1//EN", "http://www.daisy.org/z3986/2005/ncx-2005-1.dtd", null);
			base.m000708("ncx");
			base.m000710("xmlns", "http://www.daisy.org/z3986/2005/ncx/");
			base.m000710("version", "2005-1");
			base.m000710("xml:lang", base.m000e93());
			base.m000708("head");
			base.m000e91("dtb:uid", "uid");
			base.m000e91("dtb:depth", "1");
			if (base.p0001d6.SaveOptions.p000333)
			{
				base.m000e91("dtb:generator", "Aspose.Words for .NET 6.5.0.0");
			}
			base.m000e91("dtb:totalPageCount", "0");
			base.m000e91("dtb:maxPageNumber", "0");
			base.m000709();
			string text = c00055f.m000e92(base.p0001d6.BuiltInDocumentProperties.Title);
			this.m000e9d("docTitle", text);
			this.m000e9d("docAuthor", base.p0001d6.BuiltInDocumentProperties.Author);
			this.f0019e7 = c00055f.m000e95(this.f0019e5, true);
			base.m000708("navMap");
			this.m000e9b("level0", 1, text, this.f0019e7);
			if (base.p0001d6.SaveOptions.EpubExportNavigationMapLevel != 0 && this.f0019e2 != null)
			{
				this.m000e9a();
			}
			this.m000e9c();
			base.m000709();
			base.m000707();
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x0010832C File Offset: 0x0010652C
		private void m000e9a()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 2;
			using (IEnumerator enumerator = this.f0019e2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					c0003ad c0003ad = (c0003ad)obj;
					string p = string.Format("{0}#{1}", this.f0019e7, c0003ad.f001464);
					for (int i = num + 1; i < c0003ad.f001465; i++)
					{
						this.m000e9b(string.Format("level{0}-unnamed{1}", i, ++num2), num3, "***", p);
					}
					for (int j = num; j >= c0003ad.f001465; j--)
					{
						this.m000e9c();
					}
					this.m000e9b(string.Format("level{0}-{1}", c0003ad.f001465, c0003ad.f001464), num3, c0003ad.f001466, p);
					num3++;
					num = c0003ad.f001465;
				}
				goto IL_FA;
			}
			IL_F4:
			this.m000e9c();
			IL_FA:
			if (num-- <= 0)
			{
				return;
			}
			goto IL_F4;
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x0010844C File Offset: 0x0010664C
		private void m000e9b(string p0, int p1, string p2, string p3)
		{
			base.m000708("navPoint");
			base.m000710("id", p0);
			base.m000a3a("playOrder", p1);
			this.m000e9d("navLabel", p2);
			base.m000708("content");
			base.m000710("src", p3);
			base.m000709();
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x001084A8 File Offset: 0x001066A8
		private void m000e9c()
		{
			base.m000709();
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x001084B0 File Offset: 0x001066B0
		private void m000e9d(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				base.m000708(p0);
				base.m000708("text");
				base.m00070f(p1);
				base.m00070a();
				base.m00070a();
			}
		}

		// Token: 0x040024DE RID: 9438
		private readonly ArrayList f0019e2;

		// Token: 0x040024DF RID: 9439
		private string f0019e7;
	}
}
