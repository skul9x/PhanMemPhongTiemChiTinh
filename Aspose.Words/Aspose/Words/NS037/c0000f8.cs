using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;

namespace Aspose.Words.NS037
{
	// Token: 0x02000353 RID: 851
	internal class c0000f8
	{
		// Token: 0x06001E01 RID: 7681 RVA: 0x0009FF48 File Offset: 0x0009E148
		private c0000f8()
		{
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x0009FF50 File Offset: 0x0009E150
		internal static enum00028c m000311(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "top")
				{
					return enum00028c.f000098;
				}
				if (p0 == "center")
				{
					return enum00028c.f000931;
				}
				if (p0 == "baseline")
				{
					return enum00028c.f0000e8;
				}
				if (p0 == "bottom")
				{
					return enum00028c.f0007d4;
				}
				if (p0 == "auto")
				{
					return enum00028c.f00009e;
				}
			}
			return enum00028c.f00009e;
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x0009FFB0 File Offset: 0x0009E1B0
		internal static string m000312(enum00028c p0)
		{
			switch (p0)
			{
			case enum00028c.f000098:
				return "top";
			case enum00028c.f000931:
				return "center";
			case enum00028c.f0000e8:
				return "baseline";
			case enum00028c.f0007d4:
				return "bottom";
			case enum00028c.f00009e:
				return "auto";
			default:
				return "";
			}
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x000A0000 File Offset: 0x0009E200
		internal static enum00028b m000313(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "none")
				{
					return enum00028b.f0000e3;
				}
				if (p0 == "drop")
				{
					return enum00028b.f00035f;
				}
				if (p0 == "margin")
				{
					return enum00028b.f000c82;
				}
			}
			return enum00028b.f0000e3;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x000A0044 File Offset: 0x0009E244
		internal static string m000314(enum00028b p0)
		{
			switch (p0)
			{
			case enum00028b.f0000e3:
				return "none";
			case enum00028b.f00035f:
				return "drop";
			case enum00028b.f000c82:
				return "margin";
			default:
				return "";
			}
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x000A0080 File Offset: 0x0009E280
		internal static VerticalAlignment m000315(string p0)
		{
			switch (p0)
			{
			case "inline":
				return VerticalAlignment.Inline;
			case "top":
				return VerticalAlignment.Top;
			case "center":
				return VerticalAlignment.Center;
			case "bottom":
				return VerticalAlignment.Bottom;
			case "inside":
				return VerticalAlignment.Inside;
			case "outside":
				return VerticalAlignment.Outside;
			}
			return VerticalAlignment.None;
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x000A0134 File Offset: 0x0009E334
		internal static string m000316(VerticalAlignment p0)
		{
			switch (p0)
			{
			case VerticalAlignment.Inline:
				return "inline";
			case VerticalAlignment.Top:
				return "top";
			case VerticalAlignment.Center:
				return "center";
			case VerticalAlignment.Bottom:
				return "bottom";
			case VerticalAlignment.Inside:
				return "inside";
			case VerticalAlignment.Outside:
				return "outside";
			}
			return "";
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000A0194 File Offset: 0x0009E394
		internal static HorizontalAlignment m000317(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "left")
				{
					return HorizontalAlignment.Left;
				}
				if (p0 == "center")
				{
					return HorizontalAlignment.Center;
				}
				if (p0 == "right")
				{
					return HorizontalAlignment.Right;
				}
				if (p0 == "inside")
				{
					return HorizontalAlignment.Inside;
				}
				if (p0 == "outside")
				{
					return HorizontalAlignment.Outside;
				}
			}
			return HorizontalAlignment.None;
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x000A01F4 File Offset: 0x0009E3F4
		internal static string m000318(HorizontalAlignment p0)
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
				return "";
			}
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x000A0244 File Offset: 0x0009E444
		internal static RelativeHorizontalPosition m000319(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "text")
				{
					return RelativeHorizontalPosition.Column;
				}
				if (p0 == "margin")
				{
					return RelativeHorizontalPosition.Margin;
				}
				if (p0 == "page")
				{
					return RelativeHorizontalPosition.Page;
				}
			}
			return RelativeHorizontalPosition.Column;
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x000A0288 File Offset: 0x0009E488
		internal static string m00031a(RelativeHorizontalPosition p0)
		{
			switch (p0)
			{
			case RelativeHorizontalPosition.Margin:
				return "margin";
			case RelativeHorizontalPosition.Page:
				return "page";
			case RelativeHorizontalPosition.Column:
				return "text";
			default:
				return "";
			}
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x000A02C4 File Offset: 0x0009E4C4
		internal static RelativeVerticalPosition m00031b(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "text")
				{
					return RelativeVerticalPosition.Paragraph;
				}
				if (p0 == "margin")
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

		// Token: 0x06001E0D RID: 7693 RVA: 0x000A0308 File Offset: 0x0009E508
		internal static string m00031c(RelativeVerticalPosition p0)
		{
			switch (p0)
			{
			case RelativeVerticalPosition.Margin:
				return "margin";
			case RelativeVerticalPosition.Page:
				return "page";
			case RelativeVerticalPosition.Paragraph:
				return "text";
			default:
				return "";
			}
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x000A0344 File Offset: 0x0009E544
		internal static WrapType m00031d(string p0)
		{
			switch (p0)
			{
			case "auto":
				return WrapType.Inline;
			case "notBeside":
				return WrapType.TopBottom;
			case "not-beside":
				return WrapType.TopBottom;
			case "around":
				return WrapType.Square;
			case "tight":
				return WrapType.Tight;
			case "through":
				return WrapType.Through;
			case "none":
				return WrapType.None;
			}
			return WrapType.None;
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x000A0408 File Offset: 0x0009E608
		internal static string m00031e(WrapType p0, bool p1)
		{
			switch (p0)
			{
			case WrapType.Inline:
				return "auto";
			case WrapType.TopBottom:
				if (!p1)
				{
					return "not-beside";
				}
				return "notBeside";
			case WrapType.Square:
				return "around";
			case WrapType.None:
				return "none";
			case WrapType.Tight:
				return "tight";
			case WrapType.Through:
				return "through";
			default:
				return "";
			}
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x000A046C File Offset: 0x0009E66C
		internal static HeightRule m00031f(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "auto")
				{
					return HeightRule.Auto;
				}
				if (p0 == "exact")
				{
					return HeightRule.Exactly;
				}
				if (p0 == "atLeast")
				{
					return HeightRule.AtLeast;
				}
				if (p0 == "at-least")
				{
					return HeightRule.AtLeast;
				}
			}
			return HeightRule.Auto;
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000A04C0 File Offset: 0x0009E6C0
		internal static string m000320(HeightRule p0, bool p1)
		{
			switch (p0)
			{
			case HeightRule.AtLeast:
				if (!p1)
				{
					return "at-least";
				}
				return "atLeast";
			case HeightRule.Exactly:
				return "exact";
			case HeightRule.Auto:
				return "auto";
			default:
				return "";
			}
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x000A0504 File Offset: 0x0009E704
		internal static LineSpacingRule m000321(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "auto")
				{
					return LineSpacingRule.Multiple;
				}
				if (p0 == "exact")
				{
					return LineSpacingRule.Exactly;
				}
				if (p0 == "atLeast")
				{
					return LineSpacingRule.AtLeast;
				}
				if (p0 == "at-least")
				{
					return LineSpacingRule.AtLeast;
				}
			}
			return LineSpacingRule.AtLeast;
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000A0558 File Offset: 0x0009E758
		internal static string m000322(LineSpacingRule p0, bool p1)
		{
			switch (p0)
			{
			case LineSpacingRule.AtLeast:
				if (!p1)
				{
					return "at-least";
				}
				return "atLeast";
			case LineSpacingRule.Exactly:
				return "exact";
			case LineSpacingRule.Multiple:
				return "auto";
			default:
				return "";
			}
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000A059C File Offset: 0x0009E79C
		internal static ParagraphAlignment m000323(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "left")
				{
					return ParagraphAlignment.Left;
				}
				if (p0 == "center")
				{
					return ParagraphAlignment.Center;
				}
				if (p0 == "right")
				{
					return ParagraphAlignment.Right;
				}
				if (p0 == "both")
				{
					return ParagraphAlignment.Justify;
				}
				if (p0 == "distribute")
				{
					return ParagraphAlignment.Distributed;
				}
			}
			return ParagraphAlignment.Left;
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x000A05FC File Offset: 0x0009E7FC
		internal static string m000324(ParagraphAlignment p0)
		{
			switch (p0)
			{
			case ParagraphAlignment.Left:
				return "left";
			case ParagraphAlignment.Center:
				return "center";
			case ParagraphAlignment.Right:
				return "right";
			case ParagraphAlignment.Justify:
				return "both";
			case ParagraphAlignment.Distributed:
				return "distribute";
			default:
				return "";
			}
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x000A064C File Offset: 0x0009E84C
		internal static TabLeader m000325(string p0)
		{
			switch (p0)
			{
			case "none":
				return TabLeader.None;
			case "dot":
				return TabLeader.Dots;
			case "hyphen":
				return TabLeader.Dashes;
			case "underscore":
				return TabLeader.Line;
			case "heavy":
				return TabLeader.Heavy;
			case "middleDot":
				return TabLeader.MiddleDot;
			case "middle-dot":
				return TabLeader.MiddleDot;
			}
			return TabLeader.None;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x000A0710 File Offset: 0x0009E910
		internal static string m000326(TabLeader p0, bool p1)
		{
			switch (p0)
			{
			case TabLeader.None:
				return "none";
			case TabLeader.Dots:
				return "dot";
			case TabLeader.Dashes:
				return "hyphen";
			case TabLeader.Line:
				return "underscore";
			case TabLeader.Heavy:
				return "heavy";
			case TabLeader.MiddleDot:
				if (!p1)
				{
					return "middle-dot";
				}
				return "middleDot";
			default:
				return "";
			}
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x000A0774 File Offset: 0x0009E974
		internal static TabAlignment m000327(string p0)
		{
			switch (p0)
			{
			case "clear":
				return TabAlignment.Clear;
			case "left":
				return TabAlignment.Left;
			case "center":
				return TabAlignment.Center;
			case "right":
				return TabAlignment.Right;
			case "decimal":
				return TabAlignment.Decimal;
			case "bar":
				return TabAlignment.Bar;
			case "num":
				return TabAlignment.List;
			case "list":
				return TabAlignment.List;
			}
			return TabAlignment.Clear;
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x000A084C File Offset: 0x0009EA4C
		internal static string m000328(TabAlignment p0, bool p1)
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
				return "decimal";
			case TabAlignment.Bar:
				return "bar";
			case TabAlignment.List:
				if (!p1)
				{
					return "list";
				}
				return "num";
			case TabAlignment.Clear:
				return "clear";
			}
			return "";
		}
	}
}
