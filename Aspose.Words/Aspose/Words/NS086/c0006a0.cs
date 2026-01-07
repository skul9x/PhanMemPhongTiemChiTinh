using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Aspose.Words.NS013;
using Aspose.Words.NS038;
using Aspose.Words.NS068;

namespace Aspose.Words.NS086
{
	// Token: 0x02000629 RID: 1577
	internal class c0006a0 : c0005ed
	{
		// Token: 0x06003BD9 RID: 15321 RVA: 0x0013FB64 File Offset: 0x0013DD64
		public void m000931(c0005eb p0, string p1)
		{
			using (Stream stream = File.Create(p1))
			{
				this.m000931(p0, stream, p1);
			}
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x0013FBA0 File Offset: 0x0013DDA0
		public void m000931(c0005eb p0, Stream p1)
		{
			this.m000931(p0, p1, null);
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x0013FBAC File Offset: 0x0013DDAC
		private void m000931(c0005eb p0, Stream p1, string p2)
		{
			this.f001dea = new c00069f(p2);
			this.f0000c2 = new XmlTextWriter(p1, Encoding.UTF8);
			this.f0000c2.Namespaces = true;
			this.f0000c2.Formatting = Formatting.Indented;
			this.f0000c2.WriteStartDocument(true);
			this.f0000c2.WriteStartElement("svg");
			this.f0000c2.WriteAttributeString("xmlns", "http://www.w3.org/2000/svg");
			this.f0000c2.WriteAttributeString("xmlns:xlink", "http://www.w3.org/1999/xlink");
			this.f0000c2.WriteStartElement("g");
			this.f0000c2.WriteAttributeString("transform", "scale(1.33333)");
			p0.Accept(this);
			this.f0000c2.WriteEndElement();
			this.f0000c2.WriteEndElement();
			this.f0000c2.WriteEndDocument();
			this.f0000c2.Flush();
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x0013FC8C File Offset: 0x0013DE8C
		public override void VisitPageStart(c0005ee page)
		{
			this.f0000c2.WriteStartElement("g");
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x0013FCA0 File Offset: 0x0013DEA0
		public override void VisitPageEnd(c0005ee page)
		{
			this.f0000c2.WriteEndElement();
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x0013FCB0 File Offset: 0x0013DEB0
		public override void VisitCanvasStart(c0005f9 canvas)
		{
			this.f0000c2.WriteStartElement("g");
			float[] elements = canvas.p000489.Elements;
			this.m000a3a("transform", string.Format("matrix({0},{1},{2},{3},{4},{5})", new object[]
			{
				c0006a0.m001144(elements[0]),
				c0006a0.m001144(elements[1]),
				c0006a0.m001144(elements[2]),
				c0006a0.m001144(elements[3]),
				c0006a0.m001144(elements[4]),
				c0006a0.m001144(elements[5])
			}));
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x0013FD38 File Offset: 0x0013DF38
		public override void VisitCanvasEnd(c0005f9 canvas)
		{
			this.f0000c2.WriteEndElement();
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x0013FD48 File Offset: 0x0013DF48
		public override void VisitGlyphs(c0005ef glyphs)
		{
			this.f0000c2.WriteStartElement("text");
			this.m000a3a("x", glyphs.p0001ed.X);
			this.m000a3a("y", glyphs.p0001ed.Y);
			c0001d4 p = glyphs.p000237;
			this.m000a3a("font-family", p.p0000a1);
			this.m000a3a("font-size", p.p00013c);
			this.m000a3a("fill", glyphs.p0000e8);
			if (p.p00013d)
			{
				this.m000a3a("font-weight", "bold");
			}
			if (p.p00013e)
			{
				this.m000a3a("font-style", "italic");
			}
			this.f0000c2.WriteString(glyphs.Text);
			this.f0000c2.WriteEndElement();
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x0013FE20 File Offset: 0x0013E020
		public override void VisitImage(c0005fa image)
		{
			switch (image.p0001b0)
			{
			case enum0002b8.f00078f:
			case enum0002b8.f000b9c:
			case enum0002b8.f000b9b:
			case enum0002b8.f000b9e:
			case enum0002b8.f000eae:
			case enum0002b8.f000eaf:
			{
				this.f0000c2.WriteStartElement("image");
				this.m000a3a("x", image.p0001ed.X);
				this.m000a3a("y", image.p0001ed.Y);
				this.m000a3a("width", image.p00013c.Width);
				this.m000a3a("height", image.p00013c.Height);
				string text = this.f001dea.m0003f2(image.p0001b0);
				using (Stream stream = File.Create(text))
				{
					stream.Write(image.p00003d, 0, image.p00003d.Length);
				}
				this.m000a3a("xlink:href", this.f001dea.m0003f3(text));
				this.f0000c2.WriteEndElement();
				break;
			}
			case enum0002b8.f000b99:
			case enum0002b8.f000741:
			case enum0002b8.f000b9a:
				break;
			default:
				return;
			}
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x0013FF48 File Offset: 0x0013E148
		private void m000a3a(string p0, float p1)
		{
			this.f0000c2.WriteAttributeString(p0, c0006a0.m001144(p1));
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x0013FF5C File Offset: 0x0013E15C
		private void m000a3a(string p0, Color p1)
		{
			this.f0000c2.WriteAttributeString(p0, c0006a0.m001146(p1));
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x0013FF70 File Offset: 0x0013E170
		private void m000a3a(string p0, string p1)
		{
			this.f0000c2.WriteAttributeString(p0, p1);
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x0013FF80 File Offset: 0x0013E180
		private static string m001144(float p0)
		{
			return p0.ToString("0.##", CultureInfo.InvariantCulture);
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x0013FF94 File Offset: 0x0013E194
		private static string m001146(Color p0)
		{
			return string.Format("#{0:x2}{1:x2}{2:x2}", p0.R, p0.G, p0.B);
		}

		// Token: 0x04002B90 RID: 11152
		private const string f001de8 = "http://www.w3.org/2000/svg";

		// Token: 0x04002B91 RID: 11153
		private const string f001de9 = "http://www.w3.org/1999/xlink";

		// Token: 0x04002B92 RID: 11154
		private c00069f f001dea;

		// Token: 0x04002B93 RID: 11155
		private XmlTextWriter f0000c2;
	}
}
