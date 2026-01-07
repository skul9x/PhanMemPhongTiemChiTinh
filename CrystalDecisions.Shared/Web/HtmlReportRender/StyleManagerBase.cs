using System;
using System.Collections;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000213 RID: 531
	public class StyleManagerBase
	{
		// Token: 0x06000C78 RID: 3192 RVA: 0x0002E01B File Offset: 0x0002D01B
		public virtual void Reset()
		{
			this.m_styleArray.Clear();
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0002E02C File Offset: 0x0002D02C
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0002E044 File Offset: 0x0002D044
		public int PageNumber
		{
			get
			{
				return this.m_pageNumber;
			}
			set
			{
				this.m_pageNumber = value;
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0002E050 File Offset: 0x0002D050
		public virtual ArrayList GetStyleCollections()
		{
			return this.m_styleArray;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0002E068 File Offset: 0x0002D068
		internal string GetContextHashCode(object style)
		{
			return this.PageNumber.ToString() + style.GetHashCode().ToString();
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0002E09C File Offset: 0x0002D09C
		public virtual string GetCSSClassName(object style)
		{
			int nIndex = (int)this.m_styleIndexLookupTable[this.GetContextHashCode(style)];
			return this.generateClassName(nIndex);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0002E0D0 File Offset: 0x0002D0D0
		public virtual void AddStyle(object style)
		{
			if (!this.StyleIn(style))
			{
				if (!this.m_styleIndexLookupTable.ContainsKey(this.GetContextHashCode(style)))
				{
					this.m_styleArray.Add(style);
					this.m_allStyleArray.Add(style);
					this.m_styleIndexLookupTable.Add(this.GetContextHashCode(style), this.m_allStyleArray.Count - 1);
				}
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0002E144 File Offset: 0x0002D144
		protected bool StyleIn(object style)
		{
			for (int i = 0; i <= this.m_allStyleArray.Count - 1; i++)
			{
				if (this.IsSameStyle(style, this.m_allStyleArray[i]))
				{
					if (!this.m_styleIndexLookupTable.ContainsKey(this.GetContextHashCode(style)))
					{
						this.m_styleIndexLookupTable.Add(this.GetContextHashCode(style), i);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0002E1C8 File Offset: 0x0002D1C8
		protected bool IsSameStyle(object style1, object style2)
		{
			if (style1 is FontColor && style2 is FontColor)
			{
				FontColor fontColor = (FontColor)style1;
				FontColor fontColor2 = (FontColor)style2;
				if (fontColor.FontSize != fontColor2.FontSize)
				{
					return false;
				}
				if (fontColor.ForeColor != fontColor2.ForeColor)
				{
					return false;
				}
				if (fontColor.FaceName != fontColor2.FaceName)
				{
					return false;
				}
				if (fontColor.Weight != fontColor2.Weight)
				{
					return false;
				}
				if (fontColor.Italic != fontColor2.Italic)
				{
					return false;
				}
				if (fontColor.Underlined != fontColor2.Underlined)
				{
					return false;
				}
				if (fontColor.StrikeOut != fontColor2.StrikeOut)
				{
					return false;
				}
			}
			else
			{
				if (!(style1 is Adornment) || !(style2 is Adornment))
				{
					return false;
				}
				Adornment adornment = (Adornment)style1;
				Adornment adornment2 = (Adornment)style2;
				if (adornment.BackColor != adornment2.BackColor)
				{
					return false;
				}
				if (adornment.ForeColor != adornment2.ForeColor)
				{
					return false;
				}
				if (adornment.LineWidth != adornment2.LineWidth)
				{
					return false;
				}
				if (adornment.TopEdgeStyle != adornment2.TopEdgeStyle)
				{
					return false;
				}
				if (adornment.RightEdgeStyle != adornment2.RightEdgeStyle)
				{
					return false;
				}
				if (adornment.BottomEdgeStyle != adornment2.BottomEdgeStyle)
				{
					return false;
				}
				if (adornment.LeftEdgeStyle != adornment2.LeftEdgeStyle)
				{
					return false;
				}
				if (adornment.LineGap != adornment2.LineGap)
				{
					return false;
				}
				if (adornment.SingleLineBreadth != adornment2.SingleLineBreadth)
				{
					return false;
				}
				if (adornment.ThinPenWidth != adornment2.ThinPenWidth)
				{
					return false;
				}
				if (adornment.DoubleLineBreadth != adornment2.DoubleLineBreadth)
				{
					return false;
				}
				if (adornment.DoubleLineSpacing != adornment2.DoubleLineSpacing)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0002E466 File Offset: 0x0002D466
		public virtual void RenderStyleSheet(CrystalHtmlTextWriter writer)
		{
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0002E46C File Offset: 0x0002D46C
		protected virtual string generateClassName(int nIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.getStylePrefix());
			stringBuilder.Append(this.m_ClassName);
			stringBuilder.Append("-");
			stringBuilder.Append(nIndex);
			return stringBuilder.ToString();
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0002E4B8 File Offset: 0x0002D4B8
		protected virtual void writeBeginStyleSheet(string strCSSClassName, CrystalHtmlTextWriter writer)
		{
			writer.Write("\t");
			writer.Write("." + strCSSClassName);
			writer.Write(' ');
			writer.Write('{');
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0002E4EB File Offset: 0x0002D4EB
		protected virtual void writeEndStyleSheet(CrystalHtmlTextWriter writer)
		{
			writer.Write('}');
			writer.WriteLine();
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0002E500 File Offset: 0x0002D500
		protected virtual string getStylePrefix()
		{
			return string.Empty;
		}

		// Token: 0x0400127D RID: 4733
		protected const string CSS_CLASSNAME_PREFIX = ".";

		// Token: 0x0400127E RID: 4734
		protected const string CSS_CLASSNAME_SEPARATOR = "-";

		// Token: 0x0400127F RID: 4735
		protected Hashtable m_styleIndexLookupTable = new Hashtable();

		// Token: 0x04001280 RID: 4736
		protected ArrayList m_styleArray = new ArrayList();

		// Token: 0x04001281 RID: 4737
		protected ArrayList m_allStyleArray = new ArrayList();

		// Token: 0x04001282 RID: 4738
		protected string m_ClassName = Guid.NewGuid().ToString();

		// Token: 0x04001283 RID: 4739
		protected int m_pageNumber = 0;
	}
}
