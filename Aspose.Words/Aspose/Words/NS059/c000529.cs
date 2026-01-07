using System;
using System.IO;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS045;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B2 RID: 1202
	internal class c000529 : c000367
	{
		// Token: 0x06002B7A RID: 11130 RVA: 0x000F65F8 File Offset: 0x000F47F8
		internal c000529(Stream stream, bool isPrettyFormat) : base(stream, isPrettyFormat)
		{
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000F6604 File Offset: 0x000F4804
		internal void m000706()
		{
			base.p000185.WriteStartDocument(true);
			base.p000185.WriteProcessingInstruction("mso-application", "progid=\"Word.Document\"");
			base.p000185.WriteStartElement("w:wordDocument");
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000F6638 File Offset: 0x000F4838
		protected internal override void WriteBorderCore(string elementName, Border border)
		{
			base.m000a37(elementName, new object[]
			{
				"w:val",
				c0000fe.m00033f(border.LineStyle),
				"w:sz",
				border.p0002ca,
				"wx:bdrwidth",
				c00026e.m00040b((double)border.p0000e6),
				"w:space",
				border.p0002cb,
				"w:color",
				border.Color,
				"w:shadow",
				c000367.m000a3c(border.Shadow),
				"w:frame",
				c000367.m000a3c(border.p0002c6)
			});
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000F66FC File Offset: 0x000F48FC
		internal override void m000a40(Shading p0)
		{
			if (p0 == null || p0.p0002cc)
			{
				return;
			}
			base.m000a37("w:shd", new object[]
			{
				"w:val",
				c0001b3.m0005eb(p0.Texture, false),
				"w:color",
				p0.ForegroundPatternColor,
				"w:fill",
				p0.BackgroundPatternColor
			});
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000F676C File Offset: 0x000F496C
		internal void m000a41(string p0, c0001b8 p1)
		{
			if (p1 == null)
			{
				return;
			}
			base.m000a41(p0, c000239.m00076b(p1.p0004a5), c0000bd.m0001e9(p1.p00000a));
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000F6790 File Offset: 0x000F4990
		internal void m000dc5(c00026c p0, int p1)
		{
			base.p000185.WriteStartElement("aml:annotation");
			base.m000a3a("aml:id", p1);
			base.m000a3a("aml:author", p0.p0000a8);
			base.m000a3a("aml:createdate", c000239.m000769(p0.p0003a1));
			base.m000a3a("w:type", "Word.Formatting");
			base.p000185.WriteStartElement("aml:content");
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000F6800 File Offset: 0x000F4A00
		internal void m000dc6()
		{
			base.p000185.WriteEndElement();
			base.p000185.WriteEndElement();
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000F6818 File Offset: 0x000F4A18
		internal int m000dc7()
		{
			return this.f0018c8++;
		}

		// Token: 0x040022E9 RID: 8937
		private int f0018c8;
	}
}
