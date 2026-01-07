using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS035
{
	// Token: 0x0200034C RID: 844
	internal class c0000ec
	{
		// Token: 0x06001DA7 RID: 7591 RVA: 0x0009B7E8 File Offset: 0x000999E8
		private c0000ec()
		{
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x0009B7F0 File Offset: 0x000999F0
		static c0000ec()
		{
			c0001b7.m0005ff(new object[]
			{
				"auto",
				enum0001a6.f0008de,
				"black",
				enum0001a6.f00009f,
				"blackGray",
				enum0001a6.f0008e3,
				"blackWhite",
				enum0001a6.f0008e4,
				"clr",
				enum0001a6.f0008dd,
				"gray",
				enum0001a6.f0008df,
				"grayWhite",
				enum0001a6.f0008e2,
				"hidden",
				enum0001a6.f0008e5,
				"invGray",
				enum0001a6.f0008e1,
				"ltGray",
				enum0001a6.f0008e0,
				"white",
				enum0001a6.f0000a6
			}, c0000ec.f000575, c0000ec.f000576);
			c0001b7.m0005ff(new object[]
			{
				"sng",
				ShapeLineStyle.Single,
				"dbl",
				ShapeLineStyle.Double,
				"thinThick",
				ShapeLineStyle.ThinThick,
				"thickThin",
				ShapeLineStyle.ThickThin,
				"tri",
				ShapeLineStyle.Triple
			}, c0000ec.f000577, c0000ec.f000578);
			c0001b7.m0005ff(new object[]
			{
				"flat",
				EndCap.Flat,
				"sq",
				EndCap.Square,
				"rnd",
				EndCap.Round
			}, c0000ec.f000579, c0000ec.f00057a);
			c0001b7.m0005ff(new object[]
			{
				"in",
				true,
				"ctr",
				false
			}, c0000ec.f00057b, c0000ec.f00057c);
			c0001b7.m0005ff(new object[]
			{
				"character",
				RelativeHorizontalPosition.Character,
				"column",
				RelativeHorizontalPosition.Column,
				"insideMargin",
				RelativeHorizontalPosition.InsideMargin,
				"leftMargin",
				RelativeHorizontalPosition.LeftMargin,
				"margin",
				RelativeHorizontalPosition.Margin,
				"outsideMargin",
				RelativeHorizontalPosition.OutsideMargin,
				"page",
				RelativeHorizontalPosition.Page,
				"rightMargin",
				RelativeHorizontalPosition.RightMargin
			}, c0000ec.f0000b5, c0000ec.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				"bottomMargin",
				RelativeVerticalPosition.BottomMargin,
				"insideMargin",
				RelativeVerticalPosition.InsideMargin,
				"line",
				RelativeVerticalPosition.Line,
				"margin",
				RelativeVerticalPosition.Margin,
				"outsideMargin",
				RelativeVerticalPosition.OutsideMargin,
				"page",
				RelativeVerticalPosition.Page,
				"paragraph",
				RelativeVerticalPosition.Paragraph,
				"topMargin",
				RelativeVerticalPosition.TopMargin
			}, c0000ec.f0000b7, c0000ec.f0000b8);
			c0001b7.m0005ff(new object[]
			{
				"center",
				HorizontalAlignment.Center,
				"inside",
				HorizontalAlignment.Inside,
				"left",
				HorizontalAlignment.Left,
				"outside",
				HorizontalAlignment.Outside,
				"right",
				HorizontalAlignment.Right
			}, c0000ec.f0000b9, c0000ec.f0000ba);
			c0001b7.m0005ff(new object[]
			{
				"bottom",
				VerticalAlignment.Bottom,
				"center",
				VerticalAlignment.Center,
				"inside",
				VerticalAlignment.Inside,
				"outside",
				VerticalAlignment.Outside,
				"top",
				VerticalAlignment.Top
			}, c0000ec.f0000bb, c0000ec.f0000bc);
			c0001b7.m0005ff(new object[]
			{
				"bothSides",
				WrapSide.Both,
				"largest",
				WrapSide.Largest,
				"left",
				WrapSide.Left,
				"right",
				WrapSide.Right
			}, c0000ec.f00057d, c0000ec.f00057e);
			c0001b7.m0005ff(new object[]
			{
				"aliceBlue",
				Color.AliceBlue.ToArgb(),
				"antiqueWhite",
				Color.AntiqueWhite.ToArgb(),
				"aquamarine",
				Color.Aquamarine.ToArgb(),
				"azure",
				Color.Azure.ToArgb(),
				"beige",
				Color.Beige.ToArgb(),
				"bisque",
				Color.Bisque.ToArgb(),
				"black",
				Color.Black.ToArgb(),
				"blanchedAlmond",
				Color.BlanchedAlmond.ToArgb(),
				"blue",
				Color.Blue.ToArgb(),
				"blueViolet",
				Color.BlueViolet.ToArgb(),
				"brown",
				Color.Brown.ToArgb(),
				"burlyWood",
				Color.BurlyWood.ToArgb(),
				"cadetBlue",
				Color.CadetBlue.ToArgb(),
				"chartreuse",
				Color.Chartreuse.ToArgb(),
				"chocolate",
				Color.Chocolate.ToArgb(),
				"coral",
				Color.Coral.ToArgb(),
				"cornflowerBlue",
				Color.CornflowerBlue.ToArgb(),
				"cornsilk",
				Color.Cornsilk.ToArgb(),
				"crimson",
				Color.Crimson.ToArgb(),
				"cyan",
				Color.Cyan.ToArgb(),
				"deepPink",
				Color.DeepPink.ToArgb(),
				"deepSkyBlue",
				Color.DeepSkyBlue.ToArgb(),
				"dimGray",
				Color.DimGray.ToArgb(),
				"dkBlue",
				Color.DarkBlue.ToArgb(),
				"dkCyan",
				Color.DarkCyan.ToArgb(),
				"dkGoldenrod",
				Color.DarkGoldenrod.ToArgb(),
				"dkGray",
				Color.DarkGray.ToArgb(),
				"dkGreen",
				Color.DarkGreen.ToArgb(),
				"dkKhaki",
				Color.DarkKhaki.ToArgb(),
				"dkMagenta",
				Color.DarkMagenta.ToArgb(),
				"dkOliveGreen",
				Color.DarkOliveGreen.ToArgb(),
				"dkOrange",
				Color.DarkOrange.ToArgb(),
				"dkOrchid",
				Color.DarkOrchid.ToArgb(),
				"dkRed",
				Color.DarkRed.ToArgb(),
				"dkSalmon",
				Color.DarkSalmon.ToArgb(),
				"dkSeaGreen",
				Color.DarkSeaGreen.ToArgb(),
				"dkSlateBlue",
				Color.DarkSlateBlue.ToArgb(),
				"dkSlateGray",
				Color.DarkSlateGray.ToArgb(),
				"dkTurquoise",
				Color.DarkTurquoise.ToArgb(),
				"dkViolet",
				Color.DarkViolet.ToArgb(),
				"dodgerBlue",
				Color.DodgerBlue.ToArgb(),
				"firebrick",
				Color.Firebrick.ToArgb(),
				"floralWhite",
				Color.FloralWhite.ToArgb(),
				"forestGreen",
				Color.ForestGreen.ToArgb(),
				"gainsboro",
				Color.Gainsboro.ToArgb(),
				"ghostWhite",
				Color.GhostWhite.ToArgb(),
				"gold",
				Color.Gold.ToArgb(),
				"goldenrod",
				Color.Goldenrod.ToArgb(),
				"gray",
				Color.Gray.ToArgb(),
				"green",
				Color.Green.ToArgb(),
				"greenYellow",
				Color.GreenYellow.ToArgb(),
				"honeydew",
				Color.Honeydew.ToArgb(),
				"hotPink",
				Color.HotPink.ToArgb(),
				"indianRed",
				Color.IndianRed.ToArgb(),
				"indigo",
				Color.Indigo.ToArgb(),
				"ivory",
				Color.Ivory.ToArgb(),
				"khaki",
				Color.Khaki.ToArgb(),
				"lavender",
				Color.Lavender.ToArgb(),
				"lavenderBlush",
				Color.LavenderBlush.ToArgb(),
				"lawnGreen",
				Color.LawnGreen.ToArgb(),
				"lemonChiffon",
				Color.LemonChiffon.ToArgb(),
				"lime",
				Color.Lime.ToArgb(),
				"limeGreen",
				Color.LimeGreen.ToArgb(),
				"linen",
				Color.Linen.ToArgb(),
				"ltBlue",
				Color.LightBlue.ToArgb(),
				"ltCoral",
				Color.LightCoral.ToArgb(),
				"ltCyan",
				Color.LightCyan.ToArgb(),
				"ltGoldenrodYellow",
				Color.LightGoldenrodYellow.ToArgb(),
				"ltGray",
				Color.LightGray.ToArgb(),
				"ltGreen",
				Color.LightGreen.ToArgb(),
				"ltPink",
				Color.LightPink.ToArgb(),
				"ltSalmon",
				Color.LightSalmon.ToArgb(),
				"ltSeaGreen",
				Color.LightSeaGreen.ToArgb(),
				"ltSkyBlue",
				Color.LightSkyBlue.ToArgb(),
				"ltSlateGray",
				Color.LightSlateGray.ToArgb(),
				"ltSteelBlue",
				Color.LightSteelBlue.ToArgb(),
				"ltYellow",
				Color.LightYellow.ToArgb(),
				"magenta",
				Color.Magenta.ToArgb(),
				"maroon",
				Color.Maroon.ToArgb(),
				"medAquamarine",
				Color.MediumAquamarine.ToArgb(),
				"medBlue",
				Color.MediumBlue.ToArgb(),
				"medOrchid",
				Color.MediumOrchid.ToArgb(),
				"medPurple",
				Color.MediumPurple.ToArgb(),
				"medSeaGreen",
				Color.MediumSeaGreen.ToArgb(),
				"medSlateBlue",
				Color.MediumSlateBlue.ToArgb(),
				"medSpringGreen",
				Color.MediumSpringGreen.ToArgb(),
				"medTurquoise",
				Color.MediumTurquoise.ToArgb(),
				"medVioletRed",
				Color.MediumVioletRed.ToArgb(),
				"midnightBlue",
				Color.MidnightBlue.ToArgb(),
				"mintCream",
				Color.MintCream.ToArgb(),
				"mistyRose",
				Color.MistyRose.ToArgb(),
				"moccasin",
				Color.Moccasin.ToArgb(),
				"navajoWhite",
				Color.NavajoWhite.ToArgb(),
				"navy",
				Color.Navy.ToArgb(),
				"oldLace",
				Color.OldLace.ToArgb(),
				"olive",
				Color.Olive.ToArgb(),
				"oliveDrab",
				Color.OliveDrab.ToArgb(),
				"orange",
				Color.Orange.ToArgb(),
				"orangeRed",
				Color.OrangeRed.ToArgb(),
				"orchid",
				Color.Orchid.ToArgb(),
				"paleGoldenrod",
				Color.PaleGoldenrod.ToArgb(),
				"paleGreen",
				Color.PaleGreen.ToArgb(),
				"paleTurquoise",
				Color.PaleTurquoise.ToArgb(),
				"paleVioletRed",
				Color.PaleVioletRed.ToArgb(),
				"papayaWhip",
				Color.PapayaWhip.ToArgb(),
				"peachPuff",
				Color.PeachPuff.ToArgb(),
				"peru",
				Color.Peru.ToArgb(),
				"pink",
				Color.Pink.ToArgb(),
				"plum",
				Color.Plum.ToArgb(),
				"powderBlue",
				Color.PowderBlue.ToArgb(),
				"purple",
				Color.Purple.ToArgb(),
				"red",
				Color.Red.ToArgb(),
				"rosyBrown",
				Color.RosyBrown.ToArgb(),
				"royalBlue",
				Color.RoyalBlue.ToArgb(),
				"saddleBrown",
				Color.SaddleBrown.ToArgb(),
				"salmon",
				Color.Salmon.ToArgb(),
				"sandyBrown",
				Color.SandyBrown.ToArgb(),
				"seaGreen",
				Color.SeaGreen.ToArgb(),
				"seaShell",
				Color.SeaShell.ToArgb(),
				"sienna",
				Color.Sienna.ToArgb(),
				"silver",
				Color.Silver.ToArgb(),
				"skyBlue",
				Color.SkyBlue.ToArgb(),
				"slateBlue",
				Color.SlateBlue.ToArgb(),
				"slateGray",
				Color.SlateGray.ToArgb(),
				"snow",
				Color.Snow.ToArgb(),
				"springGreen",
				Color.SpringGreen.ToArgb(),
				"steelBlue",
				Color.SteelBlue.ToArgb(),
				"tan",
				Color.Tan.ToArgb(),
				"teal",
				Color.Teal.ToArgb(),
				"thistle",
				Color.Thistle.ToArgb(),
				"tomato",
				Color.Tomato.ToArgb(),
				"turquoise",
				Color.Turquoise.ToArgb(),
				"violet",
				Color.Violet.ToArgb(),
				"wheat",
				Color.Wheat.ToArgb(),
				"white",
				Color.White.ToArgb(),
				"whiteSmoke",
				Color.WhiteSmoke.ToArgb(),
				"yellow",
				Color.Yellow.ToArgb(),
				"yellowGreen",
				Color.YellowGreen.ToArgb()
			}, c0000ec.f00057f, c0000ec.f000580);
			c0001b7.m0005ff(new object[]
			{
				"accent1",
				enum0000ed.f00058b,
				"accent2",
				enum0000ed.f00058c,
				"accent3",
				enum0000ed.f00058d,
				"accent4",
				enum0000ed.f00058e,
				"accent5",
				enum0000ed.f00058f,
				"accent6",
				enum0000ed.f000590,
				"bg1",
				enum0000ed.f000591,
				"bg2",
				enum0000ed.f000592,
				"dk1",
				enum0000ed.f000593,
				"dk2",
				enum0000ed.f000594,
				"folHlink",
				enum0000ed.f000595,
				"hlink",
				enum0000ed.f000596,
				"lt1",
				enum0000ed.f000597,
				"lt2",
				enum0000ed.f000598,
				"phClr",
				enum0000ed.f000599,
				"tx1",
				enum0000ed.f00059a,
				"tx2",
				enum0000ed.f00059b
			}, c0000ec.f000581, c0000ec.f000582);
			c0001b7.m0005ff(new object[]
			{
				"dash",
				DashStyle.Dash,
				"dashDot",
				DashStyle.DashDot,
				"dot",
				DashStyle.Dot,
				"lgDash",
				DashStyle.LongDash,
				"lgDashDot",
				DashStyle.LongDashDot,
				"lgDashDotDot",
				DashStyle.LongDashDotDot,
				"solid",
				DashStyle.Solid,
				"sysDash",
				DashStyle.ShortDash,
				"sysDashDot",
				DashStyle.ShortDashDot,
				"sysDashDotDot",
				DashStyle.ShortDashDotDot,
				"sysDot",
				DashStyle.ShortDot
			}, c0000ec.f000583, c0000ec.f000584);
			c0001b7.m0005ff(new object[]
			{
				"arrow",
				ArrowType.Open,
				"diamond",
				ArrowType.Diamond,
				"none",
				ArrowType.None,
				"oval",
				ArrowType.Oval,
				"stealth",
				ArrowType.Stealth,
				"triangle",
				ArrowType.Arrow
			}, c0000ec.f000589, c0000ec.f00058a);
			c0001b7.m0005ff(new object[]
			{
				"lg",
				ArrowLength.Long,
				"med",
				ArrowLength.Medium,
				"sm",
				ArrowLength.Short
			}, c0000ec.f000587, c0000ec.f000588);
			c0001b7.m0005ff(new object[]
			{
				"lg",
				ArrowWidth.Wide,
				"med",
				ArrowWidth.Medium,
				"sm",
				ArrowWidth.Narrow
			}, c0000ec.f000585, c0000ec.f000586);
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0009D53C File Offset: 0x0009B73C
		internal static enum0001a6 m0002a9(string p0)
		{
			return (enum0001a6)c0001b7.m000600(c0000ec.f000575, p0, enum0001a6.f0008de);
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0009D554 File Offset: 0x0009B754
		internal static string m0002aa(enum0001a6 p0)
		{
			return (string)c0001b7.m000600(c0000ec.f000576, p0, "");
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x0009D570 File Offset: 0x0009B770
		internal static ShapeLineStyle m0002ab(string p0)
		{
			return (ShapeLineStyle)c0001b7.m000600(c0000ec.f000577, p0, ShapeLineStyle.Single);
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x0009D588 File Offset: 0x0009B788
		internal static string m0002ac(ShapeLineStyle p0)
		{
			return (string)c0001b7.m000600(c0000ec.f000578, p0, "");
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x0009D5A4 File Offset: 0x0009B7A4
		internal static EndCap m0002ad(string p0)
		{
			return (EndCap)c0001b7.m000600(c0000ec.f000579, p0, EndCap.Flat);
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x0009D5BC File Offset: 0x0009B7BC
		internal static string m0002ae(EndCap p0)
		{
			return (string)c0001b7.m000600(c0000ec.f00057a, p0, "");
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x0009D5D8 File Offset: 0x0009B7D8
		internal static bool m0002af(string p0)
		{
			return (bool)c0001b7.m000600(c0000ec.f00057b, p0, false);
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0009D5F0 File Offset: 0x0009B7F0
		internal static string m0002b0(bool p0)
		{
			return (string)c0001b7.m000600(c0000ec.f00057c, p0, "");
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x0009D60C File Offset: 0x0009B80C
		internal static object m0002b1(string p0)
		{
			return c0001b7.m000600(c0000ec.f0000b5, p0, RelativeHorizontalPosition.Column);
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x0009D620 File Offset: 0x0009B820
		internal static string m0002b2(object p0)
		{
			if (p0 == null)
			{
				p0 = RelativeHorizontalPosition.Column;
			}
			return (string)c0001b7.m000600(c0000ec.f0000b6, p0);
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x0009D640 File Offset: 0x0009B840
		internal static object m0002b3(string p0)
		{
			return c0001b7.m000600(c0000ec.f0000b7, p0, RelativeVerticalPosition.Paragraph);
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x0009D654 File Offset: 0x0009B854
		internal static string m0002b4(object p0)
		{
			if (p0 == null)
			{
				p0 = RelativeVerticalPosition.Paragraph;
			}
			return (string)c0001b7.m000600(c0000ec.f0000b8, p0);
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x0009D674 File Offset: 0x0009B874
		internal static object m0002b5(string p0)
		{
			return c0001b7.m000600(c0000ec.f0000b9, p0, HorizontalAlignment.None);
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x0009D688 File Offset: 0x0009B888
		internal static string m0002b6(object p0)
		{
			if (p0 == null)
			{
				p0 = HorizontalAlignment.None;
			}
			return (string)c0001b7.m000600(c0000ec.f0000ba, p0);
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0009D6A8 File Offset: 0x0009B8A8
		internal static object m0002b7(string p0)
		{
			return c0001b7.m000600(c0000ec.f0000bb, p0, VerticalAlignment.None);
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x0009D6BC File Offset: 0x0009B8BC
		internal static string m0002b8(object p0)
		{
			if (p0 == null)
			{
				p0 = VerticalAlignment.None;
			}
			return (string)c0001b7.m000600(c0000ec.f0000bc, p0);
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x0009D6DC File Offset: 0x0009B8DC
		internal static WrapSide m0002b9(string p0)
		{
			return (WrapSide)c0001b7.m000600(c0000ec.f00057d, p0, WrapSide.Both);
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x0009D6F4 File Offset: 0x0009B8F4
		internal static string m0002ba(WrapSide p0)
		{
			return (string)c0001b7.m000600(c0000ec.f00057e, p0, "");
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x0009D710 File Offset: 0x0009B910
		internal static Color m0002bb(string p0)
		{
			if (p0 == "aqua")
			{
				p0 = "cyan";
			}
			else if (p0 == "fuchsia")
			{
				p0 = "magenta";
			}
			int argb = (int)c0001b7.m000600(c0000ec.f00057f, p0, 0);
			return Color.FromArgb(argb);
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x0009D764 File Offset: 0x0009B964
		internal static string m0002bc(Color p0)
		{
			int num = p0.ToArgb();
			return (string)c0001b7.m000600(c0000ec.f000580, num, "");
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x0009D794 File Offset: 0x0009B994
		internal static enum0000ed m0002bd(string p0)
		{
			return (enum0000ed)c0001b7.m000600(c0000ec.f000581, p0, enum0000ed.f00059a);
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x0009D7B0 File Offset: 0x0009B9B0
		internal static string m0002be(enum0000ed p0)
		{
			return (string)c0001b7.m000600(c0000ec.f000582, p0, "");
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x0009D7CC File Offset: 0x0009B9CC
		internal static DashStyle m0002bf(string p0)
		{
			return (DashStyle)c0001b7.m000600(c0000ec.f000583, p0, DashStyle.Solid);
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x0009D7E4 File Offset: 0x0009B9E4
		internal static string m0002c0(DashStyle p0)
		{
			return (string)c0001b7.m000600(c0000ec.f000584, p0, "");
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x0009D800 File Offset: 0x0009BA00
		internal static ArrowWidth m0002c1(string p0)
		{
			return (ArrowWidth)c0001b7.m000600(c0000ec.f000585, p0, ArrowWidth.Narrow);
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x0009D818 File Offset: 0x0009BA18
		internal static string m0002c2(ArrowWidth p0)
		{
			return (string)c0001b7.m000600(c0000ec.f000586, p0, "");
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x0009D834 File Offset: 0x0009BA34
		internal static ArrowLength m0002c3(string p0)
		{
			return (ArrowLength)c0001b7.m000600(c0000ec.f000587, p0, ArrowLength.Short);
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x0009D84C File Offset: 0x0009BA4C
		internal static string m0002c4(ArrowLength p0)
		{
			return (string)c0001b7.m000600(c0000ec.f000588, p0, "");
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x0009D868 File Offset: 0x0009BA68
		internal static ArrowType m0002c5(string p0)
		{
			return (ArrowType)c0001b7.m000600(c0000ec.f000589, p0, ArrowType.None);
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x0009D880 File Offset: 0x0009BA80
		internal static string m0002c6(ArrowType p0)
		{
			return (string)c0001b7.m000600(c0000ec.f00058a, p0, "");
		}

		// Token: 0x04001980 RID: 6528
		private static readonly Hashtable f000575 = new Hashtable();

		// Token: 0x04001981 RID: 6529
		private static readonly Hashtable f000576 = new Hashtable();

		// Token: 0x04001982 RID: 6530
		private static readonly Hashtable f000577 = new Hashtable();

		// Token: 0x04001983 RID: 6531
		private static readonly Hashtable f000578 = new Hashtable();

		// Token: 0x04001984 RID: 6532
		private static readonly Hashtable f000579 = new Hashtable();

		// Token: 0x04001985 RID: 6533
		private static readonly Hashtable f00057a = new Hashtable();

		// Token: 0x04001986 RID: 6534
		private static readonly Hashtable f00057b = new Hashtable();

		// Token: 0x04001987 RID: 6535
		private static readonly Hashtable f00057c = new Hashtable();

		// Token: 0x04001988 RID: 6536
		private static readonly Hashtable f0000b5 = new Hashtable();

		// Token: 0x04001989 RID: 6537
		private static readonly Hashtable f0000b6 = new Hashtable();

		// Token: 0x0400198A RID: 6538
		private static readonly Hashtable f0000b7 = new Hashtable();

		// Token: 0x0400198B RID: 6539
		private static readonly Hashtable f0000b8 = new Hashtable();

		// Token: 0x0400198C RID: 6540
		private static readonly Hashtable f0000b9 = new Hashtable();

		// Token: 0x0400198D RID: 6541
		private static readonly Hashtable f0000ba = new Hashtable();

		// Token: 0x0400198E RID: 6542
		private static readonly Hashtable f0000bb = new Hashtable();

		// Token: 0x0400198F RID: 6543
		private static readonly Hashtable f0000bc = new Hashtable();

		// Token: 0x04001990 RID: 6544
		private static readonly Hashtable f00057d = new Hashtable();

		// Token: 0x04001991 RID: 6545
		private static readonly Hashtable f00057e = new Hashtable();

		// Token: 0x04001992 RID: 6546
		private static readonly Hashtable f00057f = new Hashtable();

		// Token: 0x04001993 RID: 6547
		private static readonly Hashtable f000580 = new Hashtable();

		// Token: 0x04001994 RID: 6548
		private static readonly Hashtable f000581 = new Hashtable();

		// Token: 0x04001995 RID: 6549
		private static readonly Hashtable f000582 = new Hashtable();

		// Token: 0x04001996 RID: 6550
		private static readonly Hashtable f000583 = new Hashtable();

		// Token: 0x04001997 RID: 6551
		private static readonly Hashtable f000584 = new Hashtable();

		// Token: 0x04001998 RID: 6552
		private static readonly Hashtable f000585 = new Hashtable();

		// Token: 0x04001999 RID: 6553
		private static readonly Hashtable f000586 = new Hashtable();

		// Token: 0x0400199A RID: 6554
		private static readonly Hashtable f000587 = new Hashtable();

		// Token: 0x0400199B RID: 6555
		private static readonly Hashtable f000588 = new Hashtable();

		// Token: 0x0400199C RID: 6556
		private static readonly Hashtable f000589 = new Hashtable();

		// Token: 0x0400199D RID: 6557
		private static readonly Hashtable f00058a = new Hashtable();
	}
}
