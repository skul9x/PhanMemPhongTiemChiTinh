using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000215 RID: 533
	internal class c000129
	{
		// Token: 0x060012A0 RID: 4768 RVA: 0x00049F90 File Offset: 0x00048190
		private c000129()
		{
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00049F98 File Offset: 0x00048198
		internal static c0001fe m00001a(c0000d6 p0, c000156 p1)
		{
			c0000dc p00008b = p0.p00008b;
			c0001fe c0001fe = new c0001fe();
			string text = p00008b.m00087e("font-size", "10pt");
			if (text.EndsWith("%"))
			{
				text = "10pt";
			}
			int p2 = c000158.m000419(text);
			string arg = "";
			string arg2 = "";
			string arg3 = "";
			string arg4 = "";
			string arg5 = "";
			string arg6 = "";
			string text2 = "";
			string p3 = "";
			string text3 = "";
			string p4 = "";
			p00008b.m000880();
			while (p00008b.m000881())
			{
				string p5 = p00008b.p000158;
				string p0001e;
				switch (p0001e = p00008b.p0001e3)
				{
				case "hyphenate":
				{
					bool flag = p5 == "true";
					if (p1.p0000d4 == "paragraph" && p1.p0000a1 == null)
					{
						p0.p00001f.p000619.f0009c1 = flag;
					}
					p1.p00017d.m0006a7(1410, !flag);
					break;
				}
				case "font-variant":
					if (p5 == "small-caps")
					{
						c0001fe.m0006d0(110, enum000165.f000724);
					}
					break;
				case "text-transform":
					if (p5 == "uppercase")
					{
						c0001fe.m0006d0(120, enum000165.f000724);
					}
					break;
				case "color":
					c0001fe.m0006d0(160, c000158.m000421(p5));
					break;
				case "text-outline":
					if (p5 == "true")
					{
						c0001fe.m0006d0(90, enum000165.f000724);
					}
					break;
				case "text-line-through-type":
					if (p5 == "double")
					{
						c0001fe.m0006d0(300, enum000165.f000724);
					}
					if (p5 == "single")
					{
						c0001fe.m0006d0(80, enum000165.f000724);
					}
					break;
				case "text-line-through-style":
					if (p5 == "solid")
					{
						c0001fe.m0006d0(80, enum000165.f000724);
					}
					else if (p5 == "none")
					{
						c0001fe.m0006d0(80, enum000165.f000723);
					}
					break;
				case "text-position":
				{
					if (p5 == "super 58%" || p5 == "sub 58%")
					{
						c0001fe.m0006d0(210, c000159.m000469(p5));
					}
					int num2 = c000158.m00041d(p5, p2);
					if (num2 != 0)
					{
						c0001fe.m0006d0(200, num2);
					}
					break;
				}
				case "font-name":
					c0001fe.p0005a6 = p00008b.p000158;
					c0001fe.p0005a8 = p00008b.p000158;
					break;
				case "font-name-complex":
					c0001fe.p0005a9 = p00008b.p000158;
					break;
				case "font-name-asian":
					c0001fe.p0005a7 = p00008b.p000158;
					break;
				case "font-size":
					c000158.m000419(p00008b.p000158, p1, c0001fe, 190);
					break;
				case "font-size-asian":
				case "font-size-complex":
					c000158.m000419(p00008b.p000158, p1, c0001fe, 350);
					break;
				case "font-weight":
					c0001fe.m0006d0(60, c000158.m00041b(p00008b.p000158));
					break;
				case "font-weight-asian":
				case "font-weight-complex":
					c0001fe.m0006d0(250, c000158.m00041b(p00008b.p000158));
					break;
				case "font-style":
					c0001fe.m0006d0(70, c000158.m00041a(p00008b.p000158));
					break;
				case "font-style-asian":
				case "font-style-complex":
					c0001fe.m0006d0(260, c000158.m00041a(p00008b.p000158));
					break;
				case "language":
					arg = p00008b.p000158;
					break;
				case "country":
					arg2 = p00008b.p000158;
					break;
				case "language-asian":
					arg3 = p00008b.p000158;
					break;
				case "country-asian":
					arg4 = p00008b.p000158;
					break;
				case "language-complex":
					arg5 = p00008b.p000158;
					break;
				case "country-complex":
					arg6 = p00008b.p000158;
					break;
				case "background-color":
					c0001fe.m0006d0(370, c000158.m000415(p5, (Shading)c0001fe.m0006cd(370)));
					break;
				case "letter-spacing":
					c0001fe.m0006d0(150, (p00008b.p000158 == "normal") ? 0 : c000158.m000404(p00008b.p000158));
					break;
				case "font-relief":
					if (p00008b.p000158 == "engraved")
					{
						c0001fe.m0006d0(180, enum000165.f000724);
					}
					if (p00008b.p000158 == "embossed")
					{
						c0001fe.m0006d0(170, enum000165.f000724);
					}
					break;
				case "display":
					if (p00008b.p000158 == "true")
					{
						c0001fe.m0006d0(130, enum000165.f000724);
					}
					break;
				case "text-blinking":
					if (p00008b.p000158 == "true")
					{
						c0001fe.m0006d0(310, TextEffect.BlinkingBackground);
					}
					break;
				case "text-scale":
					c0001fe.m0006d0(290, int.Parse(p00008b.p000158.Replace("%", "")));
					break;
				case "text-shadow":
					if (p00008b.p000158 != "none")
					{
						c0001fe.m0006d0(100, enum000165.f000724);
					}
					break;
				case "text-underline-width":
					text2 = p00008b.p000158;
					break;
				case "text-underline-style":
					p3 = p00008b.p000158;
					break;
				case "text-underline-type":
					p4 = p00008b.p000158;
					break;
				case "text-underline-mode":
					text3 = p00008b.p000158;
					break;
				case "text-underline-color":
					if (p00008b.p000158 != "font-color")
					{
						c0001fe.m0006d0(450, c000158.m000421(p00008b.p000158));
					}
					break;
				}
			}
			c0001fe.m0006d0(380, c000159.m000470(string.Format("{0}-{1}", arg, arg2)));
			c0001fe.m0006d0(390, c000159.m000470(string.Format("{0}-{1}", arg3, arg4)));
			c0001fe.m0006d0(340, c000159.m000470(string.Format("{0}-{1}", arg5, arg6)));
			if (c0001c3.m00064e(p3) || text3 == "skip-white-space" || text2 == "thick")
			{
				c0001fe.m0006d0(140, c000159.m000463(p3, text2, text3, p4));
			}
			return c0001fe;
		}
	}
}
