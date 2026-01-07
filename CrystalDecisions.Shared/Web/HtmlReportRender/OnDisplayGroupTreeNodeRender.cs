using System;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200021E RID: 542
	internal class OnDisplayGroupTreeNodeRender : GroupTreeNodeRender
	{
		// Token: 0x06000CF3 RID: 3315 RVA: 0x00030EF2 File Offset: 0x0002FEF2
		internal OnDisplayGroupTreeNodeRender()
		{
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00030F00 File Offset: 0x0002FF00
		protected override string getHyperLinkForNode(ReportGroupTreeRender treeRenderer)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(treeRenderer.NodeExpandPrefix);
			stringBuilder.Append(base.findParentPath(base.NodePath));
			stringBuilder.Append(treeRenderer.NodeExpandSuffix);
			return stringBuilder.ToString();
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00030F4C File Offset: 0x0002FF4C
		protected override string getImageName(TotallerTreeNode node)
		{
			bool flag = false;
			if (node.NumberOfChildren > 0)
			{
				flag = true;
			}
			else
			{
				TotallerTreeNodes subGroupNodes = node.SubGroupNodes;
				if (subGroupNodes != null && subGroupNodes.Count > 0)
				{
					flag = true;
				}
			}
			string result;
			if (flag)
			{
				if (base.CustomStyle != null && !base.CustomStyle.ShowLines)
				{
					result = "minusbox.gif";
				}
				else if (base.IsFirstNode && !base.IsLastNode)
				{
					if (base.findParentPath(base.NodePath) == "")
					{
						result = "beginminus.gif";
					}
					else
					{
						result = "minus.gif";
					}
				}
				else if (!base.IsFirstNode && !base.IsLastNode)
				{
					result = "minus.gif";
				}
				else if (!base.IsFirstNode && base.IsLastNode)
				{
					result = "lastminus.gif";
				}
				else if (base.findParentPath(base.NodePath) == "")
				{
					result = "singleminus.gif";
				}
				else
				{
					result = "lastminus.gif";
				}
			}
			else
			{
				result = base.getImageName(node);
			}
			return result;
		}
	}
}
