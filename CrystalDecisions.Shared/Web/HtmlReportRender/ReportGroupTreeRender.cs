using System;
using System.Collections;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200021C RID: 540
	public class ReportGroupTreeRender : ReportRenderBase
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00030120 File Offset: 0x0002F120
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x00030138 File Offset: 0x0002F138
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

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00030144 File Offset: 0x0002F144
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x0003015C File Offset: 0x0002F15C
		public string ReportName
		{
			get
			{
				return this.m_strReportName;
			}
			set
			{
				this.m_strReportName = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00030168 File Offset: 0x0002F168
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x00030180 File Offset: 0x0002F180
		public string NodeExpandPrefix
		{
			get
			{
				return this.m_strNodeExpandPrefix;
			}
			set
			{
				this.m_strNodeExpandPrefix = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0003018C File Offset: 0x0002F18C
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x000301A4 File Offset: 0x0002F1A4
		public string NodeExpandSuffix
		{
			get
			{
				return this.m_strNodeExpandSuffix;
			}
			set
			{
				this.m_strNodeExpandSuffix = value;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x000301B0 File Offset: 0x0002F1B0
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x000301C8 File Offset: 0x0002F1C8
		public string NavigationURLPrefix
		{
			get
			{
				return this.m_strNavigationURLPrefix;
			}
			set
			{
				this.m_strNavigationURLPrefix = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x000301D4 File Offset: 0x0002F1D4
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x000301EC File Offset: 0x0002F1EC
		public string NavigationURLSuffix
		{
			get
			{
				return this.m_strNavigationURLSuffix;
			}
			set
			{
				this.m_strNavigationURLSuffix = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x000301F8 File Offset: 0x0002F1F8
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x00030210 File Offset: 0x0002F210
		public bool EnableNavigation
		{
			get
			{
				return this.m_bEnableNavigation;
			}
			set
			{
				this.m_bEnableNavigation = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0003021C File Offset: 0x0002F21C
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x00030234 File Offset: 0x0002F234
		public string GroupPathToDisplay
		{
			get
			{
				return this.m_strGroupPathToDisplay;
			}
			set
			{
				this.m_strGroupPathToDisplay = value;
			}
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00030240 File Offset: 0x0002F240
		protected override string AddOnScript(object reportContent)
		{
			return null;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00030258 File Offset: 0x0002F258
		protected override string AddOnStyle(object reportContent)
		{
			return "<style>\r\ndiv.crgrptr a {text-decoration:none;}\r\ndiv.crgrptr a img {border-style:none; border-width:0;}\r\ndiv.crgrptr td img {vertical-align: bottom;}\r\n</style>\r\n";
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00030274 File Offset: 0x0002F274
		protected internal override void RenderContent(object reportContent, CrystalHtmlTextWriter writer)
		{
			if (!(reportContent is TotallerTree))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			TotallerTree totallerTree = (TotallerTree)reportContent;
			TotallerTreeNode treeRoot = totallerTree.TreeRoot;
			if (this.GroupPathToDisplay == null)
			{
				this.GroupPathToDisplay = "";
			}
			string[] displayPath = this.stringPathToStringArray(this.GroupPathToDisplay);
			int currPathIndex = 0;
			ArrayList arrayList = new ArrayList();
			arrayList.Add("0");
			string nodePath = "";
			this.RenderNode(treeRoot, nodePath, true, writer, displayPath, currPathIndex, arrayList);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00030308 File Offset: 0x0002F308
		private void RenderNode(TotallerTreeNode node, string nodePath, bool isLastNode, CrystalHtmlTextWriter writer, string[] displayPath, int currPathIndex, ArrayList indentPatternTable)
		{
			int num = -1;
			if (node != null)
			{
				TotallerTreeNodes subGroupNodes = node.SubGroupNodes;
				if (subGroupNodes != null)
				{
					if (currPathIndex < displayPath.Length && !(displayPath[currPathIndex] == ""))
					{
						num = int.Parse(displayPath[currPathIndex]);
					}
					for (int i = 0; i < subGroupNodes.Count; i++)
					{
						string nodePath2;
						if (nodePath == "")
						{
							nodePath2 = nodePath + i;
						}
						else
						{
							nodePath2 = nodePath + "-" + i;
						}
						bool flag = i == num;
						GroupTreeNodeRender groupTreeNodeRender;
						if (flag)
						{
							groupTreeNodeRender = new OnDisplayGroupTreeNodeRender();
						}
						else
						{
							groupTreeNodeRender = new NotOnDisplayGroupTreeNodeRender();
						}
						groupTreeNodeRender.IsFirstNode = (i == 0);
						groupTreeNodeRender.IsLastNode = (i == subGroupNodes.Count - 1);
						groupTreeNodeRender.NodePath = nodePath2;
						groupTreeNodeRender.ParentIsLastNode = isLastNode;
						groupTreeNodeRender.IndentPatternTable = indentPatternTable;
						groupTreeNodeRender.CustomStyle = this.CustomStyle;
						groupTreeNodeRender.Render(node, subGroupNodes[i], this, writer);
						int currPathIndex2 = currPathIndex + 1;
						if (flag)
						{
							this.RenderNode(subGroupNodes[num], nodePath2, i == subGroupNodes.Count - 1, writer, displayPath, currPathIndex2, groupTreeNodeRender.IndentPatternTable);
						}
					}
				}
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00030480 File Offset: 0x0002F480
		internal string[] stringPathToStringArray(string stringPath)
		{
			char[] separator = new char[]
			{
				'-'
			};
			return stringPath.Split(separator);
		}

		// Token: 0x040012A3 RID: 4771
		private const string GShowName = "GShow";

		// Token: 0x040012A4 RID: 4772
		private string m_strGroupPathToDisplay = null;

		// Token: 0x040012A5 RID: 4773
		private string m_strReportName = null;

		// Token: 0x040012A6 RID: 4774
		private string m_strNodeExpandPrefix = null;

		// Token: 0x040012A7 RID: 4775
		private string m_strNodeExpandSuffix = null;

		// Token: 0x040012A8 RID: 4776
		private string m_strNavigationURLPrefix = null;

		// Token: 0x040012A9 RID: 4777
		private string m_strNavigationURLSuffix = null;

		// Token: 0x040012AA RID: 4778
		private bool m_bEnableNavigation = true;

		// Token: 0x040012AB RID: 4779
		private GroupTreeStyle m_customStyle = null;
	}
}
