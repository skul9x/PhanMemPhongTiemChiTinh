using System;
using System.Text;

namespace Aspose.Words.NS072
{
	// Token: 0x020005CF RID: 1487
	internal class c00064f : c00062f
	{
		// Token: 0x06003979 RID: 14713 RVA: 0x001342F0 File Offset: 0x001324F0
		public c00064f(c000624 context) : base(context, false)
		{
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x001342FC File Offset: 0x001324FC
		internal static string m001199(string p0, string p1, string p2)
		{
			if (p2 == string.Empty || p2 == null)
			{
				return string.Empty;
			}
			return string.Concat(new string[]
			{
				"<",
				p0,
				(p1 == string.Empty) ? "" : (" " + p1),
				">",
				p2.StartsWith("<") ? "\n" : "",
				p2,
				p2.EndsWith(">") ? "\n" : "",
				"</",
				p0,
				">\n"
			});
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x001343B4 File Offset: 0x001325B4
		internal static string m001199(string p0, string p1)
		{
			return c00064f.m001199(p0, "", p1);
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x001343C4 File Offset: 0x001325C4
		internal static string m001199(string p0, DateTime p1)
		{
			if (!(p1 == DateTime.MinValue))
			{
				return c00064f.m001199(p0, "", p1.ToString("s") + "Z");
			}
			return string.Empty;
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x001343FC File Offset: 0x001325FC
		public override void WriteToPdf(c000621 writer)
		{
			string s = c00064f.m001199("x:xmpmeta", "xmlns:x='adobe:ns:meta/'", c00064f.m001199("rdf:RDF", "xmlns:rdf='http://www.w3.org/1999/02/22-rdf-syntax-ns#'", c00064f.m001199("rdf:Description", "rdf:about='' xmlns:pdfaid='http://www.aiim.org/pdfa/ns/id/'", "<pdfaid:part>1</pdfaid:part>\n" + "<pdfaid:conformance>B</pdfaid:conformance>\n") + c00064f.m001199("rdf:Description", "rdf:about='' xmlns:xmp='http://ns.adobe.com/xap/1.0/'", c00064f.m001199("xmp:CreatorTool", this.f000129.p000264.p00051c) + c00064f.m001199("xmp:CreateDate", this.f000129.p000264.p00051e) + c00064f.m001199("xmp:ModifyDate", this.f000129.p000264.p00051f)) + c00064f.m001199("rdf:Description", "rdf:about='' xmlns:pdf='http://ns.adobe.com/pdf/1.3/'", c00064f.m001199("pdf:Keywords", this.f000129.p000264.p00051b) + c00064f.m001199("pdf:Producer", this.f000129.p000264.p00051d)) + c00064f.m001199("rdf:Description", "rdf:about='' xmlns:dc='http://purl.org/dc/elements/1.1/'", c00064f.m001199("dc:title", "xml:lang='x-default'", c00064f.m001199("rdf:Alt", c00064f.m001199("rdf:li", "xml:lang='x-default'", this.f000129.p000264.p000230))) + c00064f.m001199("dc:creator", c00064f.m001199("rdf:Seq", c00064f.m001199("rdf:li", this.f000129.p000264.p0000a8))) + c00064f.m001199("dc:description", c00064f.m001199("rdf:Alt", c00064f.m001199("rdf:li", "xml:lang='x-default'", this.f000129.p000264.p00051a))))));
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			byte[] bytes = utf8Encoding.GetBytes(s);
			base.m000006(bytes, 0, bytes.Length);
			base.WriteToPdf(writer);
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x001345C8 File Offset: 0x001327C8
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Type", "/Metadata");
			p0.m00113a("/Subtype", "/XML");
		}
	}
}
