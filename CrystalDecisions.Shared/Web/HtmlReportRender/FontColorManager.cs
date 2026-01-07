using System;
using System.Collections;
using System.Drawing;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000214 RID: 532
	public class FontColorManager : StyleManagerBase
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x0002E524 File Offset: 0x0002D524
		public virtual ArrayList GetFontColors()
		{
			return this.m_styleArray;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0002E53C File Offset: 0x0002D53C
		public virtual string GetCSSClassName(FontColor fontColor)
		{
			string cssclassName;
			try
			{
				cssclassName = this.GetCSSClassName(fontColor);
			}
			catch
			{
				throw new CrystalReportsException(SharedSys.GetString("ID_InvalidFontColorClass"));
			}
			return cssclassName;
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0002E57C File Offset: 0x0002D57C
		public virtual void AddFontColor(FontColor fontColor)
		{
			this.AddStyle(fontColor);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0002E588 File Offset: 0x0002D588
		public override void RenderStyleSheet(CrystalHtmlTextWriter writer)
		{
			for (int i = 0; i < this.m_styleArray.Count; i++)
			{
				FontColor fontColor = (FontColor)this.m_styleArray[i];
				this.writeBeginStyleSheet(this.GetCSSClassName(fontColor), writer);
				writer.writeFontSizeStyle(FontColorManager.FONT_COLOR_STYLES[0], fontColor.FontSize);
				if (ReportObjectRender.HasColor(fontColor.ForeColor))
				{
					writer.WriteStyleAttribute(FontColorManager.FONT_COLOR_STYLES[1], ColorTranslator.ToHtml(fontColor.ForeColor));
				}
				writer.WriteStyleAttribute(FontColorManager.FONT_COLOR_STYLES[2], fontColor.FaceName);
				if (fontColor.Weight > 500)
				{
					writer.WriteStyleAttribute(FontColorManager.FONT_COLOR_STYLES[3], "bold");
				}
				else
				{
					writer.WriteStyleAttribute(FontColorManager.FONT_COLOR_STYLES[3], "normal");
				}
				if (fontColor.Italic)
				{
					writer.WriteStyleAttribute(FontColorManager.FONT_COLOR_STYLES[4], "italic");
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (fontColor.Underlined)
				{
					stringBuilder.Append(FontColorManager.TEXT_DECORATION_VALUES[0]);
				}
				if (fontColor.StrikeOut)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append(FontColorManager.TEXT_DECORATION_VALUES[1]);
				}
				if (stringBuilder.Length > 0)
				{
					writer.WriteStyleAttribute(FontColorManager.FONT_COLOR_STYLES[5], stringBuilder.ToString());
				}
				this.writeEndStyleSheet(writer);
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0002E718 File Offset: 0x0002D718
		protected override string getStylePrefix()
		{
			return "fc";
		}

		// Token: 0x04001284 RID: 4740
		protected const string CSS_FONTCOLOR_PREFIX = "fc";

		// Token: 0x04001285 RID: 4741
		protected const int FONT_MANAGER_MIN_STYLE = 0;

		// Token: 0x04001286 RID: 4742
		protected const int FONT_SIZE_STYLE = 0;

		// Token: 0x04001287 RID: 4743
		protected const int FONT_COLOR_STYLE = 1;

		// Token: 0x04001288 RID: 4744
		protected const int FONT_FAMILY_STYLE = 2;

		// Token: 0x04001289 RID: 4745
		protected const int FONT_WEIGHT_STYLE = 3;

		// Token: 0x0400128A RID: 4746
		protected const int FONT_STYLE = 4;

		// Token: 0x0400128B RID: 4747
		protected const int TEXT_DECORATION_STYLE = 5;

		// Token: 0x0400128C RID: 4748
		protected const int FONT_MANAGER_MAX_STYLE = 5;

		// Token: 0x0400128D RID: 4749
		protected const int TEXT_DECORATION_UNDERLINE = 0;

		// Token: 0x0400128E RID: 4750
		protected const int TEXT_DECORATION_LINE_THROUGH = 1;

		// Token: 0x0400128F RID: 4751
		protected const int TEXT_DECORATION_OVERLINE = 2;

		// Token: 0x04001290 RID: 4752
		protected const int TEXT_DECORATION_BLINK = 3;

		// Token: 0x04001291 RID: 4753
		protected static string[] FONT_COLOR_STYLES = new string[]
		{
			"font-size",
			"color",
			"font-family",
			"font-weight",
			"font-style",
			"text-decoration"
		};

		// Token: 0x04001292 RID: 4754
		protected static string[] TEXT_DECORATION_VALUES = new string[]
		{
			"underline",
			"line-through",
			"overline",
			"blink"
		};
	}
}
