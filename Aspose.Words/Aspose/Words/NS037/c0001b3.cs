using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.Fonts;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;

namespace Aspose.Words.NS037
{
	// Token: 0x02000354 RID: 852
	internal class c0001b3
	{
		// Token: 0x06001E1A RID: 7706 RVA: 0x000A08BC File Offset: 0x0009EABC
		static c0001b3()
		{
			c0001b7.m0005ff(new object[]
			{
				"absolute",
				VerticalAlignment.None,
				"top",
				VerticalAlignment.Top,
				"center",
				VerticalAlignment.Center,
				"bottom",
				VerticalAlignment.Bottom,
				"inside",
				VerticalAlignment.Inside,
				"outside",
				VerticalAlignment.Outside
			}, c0001b3.f0000bb, c0001b3.f0000bc);
			c0001b7.m0005ff(new object[]
			{
				"absolute",
				HorizontalAlignment.None,
				"left",
				HorizontalAlignment.Left,
				"center",
				HorizontalAlignment.Center,
				"right",
				HorizontalAlignment.Right,
				"inside",
				HorizontalAlignment.Inside,
				"outside",
				HorizontalAlignment.Outside
			}, c0001b3.f0000b9, c0001b3.f0000ba);
			c0001b7.m0005ff(new object[]
			{
				"margin",
				RelativeHorizontalPosition.Margin,
				"page",
				RelativeHorizontalPosition.Page,
				"text",
				RelativeHorizontalPosition.Column,
				"char",
				RelativeHorizontalPosition.Character
			}, c0001b3.f0000b5, c0001b3.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				"margin",
				RelativeVerticalPosition.Margin,
				"page",
				RelativeVerticalPosition.Page,
				"text",
				RelativeVerticalPosition.Paragraph,
				"line",
				RelativeVerticalPosition.Line
			}, c0001b3.f0000b7, c0001b3.f0000b8);
			c0001b7.m0005ff(new object[]
			{
				"default",
				FontPitch.Default,
				"fixed",
				FontPitch.Fixed,
				"variable",
				FontPitch.Variable
			}, c0001b3.f000705, c0001b3.f000706);
			c0001b7.m0005ff(new object[]
			{
				"Book Title",
				StyleIdentifier.BookTitle,
				"annotation reference",
				StyleIdentifier.CommentReference,
				"Default Paragraph Font",
				StyleIdentifier.DefaultParagraphFont,
				"Emphasis",
				StyleIdentifier.Emphasis,
				"endnote reference",
				StyleIdentifier.EndnoteReference,
				"FollowedHyperlink",
				StyleIdentifier.FollowedHyperlink,
				"footnote reference",
				StyleIdentifier.FootnoteReference,
				"HTML Acronym",
				StyleIdentifier.HtmlAcronym,
				"HTML Cite",
				StyleIdentifier.HtmlCite,
				"HTML Code",
				StyleIdentifier.HtmlCode,
				"HTML Definition",
				StyleIdentifier.HtmlDefinition,
				"HTML Keyboard",
				StyleIdentifier.HtmlKeyboard,
				"HTML Sample",
				StyleIdentifier.HtmlSample,
				"HTML Typewriter",
				StyleIdentifier.HtmlTypewriter,
				"HTML Variable",
				StyleIdentifier.HtmlVariable,
				"Hyperlink",
				StyleIdentifier.Hyperlink,
				"Intense Emphasis",
				StyleIdentifier.IntenseEmphasis,
				"Intense Reference",
				StyleIdentifier.IntenseReference,
				"line number",
				StyleIdentifier.LineNumber,
				"page number",
				StyleIdentifier.PageNumber,
				"Placeholder Text",
				StyleIdentifier.PlaceholderText,
				"Strong",
				StyleIdentifier.Strong,
				"Subtle Emphasis",
				StyleIdentifier.SubtleEmphasis,
				"Subtle Reference",
				StyleIdentifier.SubtleReference,
				"Balloon Text",
				StyleIdentifier.BalloonText,
				"Body Text",
				StyleIdentifier.BodyText,
				"Body Text 2",
				StyleIdentifier.BodyText2,
				"Body Text 3",
				StyleIdentifier.BodyText3,
				"Body Text First Indent",
				StyleIdentifier.BodyText1I,
				"Body Text First Indent 2",
				StyleIdentifier.BodyText1I2,
				"Body Text Indent",
				StyleIdentifier.BodyTextInd,
				"Body Text Indent 2",
				StyleIdentifier.BodyTextInd2,
				"Body Text Indent 3",
				StyleIdentifier.BodyTextInd3,
				"Closing",
				StyleIdentifier.Closing,
				"annotation subject",
				StyleIdentifier.CommentSubject,
				"annotation text",
				StyleIdentifier.CommentText,
				"Date",
				StyleIdentifier.Date,
				"Document Map",
				StyleIdentifier.DocumentMap,
				"E-mail Signature",
				StyleIdentifier.EmailSignature,
				"endnote text",
				StyleIdentifier.EndnoteText,
				"footer",
				StyleIdentifier.Footer,
				"footnote text",
				StyleIdentifier.FootnoteText,
				"header",
				StyleIdentifier.Header,
				"heading 1",
				StyleIdentifier.Heading1,
				"heading 2",
				StyleIdentifier.Heading2,
				"heading 3",
				StyleIdentifier.Heading3,
				"heading 4",
				StyleIdentifier.Heading4,
				"heading 5",
				StyleIdentifier.Heading5,
				"heading 6",
				StyleIdentifier.Heading6,
				"heading 7",
				StyleIdentifier.Heading7,
				"heading 8",
				StyleIdentifier.Heading8,
				"heading 9",
				StyleIdentifier.Heading9,
				"HTML Address",
				StyleIdentifier.HtmlAddress,
				"HTML Bottom of Form",
				StyleIdentifier.HtmlBottomOfForm,
				"HTML Preformatted",
				StyleIdentifier.HtmlPreformatted,
				"HTML Top of Form",
				StyleIdentifier.HtmlTopOfForm,
				"Intense Quote",
				StyleIdentifier.IntenseQuote,
				"macro",
				StyleIdentifier.Macro,
				"Message Header",
				StyleIdentifier.MessageHeader,
				"note heading",
				StyleIdentifier.NoteHeading,
				"Plain Text",
				StyleIdentifier.PlainText,
				"Quote",
				StyleIdentifier.Quote,
				"Salutation",
				StyleIdentifier.Salutation,
				"Signature",
				StyleIdentifier.Signature,
				"Subtitle",
				StyleIdentifier.Subtitle,
				"Title",
				StyleIdentifier.Title,
				"Bibliography",
				StyleIdentifier.Bibliography,
				"Block Text",
				StyleIdentifier.BlockText,
				"caption",
				StyleIdentifier.Caption,
				"envelope address",
				StyleIdentifier.EnvelopeAddress,
				"envelope return",
				StyleIdentifier.EnvelopeReturn,
				"index 1",
				StyleIdentifier.Index1,
				"index 2",
				StyleIdentifier.Index2,
				"index 3",
				StyleIdentifier.Index3,
				"index 4",
				StyleIdentifier.Index4,
				"index 5",
				StyleIdentifier.Index5,
				"index 6",
				StyleIdentifier.Index6,
				"index 7",
				StyleIdentifier.Index7,
				"index 8",
				StyleIdentifier.Index8,
				"index 9",
				StyleIdentifier.Index9,
				"index heading",
				StyleIdentifier.IndexHeading,
				"List",
				StyleIdentifier.List,
				"List 2",
				StyleIdentifier.List2,
				"List 3",
				StyleIdentifier.List3,
				"List 4",
				StyleIdentifier.List4,
				"List 5",
				StyleIdentifier.List5,
				"List Bullet",
				StyleIdentifier.ListBullet,
				"List Bullet 2",
				StyleIdentifier.ListBullet2,
				"List Bullet 3",
				StyleIdentifier.ListBullet3,
				"List Bullet 4",
				StyleIdentifier.ListBullet4,
				"List Bullet 5",
				StyleIdentifier.ListBullet5,
				"List Continue",
				StyleIdentifier.ListContinue,
				"List Continue 2",
				StyleIdentifier.ListContinue2,
				"List Continue 3",
				StyleIdentifier.ListContinue3,
				"List Continue 4",
				StyleIdentifier.ListContinue4,
				"List Continue 5",
				StyleIdentifier.ListContinue5,
				"List Number",
				StyleIdentifier.ListNumber,
				"List Number 2",
				StyleIdentifier.ListNumber2,
				"List Number 3",
				StyleIdentifier.ListNumber3,
				"List Number 4",
				StyleIdentifier.ListNumber4,
				"List Number 5",
				StyleIdentifier.ListNumber5,
				"List Paragraph",
				StyleIdentifier.ListParagraph,
				"No Spacing",
				StyleIdentifier.NoSpacing,
				"Normal",
				StyleIdentifier.Normal,
				"Normal (Web)",
				StyleIdentifier.NormalWeb,
				"Normal Indent",
				StyleIdentifier.NormalIndent,
				"Revision",
				StyleIdentifier.Revision,
				"table of authorities",
				StyleIdentifier.TableOfAuthorities,
				"table of figures",
				StyleIdentifier.TableOfFigures,
				"toa heading",
				StyleIdentifier.ToaHeading,
				"toc 1",
				StyleIdentifier.Toc1,
				"toc 2",
				StyleIdentifier.Toc2,
				"toc 3",
				StyleIdentifier.Toc3,
				"toc 4",
				StyleIdentifier.Toc4,
				"toc 5",
				StyleIdentifier.Toc5,
				"toc 6",
				StyleIdentifier.Toc6,
				"toc 7",
				StyleIdentifier.Toc7,
				"toc 8",
				StyleIdentifier.Toc8,
				"toc 9",
				StyleIdentifier.Toc9,
				"TOC Heading",
				StyleIdentifier.TocHeading,
				"Outline List 1",
				StyleIdentifier.OutlineList1,
				"Outline List 2",
				StyleIdentifier.OutlineList2,
				"Outline List 3",
				StyleIdentifier.OutlineList3,
				"No List",
				StyleIdentifier.NoList,
				"Colorful Grid",
				StyleIdentifier.ColorfulGrid,
				"Colorful Grid Accent 1",
				StyleIdentifier.f001675,
				"Colorful Grid Accent 2",
				StyleIdentifier.f001676,
				"Colorful Grid Accent 3",
				StyleIdentifier.f001677,
				"Colorful Grid Accent 4",
				StyleIdentifier.f001678,
				"Colorful Grid Accent 5",
				StyleIdentifier.f001679,
				"Colorful Grid Accent 6",
				StyleIdentifier.f00167a,
				"Colorful List",
				StyleIdentifier.ColorfulList,
				"Colorful List Accent 1",
				StyleIdentifier.f00167b,
				"Colorful List Accent 2",
				StyleIdentifier.f00167c,
				"Colorful List Accent 3",
				StyleIdentifier.f00167d,
				"Colorful List Accent 4",
				StyleIdentifier.f00167e,
				"Colorful List Accent 5",
				StyleIdentifier.f00167f,
				"Colorful List Accent 6",
				StyleIdentifier.f001680,
				"Colorful Shading",
				StyleIdentifier.ColorfulShading,
				"Colorful Shading Accent 1",
				StyleIdentifier.f001681,
				"Colorful Shading Accent 2",
				StyleIdentifier.f001682,
				"Colorful Shading Accent 3",
				StyleIdentifier.f001683,
				"Colorful Shading Accent 4",
				StyleIdentifier.f001684,
				"Colorful Shading Accent 5",
				StyleIdentifier.f001685,
				"Colorful Shading Accent 6",
				StyleIdentifier.f001686,
				"Dark List",
				StyleIdentifier.DarkList,
				"Dark List Accent 1",
				StyleIdentifier.DarkListAccent1,
				"Dark List Accent 2",
				StyleIdentifier.DarkListAccent2,
				"Dark List Accent 3",
				StyleIdentifier.DarkListAccent3,
				"Dark List Accent 4",
				StyleIdentifier.DarkListAccent4,
				"Dark List Accent 5",
				StyleIdentifier.DarkListAccent5,
				"Dark List Accent 6",
				StyleIdentifier.DarkListAccent6,
				"Light Grid",
				StyleIdentifier.LightGrid,
				"Light Grid Accent 1",
				StyleIdentifier.f001687,
				"Light Grid Accent 2",
				StyleIdentifier.f001688,
				"Light Grid Accent 3",
				StyleIdentifier.f001689,
				"Light Grid Accent 4",
				StyleIdentifier.f00168a,
				"Light Grid Accent 5",
				StyleIdentifier.f00168b,
				"Light Grid Accent 6",
				StyleIdentifier.f00168c,
				"Light List",
				StyleIdentifier.LightList,
				"Light List Accent 1",
				StyleIdentifier.f00168d,
				"Light List Accent 2",
				StyleIdentifier.f00168e,
				"Light List Accent 3",
				StyleIdentifier.f00168f,
				"Light List Accent 4",
				StyleIdentifier.f001690,
				"Light List Accent 5",
				StyleIdentifier.f001691,
				"Light List Accent 6",
				StyleIdentifier.f001692,
				"Light Shading",
				StyleIdentifier.LightShading,
				"Light Shading Accent 1",
				StyleIdentifier.f001693,
				"Light Shading Accent 2",
				StyleIdentifier.f001694,
				"Light Shading Accent 3",
				StyleIdentifier.f001695,
				"Light Shading Accent 4",
				StyleIdentifier.f001696,
				"Light Shading Accent 5",
				StyleIdentifier.f001697,
				"Light Shading Accent 6",
				StyleIdentifier.f001698,
				"Medium Grid 1",
				StyleIdentifier.MediumGrid1,
				"Medium Grid 1 Accent 1",
				StyleIdentifier.f001699,
				"Medium Grid 1 Accent 2",
				StyleIdentifier.f00169a,
				"Medium Grid 1 Accent 3",
				StyleIdentifier.f00169b,
				"Medium Grid 1 Accent 4",
				StyleIdentifier.f00169c,
				"Medium Grid 1 Accent 5",
				StyleIdentifier.f00169d,
				"Medium Grid 1 Accent 6",
				StyleIdentifier.f00169e,
				"Medium Grid 2",
				StyleIdentifier.MediumGrid2,
				"Medium Grid 2 Accent 1",
				StyleIdentifier.f00169f,
				"Medium Grid 2 Accent 2",
				StyleIdentifier.f0016a0,
				"Medium Grid 2 Accent 3",
				StyleIdentifier.f0016a1,
				"Medium Grid 2 Accent 4",
				StyleIdentifier.f0016a2,
				"Medium Grid 2 Accent 5",
				StyleIdentifier.f0016a3,
				"Medium Grid 2 Accent 6",
				StyleIdentifier.f0016a4,
				"Medium Grid 3",
				StyleIdentifier.MediumGrid3,
				"Medium Grid 3 Accent 1",
				StyleIdentifier.f0016a5,
				"Medium Grid 3 Accent 2",
				StyleIdentifier.f0016a6,
				"Medium Grid 3 Accent 3",
				StyleIdentifier.f0016a7,
				"Medium Grid 3 Accent 4",
				StyleIdentifier.f0016a8,
				"Medium Grid 3 Accent 5",
				StyleIdentifier.f0016a9,
				"Medium Grid 3 Accent 6",
				StyleIdentifier.f0016aa,
				"Medium List 1",
				StyleIdentifier.MediumList1,
				"Medium List 1 Accent 1",
				StyleIdentifier.f0016ab,
				"Medium List 1 Accent 2",
				StyleIdentifier.f0016ac,
				"Medium List 1 Accent 3",
				StyleIdentifier.f0016ad,
				"Medium List 1 Accent 4",
				StyleIdentifier.f0016ae,
				"Medium List 1 Accent 5",
				StyleIdentifier.f0016af,
				"Medium List 1 Accent 6",
				StyleIdentifier.f0016b0,
				"Medium List 2",
				StyleIdentifier.MediumList2,
				"Medium List 2 Accent 1",
				StyleIdentifier.f0016b1,
				"Medium List 2 Accent 2",
				StyleIdentifier.f0016b2,
				"Medium List 2 Accent 3",
				StyleIdentifier.f0016b3,
				"Medium List 2 Accent 4",
				StyleIdentifier.f0016b4,
				"Medium List 2 Accent 5",
				StyleIdentifier.f0016b5,
				"Medium List 2 Accent 6",
				StyleIdentifier.f0016b6,
				"Medium Shading 1",
				StyleIdentifier.MediumShading1,
				"Medium Shading 1 Accent 1",
				StyleIdentifier.f0016b7,
				"Medium Shading 1 Accent 2",
				StyleIdentifier.f0016b8,
				"Medium Shading 1 Accent 3",
				StyleIdentifier.f0016b9,
				"Medium Shading 1 Accent 4",
				StyleIdentifier.f0016ba,
				"Medium Shading 1 Accent 5",
				StyleIdentifier.f0016bb,
				"Medium Shading 1 Accent 6",
				StyleIdentifier.f0016bc,
				"Medium Shading 2",
				StyleIdentifier.MediumShading2,
				"Medium Shading 2 Accent 1",
				StyleIdentifier.f0016bd,
				"Medium Shading 2 Accent 2",
				StyleIdentifier.f0016be,
				"Medium Shading 2 Accent 3",
				StyleIdentifier.f0016bf,
				"Medium Shading 2 Accent 4",
				StyleIdentifier.f0016c0,
				"Medium Shading 2 Accent 5",
				StyleIdentifier.f0016c1,
				"Medium Shading 2 Accent 6",
				StyleIdentifier.f0016c2,
				"Table 3D effects 1",
				StyleIdentifier.Table3DEffects1,
				"Table 3D effects 2",
				StyleIdentifier.Table3DEffects2,
				"Table 3D effects 3",
				StyleIdentifier.Table3DEffects3,
				"Table Classic 1",
				StyleIdentifier.TableClassic1,
				"Table Classic 2",
				StyleIdentifier.TableClassic2,
				"Table Classic 3",
				StyleIdentifier.TableClassic3,
				"Table Classic 4",
				StyleIdentifier.TableClassic4,
				"Table Colorful 1",
				StyleIdentifier.TableColorful1,
				"Table Colorful 2",
				StyleIdentifier.TableColorful2,
				"Table Colorful 3",
				StyleIdentifier.TableColorful3,
				"Table Columns 1",
				StyleIdentifier.TableColumns1,
				"Table Columns 2",
				StyleIdentifier.TableColumns2,
				"Table Columns 3",
				StyleIdentifier.TableColumns3,
				"Table Columns 4",
				StyleIdentifier.TableColumns4,
				"Table Columns 5",
				StyleIdentifier.TableColumns5,
				"Table Contemporary",
				StyleIdentifier.TableContemporary,
				"Table Elegant",
				StyleIdentifier.TableElegant,
				"Table Grid",
				StyleIdentifier.TableGrid,
				"Table Grid 1",
				StyleIdentifier.TableGrid1,
				"Table Grid 2",
				StyleIdentifier.TableGrid2,
				"Table Grid 3",
				StyleIdentifier.TableGrid3,
				"Table Grid 4",
				StyleIdentifier.TableGrid4,
				"Table Grid 5",
				StyleIdentifier.TableGrid5,
				"Table Grid 6",
				StyleIdentifier.TableGrid6,
				"Table Grid 7",
				StyleIdentifier.TableGrid7,
				"Table Grid 8",
				StyleIdentifier.TableGrid8,
				"Table List 1",
				StyleIdentifier.TableList1,
				"Table List 2",
				StyleIdentifier.TableList2,
				"Table List 3",
				StyleIdentifier.TableList3,
				"Table List 4",
				StyleIdentifier.TableList4,
				"Table List 5",
				StyleIdentifier.TableList5,
				"Table List 6",
				StyleIdentifier.TableList6,
				"Table List 7",
				StyleIdentifier.TableList7,
				"Table List 8",
				StyleIdentifier.TableList8,
				"Normal Table",
				StyleIdentifier.TableNormal,
				"Table Professional",
				StyleIdentifier.TableProfessional,
				"Table Simple 1",
				StyleIdentifier.TableSimple1,
				"Table Simple 2",
				StyleIdentifier.TableSimple2,
				"Table Simple 3",
				StyleIdentifier.TableSimple3,
				"Table Subtle 1",
				StyleIdentifier.TableSubtle1,
				"Table Subtle 2",
				StyleIdentifier.TableSubtle2,
				"Table Theme",
				StyleIdentifier.TableTheme,
				"Table Web 1",
				StyleIdentifier.TableWeb1,
				"Table Web 2",
				StyleIdentifier.TableWeb2,
				"Table Web 3",
				StyleIdentifier.TableWeb3
			}, c0001b3.f000907, c0001b3.f000908);
			c0001b7.m0005ff(new object[]
			{
				"annotation reference",
				"Comment Reference",
				"endnote reference",
				"Endnote Reference",
				"footnote reference",
				"Footnote Reference",
				"line number",
				"Line Number",
				"page number",
				"Page Number",
				"annotation subject",
				"Comment Subject",
				"annotation text",
				"Comment Text",
				"caption",
				"Caption",
				"endnote text",
				"Endnote Text",
				"envelope address",
				"Envelope Address",
				"envelope return",
				"Envelope Return",
				"footer",
				"Footer",
				"footnote text",
				"Footnote Text",
				"header",
				"Header",
				"heading 1",
				"Heading 1",
				"heading 2",
				"Heading 2",
				"heading 3",
				"Heading 3",
				"heading 4",
				"Heading 4",
				"heading 5",
				"Heading 5",
				"heading 6",
				"Heading 6",
				"heading 7",
				"Heading 7",
				"heading 8",
				"Heading 8",
				"heading 9",
				"Heading 9",
				"index 1",
				"Index 1",
				"index 2",
				"Index 2",
				"index 3",
				"Index 3",
				"index 4",
				"Index 4",
				"index 5",
				"Index 5",
				"index 6",
				"Index 6",
				"index 7",
				"Index 7",
				"index 8",
				"Index 8",
				"index 9",
				"Index 9",
				"index heading",
				"Index Heading",
				"macro",
				"Macro",
				"note heading",
				"Note Heading",
				"table of authorities",
				"Table of Authorities",
				"table of figures",
				"Table of Figures",
				"toa heading",
				"TOA Heading",
				"toc 1",
				"TOC 1",
				"toc 2",
				"TOC 2",
				"toc 3",
				"TOC 3",
				"toc 4",
				"TOC 4",
				"toc 5",
				"TOC 5",
				"toc 6",
				"TOC 6",
				"toc 7",
				"TOC 7",
				"toc 8",
				"TOC 8",
				"toc 9",
				"TOC 9",
				"Outline List 1",
				"1 / a / i",
				"Outline List 2",
				"1 / 1.1 / 1.1.1",
				"Outline List 3",
				"Article / Section",
				"Normal Table",
				"Table Normal"
			}, c0001b3.f000701, c0001b3.f000702);
			c0001b7.m0005ff(new object[]
			{
				"1024x768",
				enum0001ba.f00091b,
				"1152x882",
				enum0001ba.f00091c,
				"1152x900",
				enum0001ba.f00091d,
				"1280x1024",
				enum0001ba.f00091e,
				"1600x1200",
				enum0001ba.f00091f,
				"1800x1440",
				enum0001ba.f000920,
				"1920x1200",
				enum0001ba.f000921,
				"544x376",
				enum0001ba.f000917,
				"640x480",
				enum0001ba.f000918,
				"720x512",
				enum0001ba.f000919,
				"800x600",
				enum0001ba.f00091a
			}, c0001b3.f000909, c0001b3.f00090a);
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x000A2DE4 File Offset: 0x000A0FE4
		internal static enum0001b4 m0005de(string p0)
		{
			switch (p0)
			{
			case "band1Horz":
				return enum0001b4.f00090b;
			case "band1Vert":
				return enum0001b4.f00090c;
			case "band2Horz":
				return enum0001b4.f00090d;
			case "band2Vert":
				return enum0001b4.f00090e;
			case "firstCol":
				return enum0001b4.f000130;
			case "firstRow":
				return enum0001b4.f00012e;
			case "lastCol":
				return enum0001b4.f000131;
			case "lastRow":
				return enum0001b4.f00012f;
			case "neCell":
				return enum0001b4.f00090f;
			case "nwCell":
				return enum0001b4.f000910;
			case "seCell":
				return enum0001b4.f000911;
			case "swCell":
				return enum0001b4.f000912;
			case "wholeTable":
				return enum0001b4.f000913;
			}
			return enum0001b4.f0000e3;
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x000A2F20 File Offset: 0x000A1120
		internal static string m0005df(enum0001b4 p0)
		{
			switch (p0)
			{
			case enum0001b4.f00090b:
				return "band1Horz";
			case enum0001b4.f00090c:
				return "band1Vert";
			case enum0001b4.f00090d:
				return "band2Horz";
			case enum0001b4.f00090e:
				return "band2Vert";
			case enum0001b4.f000130:
				return "firstCol";
			case enum0001b4.f00012e:
				return "firstRow";
			case enum0001b4.f000131:
				return "lastCol";
			case enum0001b4.f00012f:
				return "lastRow";
			case enum0001b4.f00090f:
				return "neCell";
			case enum0001b4.f000910:
				return "nwCell";
			case enum0001b4.f000911:
				return "seCell";
			case enum0001b4.f000912:
				return "swCell";
			case enum0001b4.f000913:
				return "wholeTable";
			default:
				return "wholeTable";
			}
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x000A2FC0 File Offset: 0x000A11C0
		internal static FontPitch m0005e0(string p0)
		{
			return (FontPitch)c0001b7.m000600(c0001b3.f000705, p0, FontPitch.Default);
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x000A2FD8 File Offset: 0x000A11D8
		internal static string m0005e1(FontPitch p0)
		{
			return (string)c0001b7.m000600(c0001b3.f000706, p0, "");
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x000A2FF4 File Offset: 0x000A11F4
		internal static RelativeVerticalPosition m00031b(string p0)
		{
			return (RelativeVerticalPosition)c0001b7.m000600(c0001b3.f0000b7, p0, RelativeVerticalPosition.Paragraph);
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x000A300C File Offset: 0x000A120C
		internal static string m00031c(RelativeVerticalPosition p0)
		{
			return (string)c0001b7.m000600(c0001b3.f0000b8, p0, "");
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x000A3028 File Offset: 0x000A1228
		internal static RelativeHorizontalPosition m000319(string p0)
		{
			return (RelativeHorizontalPosition)c0001b7.m000600(c0001b3.f0000b5, p0, RelativeHorizontalPosition.Column);
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x000A3040 File Offset: 0x000A1240
		internal static string m00031a(RelativeHorizontalPosition p0)
		{
			return (string)c0001b7.m000600(c0001b3.f0000b6, p0, "");
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x000A305C File Offset: 0x000A125C
		internal static HorizontalAlignment m000317(string p0)
		{
			return (HorizontalAlignment)c0001b7.m000600(c0001b3.f0000b9, p0, HorizontalAlignment.None);
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x000A3074 File Offset: 0x000A1274
		internal static string m000318(HorizontalAlignment p0)
		{
			return (string)c0001b7.m000600(c0001b3.f0000ba, p0, "");
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x000A3090 File Offset: 0x000A1290
		internal static VerticalAlignment m000315(string p0)
		{
			return (VerticalAlignment)c0001b7.m000600(c0001b3.f0000bb, p0, VerticalAlignment.None);
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x000A30A8 File Offset: 0x000A12A8
		internal static string m000316(VerticalAlignment p0)
		{
			return (string)c0001b7.m000600(c0001b3.f0000bc, p0, "");
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x000A30C4 File Offset: 0x000A12C4
		internal static StyleIdentifier m0005e2(string p0)
		{
			return (StyleIdentifier)c0001b7.m000600(c0001b3.f000907, p0, StyleIdentifier.User);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x000A30E0 File Offset: 0x000A12E0
		internal static string m0005e3(StyleIdentifier p0, string p1)
		{
			return (string)c0001b7.m000600(c0001b3.f000908, p0, p1);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x000A30F8 File Offset: 0x000A12F8
		internal static string m0005e4(string p0)
		{
			return (string)c0001b7.m000600(c0001b3.f000701, p0, p0);
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x000A310C File Offset: 0x000A130C
		internal static string m0005e5(string p0)
		{
			return (string)c0001b7.m000600(c0001b3.f000702, p0, p0);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x000A3120 File Offset: 0x000A1320
		internal static enum0001ba m0005e6(string p0)
		{
			return (enum0001ba)c0001b7.m000600(c0001b3.f000909, p0, enum0001ba.f00091a);
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x000A3138 File Offset: 0x000A1338
		internal static string m0005e7(enum0001ba p0)
		{
			return (string)c0001b7.m000600(c0001b3.f00090a, p0, "");
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x000A3154 File Offset: 0x000A1354
		internal static enum0001bb m0005e8(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "pct")
				{
					return enum0001bb.f000922;
				}
				if (p0 == "dxa")
				{
					return enum0001bb.f000923;
				}
				if (p0 == "auto")
				{
					return enum0001bb.f0000e3;
				}
			}
			return enum0001bb.f0000e3;
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000A3198 File Offset: 0x000A1398
		internal static string m0005e9(enum0001bb p0)
		{
			switch (p0)
			{
			case enum0001bb.f0000e3:
				return "auto";
			case enum0001bb.f000922:
				return "pct";
			case enum0001bb.f000923:
				return "dxa";
			default:
				return "";
			}
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x000A31D4 File Offset: 0x000A13D4
		internal static TextureIndex m0005ea(string p0)
		{
			switch (p0)
			{
			case "clear":
				return TextureIndex.TextureNone;
			case "solid":
				return TextureIndex.TextureSolid;
			case "horzStripe":
			case "horz-stripe":
				return TextureIndex.TextureDarkHorizontal;
			case "vertStripe":
			case "vert-stripe":
				return TextureIndex.TextureDarkVertical;
			case "reverseDiagStripe":
			case "reverse-diag-stripe":
				return TextureIndex.TextureDarkDiagonalDown;
			case "diagStripe":
			case "diag-stripe":
				return TextureIndex.TextureDarkDiagonalUp;
			case "horzCross":
			case "horz-cross":
				return TextureIndex.TextureDarkCross;
			case "diagCross":
			case "diag-cross":
				return TextureIndex.TextureDarkDiagonalCross;
			case "thinHorzStripe":
			case "thin-horz-stripe":
				return TextureIndex.TextureHorizontal;
			case "thinVertStripe":
			case "thin-vert-stripe":
				return TextureIndex.TextureVertical;
			case "thinReverseDiagStripe":
			case "thin-reverse-diag-stripe":
				return TextureIndex.TextureDiagonalDown;
			case "thinDiagStripe":
			case "thin-diag-stripe":
				return TextureIndex.TextureDiagonalUp;
			case "thinHorzCross":
			case "thin-horz-cross":
				return TextureIndex.TextureCross;
			case "thinDiagCross":
			case "thin-diag-cross":
				return TextureIndex.TextureDiagonalCross;
			case "pct5":
			case "pct-5":
				return TextureIndex.Texture5Percent;
			case "pct10":
			case "pct-10":
				return TextureIndex.f0016c8;
			case "pct12":
			case "pct-12":
				return TextureIndex.f0016c9;
			case "pct15":
			case "pct-15":
				return TextureIndex.f0016ca;
			case "pct20":
			case "pct-20":
				return TextureIndex.f0016cc;
			case "pct25":
			case "pct-25":
				return TextureIndex.f0016ce;
			case "pct30":
			case "pct-30":
				return TextureIndex.f0016d1;
			case "pct35":
			case "pct-35":
				return TextureIndex.f0016d3;
			case "pct37":
			case "pct-37":
				return TextureIndex.f0016d4;
			case "pct40":
			case "pct-40":
				return TextureIndex.f0016d5;
			case "pct45":
			case "pct-45":
				return TextureIndex.f0016d7;
			case "pct50":
			case "pct-50":
				return TextureIndex.f0016d9;
			case "pct55":
			case "pct-55":
				return TextureIndex.f0016db;
			case "pct60":
			case "pct-60":
				return TextureIndex.f0016dd;
			case "pct62":
			case "pct-62":
				return TextureIndex.f0016de;
			case "pct65":
			case "pct-65":
				return TextureIndex.f0016df;
			case "pct70":
			case "pct-70":
				return TextureIndex.f0016e1;
			case "pct75":
			case "pct-75":
				return TextureIndex.f0016e3;
			case "pct80":
			case "pct-80":
				return TextureIndex.f0016e6;
			case "pct85":
			case "pct-85":
				return TextureIndex.f0016e8;
			case "pct87":
			case "pct-87":
				return TextureIndex.f0016e9;
			case "pct90":
			case "pct-90":
				return TextureIndex.f0016ea;
			case "pct95":
			case "pct-95":
				return TextureIndex.f0016ec;
			}
			return TextureIndex.TextureNone;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000A3748 File Offset: 0x000A1948
		internal static string m0005eb(TextureIndex p0, bool p1)
		{
			switch (p0)
			{
			case TextureIndex.TextureNone:
				return "clear";
			case TextureIndex.TextureSolid:
				return "solid";
			case TextureIndex.Texture5Percent:
				if (!p1)
				{
					return "pct-5";
				}
				return "pct5";
			case TextureIndex.f0016c8:
				if (!p1)
				{
					return "pct-10";
				}
				return "pct10";
			case TextureIndex.f0016cc:
				if (!p1)
				{
					return "pct-20";
				}
				return "pct20";
			case TextureIndex.f0016ce:
				if (!p1)
				{
					return "pct-25";
				}
				return "pct25";
			case TextureIndex.f0016d1:
				if (!p1)
				{
					return "pct-30";
				}
				return "pct30";
			case TextureIndex.f0016d5:
				if (!p1)
				{
					return "pct-40";
				}
				return "pct40";
			case TextureIndex.f0016d9:
				if (!p1)
				{
					return "pct-50";
				}
				return "pct50";
			case TextureIndex.f0016dd:
				if (!p1)
				{
					return "pct-60";
				}
				return "pct60";
			case TextureIndex.f0016e1:
				if (!p1)
				{
					return "pct-70";
				}
				return "pct70";
			case TextureIndex.f0016e3:
				if (!p1)
				{
					return "pct-75";
				}
				return "pct75";
			case TextureIndex.f0016e6:
				if (!p1)
				{
					return "pct-80";
				}
				return "pct80";
			case TextureIndex.f0016ea:
				if (!p1)
				{
					return "pct-90";
				}
				return "pct90";
			case TextureIndex.TextureDarkHorizontal:
				if (!p1)
				{
					return "horz-stripe";
				}
				return "horzStripe";
			case TextureIndex.TextureDarkVertical:
				if (!p1)
				{
					return "vert-stripe";
				}
				return "vertStripe";
			case TextureIndex.TextureDarkDiagonalDown:
				if (!p1)
				{
					return "reverse-diag-stripe";
				}
				return "reverseDiagStripe";
			case TextureIndex.TextureDarkDiagonalUp:
				if (!p1)
				{
					return "diag-stripe";
				}
				return "diagStripe";
			case TextureIndex.TextureDarkCross:
				if (!p1)
				{
					return "horz-cross";
				}
				return "horzCross";
			case TextureIndex.TextureDarkDiagonalCross:
				if (!p1)
				{
					return "diag-cross";
				}
				return "diagCross";
			case TextureIndex.TextureHorizontal:
				if (!p1)
				{
					return "thin-horz-stripe";
				}
				return "thinHorzStripe";
			case TextureIndex.TextureVertical:
				if (!p1)
				{
					return "thin-vert-stripe";
				}
				return "thinVertStripe";
			case TextureIndex.TextureDiagonalDown:
				if (!p1)
				{
					return "thin-reverse-diag-stripe";
				}
				return "thinReverseDiagStripe";
			case TextureIndex.TextureDiagonalUp:
				if (!p1)
				{
					return "thin-diag-stripe";
				}
				return "thinDiagStripe";
			case TextureIndex.TextureCross:
				if (!p1)
				{
					return "thin-horz-cross";
				}
				return "thinHorzCross";
			case TextureIndex.TextureDiagonalCross:
				if (!p1)
				{
					return "thin-diag-cross";
				}
				return "thinDiagCross";
			case TextureIndex.f0016d0:
				if (!p1)
				{
					return "pct-5";
				}
				return "pct5";
			case TextureIndex.f0016e5:
				if (!p1)
				{
					return "pct-10";
				}
				return "pct10";
			case TextureIndex.f0016c9:
				if (!p1)
				{
					return "pct-12";
				}
				return "pct12";
			case TextureIndex.f0016ca:
				if (!p1)
				{
					return "pct-15";
				}
				return "pct15";
			case TextureIndex.f0016cb:
				if (!p1)
				{
					return "pct-20";
				}
				return "pct20";
			case TextureIndex.f0016cd:
				if (!p1)
				{
					return "pct-25";
				}
				return "pct25";
			case TextureIndex.f0016cf:
				if (!p1)
				{
					return "pct-30";
				}
				return "pct30";
			case TextureIndex.f0016d2:
				if (!p1)
				{
					return "pct-35";
				}
				return "pct35";
			case TextureIndex.f0016d3:
				if (!p1)
				{
					return "pct-35";
				}
				return "pct35";
			case TextureIndex.f0016d4:
				if (!p1)
				{
					return "pct-37";
				}
				return "pct37";
			case TextureIndex.f0016d6:
				if (!p1)
				{
					return "pct-40";
				}
				return "pct40";
			case TextureIndex.f0016d7:
				if (!p1)
				{
					return "pct-45";
				}
				return "pct45";
			case TextureIndex.f0016d8:
				if (!p1)
				{
					return "pct-45";
				}
				return "pct45";
			case TextureIndex.f0016da:
				if (!p1)
				{
					return "pct-50";
				}
				return "pct50";
			case TextureIndex.f0016db:
				if (!p1)
				{
					return "pct-55";
				}
				return "pct55";
			case TextureIndex.f0016dc:
				if (!p1)
				{
					return "pct-55";
				}
				return "pct55";
			case TextureIndex.f0016de:
				if (!p1)
				{
					return "pct-62";
				}
				return "pct62";
			case TextureIndex.f0016df:
				if (!p1)
				{
					return "pct-65";
				}
				return "pct65";
			case TextureIndex.f0016e0:
				if (!p1)
				{
					return "pct-65";
				}
				return "pct65";
			case TextureIndex.f0016e2:
				if (!p1)
				{
					return "pct-70";
				}
				return "pct70";
			case TextureIndex.f0016e4:
				if (!p1)
				{
					return "pct-80";
				}
				return "pct80";
			case TextureIndex.f0016e7:
				if (!p1)
				{
					return "pct-85";
				}
				return "pct85";
			case TextureIndex.f0016e8:
				if (!p1)
				{
					return "pct-85";
				}
				return "pct85";
			case TextureIndex.f0016e9:
				if (!p1)
				{
					return "pct-87";
				}
				return "pct87";
			case TextureIndex.f0016eb:
				if (!p1)
				{
					return "pct-90";
				}
				return "pct90";
			case TextureIndex.f0016ec:
				if (!p1)
				{
					return "pct-95";
				}
				return "pct95";
			case TextureIndex.f0016ed:
				if (!p1)
				{
					return "pct-95";
				}
				return "pct95";
			}
			return "nil";
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x000A3B68 File Offset: 0x000A1D68
		internal static TextOrientation m0005ec(string p0)
		{
			switch (p0)
			{
			case "btLr":
			case "bt-lr":
				return TextOrientation.Upward;
			case "lrTb":
			case "lr-tb":
				return TextOrientation.Horizontal;
			case "lrTbV":
			case "lr-tb-v":
				return TextOrientation.HorizontalRotatedFarEast;
			case "tbRlV":
			case "tb-rl-v":
				return TextOrientation.VerticalFarEast;
			case "tbRl":
			case "tb-rl":
				return TextOrientation.Downward;
			}
			return TextOrientation.Horizontal;
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x000A3C5C File Offset: 0x000A1E5C
		internal static string m0005ed(TextOrientation p0, bool p1)
		{
			switch (p0)
			{
			case TextOrientation.Horizontal:
				if (!p1)
				{
					return "lr-tb";
				}
				return "lrTb";
			case TextOrientation.Downward:
				if (!p1)
				{
					return "tb-rl";
				}
				return "tbRl";
			case TextOrientation.Upward:
				if (!p1)
				{
					return "bt-lr";
				}
				return "btLr";
			case TextOrientation.HorizontalRotatedFarEast:
				if (!p1)
				{
					return "lr-tb-v";
				}
				return "lrTbV";
			case TextOrientation.VerticalFarEast:
				if (!p1)
				{
					return "tb-rl-v";
				}
				return "tbRlV";
			}
			return "";
		}

		// Token: 0x040019AC RID: 6572
		private static readonly Hashtable f000705 = new Hashtable();

		// Token: 0x040019AD RID: 6573
		private static readonly Hashtable f000706 = new Hashtable();

		// Token: 0x040019AE RID: 6574
		private static readonly Hashtable f0000b7 = new Hashtable();

		// Token: 0x040019AF RID: 6575
		private static readonly Hashtable f0000b8 = new Hashtable();

		// Token: 0x040019B0 RID: 6576
		private static readonly Hashtable f0000b5 = new Hashtable();

		// Token: 0x040019B1 RID: 6577
		private static readonly Hashtable f0000b6 = new Hashtable();

		// Token: 0x040019B2 RID: 6578
		private static readonly Hashtable f0000b9 = new Hashtable();

		// Token: 0x040019B3 RID: 6579
		private static readonly Hashtable f0000ba = new Hashtable();

		// Token: 0x040019B4 RID: 6580
		private static readonly Hashtable f0000bb = new Hashtable();

		// Token: 0x040019B5 RID: 6581
		private static readonly Hashtable f0000bc = new Hashtable();

		// Token: 0x040019B6 RID: 6582
		private static readonly Hashtable f000907 = new Hashtable();

		// Token: 0x040019B7 RID: 6583
		private static readonly Hashtable f000908 = new Hashtable();

		// Token: 0x040019B8 RID: 6584
		private static readonly Hashtable f000701 = new Hashtable();

		// Token: 0x040019B9 RID: 6585
		private static readonly Hashtable f000702 = new Hashtable();

		// Token: 0x040019BA RID: 6586
		private static readonly Hashtable f000909 = new Hashtable();

		// Token: 0x040019BB RID: 6587
		private static readonly Hashtable f00090a = new Hashtable();
	}
}
