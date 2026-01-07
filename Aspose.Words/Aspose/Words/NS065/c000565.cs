using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Xml;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS065
{
	// Token: 0x020004EE RID: 1262
	internal class c000565
	{
		// Token: 0x06002DF3 RID: 11763 RVA: 0x00109E90 File Offset: 0x00108090
		internal void m000706(Stream p0)
		{
			this.f000560 = p0;
			this.f0004d9 = new XmlDocument();
			XmlDeclaration newChild = this.f0004d9.CreateXmlDeclaration("1.0", "UTF-8", null);
			this.f0004d9.InsertBefore(newChild, this.f0004d9.DocumentElement);
			this.m000abb("Pdf");
			XmlAttribute xmlAttribute = this.f0004d9.CreateAttribute("xml", "space", "http://www.w3.org/XML/1998/namespace");
			xmlAttribute.Value = "preserve";
			this.f0019f7.Attributes.Append(xmlAttribute);
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x00109F24 File Offset: 0x00108124
		internal void m000707()
		{
			this.f0004d9.Save(this.f000560);
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x00109F38 File Offset: 0x00108138
		internal void m000abb(string p0)
		{
			XmlElement newChild = this.f0004d9.CreateElement(p0, string.Intern("Aspose.Pdf"));
			if (this.f0019f7 != null)
			{
				this.f0019f7.AppendChild(newChild);
			}
			else
			{
				this.f0004d9.AppendChild(newChild);
			}
			this.f0019f7 = newChild;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x00109F8C File Offset: 0x0010818C
		internal void m000abd()
		{
			this.m000abd(false);
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x00109F98 File Offset: 0x00108198
		internal void m000abd(bool p0)
		{
			XmlElement xmlElement = this.f0019f7;
			this.f0019f7 = (XmlElement)this.f0019f7.ParentNode;
			if (p0 && !xmlElement.HasChildNodes)
			{
				this.f0019f7.RemoveChild(xmlElement);
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x00109FDC File Offset: 0x001081DC
		internal string p0003e0
		{
			get
			{
				return this.f0019f7.Name;
			}
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x00109FEC File Offset: 0x001081EC
		internal string m0009ca(string p0)
		{
			return this.f0019f7.GetAttribute(p0);
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x00109FFC File Offset: 0x001081FC
		internal void m0009c8(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				this.f0019f7.SetAttribute(p0, p1);
			}
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x0010A014 File Offset: 0x00108214
		internal void m0009c8(string p0, int p1)
		{
			this.m0009c8(p0, p1.ToString());
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x0010A024 File Offset: 0x00108224
		internal void m0009c8(string p0, double p1)
		{
			this.m0009c8(p0, c0001c3.m00065d(p1));
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x0010A034 File Offset: 0x00108234
		internal void m0009c8(string p0, bool p1)
		{
			this.m0009c8(p0, p1 ? "true" : "false");
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x0010A04C File Offset: 0x0010824C
		internal void m0009c8(string p0, Color p1)
		{
			byte r = p1.R;
			byte g = p1.G;
			byte b = p1.B;
			string p2 = (r == g && g == b) ? string.Format("gray {0}", r) : string.Format("rgb {0} {1} {2}", r, g, b);
			this.m0009c8(p0, p2);
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x0010A0B0 File Offset: 0x001082B0
		internal void m0009c8(string p0, ParagraphAlignment p1)
		{
			this.m0009c8(p0, c000565.m000ec6(p1));
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x0010A0C0 File Offset: 0x001082C0
		internal void m0009c8(string p0, CellVerticalAlignment p1)
		{
			this.m0009c8(p0, c000565.m000ec7(p1));
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x0010A0D0 File Offset: 0x001082D0
		internal void m0009c8(string p0, NumberStyle p1)
		{
			this.m0009c8(p0, c000565.m000ec8(p1));
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x0010A0E0 File Offset: 0x001082E0
		internal void m0009c8(string p0, TabLeader p1)
		{
			this.m0009c8(p0, c000565.m000ecd(p1));
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x0010A0F0 File Offset: 0x001082F0
		internal void m0009c8(string p0, TabAlignment p1)
		{
			this.m0009c8(p0, c000565.m000ece(p1));
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x0010A100 File Offset: 0x00108300
		internal void m0009c8(string p0, ListLevelAlignment p1)
		{
			this.m0009c8(p0, c000565.m000ecf(p1));
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x0010A110 File Offset: 0x00108310
		internal void m0009c8(string p0, float[] p1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p1.Length; i++)
			{
				stringBuilder.Append(c0001c3.m00065e(p1[i]));
				if (i < p1.Length - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			this.m0009c8(p0, stringBuilder.ToString());
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x0010A164 File Offset: 0x00108364
		internal void m0009c8(string p0, double[] p1)
		{
			float[] array = new float[p1.Length];
			for (int i = 0; i < p1.Length; i++)
			{
				array[i] = (float)p1[i];
			}
			this.m0009c8(p0, array);
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x0010A198 File Offset: 0x00108398
		internal void m000ebd(Shading p0)
		{
			this.m000ebd("BackgroundColor", p0);
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x0010A1A8 File Offset: 0x001083A8
		internal void m000ebd(string p0, Shading p1)
		{
			if (p1 == null)
			{
				return;
			}
			Color p2 = c000565.m000ebf(p1);
			if (!p2.IsEmpty)
			{
				this.m0009c8(p0, p2);
			}
			this.f0019f8.m000726(p1);
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x0010A1E0 File Offset: 0x001083E0
		internal Color m000ebe()
		{
			Shading shading = this.f0019f8.m000728();
			if (shading == null)
			{
				return Color.Empty;
			}
			return c000565.m000ebf(shading);
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x0010A208 File Offset: 0x00108408
		internal void m000727(Shading p0)
		{
			if (p0 == null)
			{
				return;
			}
			this.f0019f8.m000727(p0);
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x0010A21C File Offset: 0x0010841C
		internal Color m000729(Color p0)
		{
			return this.f0019f8.m000729(p0);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x0010A22C File Offset: 0x0010842C
		private static Color m000ebf(Shading p0)
		{
			Color result = Color.Empty;
			if (p0.Texture == TextureIndex.TextureSolid)
			{
				result = p0.ForegroundPatternColor;
			}
			else
			{
				double num = c00007f.m000148(p0.Texture);
				if (num < 1.0 && (p0.BackgroundPatternColor.ToArgb() == c00019b.f00009e.ToArgb() || p0.BackgroundPatternColor.ToArgb() == Color.White.ToArgb()) && (p0.ForegroundPatternColor.ToArgb() == c00019b.f00009e.ToArgb() || p0.ForegroundPatternColor.ToArgb() == Color.Black.ToArgb()))
				{
					int num2 = (int)((1.0 - num) * 255.0);
					result = Color.FromArgb(num2, num2, num2);
				}
				else if (p0.BackgroundPatternColor.ToArgb() != c00019b.f00009e.ToArgb())
				{
					result = p0.BackgroundPatternColor;
				}
			}
			return result;
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x0010A338 File Offset: 0x00108538
		internal void m0003d1(string p0)
		{
			this.f0019f7.AppendChild(this.f0004d9.CreateTextNode(p0));
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x0010A354 File Offset: 0x00108554
		internal void m000ec0(string p0, Border p1)
		{
			this.m000ec0(p0, !c000565.m000ec5(p1), p1);
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x0010A368 File Offset: 0x00108568
		internal void m000ec1(string p0, Border p1)
		{
			this.m000ec0(p0, p1 != null, p1);
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x0010A37C File Offset: 0x0010857C
		private void m000ec0(string p0, bool p1, Border p2)
		{
			if (p1)
			{
				this.m000abb(p0);
				this.m000ec4("Box", p2);
				this.m000abd();
			}
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x0010A39C File Offset: 0x0010859C
		internal void m000ec2(string p0, Border p1, Border p2, Border p3, Border p4)
		{
			this.m000ec2(p0, !c000565.m000ec5(p1), p1, !c000565.m000ec5(p2), p2, !c000565.m000ec5(p3), p3, !c000565.m000ec5(p4), p4);
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x0010A3DC File Offset: 0x001085DC
		internal void m000ec3(string p0, Border p1, Border p2, Border p3, Border p4)
		{
			this.m000ec2(p0, p1 != null, p1, p2 != null, p2, p3 != null, p3, p4 != null, p4);
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x0010A414 File Offset: 0x00108614
		private void m000ec2(string p0, bool p1, Border p2, bool p3, Border p4, bool p5, Border p6, bool p7, Border p8)
		{
			if (p1 || p3 || p5 || p7)
			{
				this.m000abb(p0);
				if (p1 && p3 && p5 && p7 && p2.Equals(p4) && p2.Equals(p6) && p2.Equals(p8))
				{
					this.m000ec4("Box", p2);
				}
				else
				{
					if (p1)
					{
						this.m000ec4("Top", p2);
					}
					if (p3)
					{
						this.m000ec4("Left", p4);
					}
					if (p5)
					{
						this.m000ec4("Bottom", p6);
					}
					if (p7)
					{
						this.m000ec4("Right", p8);
					}
				}
				this.m000abd();
			}
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x0010A4C0 File Offset: 0x001086C0
		private void m000ec4(string p0, Border p1)
		{
			this.m000ec4(p0, p1.Color, p1.p0002c3, p1.LineStyle);
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x0010A4DC File Offset: 0x001086DC
		internal void m000ec4(string p0, Color p1, double p2, LineStyle p3)
		{
			this.m000abb(p0);
			bool flag = false;
			switch (p3)
			{
			case LineStyle.None:
				this.m0009c8("BorderStyle", "None");
				flag = true;
				break;
			case LineStyle.Double:
				this.m0009c8("BorderStyle", "Double");
				break;
			case LineStyle.Dot:
			case LineStyle.DashLargeGap:
			case LineStyle.DotDash:
			case LineStyle.DotDotDash:
			case LineStyle.DashSmallGap:
			{
				float[] array = Border.m000bd1(p3, (float)p2);
				this.m0009c8((array.Length == 2) ? "Dash" : "PolyDash", array);
				break;
			}
			}
			if (!flag)
			{
				if ((p1.ToArgb() & 16777215) != 0)
				{
					this.m0009c8("Color", p1);
				}
				if (p2 != 1.0)
				{
					this.m0009c8("LineWidth", p2);
				}
			}
			this.m000abd();
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x0010A5F4 File Offset: 0x001087F4
		private static bool m000ec5(Border p0)
		{
			return p0 == null || !p0.IsVisible;
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x0010A604 File Offset: 0x00108804
		private static string m000ec6(ParagraphAlignment p0)
		{
			switch (p0)
			{
			case ParagraphAlignment.Left:
				return "Left";
			case ParagraphAlignment.Center:
				return "Center";
			case ParagraphAlignment.Right:
				return "Right";
			case ParagraphAlignment.Justify:
				return "Justify";
			case ParagraphAlignment.Distributed:
				return "FullJustify";
			default:
				return "Left";
			}
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x0010A654 File Offset: 0x00108854
		private static string m000ec7(CellVerticalAlignment p0)
		{
			switch (p0)
			{
			case CellVerticalAlignment.Top:
				return "Top";
			case CellVerticalAlignment.Center:
				return "Center";
			case CellVerticalAlignment.Bottom:
				return "Bottom";
			default:
				return "Top";
			}
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x0010A690 File Offset: 0x00108890
		private static string m000ec8(NumberStyle p0)
		{
			switch (p0)
			{
			case NumberStyle.Arabic:
			case NumberStyle.Ordinal:
			case NumberStyle.Number:
			case NumberStyle.OrdinalText:
				break;
			case NumberStyle.UppercaseRoman:
				return "RomanUpper";
			case NumberStyle.LowercaseRoman:
				return "RomanLower";
			case NumberStyle.UppercaseLetter:
				return "EnglishUpper";
			case NumberStyle.LowercaseLetter:
				return "EnglishLower";
			default:
				if (p0 != NumberStyle.LeadingZero)
				{
				}
				break;
			}
			return "";
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x0010A6EC File Offset: 0x001088EC
		internal static string m000ec9(RelativeVerticalPosition p0)
		{
			switch (p0)
			{
			case RelativeVerticalPosition.Margin:
				return "Margin";
			case RelativeVerticalPosition.Page:
				return "Page";
			case RelativeVerticalPosition.Paragraph:
				return "Paragraph";
			}
			return "Paragraph";
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x0010A72C File Offset: 0x0010892C
		internal static string m000eca(RelativeHorizontalPosition p0)
		{
			switch (p0)
			{
			case RelativeHorizontalPosition.Margin:
				return "Margin";
			case RelativeHorizontalPosition.Page:
				return "Page";
			case RelativeHorizontalPosition.Column:
				return "Column";
			}
			return "Column";
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x0010A76C File Offset: 0x0010896C
		internal static string m000ecb(HorizontalAlignment p0)
		{
			switch (p0)
			{
			case HorizontalAlignment.None:
				return "None";
			case HorizontalAlignment.Left:
				return "Left";
			case HorizontalAlignment.Center:
				return "Center";
			case HorizontalAlignment.Right:
				return "Right";
			case HorizontalAlignment.Inside:
				return "Left";
			case HorizontalAlignment.Outside:
				return "Right";
			default:
				return "None";
			}
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x0010A7C4 File Offset: 0x001089C4
		internal static string m000ecc(VerticalAlignment p0)
		{
			switch (p0)
			{
			case VerticalAlignment.None:
				return "None";
			case VerticalAlignment.Top:
				return "Top";
			case VerticalAlignment.Center:
				return "Center";
			case VerticalAlignment.Bottom:
				return "Bottom";
			case VerticalAlignment.Inside:
				return "Top";
			case VerticalAlignment.Outside:
				return "Bottom";
			default:
				return "None";
			}
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x0010A81C File Offset: 0x00108A1C
		private static string m000ecd(TabLeader p0)
		{
			switch (p0)
			{
			case TabLeader.None:
				return "None";
			case TabLeader.Dots:
			case TabLeader.MiddleDot:
				return "Dot";
			case TabLeader.Dashes:
				return "Dash";
			case TabLeader.Line:
			case TabLeader.Heavy:
				return "Solid";
			default:
				return "None";
			}
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x0010A868 File Offset: 0x00108A68
		private static string m000ece(TabAlignment p0)
		{
			switch (p0)
			{
			case TabAlignment.Left:
				return "Left";
			case TabAlignment.Center:
				return "Center";
			case TabAlignment.Right:
				return "Right";
			case TabAlignment.Decimal:
				return "Decimal";
			case TabAlignment.Bar:
			case TabAlignment.List:
				return "Left";
			}
			return "Left";
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x0010A8C0 File Offset: 0x00108AC0
		private static string m000ecf(ListLevelAlignment p0)
		{
			switch (p0)
			{
			case ListLevelAlignment.Center:
				return "Center";
			case ListLevelAlignment.Right:
				return "Right";
			default:
				return "Left";
			}
		}

		// Token: 0x040024F9 RID: 9465
		private const string f0019f6 = "Aspose.Pdf";

		// Token: 0x040024FA RID: 9466
		private Stream f000560;

		// Token: 0x040024FB RID: 9467
		private XmlDocument f0004d9;

		// Token: 0x040024FC RID: 9468
		private XmlElement f0019f7;

		// Token: 0x040024FD RID: 9469
		private readonly c000223 f0019f8 = new c000223();
	}
}
