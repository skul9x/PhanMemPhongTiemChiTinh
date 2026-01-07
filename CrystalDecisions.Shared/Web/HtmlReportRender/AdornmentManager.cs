using System;
using System.Collections;
using System.Drawing;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200023E RID: 574
	public class AdornmentManager : StyleManagerBase
	{
		// Token: 0x06000E0E RID: 3598 RVA: 0x00039D0C File Offset: 0x00038D0C
		public virtual ArrayList GetAdornments()
		{
			return this.m_styleArray;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x00039D24 File Offset: 0x00038D24
		public virtual string GetCSSClassName(Adornment adornment)
		{
			string cssclassName;
			try
			{
				cssclassName = this.GetCSSClassName(adornment);
			}
			catch
			{
				throw new CrystalReportsException(SharedSys.GetString("ID_InvalidAdornmentClass"));
			}
			return cssclassName;
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00039D64 File Offset: 0x00038D64
		public virtual void AddAdornment(Adornment adornment)
		{
			this.AddStyle(adornment);
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00039D70 File Offset: 0x00038D70
		public override void RenderStyleSheet(CrystalHtmlTextWriter writer)
		{
			for (int i = 0; i < this.m_styleArray.Count; i++)
			{
				Adornment adornment = (Adornment)this.m_styleArray[i];
				this.writeBeginStyleSheet(this.GetCSSClassName(adornment), writer);
				if (ReportObjectRender.HasColor(adornment.BackColor))
				{
					writer.WriteStyleAttribute(AdornmentManager.ADORNMENT_STYLES[0], ColorTranslator.ToHtml(adornment.BackColor));
					writer.WriteStyleAttribute(AdornmentManager.ADORNMENT_STYLES[1], ColorTranslator.ToHtml(adornment.BackColor));
				}
				this.writeBorderStyles(adornment, writer);
				this.writeEndStyleSheet(writer);
			}
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00039E18 File Offset: 0x00038E18
		protected virtual void writeBorderStyles(Adornment adornment, CrystalHtmlTextWriter writer)
		{
			if (ReportObjectRender.HasColor(adornment.ForeColor))
			{
				writer.WriteStyleAttribute(AdornmentManager.ADORNMENT_STYLES[2], ColorTranslator.ToHtml(adornment.ForeColor));
			}
			if (ReportObjectRender.HasSomeBorders(adornment))
			{
				writer.WriteStyleAttribute(AdornmentManager.ADORNMENT_STYLES[3], "solid");
				writer.WriteStyleAttribute(AdornmentManager.ADORNMENT_STYLES[4], "0px");
			}
			this.writeBorderStyleAttribute(adornment.LeftEdgeStyle, AdornmentManager.ADORNMENT_STYLES[5], false, writer);
			this.writeBorderWidthAttribute(adornment.LeftEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, AdornmentManager.ADORNMENT_STYLES[9], writer);
			this.writeBorderStyleAttribute(adornment.RightEdgeStyle, AdornmentManager.ADORNMENT_STYLES[6], false, writer);
			this.writeBorderWidthAttribute(adornment.RightEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, AdornmentManager.ADORNMENT_STYLES[10], writer);
			this.writeBorderStyleAttribute(adornment.TopEdgeStyle, AdornmentManager.ADORNMENT_STYLES[7], false, writer);
			this.writeBorderWidthAttribute(adornment.TopEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, AdornmentManager.ADORNMENT_STYLES[11], writer);
			this.writeBorderStyleAttribute(adornment.BottomEdgeStyle, AdornmentManager.ADORNMENT_STYLES[8], adornment.DropShadow, writer);
			this.writeBorderWidthAttribute(adornment.BottomEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, AdornmentManager.ADORNMENT_STYLES[12], writer);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00039F70 File Offset: 0x00038F70
		protected virtual void writeBorderStyleAttribute(LineStyle borderStyle, string name, bool bHasDropShadow, CrystalHtmlTextWriter writer)
		{
			switch (borderStyle)
			{
			case LineStyle.SingleLine:
				writer.WriteStyleAttribute(name, "solid");
				break;
			case LineStyle.DoubleLine:
				writer.WriteStyleAttribute(name, "double");
				break;
			case LineStyle.DashLine:
				writer.WriteStyleAttribute(name, "dashed");
				break;
			case LineStyle.DotLine:
				writer.WriteStyleAttribute(name, "dotted");
				break;
			default:
				if (bHasDropShadow)
				{
					writer.WriteStyleAttribute(name, "outset");
				}
				break;
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00039FF4 File Offset: 0x00038FF4
		protected virtual void writeBorderWidthAttribute(LineStyle borderStyle, int lineWidth, int doubleLineBreadth, string name, CrystalHtmlTextWriter writer)
		{
			int num = lineWidth;
			if (borderStyle != LineStyle.NoLine && lineWidth == 0)
			{
				num = 5;
			}
			if (borderStyle == LineStyle.NoLine)
			{
				num = 0;
			}
			else if (borderStyle == LineStyle.DoubleLine)
			{
				num += doubleLineBreadth;
			}
			writer.WriteStyleAttribute(name, CrystalHtmlTextWriter.TwipsToPixels(num).ToString());
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0003A054 File Offset: 0x00039054
		protected override string getStylePrefix()
		{
			return "ad";
		}

		// Token: 0x04001358 RID: 4952
		protected const string CSS_ADORNMENT_PREFIX = "ad";

		// Token: 0x04001359 RID: 4953
		protected const int ADORNMENT_MANAGER_MIN_STYLE = 0;

		// Token: 0x0400135A RID: 4954
		protected const int BACKGROUND_COLOR = 0;

		// Token: 0x0400135B RID: 4955
		protected const int LAYER_BACKGROUND_COLOR = 1;

		// Token: 0x0400135C RID: 4956
		protected const int BORDER_COLOR = 2;

		// Token: 0x0400135D RID: 4957
		protected const int BORDER_STYLE = 3;

		// Token: 0x0400135E RID: 4958
		protected const int BORDER_WIDTH = 4;

		// Token: 0x0400135F RID: 4959
		protected const int BORDER_LEFT_STYLE = 5;

		// Token: 0x04001360 RID: 4960
		protected const int BORDER_RIGHT_STYLE = 6;

		// Token: 0x04001361 RID: 4961
		protected const int BORDER_TOP_STYLE = 7;

		// Token: 0x04001362 RID: 4962
		protected const int BORDER_BOTTOM_STYLE = 8;

		// Token: 0x04001363 RID: 4963
		protected const int BORDER_LEFT_WIDTH = 9;

		// Token: 0x04001364 RID: 4964
		protected const int BORDER_RIGHT_WIDTH = 10;

		// Token: 0x04001365 RID: 4965
		protected const int BORDER_TOP_WIDTH = 11;

		// Token: 0x04001366 RID: 4966
		protected const int BORDER_BOTTOM_WIDTH = 12;

		// Token: 0x04001367 RID: 4967
		protected const int ADORNMENT_MANAGER_MAX_STYLE = 12;

		// Token: 0x04001368 RID: 4968
		protected static string[] ADORNMENT_STYLES = new string[]
		{
			"background-color",
			"layer-background-color",
			"border-color",
			"border-style",
			"border-width",
			"border-left-style",
			"border-right-style",
			"border-top-style",
			"border-bottom-style",
			"border-left-width",
			"border-right-width",
			"border-top-width",
			"border-bottom-width"
		};
	}
}
