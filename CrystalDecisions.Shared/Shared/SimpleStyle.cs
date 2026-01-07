using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000175 RID: 373
	[ToolboxItem(false)]
	[CLSCompliant(true)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class SimpleStyle : Style
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x000188A0 File Offset: 0x000178A0
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x000188B8 File Offset: 0x000178B8
		[NotifyParentProperty(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new virtual Unit Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x000188C4 File Offset: 0x000178C4
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x000188DC File Offset: 0x000178DC
		[NotifyParentProperty(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new virtual Unit Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000188E8 File Offset: 0x000178E8
		public virtual void AddAttributesToRender(CrystalHtmlTextWriter writer)
		{
			this.AddFontAttributesToRender(writer);
			if (base.CssClass != null && base.CssClass.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, base.CssClass);
			}
			if (!base.ForeColor.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Color, ColorTranslator.ToHtml(base.ForeColor));
			}
			if (!base.BackColor.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(base.BackColor));
			}
			if (!base.BorderColor.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(base.BorderColor));
			}
			BorderStyle borderStyle = base.BorderStyle;
			Unit borderWidth = base.BorderWidth;
			if (!borderWidth.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, borderWidth.ToString(CultureInfo.InvariantCulture));
				if (borderStyle == BorderStyle.NotSet)
				{
					if (borderWidth.Value != 0.0)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "solid");
					}
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, Enum.Format(typeof(BorderStyle), borderStyle, "G"));
				}
			}
			else if (borderStyle != BorderStyle.NotSet)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, Enum.Format(typeof(BorderStyle), borderStyle, "G"));
			}
			if (!this.Height.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, this.Height.ToString(CultureInfo.InvariantCulture));
			}
			if (!this.Width.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, this.Width.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00018AB4 File Offset: 0x00017AB4
		public virtual void AddFontAttributesToRender(CrystalHtmlTextWriter writer)
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Color, ColorTranslator.ToHtml(base.ForeColor));
			FontInfo font = base.Font;
			string[] names = font.Names;
			if (names.Length > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, SimpleStyle.FormatStringArray(names, ','));
			}
			FontUnit size = font.Size;
			if (!size.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, size.ToString(CultureInfo.InvariantCulture));
			}
			bool bold = font.Bold;
			if (bold)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			}
			bool italic = font.Italic;
			if (italic)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontStyle, "italic");
			}
			bool underline = font.Underline;
			bool overline = font.Overline;
			bool strikeout = font.Strikeout;
			string text = string.Empty;
			if (underline)
			{
				text = "underline";
			}
			if (overline)
			{
				text += " overline";
			}
			if (strikeout)
			{
				text += " line-through";
			}
			if (text.Length > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, text);
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00018BEC File Offset: 0x00017BEC
		private static string FormatStringArray(string[] array, char delimiter)
		{
			int num = array.Length;
			string text = string.Empty;
			string result;
			if (num == 1)
			{
				result = array[0];
			}
			else
			{
				if (num != 0)
				{
					StringBuilder stringBuilder = new StringBuilder(num * array[0].Length);
					for (int i = 0; i < num; i++)
					{
						string value = array[i].ToString();
						if (i > 0)
						{
							stringBuilder.Append(delimiter);
						}
						stringBuilder.Append(value);
					}
					text = stringBuilder.ToString();
				}
				result = text;
			}
			return result;
		}
	}
}
