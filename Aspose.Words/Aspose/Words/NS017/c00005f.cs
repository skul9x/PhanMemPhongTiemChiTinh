using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS040;
using Aspose.Words.NS045;

namespace Aspose.Words.NS017
{
	// Token: 0x0200025F RID: 607
	internal class c00005f : c000367
	{
		// Token: 0x06001444 RID: 5188 RVA: 0x000534E4 File Offset: 0x000516E4
		internal c00005f(c0001f2 part, bool isPrettyFormat) : base(part.p0000a4, isPrettyFormat)
		{
			this.f000f20 = part;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x000534FC File Offset: 0x000516FC
		internal void m001281(string p0)
		{
			base.m000706(p0);
			base.m000710("xmlns:ve", "http://schemas.openxmlformats.org/markup-compatibility/2006");
			base.m000710("xmlns:o", "urn:schemas-microsoft-com:office:office");
			base.m000710("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			base.m000710("xmlns:m", "http://schemas.openxmlformats.org/officeDocument/2006/math");
			base.m000710("xmlns:v", "urn:schemas-microsoft-com:vml");
			base.m000710("xmlns:wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing");
			base.m000710("xmlns:w10", "urn:schemas-microsoft-com:office:word");
			base.m000710("xmlns:w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			base.m000710("xmlns:wne", "http://schemas.microsoft.com/office/word/2006/wordml");
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000535A0 File Offset: 0x000517A0
		protected internal override void WriteBorderCore(string elementName, Border border)
		{
			base.m000a37(elementName, new object[]
			{
				"w:val",
				c0000f3.m0002f2(border.LineStyle),
				"w:sz",
				border.p0002ca,
				"w:space",
				border.p0002cb,
				"w:color",
				border.Color,
				"w:themeColor",
				border.p0002c7,
				"w:themeShade",
				border.p0002c8,
				"w:themeTint",
				border.p0002c9,
				"w:shadow",
				c000367.m000a3c(border.Shadow),
				"w:frame",
				c000367.m000a3c(border.p0002c6)
			});
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00053680 File Offset: 0x00051880
		internal override void m000a40(Shading p0)
		{
			if (p0 == null || p0.p0002cc)
			{
				return;
			}
			base.m000a37("w:shd", new object[]
			{
				"w:val",
				c0001b3.m0005eb(p0.Texture, true),
				"w:color",
				p0.ForegroundPatternColor,
				"w:fill",
				p0.BackgroundPatternColor,
				"w:themeColor",
				p0.p0002c7,
				"w:themeShade",
				p0.p0002c8,
				"w:themeTint",
				p0.p0002c9,
				"w:themeFill",
				p0.p000339,
				"w:themeFillShade",
				p0.p00033a,
				"w:themeFillTint",
				p0.p00033b
			});
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00053760 File Offset: 0x00051960
		internal void m000a41(string p0, c0001b8 p1)
		{
			if (p1 == null)
			{
				return;
			}
			base.m000a41(p0, c000239.m00076b(p1.p0004a5), c0001b3.m0005e9(p1.p00000a));
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00053784 File Offset: 0x00051984
		internal void m001282(string p0, bool p1)
		{
			base.m000a33(p0, p1 ? "1" : "0");
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0005379C File Offset: 0x0005199C
		internal override void m000a33(string p0, bool p1)
		{
			if (p1)
			{
				base.m00070c(p0);
				return;
			}
			base.m000a33(p0, "0");
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x000537B8 File Offset: 0x000519B8
		internal override void m000a3a(string p0, bool p1)
		{
			base.m000710(p0, p1 ? "1" : "0");
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x000537D0 File Offset: 0x000519D0
		internal override void m000a3b(string p0, bool p1)
		{
			if (p1)
			{
				base.m000710(p0, "1");
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x000537E4 File Offset: 0x000519E4
		internal string m001283(string p0, string p1, bool p2)
		{
			if (p2)
			{
				if (c0001c4.m00066e(p1))
				{
					p1 = "file:///" + p1;
				}
				p1 = c0001c4.m000677(p1);
			}
			return this.f000f20.p000137.m000063(p0, p1, p2);
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x0005381C File Offset: 0x00051A1C
		internal bool p000563
		{
			get
			{
				return this.f000f20.p00016a == "application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml";
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00053834 File Offset: 0x00051A34
		internal ArrayList p00012a
		{
			get
			{
				if (this.f0018cb == null)
				{
					this.f0018cb = new ArrayList();
				}
				return this.f0018cb;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00053850 File Offset: 0x00051A50
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x00053858 File Offset: 0x00051A58
		internal string p000564
		{
			get
			{
				return this.f001e24;
			}
			set
			{
				this.f001e24 = value;
			}
		}

		// Token: 0x040014FE RID: 5374
		private readonly c0001f2 f000f20;

		// Token: 0x040014FF RID: 5375
		private ArrayList f0018cb;

		// Token: 0x04001500 RID: 5376
		private string f001e24;
	}
}
