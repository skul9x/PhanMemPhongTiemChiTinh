using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.Fonts;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS015;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.Properties;
using Aspose.Words.Tables;

namespace Aspose.Words.NS034
{
	// Token: 0x02000349 RID: 841
	internal class c000159
	{
		// Token: 0x06001D52 RID: 7506 RVA: 0x000996B0 File Offset: 0x000978B0
		static c000159()
		{
			c0001b7.m0005ff(new object[]
			{
				"char",
				RelativeHorizontalPosition.Character,
				"page",
				RelativeHorizontalPosition.Page
			}, c000159.f0000b5, c000159.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				"portrait",
				Orientation.Portrait,
				"landscape",
				Orientation.Landscape
			}, c000159.f00070b, c000159.f00070c);
			c0001b7.m0005ff(new object[]
			{
				"bottom",
				enum00028c.f0007d4,
				"middle",
				enum00028c.f000931,
				"top",
				enum00028c.f000098,
				"auto",
				enum00028c.f00009e
			}, c000159.f000709, c000159.f00070a);
			c0001b7.m0005ff(new object[]
			{
				"bottom",
				VerticalAlignment.Bottom,
				"middle",
				VerticalAlignment.Center,
				"top",
				VerticalAlignment.Top,
				"from-top",
				VerticalAlignment.Inline
			}, c000159.f0000bb, c000159.f0000bc);
			c0001b7.m0005ff(new object[]
			{
				"bitmap",
				enum0001a9.f0008eb,
				"solid",
				enum0001a9.f0008e8
			}, c000159.f000707, c000159.f000708);
			c0001b7.m0005ff(new object[]
			{
				"fixed",
				FontPitch.Fixed,
				"variable",
				FontPitch.Variable
			}, c000159.f000705, c000159.f000706);
			c0001b7.m0005ff(new object[]
			{
				"",
				FontFamily.Auto,
				"roman",
				FontFamily.Roman,
				"swiss",
				FontFamily.Swiss,
				"modern",
				FontFamily.Modern,
				"script",
				FontFamily.Script,
				"decorative",
				FontFamily.Decorative
			}, c000159.f0005aa, c000159.f0005ab);
			c0001b7.m0005ff(new object[]
			{
				"text",
				FootnoteLocation.BeneathText,
				"page",
				FootnoteLocation.BottomOfPage,
				"section",
				FootnoteLocation.EndOfSection,
				"document",
				FootnoteLocation.EndOfDocument
			}, c000159.f000703, c000159.f000704);
			c0001b7.m0005ff(new object[]
			{
				"",
				enum000061.f0000e8,
				"super 58%",
				enum000061.f0000e9,
				"sub 58%",
				enum000061.f0000ea
			}, c000159.f000524, c000159.f000525);
			c0001b7.m0005ff(new object[]
			{
				"az-cyrillic",
				enum000113.f0005db,
				"az-AZ",
				enum000113.f0005dc,
				"iu-CA",
				enum000113.f000630,
				"om-ET",
				enum000113.f000655,
				"tg-TJ",
				enum000113.f000694,
				"none",
				enum000113.f0006af
			}, c000159.f000514, c000159.f000515);
			c0001b7.m0005ff(new object[]
			{
				"paragraph",
				StyleType.Paragraph,
				"text",
				StyleType.Character
			}, c000159.f0005ae, c000159.f0005af);
			c0001b7.m0005ff(new object[]
			{
				"Heading 1",
				"heading 1",
				"Heading 2",
				"heading 2",
				"Heading 3",
				"heading 3",
				"Heading 4",
				"heading 4",
				"Heading 5",
				"heading 5",
				"Heading 6",
				"heading 6",
				"Heading 7",
				"heading 7",
				"Heading 8",
				"heading 8",
				"Heading 9",
				"heading 9",
				"Caption",
				"caption",
				"Footer",
				"footer",
				"Header",
				"header",
				"Standard",
				"Normal",
				"Internet link",
				"Hyperlink",
				"Endnote text",
				"endnote text",
				"Footnote text",
				"footnote text",
				"Endnote reference",
				"endnote reference",
				"Footnote reference",
				"footnote reference"
			}, c000159.f000701, c000159.f000702);
			c0001b7.m0005ff(new object[]
			{
				"1",
				OutlineLevel.Level1,
				"2",
				OutlineLevel.Level2,
				"3",
				OutlineLevel.Level3,
				"4",
				OutlineLevel.Level4,
				"5",
				OutlineLevel.Level5,
				"6",
				OutlineLevel.Level6,
				"7",
				OutlineLevel.Level7,
				"8",
				OutlineLevel.Level8,
				"9",
				OutlineLevel.Level9
			}, c000159.f00070d, c000159.f00070e);
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x00099DE4 File Offset: 0x00097FE4
		internal static string m00042c(OutlineLevel p0)
		{
			return (string)c0001b7.m000600(c000159.f00070e, p0, "");
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x00099E00 File Offset: 0x00098000
		internal static OutlineLevel m00042d(string p0)
		{
			return (OutlineLevel)c0001b7.m000600(c000159.f00070d, p0, OutlineLevel.BodyText);
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x00099E1C File Offset: 0x0009801C
		internal static c000157 m00042e(Shape p0)
		{
			c000157 result = new c000157();
			if (!p0.p00027b.m000066(462))
			{
				return result;
			}
			switch ((DashStyle)p0.p00027b.m0006ed(462))
			{
			case DashStyle.ShortDash:
				result = c000159.m00042f("Line_20_Style_20_9", "Line Style 9", "1", "197%", null, null, "120%");
				break;
			case DashStyle.ShortDot:
				result = c000159.m00042f("_32__20_Dots_20_1_20_Dash", "2 Dots 1 Dash", "2", null, "1", "0.203cm", "0.203cm");
				break;
			case DashStyle.ShortDashDot:
				result = c000159.m00042f("Fine_20_Dashed", "Fine Dashed", "1", "0.508cm", "1", "0.508cm", "0.508cm");
				break;
			case DashStyle.ShortDashDotDot:
				result = c000159.m00042f("Ultrafine_20_2_20_Dots_20_3_20_Dashes", "Ultrafine 2 Dots 3 Dashes", "2", "0.051cm", "3", "0.254cm", "0.127cm");
				break;
			case DashStyle.Dot:
				result = c000159.m00042f("Fine_20_Dotted", "Fine Dotted", "1", null, null, null, "0.457cm");
				break;
			case DashStyle.Dash:
				result = c000159.m00042f("Fine_20_Dashed_20__28_var_29_", "Fine Dashed (var)", "1", "197%", null, null, "197%");
				break;
			case DashStyle.LongDash:
				result = c000159.m00042f("Fine_20_Dashed", "Fine Dashed", "1", "0.508cm", "1", "0.508cm", "0.508cm");
				break;
			case DashStyle.DashDot:
				result = c000159.m00042f("Ultrafine_20_2_20_Dots_20_3_20_Dashes", "Ultrafine 2 Dots 3 Dashes", "2", "0.051cm", "3", "0.254cm", "0.127cm");
				break;
			case DashStyle.LongDashDot:
				result = c000159.m00042f("Line_20_with_20_Fine_20_Dots", "Line with Fine Dots", "1", "2.007cm", "10", null, "0.057cm");
				break;
			case DashStyle.LongDashDotDot:
				result = c000159.m00042f("Ultrafine_20_2_20_Dots_20_3_20_Dashes", "Ultrafine 2 Dots 3 Dashes", "2", "0.051cm", "3", "0.254cm", "0.127cm");
				break;
			default:
				result = c000159.m00042f("Fine_20_Dotted", "Fine Dotted", "1", null, null, null, "0.457cm");
				break;
			}
			return result;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x0009A050 File Offset: 0x00098250
		private static c000157 m00042f(string p0, string p1, string p2, string p3, string p4, string p5, string p6)
		{
			return new c000157
			{
				p0000a1 = p0,
				p0000a2 = p1,
				p0000cf = p2,
				p0000d0 = p3,
				p0000d1 = p4,
				p0000d2 = p5,
				p0000d3 = p6
			};
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x0009A098 File Offset: 0x00098298
		private static string m000430(string p0)
		{
			if (c0001c3.m00064e(p0))
			{
				return string.Format("{0} ", p0);
			}
			return "";
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0009A0B4 File Offset: 0x000982B4
		internal static DashStyle m000431(string p0, c000157 p1)
		{
			if (p0 == "solid")
			{
				return DashStyle.Solid;
			}
			if (!(p0 == "dash") || p1 == null)
			{
				return DashStyle.Solid;
			}
			string text = string.Format("{0}{1}{2}{3}{4}", new object[]
			{
				c000159.m000430(p1.p0000cf),
				c000159.m000430(p1.p0000d0),
				c000159.m000430(p1.p0000d1),
				c000159.m000430(p1.p0000d2),
				c000159.m000430(p1.p0000d3).Trim()
			});
			string key;
			switch (key = text)
			{
			case "3 5 0.028cm 0.057cm":
				return DashStyle.ShortDashDotDot;
			case "1 0.508cm 1 0.508cm 0.508cm":
				return DashStyle.Dash;
			case "2 0.051cm 3 0.254cm 0.127cm":
				return DashStyle.ShortDashDotDot;
			case "1 0.457cm":
				return DashStyle.Dot;
			case "1 2.007cm 10 0.152cm":
				return DashStyle.Dot;
			case "1 197% 197%":
				return DashStyle.Dash;
			case "3 197% 3 100%":
				return DashStyle.ShortDashDotDot;
			case "1 50%":
				return DashStyle.ShortDot;
			case "1 197% 120%":
				return DashStyle.ShortDash;
			case "2 1 0.203cm 0.203cm":
				return DashStyle.ShortDot;
			case "1 197% 127%":
				return DashStyle.Dash;
			}
			return DashStyle.Solid;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0009A244 File Offset: 0x00098444
		internal static void m000432(c0000d6 p0, string p1, c0001be p2, bool p3)
		{
			c000155 c = (c000155)p0.p00008c.get_p000013(p1, null, false, false);
			if (c == null)
			{
				return;
			}
			ArrowType arrowType = ArrowType.Arrow;
			string key;
			switch (key = string.Format("{0}{1}", c.p0000cc, c.p0000cd))
			{
			case "0 0 20 30m10 0-10 30h20z":
			case "0 0 1321 3493m1321 3493h-1321l702-3493z":
			case "0 0 1131 1918m737 1131h394l-564-1131-567 1131h398l-398 787h1131z":
			case "0 0 1013 1130m1009 1050-449-1008-22-30-29-12-34 12-21 26-449 1012-5 13v8l5 21 12 21 17 13 21 4h903l21-4 21-13 9-21 4-21v-8z":
			case "0 0 1131 902m564 0-564 902h1131z":
			case "0 0 1131 2256m1127 2120-449-2006-9-42-25-39-38-25-38-8-43 8-38 25-25 39-9 42-449 2006v13l-4 9 9 42 25 38 38 25 42 9h903l42-9 38-25 26-38 8-42v-9z":
				arrowType = ArrowType.Arrow;
				break;
			case "0 0 10 10m0 0h10v10h-10z":
			case "0 0 1131 1131m0 564 564 567 567-567-567-564z":
				arrowType = ArrowType.Diamond;
				break;
			case "0 0 836 110m0 0h278 278 280v36 36 38h-278-278-280v-36-36z":
				p2.SetAttr(p3 ? 467 : 469, ArrowLength.Short);
				p2.SetAttr(p3 ? 466 : 468, ArrowWidth.Wide);
				arrowType = ArrowType.Oval;
				break;
			case "0 0 1131 1131m462 1118-102-29-102-51-93-72-72-93-51-102-29-102-13-105 13-102 29-106 51-102 72-89 93-72 102-50 102-34 106-9 101 9 106 34 98 50 93 72 72 89 51 102 29 106 13 102-13 105-29 102-51 102-72 93-93 72-98 51-106 29-101 13z":
				arrowType = ArrowType.Oval;
				break;
			case "0 0 1122 2243m0 2108v17 17l12 42 30 34 38 21 43 4 29-8 30-21 25-26 13-34 343-1532 339 1520 13 42 29 34 39 21 42 4 42-12 34-30 21-42v-39-12l-4 4-440-1998-9-42-25-39-38-25-43-8-42 8-38 25-26 39-8 42z":
				arrowType = ArrowType.Open;
				break;
			case "0 0 1131 1580m1013 1491 118 89-567-1580-564 1580 114-85 136-68 148-46 161-17 161 13 153 46z":
				arrowType = ArrowType.Stealth;
				break;
			}
			p2.SetAttr(p3 ? 464 : 465, arrowType);
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0009A3EC File Offset: 0x000985EC
		internal static string m000433(PropertyType p0)
		{
			switch (p0)
			{
			case PropertyType.Boolean:
				return "boolean";
			case PropertyType.DateTime:
				return "date";
			case PropertyType.Double:
			case PropertyType.Number:
				return "float";
			default:
				return null;
			}
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0009A428 File Offset: 0x00098628
		internal static string m000434(ImageType p0)
		{
			switch (p0)
			{
			case ImageType.Emf:
				return "emf";
			case ImageType.Wmf:
				return "wmf";
			case ImageType.Pict:
				return "pict";
			case ImageType.Jpeg:
				return "jpeg";
			case ImageType.Png:
				return "png";
			case ImageType.Bmp:
				return "bmp";
			default:
				return "";
			}
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0009A484 File Offset: 0x00098684
		internal static enum0001a9 m000435(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "bitmap")
				{
					return enum0001a9.f0008eb;
				}
				if (p0 == "gradient")
				{
					return enum0001a9.f0008e8;
				}
				if (p0 == "solid" || p0 == "hatch")
				{
					return enum0001a9.f0008e8;
				}
			}
			return enum0001a9.f0008e8;
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x0009A4D4 File Offset: 0x000986D4
		internal static string m000436(enum0001a9 p0)
		{
			return (string)c0001b7.m000600(c000159.f000708, p0, "solid");
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0009A4F0 File Offset: 0x000986F0
		internal static string m000437(FootnoteNumberingRule p0)
		{
			switch (p0)
			{
			case FootnoteNumberingRule.RestartPage:
				return "page";
			}
			return null;
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0009A51C File Offset: 0x0009871C
		internal static FootnoteNumberingRule m000437(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "page")
				{
					return FootnoteNumberingRule.RestartPage;
				}
				if (!(p0 == "chapter") && !(p0 == "document"))
				{
				}
			}
			return FootnoteNumberingRule.Continuous;
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x0009A55C File Offset: 0x0009875C
		internal static string m000438(FontFamily p0)
		{
			return (string)c0001b7.m000600(c000159.f0005ab, p0, "");
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x0009A578 File Offset: 0x00098778
		internal static FontFamily m000439(string p0)
		{
			return (FontFamily)c0001b7.m000600(c000159.f0005aa, p0, FontFamily.Auto);
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x0009A590 File Offset: 0x00098790
		internal static string m00043a(FontPitch p0)
		{
			return (string)c0001b7.m000600(c000159.f000706, p0, "");
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0009A5AC File Offset: 0x000987AC
		internal static FontPitch m00043b(string p0)
		{
			return (FontPitch)c0001b7.m000600(c000159.f000705, p0, FontPitch.Default);
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0009A5C4 File Offset: 0x000987C4
		internal static FootnoteLocation m00043c(string p0)
		{
			return (FootnoteLocation)c0001b7.m000600(c000159.f000703, p0, FootnoteLocation.BottomOfPage);
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0009A5DC File Offset: 0x000987DC
		internal static string m00043d(FootnoteLocation p0)
		{
			return (string)c0001b7.m000600(c000159.f000704, p0, "");
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0009A5F8 File Offset: 0x000987F8
		internal static string m00043e(WrapType p0, WrapSide p1)
		{
			if ((p0 == WrapType.None && (p1 == WrapSide.Both || p1 == WrapSide.Both)) || p0 == WrapType.Through)
			{
				return "run-through";
			}
			if (p0 == WrapType.Square || p0 == WrapType.Tight)
			{
				return "parallel";
			}
			if (p1 == WrapSide.Largest)
			{
				return "biggest";
			}
			if (p1 == WrapSide.Left)
			{
				return "left";
			}
			if (p1 == WrapSide.Right)
			{
				return "right";
			}
			return null;
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0009A648 File Offset: 0x00098848
		internal static WrapType m00043f(string p0)
		{
			if (p0 != null && p0 == "parallel")
			{
				return WrapType.Square;
			}
			return WrapType.None;
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0009A66C File Offset: 0x0009886C
		internal static WrapSide m000440(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "left")
				{
					return WrapSide.Left;
				}
				if (p0 == "right")
				{
					return WrapSide.Right;
				}
				if (p0 == "biggest")
				{
					return WrapSide.Largest;
				}
			}
			return WrapSide.Both;
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0009A6B0 File Offset: 0x000988B0
		internal static string m000441(Border p0, bool p1)
		{
			if (p0.p0000e6 <= 3f && p0.LineStyle != LineStyle.Outset && p0.LineStyle != LineStyle.Inset)
			{
				return null;
			}
			switch (p0.LineStyle)
			{
			case LineStyle.Double:
			case LineStyle.Triple:
			case LineStyle.ThinThickThinSmallGap:
			case LineStyle.ThinThickThinMediumGap:
			case LineStyle.ThinThickThinLargeGap:
				return "0.088cm 0.088cm 0.088cm";
			case LineStyle.ThinThickSmallGap:
			case LineStyle.ThinThickMediumGap:
			case LineStyle.ThinThickLargeGap:
				if (p1)
				{
					return "0.141cm 0.088cm 0.088cm";
				}
				return "0.088cm 0.088cm 0.141cm";
			case LineStyle.ThickThinSmallGap:
			case LineStyle.ThickThinMediumGap:
			case LineStyle.ThickThinLargeGap:
				if (p1)
				{
					return "0.088cm 0.088cm 0.141cm";
				}
				return "0.141cm 0.088cm 0.088cm";
			case LineStyle.Outset:
			case LineStyle.Inset:
				return "0.002cm 0.088cm 0.002cm";
			}
			return null;
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0009A780 File Offset: 0x00098980
		internal static string m000442(Border p0)
		{
			string result = "solid";
			if (p0.p0000e6 > 3f && (p0.LineStyle == LineStyle.ThickThinSmallGap || p0.LineStyle == LineStyle.ThinThickSmallGap || p0.LineStyle == LineStyle.ThinThickThinMediumGap || p0.LineStyle == LineStyle.ThinThickThinSmallGap || p0.LineStyle == LineStyle.ThinThickMediumGap || p0.LineStyle == LineStyle.ThickThinMediumGap || p0.LineStyle == LineStyle.ThinThickThinLargeGap || p0.LineStyle == LineStyle.ThickThinLargeGap || p0.LineStyle == LineStyle.ThinThickLargeGap || p0.LineStyle == LineStyle.Double || p0.LineStyle == LineStyle.Triple || p0.LineStyle == LineStyle.Outset || p0.LineStyle == LineStyle.Inset))
			{
				result = "double";
			}
			return result;
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0009A834 File Offset: 0x00098A34
		internal static LineStyle m000443(string p0)
		{
			if (p0 == "double")
			{
				return LineStyle.Double;
			}
			return LineStyle.Single;
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0009A848 File Offset: 0x00098A48
		internal static double m000444(TextureIndex p0)
		{
			switch (p0)
			{
			case TextureIndex.TextureNone:
				return 0.0;
			case TextureIndex.Texture5Percent:
				return 0.05;
			case TextureIndex.f0016c8:
				return 0.1;
			case TextureIndex.f0016cc:
				return 0.2;
			case TextureIndex.f0016ce:
				return 0.25;
			case TextureIndex.f0016d1:
				return 0.3;
			case TextureIndex.f0016d5:
				return 0.4;
			case TextureIndex.f0016d9:
				return 0.5;
			case TextureIndex.f0016dd:
				return 0.6;
			case TextureIndex.f0016e1:
				return 0.7;
			case TextureIndex.f0016e3:
				return 0.75;
			case TextureIndex.f0016e6:
				return 0.8;
			case TextureIndex.f0016ea:
				return 0.9;
			case TextureIndex.TextureDarkHorizontal:
			case TextureIndex.TextureDarkVertical:
			case TextureIndex.TextureDarkDiagonalDown:
			case TextureIndex.TextureDarkDiagonalUp:
			case TextureIndex.TextureDarkCross:
			case TextureIndex.TextureDarkDiagonalCross:
			case TextureIndex.TextureHorizontal:
			case TextureIndex.TextureVertical:
			case TextureIndex.TextureDiagonalDown:
			case TextureIndex.TextureDiagonalUp:
			case TextureIndex.TextureCross:
			case TextureIndex.TextureDiagonalCross:
				return 0.33;
			case TextureIndex.f0016d0:
				return 0.025;
			case TextureIndex.f0016e5:
				return 0.075;
			case TextureIndex.f0016c9:
				return 0.125;
			case TextureIndex.f0016ca:
				return 0.15;
			case TextureIndex.f0016cb:
				return 0.175;
			case TextureIndex.f0016cd:
				return 0.225;
			case TextureIndex.f0016cf:
				return 0.275;
			case TextureIndex.f0016d2:
				return 0.325;
			case TextureIndex.f0016d3:
				return 0.35;
			case TextureIndex.f0016d4:
				return 0.375;
			case TextureIndex.f0016d6:
				return 0.425;
			case TextureIndex.f0016d7:
				return 0.45;
			case TextureIndex.f0016d8:
				return 0.475;
			case TextureIndex.f0016da:
				return 0.525;
			case TextureIndex.f0016db:
				return 0.55;
			case TextureIndex.f0016dc:
				return 0.575;
			case TextureIndex.f0016de:
				return 0.625;
			case TextureIndex.f0016df:
				return 0.65;
			case TextureIndex.f0016e0:
				return 0.675;
			case TextureIndex.f0016e2:
				return 0.725;
			case TextureIndex.f0016e4:
				return 0.775;
			case TextureIndex.f0016e7:
				return 0.825;
			case TextureIndex.f0016e8:
				return 0.85;
			case TextureIndex.f0016e9:
				return 0.875;
			case TextureIndex.f0016eb:
				return 0.925;
			case TextureIndex.f0016ec:
				return 0.95;
			case TextureIndex.f0016ed:
				return 0.975;
			}
			return 1.0;
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0009AB00 File Offset: 0x00098D00
		internal static string m000445(TextOrientation p0)
		{
			switch (p0)
			{
			case TextOrientation.Horizontal:
			case TextOrientation.Upward:
				return null;
			case TextOrientation.Downward:
				return "tb-rl";
			case TextOrientation.HorizontalRotatedFarEast:
				return "lr-tb-v";
			case TextOrientation.VerticalFarEast:
				return "tb-rl-v";
			}
			return "page";
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0009AB48 File Offset: 0x00098D48
		internal static TextOrientation m000446(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "tb-rl")
				{
					return TextOrientation.Downward;
				}
				if (p0 == "lr-tb-v")
				{
					return TextOrientation.HorizontalRotatedFarEast;
				}
				if (p0 == "tb-rl-v")
				{
					return TextOrientation.VerticalFarEast;
				}
			}
			return TextOrientation.Horizontal;
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x0009AB8C File Offset: 0x00098D8C
		internal static string m000447(RelativeVerticalPosition p0)
		{
			switch (p0)
			{
			case RelativeVerticalPosition.Margin:
				return "page-content";
			case RelativeVerticalPosition.Page:
				return "page";
			case RelativeVerticalPosition.Line:
				return "line";
			}
			return "paragraph";
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x0009ABCC File Offset: 0x00098DCC
		internal static RelativeVerticalPosition m000448(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "line")
				{
					return RelativeVerticalPosition.Line;
				}
				if (p0 == "page-content")
				{
					return RelativeVerticalPosition.Margin;
				}
				if (p0 == "page")
				{
					return RelativeVerticalPosition.Page;
				}
			}
			return RelativeVerticalPosition.Paragraph;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0009AC10 File Offset: 0x00098E10
		internal static string m000449(VerticalAlignment p0)
		{
			return (string)c0001b7.m000600(c000159.f0000bc, p0, "from-top");
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0009AC2C File Offset: 0x00098E2C
		internal static VerticalAlignment m00044a(string p0)
		{
			return (VerticalAlignment)c0001b7.m000600(c000159.f0000bb, p0, VerticalAlignment.None);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0009AC44 File Offset: 0x00098E44
		internal static string m00044b(enum00028c p0)
		{
			return (string)c0001b7.m000600(c000159.f00070a, p0, "");
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0009AC60 File Offset: 0x00098E60
		internal static enum00028c m00044c(string p0)
		{
			return (enum00028c)c0001b7.m000600(c000159.f000709, p0, enum00028c.f0000e8);
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0009AC78 File Offset: 0x00098E78
		internal static string m00044d(RelativeHorizontalPosition p0)
		{
			return (string)c0001b7.m000600(c000159.f0000b6, p0, "paragraph");
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0009AC94 File Offset: 0x00098E94
		internal static RelativeHorizontalPosition m00044e(string p0)
		{
			return (RelativeHorizontalPosition)c0001b7.m000600(c000159.f0000b5, p0, RelativeHorizontalPosition.Column);
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0009ACAC File Offset: 0x00098EAC
		internal static string m00044f(HorizontalAlignment p0)
		{
			switch (p0)
			{
			case HorizontalAlignment.Left:
				return "left";
			case HorizontalAlignment.Center:
				return "center";
			case HorizontalAlignment.Right:
				return "right";
			case HorizontalAlignment.Inside:
				return "inside";
			case HorizontalAlignment.Outside:
				return "outside";
			default:
				return null;
			}
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0009ACF8 File Offset: 0x00098EF8
		internal static HorizontalAlignment m000450(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "center")
				{
					return HorizontalAlignment.Center;
				}
				if (p0 == "inside")
				{
					return HorizontalAlignment.Inside;
				}
				if (p0 == "left")
				{
					return HorizontalAlignment.Left;
				}
				if (p0 == "outside")
				{
					return HorizontalAlignment.Outside;
				}
				if (p0 == "right")
				{
					return HorizontalAlignment.Right;
				}
			}
			return HorizontalAlignment.None;
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0009AD58 File Offset: 0x00098F58
		internal static string m000451(CellVerticalAlignment p0)
		{
			switch (p0)
			{
			case CellVerticalAlignment.Top:
				return "top";
			case CellVerticalAlignment.Center:
				return "middle";
			case CellVerticalAlignment.Bottom:
				return "bottom";
			default:
				return null;
			}
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0009AD90 File Offset: 0x00098F90
		internal static CellVerticalAlignment m000452(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "middle")
				{
					return CellVerticalAlignment.Center;
				}
				if (p0 == "bottom")
				{
					return CellVerticalAlignment.Bottom;
				}
			}
			return CellVerticalAlignment.Top;
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0009ADC4 File Offset: 0x00098FC4
		internal static RowAlignment m000453(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "right")
				{
					return RowAlignment.Right;
				}
				if (p0 == "center")
				{
					return RowAlignment.Center;
				}
			}
			return RowAlignment.Left;
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0009ADF8 File Offset: 0x00098FF8
		internal static string m000454(RowAlignment p0)
		{
			switch (p0)
			{
			case RowAlignment.Center:
				return "center";
			case RowAlignment.Right:
				return "right";
			default:
				return "left";
			}
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0009AE2C File Offset: 0x0009902C
		internal static string m000455(ArrowType p0)
		{
			switch (p0)
			{
			case ArrowType.None:
				return "None";
			case ArrowType.Arrow:
				return "Arrow";
			case ArrowType.Stealth:
				return "Stealth";
			case ArrowType.Diamond:
				return "Diamond";
			case ArrowType.Oval:
				return "Oval";
			case ArrowType.Open:
				return "Open";
			default:
				return null;
			}
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0009AE80 File Offset: 0x00099080
		internal static string m000456(ListLevelAlignment p0)
		{
			switch (p0)
			{
			case ListLevelAlignment.Left:
				return "start";
			case ListLevelAlignment.Center:
				return "center";
			case ListLevelAlignment.Right:
				return "end";
			default:
				return null;
			}
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x0009AEB8 File Offset: 0x000990B8
		internal static ListLevelAlignment m000457(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "center")
				{
					return ListLevelAlignment.Center;
				}
				if (p0 == "end" || p0 == "right")
				{
					return ListLevelAlignment.Right;
				}
			}
			return ListLevelAlignment.Left;
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x0009AEF8 File Offset: 0x000990F8
		internal static string m000458(NumberStyle p0)
		{
			switch (p0)
			{
			case NumberStyle.Arabic:
			case NumberStyle.Number:
				return "1";
			case NumberStyle.UppercaseRoman:
				return "I";
			case NumberStyle.LowercaseRoman:
				return "i";
			case NumberStyle.UppercaseLetter:
				return "A";
			case NumberStyle.LowercaseLetter:
				return "a";
			}
			return null;
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0009AF4C File Offset: 0x0009914C
		internal static NumberStyle m000459(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "I")
				{
					return NumberStyle.UppercaseRoman;
				}
				if (p0 == "i")
				{
					return NumberStyle.LowercaseRoman;
				}
				if (p0 == "A")
				{
					return NumberStyle.UppercaseLetter;
				}
				if (p0 == "a")
				{
					return NumberStyle.LowercaseLetter;
				}
			}
			return NumberStyle.Arabic;
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x0009AFA0 File Offset: 0x000991A0
		internal static string m00045a(TabAlignment p0)
		{
			switch (p0)
			{
			case TabAlignment.Left:
				return "left";
			case TabAlignment.Center:
				return "center";
			case TabAlignment.Right:
				return "right";
			case TabAlignment.Decimal:
				return "char";
			default:
				return null;
			}
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0009AFE0 File Offset: 0x000991E0
		internal static TabAlignment m00045b(string p0, string p1)
		{
			if (p0 != null)
			{
				if (p0 == "center")
				{
					return TabAlignment.Center;
				}
				if (p0 == "right")
				{
					return TabAlignment.Right;
				}
				if (p0 == "char")
				{
					if (c0001c3.m00064e(p1))
					{
						return TabAlignment.Left;
					}
					return TabAlignment.Decimal;
				}
			}
			return TabAlignment.Left;
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0009B02C File Offset: 0x0009922C
		internal static TabLeader m00045c(string p0, string p1)
		{
			if (p1.Length > 0 && p1 != null)
			{
				if (p1 == "-")
				{
					return TabLeader.Dashes;
				}
				if (p1 == ".")
				{
					return TabLeader.Dots;
				}
				if (p1 == "_")
				{
					return TabLeader.Line;
				}
			}
			switch (p0)
			{
			case "solid":
			case "wave":
				return TabLeader.Line;
			case "dotted":
				return TabLeader.Dots;
			case "dash":
			case "long-dash":
			case "dot-dash":
			case "dot-dot-dash":
				return TabLeader.Dashes;
			}
			return TabLeader.None;
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0009B124 File Offset: 0x00099324
		internal static string m00045d(TabLeader p0)
		{
			switch (p0)
			{
			case TabLeader.Dots:
			case TabLeader.MiddleDot:
				return ".";
			case TabLeader.Dashes:
				return "-";
			case TabLeader.Line:
			case TabLeader.Heavy:
				return "_";
			default:
				return null;
			}
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0009B164 File Offset: 0x00099364
		internal static string m00045e(TabLeader p0)
		{
			switch (p0)
			{
			case TabLeader.None:
				return "none";
			case TabLeader.Dots:
			case TabLeader.MiddleDot:
				return "dotted";
			case TabLeader.Dashes:
				return "dash";
			case TabLeader.Line:
			case TabLeader.Heavy:
				return "solid";
			default:
				return null;
			}
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0009B1AC File Offset: 0x000993AC
		internal static string m00045f(ParagraphAlignment p0, bool p1)
		{
			switch (p0)
			{
			case ParagraphAlignment.Left:
				if (p1)
				{
					return "right";
				}
				return "left";
			case ParagraphAlignment.Center:
				return "center";
			case ParagraphAlignment.Right:
				if (p1)
				{
					return "left";
				}
				return "right";
			case ParagraphAlignment.Justify:
			case ParagraphAlignment.Distributed:
				return "justify";
			default:
				return null;
			}
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0009B204 File Offset: 0x00099404
		internal static ParagraphAlignment m000460(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "end" || p0 == "right")
				{
					return ParagraphAlignment.Right;
				}
				if (p0 == "center")
				{
					return ParagraphAlignment.Center;
				}
				if (p0 == "justify")
				{
					return ParagraphAlignment.Justify;
				}
			}
			return ParagraphAlignment.Left;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0009B254 File Offset: 0x00099454
		internal static string m000461(Underline p0)
		{
			if (p0 != Underline.Thick)
			{
				switch (p0)
				{
				case Underline.DottedHeavy:
				case Underline.DashHeavy:
				case Underline.DotDashHeavy:
				case Underline.DotDotDashHeavy:
				case Underline.WavyHeavy:
					break;
				case (Underline)21:
				case (Underline)22:
				case (Underline)24:
					goto IL_42;
				default:
					if (p0 != Underline.DashLongHeavy)
					{
						goto IL_42;
					}
					break;
				}
				return "bold";
				IL_42:
				return null;
			}
			return "thick";
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0009B2A4 File Offset: 0x000994A4
		internal static string m000462(Underline p0)
		{
			if (p0 <= Underline.DashLong)
			{
				switch (p0)
				{
				case Underline.None:
					return "none";
				case Underline.Single:
				case Underline.Words:
				case Underline.Double:
				case Underline.Thick:
					return "solid";
				case Underline.Dotted:
				case Underline.DottedHeavy:
					return "dotted";
				case (Underline)5:
				case (Underline)8:
				case (Underline)12:
				case (Underline)13:
				case (Underline)14:
				case (Underline)15:
				case (Underline)16:
				case (Underline)17:
				case (Underline)18:
				case (Underline)19:
				case (Underline)21:
				case (Underline)22:
				case (Underline)24:
					goto IL_C3;
				case Underline.Dash:
				case Underline.DashHeavy:
					return "dash";
				case Underline.DotDash:
				case Underline.DotDashHeavy:
					return "dot-dash";
				case Underline.DotDotDash:
				case Underline.DotDotDashHeavy:
					return "dot-dot-dash";
				case Underline.Wavy:
				case Underline.WavyHeavy:
					goto IL_B1;
				default:
					if (p0 != Underline.DashLong)
					{
						goto IL_C3;
					}
					break;
				}
			}
			else
			{
				if (p0 == Underline.WavyDouble)
				{
					goto IL_B1;
				}
				if (p0 != Underline.DashLongHeavy)
				{
					goto IL_C3;
				}
			}
			return "long-dash";
			IL_B1:
			return "wave";
			IL_C3:
			return null;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0009B378 File Offset: 0x00099578
		internal static Underline m000463(string p0, string p1, string p2, string p3)
		{
			bool flag = p1 == "bold";
			switch (p0)
			{
			case "dash":
				if (!flag)
				{
					return Underline.Dash;
				}
				return Underline.DashHeavy;
			case "long-dash":
				if (!flag)
				{
					return Underline.DashLong;
				}
				return Underline.DashLongHeavy;
			case "dot-dash":
				if (!flag)
				{
					return Underline.DotDash;
				}
				return Underline.DotDashHeavy;
			case "dot-dot-dash":
				if (!flag)
				{
					return Underline.DotDotDash;
				}
				return Underline.DotDotDashHeavy;
			case "dotted":
				if (!flag)
				{
					return Underline.Dotted;
				}
				return Underline.DottedHeavy;
			case "wave":
				if (flag)
				{
					return Underline.WavyHeavy;
				}
				if (!(p3 == "double"))
				{
					return Underline.Wavy;
				}
				return Underline.WavyDouble;
			}
			if (p2 == "skip-white-space")
			{
				return Underline.Words;
			}
			if (p1 == "thick")
			{
				return Underline.Thick;
			}
			if (p3 == "double")
			{
				return Underline.Double;
			}
			if (p0 == "solid" || p3 == "single")
			{
				return Underline.Single;
			}
			return Underline.None;
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0009B4B8 File Offset: 0x000996B8
		internal static string m000464(TextOrientation p0)
		{
			switch (p0)
			{
			case TextOrientation.Upward:
				return "90";
			case TextOrientation.HorizontalRotatedFarEast:
				return "0";
			case TextOrientation.VerticalFarEast:
				return "270";
			default:
				return null;
			}
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0009B4F0 File Offset: 0x000996F0
		internal static string m000465(string p0, int p1)
		{
			int num = 0;
			for (int i = 0; i <= p1; i++)
			{
				num = p0.IndexOf((char)i);
				if (num != -1)
				{
					break;
				}
			}
			if (num != -1)
			{
				return p0.Substring(0, num);
			}
			return null;
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0009B528 File Offset: 0x00099728
		internal static string m000466(string p0, int p1)
		{
			int num = p0.IndexOf((char)p1);
			if (num != -1 && num < p0.Length - 1)
			{
				return p0.Substring(num + 1);
			}
			return null;
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0009B558 File Offset: 0x00099758
		internal static string m000467(string p0, int p1)
		{
			int num = p1 + 1;
			for (int i = 0; i < p1; i++)
			{
				if (p0.IndexOf((char)i) == -1)
				{
					num--;
				}
			}
			if (num != 1)
			{
				return num.ToString();
			}
			return null;
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0009B594 File Offset: 0x00099794
		internal static string m000468(enum000061 p0)
		{
			return (string)c0001b7.m000600(c000159.f000525, p0, "");
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0009B5B0 File Offset: 0x000997B0
		internal static enum000061 m000469(string p0)
		{
			return (enum000061)c0001b7.m000600(c000159.f000524, p0, "");
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0009B5C8 File Offset: 0x000997C8
		internal static string m00046a(StyleType p0)
		{
			return (string)c0001b7.m000600(c000159.f0005af, p0, "paragraph");
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0009B5E4 File Offset: 0x000997E4
		internal static StyleType m00046b(string p0)
		{
			return (StyleType)c0001b7.m000600(c000159.f0005ae, p0, StyleType.Paragraph);
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0009B5FC File Offset: 0x000997FC
		internal static string m00046c(Style p0)
		{
			if (p0 == null)
			{
				return "No_20_List";
			}
			string text = c0001b3.m0005e3(p0.StyleIdentifier, "");
			if (c0001c3.m00064e(text))
			{
				string p = (string)c0001b7.m000600(c000159.f000702, text, text);
				p = c00007f.m00013d(p);
				return c000159.m00046d(p);
			}
			return c000159.m00046d(p0.Name);
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0009B658 File Offset: 0x00099858
		private static string m00046d(string p0)
		{
			return p0.Replace(" ", "_20_");
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0009B66C File Offset: 0x0009986C
		internal static string m00046e(string p0)
		{
			p0 = ((p0 != null) ? p0.Replace("_20_", " ") : null);
			return (string)c0001b7.m000600(c000159.f000701, p0, p0);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0009B698 File Offset: 0x00099898
		internal static string m00046f(int p0)
		{
			string text = (string)c0001b7.m000600(c000159.f000515, (enum000113)p0, "");
			if (text == "")
			{
				return c000112.m000374(p0);
			}
			return text;
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x0009B6D8 File Offset: 0x000998D8
		internal static int m000470(string p0)
		{
			int num = (int)c0001b7.m000600(c000159.f000514, p0, -1);
			if (num == -1)
			{
				return c000112.m000373(p0);
			}
			return num;
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0009B708 File Offset: 0x00099908
		internal static string m000471(string p0, string p1)
		{
			return c000159.m000473(p0, p1, 0);
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0009B714 File Offset: 0x00099914
		internal static string m000472(string p0, string p1)
		{
			return c000159.m000473(p0, p1, 1);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x0009B720 File Offset: 0x00099920
		private static string m000473(string p0, string p1, int p2)
		{
			string text;
			if (c0001c3.m00064e(p0))
			{
				text = p0;
			}
			else
			{
				if (!c0001c3.m00064e(p1))
				{
					return null;
				}
				text = p1;
			}
			string[] array = text.Split(new char[]
			{
				'-'
			});
			if (array.Length != 2)
			{
				return null;
			}
			return array[p2];
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x0009B768 File Offset: 0x00099968
		internal static string m000474(Orientation p0)
		{
			return (string)c0001b7.m000600(c000159.f00070c, p0, "portrait");
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x0009B784 File Offset: 0x00099984
		internal static Orientation m000475(string p0)
		{
			return (Orientation)c0001b7.m000600(c000159.f00070b, p0, Orientation.Portrait);
		}

		// Token: 0x0400195D RID: 6493
		private const int f000700 = 3;

		// Token: 0x0400195E RID: 6494
		private static readonly Hashtable f000514 = new Hashtable();

		// Token: 0x0400195F RID: 6495
		private static readonly Hashtable f000515 = new Hashtable();

		// Token: 0x04001960 RID: 6496
		private static readonly Hashtable f0005ae = new Hashtable();

		// Token: 0x04001961 RID: 6497
		private static readonly Hashtable f0005af = new Hashtable();

		// Token: 0x04001962 RID: 6498
		private static readonly Hashtable f000701 = new Hashtable();

		// Token: 0x04001963 RID: 6499
		private static readonly Hashtable f000702 = new Hashtable();

		// Token: 0x04001964 RID: 6500
		private static readonly Hashtable f000524 = new Hashtable();

		// Token: 0x04001965 RID: 6501
		private static readonly Hashtable f000525 = new Hashtable();

		// Token: 0x04001966 RID: 6502
		private static readonly Hashtable f000703 = new Hashtable();

		// Token: 0x04001967 RID: 6503
		private static readonly Hashtable f000704 = new Hashtable();

		// Token: 0x04001968 RID: 6504
		private static readonly Hashtable f0005aa = new Hashtable();

		// Token: 0x04001969 RID: 6505
		private static readonly Hashtable f0005ab = new Hashtable();

		// Token: 0x0400196A RID: 6506
		private static readonly Hashtable f000705 = new Hashtable();

		// Token: 0x0400196B RID: 6507
		private static readonly Hashtable f000706 = new Hashtable();

		// Token: 0x0400196C RID: 6508
		private static readonly Hashtable f000707 = new Hashtable();

		// Token: 0x0400196D RID: 6509
		private static readonly Hashtable f000708 = new Hashtable();

		// Token: 0x0400196E RID: 6510
		private static readonly Hashtable f0000bb = new Hashtable();

		// Token: 0x0400196F RID: 6511
		private static readonly Hashtable f0000bc = new Hashtable();

		// Token: 0x04001970 RID: 6512
		private static readonly Hashtable f000709 = new Hashtable();

		// Token: 0x04001971 RID: 6513
		private static readonly Hashtable f00070a = new Hashtable();

		// Token: 0x04001972 RID: 6514
		private static readonly Hashtable f00070b = new Hashtable();

		// Token: 0x04001973 RID: 6515
		private static readonly Hashtable f00070c = new Hashtable();

		// Token: 0x04001974 RID: 6516
		private static readonly Hashtable f0000b5 = new Hashtable();

		// Token: 0x04001975 RID: 6517
		private static readonly Hashtable f0000b6 = new Hashtable();

		// Token: 0x04001976 RID: 6518
		private static readonly Hashtable f00070d = new Hashtable();

		// Token: 0x04001977 RID: 6519
		private static readonly Hashtable f00070e = new Hashtable();
	}
}
