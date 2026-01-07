using System;
using System.IO;
using System.Text;
using System.Web.UI;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200020F RID: 527
	public class CrystalHtmlTextWriter
	{
		// Token: 0x06000BDB RID: 3035 RVA: 0x0002BC94 File Offset: 0x0002AC94
		public static double TwipsToPoints(int twips)
		{
			return (double)twips / 20.0;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0002BCB4 File Offset: 0x0002ACB4
		public static int TwipsToFontSizeInPoints(int twips)
		{
			return (int)((double)twips / 20.0 - 1.0);
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0002BCE0 File Offset: 0x0002ACE0
		public static int TwipsToPixels(int twips)
		{
			float num = (float)twips / 15f;
			int result;
			if (num > 1f)
			{
				result = (int)(num + 0.55f);
			}
			else if (num > 0f)
			{
				result = 1;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0002BD2C File Offset: 0x0002AD2C
		public static int TwipsToHTML32FontSize(int valueInTwips)
		{
			int result;
			if (valueInTwips < 0)
			{
				result = 2;
			}
			else if (valueInTwips < 150)
			{
				result = 1;
			}
			else if (valueInTwips <= 170)
			{
				result = 1;
			}
			else if (valueInTwips <= 210)
			{
				result = 2;
			}
			else if (valueInTwips < 270)
			{
				result = 3;
			}
			else if (valueInTwips < 350)
			{
				result = 4;
			}
			else if (valueInTwips < 470)
			{
				result = 5;
			}
			else if (valueInTwips < 710)
			{
				result = 6;
			}
			else
			{
				result = 7;
			}
			return result;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0002BDD0 File Offset: 0x0002ADD0
		public CrystalHtmlTextWriter(HtmlOutputSchema schema) : this(new StringWriter(), "    ", schema)
		{
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0002BDE6 File Offset: 0x0002ADE6
		public CrystalHtmlTextWriter(TextWriter writer, HtmlOutputSchema schema) : this(writer, "    ", schema)
		{
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0002BDF8 File Offset: 0x0002ADF8
		public CrystalHtmlTextWriter(TextWriter _writer, string tabString, HtmlOutputSchema schema)
		{
			if (schema == HtmlOutputSchema.Html40)
			{
				this.writer = new CrystalHtml40TextWriter(_writer, tabString);
			}
			else if (schema == HtmlOutputSchema.Html32)
			{
				this.writer = new CrystalHtml32TextWriter(_writer, tabString);
			}
			else
			{
				this.writer = new CrystalHtml32TextWriter(_writer, tabString);
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x0002BE6C File Offset: 0x0002AE6C
		// (set) Token: 0x06000BE3 RID: 3043 RVA: 0x0002BE84 File Offset: 0x0002AE84
		public double ZoomFactor
		{
			get
			{
				return this.zoomFactor;
			}
			set
			{
				if (value > 5.0)
				{
					this.zoomFactor = 5.0;
				}
				else if (this.writer is CrystalHtml40TextWriter && value < 0.1)
				{
					this.zoomFactor = 0.1;
				}
				else if (this.writer is CrystalHtml32TextWriter && value < 0.5)
				{
					this.zoomFactor = 0.5;
				}
				else
				{
					this.zoomFactor = value;
				}
			}
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0002BF28 File Offset: 0x0002AF28
		public override string ToString()
		{
			return this.writer.ToString();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0002BF48 File Offset: 0x0002AF48
		public virtual void writeTwipsClipRect(int topInTwips, int leftInTwips, int bottomInTwips, int rightInTwips)
		{
			leftInTwips = (int)((double)leftInTwips * this.zoomFactor);
			topInTwips = (int)((double)topInTwips * this.zoomFactor);
			rightInTwips = (int)((double)rightInTwips * this.zoomFactor);
			bottomInTwips = (int)((double)bottomInTwips * this.zoomFactor);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("rect(");
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(topInTwips));
			stringBuilder.Append("px");
			stringBuilder.Append(',');
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(rightInTwips));
			stringBuilder.Append("px");
			stringBuilder.Append(',');
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(bottomInTwips));
			stringBuilder.Append("px");
			stringBuilder.Append(',');
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(leftInTwips));
			stringBuilder.Append("px");
			stringBuilder.Append(")");
			this.AddStyleAttribute(501, stringBuilder.ToString());
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0002C038 File Offset: 0x0002B038
		public virtual void writeTwipsPosition(int topInTwips, int leftInTwips)
		{
			topInTwips = (int)((double)topInTwips * this.zoomFactor);
			leftInTwips = (int)((double)leftInTwips * this.zoomFactor);
			this.AddStyleAttribute(502, CrystalHtmlTextWriter.TwipsToPixels(topInTwips).ToString() + "px");
			this.AddStyleAttribute(503, CrystalHtmlTextWriter.TwipsToPixels(leftInTwips).ToString() + "px");
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0002C0A8 File Offset: 0x0002B0A8
		public virtual void writeTwipsSize(int widthInTwips, int heightInTwips)
		{
			heightInTwips = (int)((double)heightInTwips * this.zoomFactor);
			widthInTwips = (int)((double)widthInTwips * this.zoomFactor);
			this.AddStyleAttribute(520, CrystalHtmlTextWriter.TwipsToPixels(widthInTwips).ToString() + "px");
			this.AddStyleAttribute(521, CrystalHtmlTextWriter.TwipsToPixels(heightInTwips).ToString() + "px");
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0002C118 File Offset: 0x0002B118
		public virtual void writeCoordsInPixel(int leftInTwips, int topInTwips, int rightInTwips, int bottomInTwips)
		{
			leftInTwips = (int)((double)leftInTwips * this.zoomFactor);
			topInTwips = (int)((double)topInTwips * this.zoomFactor);
			rightInTwips = (int)((double)rightInTwips * this.zoomFactor);
			bottomInTwips = (int)((double)bottomInTwips * this.zoomFactor);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(leftInTwips));
			stringBuilder.Append(',');
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(topInTwips));
			stringBuilder.Append(',');
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(rightInTwips));
			stringBuilder.Append(',');
			stringBuilder.Append(CrystalHtmlTextWriter.TwipsToPixels(bottomInTwips));
			this.AddAttribute(517, stringBuilder.ToString());
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0002C1C0 File Offset: 0x0002B1C0
		public virtual void writeAttributeInPixels(HtmlTextWriterAttribute key, int valueInTwips)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			this.AddAttribute(key, CrystalHtmlTextWriter.TwipsToPixels(valueInTwips).ToString() + "px");
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0002C1FC File Offset: 0x0002B1FC
		public virtual void writeAttributeInPixels(int key, int valueInTwips)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			this.AddAttribute(key, CrystalHtmlTextWriter.TwipsToPixels(valueInTwips).ToString() + "px");
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0002C238 File Offset: 0x0002B238
		public virtual void writeStyleInPixels(HtmlTextWriterStyle key, int valueInTwips)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			this.AddStyleAttribute(key, CrystalHtmlTextWriter.TwipsToPixels(valueInTwips).ToString() + "px");
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0002C274 File Offset: 0x0002B274
		public virtual void writeStyleInPixels(int key, int valueInTwips)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			this.AddStyleAttribute(key, CrystalHtmlTextWriter.TwipsToPixels(valueInTwips).ToString() + "px");
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0002C2AE File Offset: 0x0002B2AE
		public virtual void writeStyleInPixels(string key, int valueInTwips)
		{
			this.writeStyleInPixels(key, valueInTwips, true);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0002C2BC File Offset: 0x0002B2BC
		public virtual void writeStyleInPixels(string key, int valueInTwips, bool bAddAttribute)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			if (bAddAttribute)
			{
				this.AddStyleAttribute(key, CrystalHtmlTextWriter.TwipsToPixels(valueInTwips).ToString() + "px");
			}
			else
			{
				this.WriteStyleAttribute(key, CrystalHtmlTextWriter.TwipsToPixels(valueInTwips).ToString() + "px");
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0002C324 File Offset: 0x0002B324
		public virtual void writeStyleInPoints(HtmlTextWriterStyle key, int valueInTwips)
		{
			if (key == HtmlTextWriterStyle.FontSize)
			{
				this.writeFontSizeStyleInPoints(valueInTwips);
			}
			else
			{
				valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
				this.AddStyleAttribute(key, CrystalHtmlTextWriter.TwipsToPoints(valueInTwips).ToString() + "pt");
			}
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0002C378 File Offset: 0x0002B378
		protected virtual void writeFontSizeStyleInPoints(int valueInTwips)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			this.AddStyleAttribute(HtmlTextWriterStyle.FontSize, CrystalHtmlTextWriter.TwipsToFontSizeInPoints(valueInTwips).ToString() + "pt");
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0002C3B4 File Offset: 0x0002B3B4
		public virtual void writeFontSizeStyle(string name, int valueInTwips)
		{
			valueInTwips = (int)((double)valueInTwips * this.zoomFactor);
			int num = CrystalHtmlTextWriter.TwipsToFontSizeInPoints(valueInTwips);
			this.writer.WriteStyleAttribute(name, num.ToString() + "pt");
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0002C3F4 File Offset: 0x0002B3F4
		public virtual void AddStyleAttribute(int key, string value)
		{
			if (key >= 500 && key <= 522)
			{
				this.writer.AddStyleAttribute(CrystalHtmlTextWriter.STYLES[key - 500], value);
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0002C433 File Offset: 0x0002B433
		public virtual void AddStyleAttribute(HtmlTextWriterStyle key, string value)
		{
			this.writer.AddStyleAttribute(key, value);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0002C444 File Offset: 0x0002B444
		public virtual void AddAttribute(HtmlTextWriterAttribute key, string value)
		{
			this.writer.AddAttribute(key, value);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0002C458 File Offset: 0x0002B458
		public virtual void AddAttribute(int key, string value)
		{
			if (key >= 500 && key <= 534)
			{
				this.writer.AddAttribute(CrystalHtmlTextWriter.ATTRS[key - 500], value);
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0002C497 File Offset: 0x0002B497
		public virtual void AddAttribute(string name, string value, bool fEncode)
		{
			this.writer.AddAttribute(name, value, fEncode);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0002C4A9 File Offset: 0x0002B4A9
		public virtual void WriteText(string text)
		{
			this.writer.Write(text);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0002C4B9 File Offset: 0x0002B4B9
		public virtual void Write(string text)
		{
			this.writer.Write(text);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0002C4C9 File Offset: 0x0002B4C9
		public virtual void Write(char value)
		{
			this.writer.Write(value);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0002C4D9 File Offset: 0x0002B4D9
		public virtual void WriteLine()
		{
			this.writer.WriteLine();
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0002C4E8 File Offset: 0x0002B4E8
		public virtual void AddStyleAttribute(string name, string value)
		{
			this.writer.AddStyleAttribute(name, value);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0002C4F9 File Offset: 0x0002B4F9
		public virtual void RenderBeginTag(HtmlTextWriterTag tagKey)
		{
			this.writer.RenderBeginTag(tagKey);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0002C50C File Offset: 0x0002B50C
		public virtual void RenderBeginTag(int tagKey)
		{
			if (tagKey >= 500 && tagKey <= 501)
			{
				this.writer.RenderBeginTag(CrystalHtmlTextWriter.TAGS[tagKey - 500]);
			}
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0002C54A File Offset: 0x0002B54A
		public virtual void RenderEndTag()
		{
			this.writer.RenderEndTag();
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0002C559 File Offset: 0x0002B559
		public virtual void WriteAttribute(string name, string value)
		{
			this.writer.WriteAttribute(name, value);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0002C56A File Offset: 0x0002B56A
		public virtual void WriteBeginTag(string tagName)
		{
			this.writer.WriteBeginTag(tagName);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0002C57A File Offset: 0x0002B57A
		public virtual void WriteFullBeginTag(string tagName)
		{
			this.writer.WriteFullBeginTag(tagName);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0002C58A File Offset: 0x0002B58A
		public virtual void WriteEndTag(string tagName)
		{
			this.writer.WriteEndTag(tagName);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0002C59A File Offset: 0x0002B59A
		public virtual void WriteStyleAttribute(string name, string value)
		{
			this.writer.WriteStyleAttribute(name, value);
		}

		// Token: 0x040011F1 RID: 4593
		public const int CRYSTAL_MIN_STYLE = 500;

		// Token: 0x040011F2 RID: 4594
		public const int CRYSTAL_STYLE_Z_INDEX = 500;

		// Token: 0x040011F3 RID: 4595
		public const int CRYSTAL_STYLE_CLIP = 501;

		// Token: 0x040011F4 RID: 4596
		public const int CRYSTAL_STYLE_TOP = 502;

		// Token: 0x040011F5 RID: 4597
		public const int CRYSTAL_STYLE_LEFT = 503;

		// Token: 0x040011F6 RID: 4598
		public const int CRYSTAL_STYLE_BORDER_LEFT = 504;

		// Token: 0x040011F7 RID: 4599
		public const int CRYSTAL_STYLE_BORDER_TOP = 505;

		// Token: 0x040011F8 RID: 4600
		public const int CRYSTAL_STYLE_BORDER_RIGHT = 506;

		// Token: 0x040011F9 RID: 4601
		public const int CRYSTAL_STYLE_BORDER_BOTTOM = 507;

		// Token: 0x040011FA RID: 4602
		public const int CRYSTAL_STYLE_BORDER_LEFT_COLOR = 508;

		// Token: 0x040011FB RID: 4603
		public const int CRYSTAL_STYLE_BORDER_TOP_COLOR = 509;

		// Token: 0x040011FC RID: 4604
		public const int CRYSTAL_STYLE_BORDER_RIGHT_COLOR = 510;

		// Token: 0x040011FD RID: 4605
		public const int CRYSTAL_STYLE_BORDER_BOTTOM_COLOR = 511;

		// Token: 0x040011FE RID: 4606
		public const int CRYSTAL_STYLE_BORDER_LEFT_WIDTH = 512;

		// Token: 0x040011FF RID: 4607
		public const int CRYSTAL_STYLE_BORDER_TOP_WIDTH = 513;

		// Token: 0x04001200 RID: 4608
		public const int CRYSTAL_STYLE_BORDER_RIGHT_WIDTH = 514;

		// Token: 0x04001201 RID: 4609
		public const int CRYSTAL_STYLE_BORDER_BOTTOM_WIDTH = 515;

		// Token: 0x04001202 RID: 4610
		public const int CRYSTAL_STYLE_TEXT_ALIGN = 516;

		// Token: 0x04001203 RID: 4611
		public const int CRYSTAL_STYLE_CURSOR = 517;

		// Token: 0x04001204 RID: 4612
		public const int CRYSTAL_STYLE_TITLE = 518;

		// Token: 0x04001205 RID: 4613
		public const int CRYSTAL_STYLE_LAYER_BACKGROUND_COLOR = 519;

		// Token: 0x04001206 RID: 4614
		public const int CRYSTAL_STYLE_WIDTH = 520;

		// Token: 0x04001207 RID: 4615
		public const int CRYSTAL_STYLE_HEIGHT = 521;

		// Token: 0x04001208 RID: 4616
		public const int CRYSTAL_STYLE_TEXT_INDENT = 522;

		// Token: 0x04001209 RID: 4617
		public const int CRYSTAL_MAX_STYLE = 522;

		// Token: 0x0400120A RID: 4618
		public const int CRYSTAL_MIN_ATTR = 500;

		// Token: 0x0400120B RID: 4619
		public const int CRYSTAL_ATTR_ONDBCLICK = 500;

		// Token: 0x0400120C RID: 4620
		public const int CRYSTAL_ATTR_ONCONTEXTMENU = 501;

		// Token: 0x0400120D RID: 4621
		public const int CRYSTAL_ATTR_ONMOUSEDOWN = 502;

		// Token: 0x0400120E RID: 4622
		public const int CRYSTAL_ATTR_ONMOUSEENTER = 503;

		// Token: 0x0400120F RID: 4623
		public const int CRYSTAL_ATTR_ONMOUSELEAVE = 504;

		// Token: 0x04001210 RID: 4624
		public const int CRYSTAL_ATTR_ONMOUSEMOVE = 505;

		// Token: 0x04001211 RID: 4625
		public const int CRYSTAL_ATTR_ONMOUSEOUT = 506;

		// Token: 0x04001212 RID: 4626
		public const int CRYSTAL_ATTR_ONMOUSEOVER = 507;

		// Token: 0x04001213 RID: 4627
		public const int CRYSTAL_ATTR_ONMOUSEUP = 508;

		// Token: 0x04001214 RID: 4628
		public const int CRYSTAL_ATTR_ONSELECT = 509;

		// Token: 0x04001215 RID: 4629
		public const int CRYSTAL_ATTR_ONSELECTCHANGE = 510;

		// Token: 0x04001216 RID: 4630
		public const int CRYSTAL_ATTR_ONSELECTSTART = 511;

		// Token: 0x04001217 RID: 4631
		public const int CRYSTAL_ATTR_OBJECTKIND = 512;

		// Token: 0x04001218 RID: 4632
		public const int CRYSTAL_ATTR_COLOR = 513;

		// Token: 0x04001219 RID: 4633
		public const int CRYSTAL_ATTR_FACE = 514;

		// Token: 0x0400121A RID: 4634
		public const int CRYSTAL_ATTR_SHAPE = 515;

		// Token: 0x0400121B RID: 4635
		public const int CRYSTAL_ATTR_USEMAP = 516;

		// Token: 0x0400121C RID: 4636
		public const int CRYSTAL_ATTR_COORDS = 517;

		// Token: 0x0400121D RID: 4637
		public const int CRYSTAL_ATTR_BORDER = 518;

		// Token: 0x0400121E RID: 4638
		public const int CRYSTAL_ATTR_WIDTH = 519;

		// Token: 0x0400121F RID: 4639
		public const int CRYSTAL_ATTR_ONDRAG = 520;

		// Token: 0x04001220 RID: 4640
		public const int CRYSTAL_ATTR_ONDRAGSTART = 521;

		// Token: 0x04001221 RID: 4641
		public const int CRYSTAL_ATTR_ONDRAGEND = 522;

		// Token: 0x04001222 RID: 4642
		public const int CRYSTAL_ATTR_ONDRAGENTER = 523;

		// Token: 0x04001223 RID: 4643
		public const int CRYSTAL_ATTR_ONDRAGLEAVE = 524;

		// Token: 0x04001224 RID: 4644
		public const int CRYSTAL_ATTR_ONDRAGOVER = 525;

		// Token: 0x04001225 RID: 4645
		public const int CRYSTAL_ATTR_ONDROP = 526;

		// Token: 0x04001226 RID: 4646
		public const int CRYSTAL_ATTR_ONFOCUS = 527;

		// Token: 0x04001227 RID: 4647
		public const int CRYSTAL_ATTR_ONFOCUSIN = 528;

		// Token: 0x04001228 RID: 4648
		public const int CRYSTAL_ATTR_ONFOCUSOUT = 529;

		// Token: 0x04001229 RID: 4649
		public const int CRYSTAL_ATTR_ONKEYDOWN = 530;

		// Token: 0x0400122A RID: 4650
		public const int CRYSTAL_ATTR_ONKEYUP = 531;

		// Token: 0x0400122B RID: 4651
		public const int CRYSTAL_ATTR_ONKEYPRESS = 532;

		// Token: 0x0400122C RID: 4652
		public const int CRYSTAL_ATTR_ONSTOP = 533;

		// Token: 0x0400122D RID: 4653
		public const int CRYSTAL_ATTR_ONBLUR = 534;

		// Token: 0x0400122E RID: 4654
		public const int CRYSTAL_MAX_ATTR = 534;

		// Token: 0x0400122F RID: 4655
		public const int CRYSTAL_MIN_TAG = 500;

		// Token: 0x04001230 RID: 4656
		public const int CRYSTAL_TAG_REPORT_OBJECT = 500;

		// Token: 0x04001231 RID: 4657
		public const int CRYSTAL_TAG_CONTAINER_OBJECT = 501;

		// Token: 0x04001232 RID: 4658
		public const int CRYSTAL_MAX_TAG = 501;

		// Token: 0x04001233 RID: 4659
		public const int TWIPS_PER_INCH = 1440;

		// Token: 0x04001234 RID: 4660
		public const string PIXEL = "px";

		// Token: 0x04001235 RID: 4661
		public const string POINT = "pt";

		// Token: 0x04001236 RID: 4662
		public const char OPENBRACE_CHAR = '{';

		// Token: 0x04001237 RID: 4663
		public const char CLOSEBRACE_CHAR = '}';

		// Token: 0x04001238 RID: 4664
		public const string TAG_DIV = "div";

		// Token: 0x04001239 RID: 4665
		public const string ATTR_ALIGN = "align";

		// Token: 0x0400123A RID: 4666
		private const double MaxZoomFactor = 5.0;

		// Token: 0x0400123B RID: 4667
		private const double MinZoomFactor = 0.1;

		// Token: 0x0400123C RID: 4668
		private const double Min32ZoomFactor = 0.5;

		// Token: 0x0400123D RID: 4669
		public static string[] TAGS = new string[]
		{
			"REPORT_OBJECT",
			"CONTAINTER_OBJECT"
		};

		// Token: 0x0400123E RID: 4670
		public static string[] STYLES = new string[]
		{
			"z-index",
			"clip",
			"top",
			"left",
			"border-left-style",
			"border-top-style",
			"border-right-style",
			"border-bottom-style",
			"border-left-color",
			"border-top-color",
			"border-right-color",
			"border-bottom-color",
			"border-left-width",
			"border-top-width",
			"border-right-width",
			"border-bottom-width",
			"text-align",
			"cursor",
			"title",
			"layer-background-color",
			"crystal-width",
			"crystal-height",
			"text-indent"
		};

		// Token: 0x0400123F RID: 4671
		public static string[] ATTRS = new string[]
		{
			"ondbclick",
			"oncontextmenu",
			"onmousedown",
			"onmouseenter",
			"onmouseleave",
			"onmousemove",
			"onmouseout",
			"onmouseover",
			"onmouseup",
			"onselect",
			"onselectchange",
			"onselectstart",
			"objectkind",
			"color",
			"face",
			"shape",
			"usemap",
			"coords",
			"crystal-border",
			"crystal-width",
			"ondrag",
			"ondragstart",
			"ondragend",
			"ondragenter",
			"ondragleave",
			"ondragover",
			"ondrop",
			"onfocus",
			"onfocusin",
			"onfocusout",
			"onkeydown",
			"onkeyup",
			"onkeypress",
			"onstop",
			"onblur"
		};

		// Token: 0x04001240 RID: 4672
		protected HtmlTextWriter writer = null;

		// Token: 0x04001241 RID: 4673
		private double zoomFactor = 1.0;
	}
}
