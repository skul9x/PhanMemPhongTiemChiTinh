using System;
using System.Text;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000222 RID: 546
	internal class NumericFieldObjectRender : FieldObjectRender
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x00031584 File Offset: 0x00030584
		protected override Alignment GetDefaultHAlignment()
		{
			return Alignment.RightAlign;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00031598 File Offset: 0x00030598
		protected override string GetNthTextLine(FieldObjectInstance fieldObject, int nLineN)
		{
			if (!(fieldObject is NumericFieldObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			NumericFieldObjectInstance numericFieldObjectInstance = (NumericFieldObjectInstance)fieldObject;
			StringBuilder stringBuilder = new StringBuilder();
			if (nLineN == 0)
			{
				string fixedStringWithReserve = this.GetFixedStringWithReserve(numericFieldObjectInstance.Prefix, numericFieldObjectInstance.PrefixReserve);
				stringBuilder.Append(fixedStringWithReserve);
			}
			stringBuilder.Append(numericFieldObjectInstance.TextLines[nLineN]);
			if (nLineN == 0)
			{
				string fixedStringWithReserve2 = this.GetFixedStringWithReserve(numericFieldObjectInstance.Suffix, numericFieldObjectInstance.SuffixReserve);
				stringBuilder.Append(fixedStringWithReserve2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003164C File Offset: 0x0003064C
		protected override void RenderNthTextLine(FieldObjectInstance fieldObject, int nLineN, ReportContentRender topRenderer, CrystalHtmlTextWriter writer)
		{
			if (!(fieldObject is NumericFieldObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			NumericFieldObjectInstance numericFieldObjectInstance = (NumericFieldObjectInstance)fieldObject;
			if (nLineN != 0 || ((numericFieldObjectInstance.FixedLeft == null || numericFieldObjectInstance.FixedLeft.Length <= 0) && (numericFieldObjectInstance.FixedRight == null || numericFieldObjectInstance.FixedRight.Length <= 0)))
			{
				base.RenderNthTextLine(fieldObject, nLineN, topRenderer, writer);
			}
			else
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				string link = this.GetLink(fieldObject, topRenderer);
				bool bHasStyleSheet = ReportObjectRender.IsValid(fieldObject.ObjectFormat.StyleSheetName);
				this.addFontClassAttribute(fieldObject.FontColor, fieldObject.ObjectFormat.StyleSheetName, topRenderer.FontColorManager, writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				bool flag;
				if (numericFieldObjectInstance.FixedLeft != null && numericFieldObjectInstance.FixedLeft.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "left");
					writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					if (link != null && link.Length > 0)
					{
						this.WriteALink(fieldObject, topRenderer, writer, link);
					}
					flag = this.writeOverrideFontAttributes(fieldObject.FontColor, bHasStyleSheet, writer);
					if (flag)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Font);
					}
					string text = this.GetFixedStringWithReserve(numericFieldObjectInstance.FixedLeft, numericFieldObjectInstance.FixedLeftReserve);
					text = HttpUtility.HtmlEncode(text);
					text = text.Replace(" ", "&nbsp;");
					writer.Write(text);
					if (flag)
					{
						writer.RenderEndTag();
					}
					if (link != null && link.Length > 0)
					{
						writer.RenderEndTag();
					}
					writer.RenderEndTag();
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
				this.addHAlignmentAttribute(fieldObject.ObjectFormat, bHasStyleSheet, writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (link != null && link.Length > 0)
				{
					this.WriteALink(fieldObject, topRenderer, writer, link);
				}
				flag = this.writeOverrideFontAttributes(fieldObject.FontColor, bHasStyleSheet, writer);
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Font);
				}
				string text2 = this.GetNthTextLine(fieldObject, nLineN);
				text2 = HttpUtility.HtmlEncode(text2);
				text2 = text2.Replace(" ", "&nbsp;");
				writer.Write(text2);
				if (flag)
				{
					writer.RenderEndTag();
				}
				if (link != null && link.Length > 0)
				{
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
				if (numericFieldObjectInstance.FixedRight != null && numericFieldObjectInstance.FixedRight.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "right");
					writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					if (link != null && link.Length > 0)
					{
						this.WriteALink(fieldObject, topRenderer, writer, link);
					}
					flag = this.writeOverrideFontAttributes(fieldObject.FontColor, bHasStyleSheet, writer);
					if (flag)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Font);
					}
					string text3 = this.GetFixedStringWithReserve(numericFieldObjectInstance.FixedRight, numericFieldObjectInstance.FixedRightReserve);
					text3 = HttpUtility.HtmlEncode(text3);
					text3 = text3.Replace(" ", "&nbsp;");
					writer.Write(text3);
					if (flag)
					{
						writer.RenderEndTag();
					}
					if (link != null && link.Length > 0)
					{
						writer.RenderEndTag();
					}
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00031A78 File Offset: 0x00030A78
		private void WriteALink(FieldObjectInstance fieldObject, ReportContentRender topRenderer, CrystalHtmlTextWriter writer, string strDrilldownUrl)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Href, strDrilldownUrl);
			this.addFontClassAttribute(fieldObject.FontColor, fieldObject.ObjectFormat.StyleSheetName, topRenderer.FontColorManager, writer);
			string linkTarget = this.GetLinkTarget(fieldObject, topRenderer);
			if (linkTarget != null && linkTarget.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Target, linkTarget);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.A);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00031AE4 File Offset: 0x00030AE4
		private string GetFixedStringWithReserve(string affix, string affixReserve)
		{
			if (affix == null)
			{
				affix = "";
			}
			string result;
			if (affixReserve != null && affixReserve.Length > 0 && affixReserve.Length > affix.Length)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = affixReserve.IndexOf(affix);
				for (int i = 0; i < num; i++)
				{
					stringBuilder.Append(" ");
				}
				stringBuilder.Append(affix);
				int num2 = affixReserve.Length - (num + affix.Length);
				for (int i = 0; i < num2; i++)
				{
					stringBuilder.Append(" ");
				}
				result = stringBuilder.ToString();
			}
			else
			{
				result = affix;
			}
			return result;
		}
	}
}
