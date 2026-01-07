using System;
using System.Collections;
using System.Text;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200021D RID: 541
	public class GroupTreeNodeRender
	{
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x000304E0 File Offset: 0x0002F4E0
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x000304F8 File Offset: 0x0002F4F8
		public GroupTreeStyle CustomStyle
		{
			get
			{
				return this.m_customStyle;
			}
			set
			{
				this.m_customStyle = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x00030504 File Offset: 0x0002F504
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x0003051C File Offset: 0x0002F51C
		internal string NodePath
		{
			get
			{
				return this.m_nodePath;
			}
			set
			{
				this.m_nodePath = value;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x00030528 File Offset: 0x0002F528
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x00030540 File Offset: 0x0002F540
		internal bool IsFirstNode
		{
			get
			{
				return this.m_isFirstNode;
			}
			set
			{
				this.m_isFirstNode = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0003054C File Offset: 0x0002F54C
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x00030564 File Offset: 0x0002F564
		internal bool IsLastNode
		{
			get
			{
				return this.m_isLastNode;
			}
			set
			{
				this.m_isLastNode = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00030570 File Offset: 0x0002F570
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00030588 File Offset: 0x0002F588
		internal bool ParentIsLastNode
		{
			get
			{
				return this.m_parentIsLastNode;
			}
			set
			{
				this.m_parentIsLastNode = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00030594 File Offset: 0x0002F594
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x000305AC File Offset: 0x0002F5AC
		internal ArrayList IndentPatternTable
		{
			get
			{
				return this.m_indentPatternTable;
			}
			set
			{
				this.m_indentPatternTable = value;
			}
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x000305B8 File Offset: 0x0002F5B8
		public void Render(TotallerTreeNode parent, TotallerTreeNode node, ReportGroupTreeRender treeRenderer, CrystalHtmlTextWriter writer)
		{
			treeRenderer.OnBeforeRenderObject(new BeforeRenderObjectEvent
			{
				Object = node
			});
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			this.writeAlignmentTAG(parent, node, treeRenderer, writer);
			this.writeCellTAG(node, treeRenderer, writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			treeRenderer.OnAfterRenderObject(new AfterRenderObjectEvent
			{
				Object = node
			});
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00030658 File Offset: 0x0002F658
		private void writeAlignmentTAG(TotallerTreeNode parent, TotallerTreeNode node, ReportGroupTreeRender treeRenderer, CrystalHtmlTextWriter writer)
		{
			if (parent == null)
			{
			}
			if (node == null)
			{
			}
			int count = this.m_indentPatternTable.Count;
			string[] array = treeRenderer.stringPathToStringArray(this.m_nodePath);
			int num = array.Length;
			if (this.m_parentIsLastNode)
			{
				if (count < num)
				{
					this.m_indentPatternTable.Add("0");
				}
				else
				{
					this.m_indentPatternTable.RemoveAt(num - 1);
					this.m_indentPatternTable.Insert(num - 1, "0");
				}
			}
			else if (count < num)
			{
				this.m_indentPatternTable.Add("1");
			}
			else
			{
				this.m_indentPatternTable.RemoveAt(num - 1);
				this.m_indentPatternTable.Insert(num - 1, "1");
			}
			for (int i = 1; i < num; i++)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<td width=17 height=20>");
				if (this.CustomStyle != null && !this.CustomStyle.ShowLines)
				{
					stringBuilder.Append(this.getImageTAG("blank.gif", string.Empty, treeRenderer));
				}
				else if ((string)this.m_indentPatternTable[i] == "0")
				{
					stringBuilder.Append(this.getImageTAG("blank.gif", string.Empty, treeRenderer));
				}
				else
				{
					stringBuilder.Append(this.getImageTAG("blankdots.gif", string.Empty, treeRenderer));
				}
				stringBuilder.Append("</td>");
				writer.Write(stringBuilder.ToString());
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0003081C File Offset: 0x0002F81C
		private string getImageTAG(string imageName, string tooltip, ReportGroupTreeRender treeRenderer)
		{
			string imagePrefix = treeRenderer.ImagePrefix;
			StringBuilder stringBuilder = new StringBuilder();
			if (imageName == "magnify.gif")
			{
				string str = string.Format(SharedSys.GetString("IDS_MagnifierTip"), new object[0]);
				stringBuilder.Append("<img border=0 title=\"" + str + "\" src='");
			}
			else
			{
				stringBuilder.Append("<img border=0 src='");
			}
			if (this.CustomStyle != null && this.CustomStyle.ImageUrlTable != null && this.CustomStyle.ImageUrlTable.Count > 0 && imagePrefix.Length == 0)
			{
				stringBuilder.Append((string)this.CustomStyle.ImageUrlTable[imageName]);
			}
			else
			{
				stringBuilder.Append(treeRenderer.ImagePrefix);
				stringBuilder.Append(imageName);
			}
			stringBuilder.Append("'");
			if (tooltip != null && tooltip.Length > 0)
			{
				stringBuilder.Append(" alt=\"");
				stringBuilder.Append(HttpUtility.HtmlEncode(tooltip));
				stringBuilder.Append("\"");
			}
			stringBuilder.Append(">");
			return stringBuilder.ToString();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00030960 File Offset: 0x0002F960
		private string getImageToolTip(ReportGroupTreeRender treeRenderer, string imageName, string nodeName)
		{
			string result = string.Empty;
			if (treeRenderer.EnableToolTips)
			{
				if (imageName.IndexOf("plus") != -1)
				{
					result = string.Format(SharedSys.GetString("IDS_ExpandTreeNode"), new object[]
					{
						nodeName
					});
				}
				else if (imageName.IndexOf("minus") != -1)
				{
					result = string.Format(SharedSys.GetString("IDS_CollapseTreeNode"), new object[]
					{
						nodeName
					});
				}
			}
			return result;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x000309EC File Offset: 0x0002F9EC
		private void writeCellTAG(TotallerTreeNode node, ReportGroupTreeRender treeRenderer, CrystalHtmlTextWriter writer)
		{
			string imageName = this.getImageName(node);
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "17");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "20");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (node.NumberOfChildren > 0 || (node.SubGroupNodes != null && node.SubGroupNodes.Count > 0))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, this.getHyperLinkForNode(treeRenderer));
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				string imageToolTip = this.getImageToolTip(treeRenderer, imageName, node.GroupName);
				writer.Write(this.getImageTAG(imageName, imageToolTip, treeRenderer));
				writer.RenderEndTag();
			}
			else
			{
				writer.Write(this.getImageTAG(imageName, string.Empty, treeRenderer));
			}
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.writeNameTAG(node, treeRenderer, writer);
			writer.RenderEndTag();
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00030ADC File Offset: 0x0002FADC
		protected virtual string getImageName(TotallerTreeNode node)
		{
			string result;
			if (this.CustomStyle != null && !this.CustomStyle.ShowLines)
			{
				result = "blank.gif";
			}
			else
			{
				string text;
				if (this.IsFirstNode && !this.IsLastNode)
				{
					if (this.findParentPath(this.NodePath) == "")
					{
						text = "begindots.gif";
					}
					else
					{
						text = "dots.gif";
					}
				}
				else if (!this.IsFirstNode && !this.IsLastNode)
				{
					text = "dots.gif";
				}
				else if (!this.IsFirstNode && this.IsLastNode)
				{
					text = "lastdots.gif";
				}
				else if (this.findParentPath(this.NodePath) == "")
				{
					text = "blank.gif";
				}
				else
				{
					text = "lastdots.gif";
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00030BC4 File Offset: 0x0002FBC4
		protected virtual string getHyperLinkForNode(ReportGroupTreeRender treeRenderer)
		{
			return "";
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00030BDC File Offset: 0x0002FBDC
		private void writeNameTAG(TotallerTreeNode node, ReportGroupTreeRender treeRenderer, CrystalHtmlTextWriter writer)
		{
			string hyperLinkForDrilldown = this.getHyperLinkForDrilldown(node, treeRenderer);
			if (hyperLinkForDrilldown.Length == 0)
			{
				writer.Write(node.GroupName);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, GroupTreeNodeRender.CR_GROUPTREE_LEVEL + node.GroupLevel.ToString());
				this.CustomStyle.AddFontAttributesToRender(writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, hyperLinkForDrilldown);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, GroupTreeNodeRender.CR_GROUPTREE_LEVEL + node.GroupLevel.ToString());
				if (!this.hasHyperlinkToRender(node, treeRenderer))
				{
					this.CustomStyle.AddFontAttributesToRender(writer);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				if (!node.Visible)
				{
					writer.Write(this.getImageTAG("magnify.gif", string.Empty, treeRenderer));
				}
				writer.Write(HttpUtility.HtmlEncode(node.GroupName));
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00030CDC File Offset: 0x0002FCDC
		private string getHyperLinkForDrilldown(TotallerTreeNode node, ReportGroupTreeRender treeRenderer)
		{
			string result = "";
			if (node.Visible)
			{
				if (treeRenderer.EnableNavigation)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["grp"] = this.groupPathToString(node);
					hashtable["drillname"] = node.GroupName;
					string str = SharedUtils.UrlEncodeDictionary(hashtable);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(treeRenderer.NavigationURLPrefix);
					stringBuilder.Append(SharedUtils.ScriptStringEncode(HttpUtility.UrlEncode(str)));
					stringBuilder.Append(treeRenderer.NavigationURLSuffix);
					result = stringBuilder.ToString();
				}
			}
			else if (treeRenderer.EnableDrilldown)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["brch"] = this.groupPathToString(node);
				hashtable["drillname"] = node.GroupName;
				string str = SharedUtils.UrlEncodeDictionary(hashtable);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(treeRenderer.DrilldownPrefix);
				stringBuilder.Append(SharedUtils.ScriptStringEncode(HttpUtility.UrlEncode(str)));
				stringBuilder.Append(treeRenderer.DrilldownSuffix);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00030E08 File Offset: 0x0002FE08
		private bool hasHyperlinkToRender(TotallerTreeNode node, ReportGroupTreeRender treeRenderer)
		{
			return (node.Visible && treeRenderer.EnableNavigation) || (!node.Visible && treeRenderer.EnableDrilldown);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00030E40 File Offset: 0x0002FE40
		private string groupPathToString(TotallerTreeNode node)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < node.GroupPath.Length; i++)
			{
				if (i == 0)
				{
					stringBuilder.Append(node.GroupPath[0]);
				}
				else
				{
					stringBuilder.Append("-");
					stringBuilder.Append(node.GroupPath[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00030EB0 File Offset: 0x0002FEB0
		protected string findParentPath(string nodePath)
		{
			int num = nodePath.LastIndexOf('-');
			string result = "";
			if (num > 0)
			{
				result = nodePath.Substring(0, num);
			}
			return result;
		}

		// Token: 0x040012AC RID: 4780
		private string m_nodePath = null;

		// Token: 0x040012AD RID: 4781
		private bool m_isFirstNode = false;

		// Token: 0x040012AE RID: 4782
		private bool m_isLastNode = false;

		// Token: 0x040012AF RID: 4783
		private bool m_parentIsLastNode = false;

		// Token: 0x040012B0 RID: 4784
		private ArrayList m_indentPatternTable = new ArrayList();

		// Token: 0x040012B1 RID: 4785
		private static string CR_GROUPTREE_LEVEL = "crgrplvl";

		// Token: 0x040012B2 RID: 4786
		private GroupTreeStyle m_customStyle = null;
	}
}
