using System;
using System.Text;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200021F RID: 543
	internal class NotOnDisplayGroupTreeNodeRender : GroupTreeNodeRender
	{
		// Token: 0x06000CF6 RID: 3318 RVA: 0x00031094 File Offset: 0x00030094
		internal NotOnDisplayGroupTreeNodeRender()
		{
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000310A0 File Offset: 0x000300A0
		protected override string getHyperLinkForNode(ReportGroupTreeRender treeRenderer)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(treeRenderer.NodeExpandPrefix);
			stringBuilder.Append(base.NodePath);
			stringBuilder.Append(treeRenderer.NodeExpandSuffix);
			return stringBuilder.ToString();
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000310E8 File Offset: 0x000300E8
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
					result = "plusbox.gif";
				}
				else if (base.IsFirstNode && !base.IsLastNode)
				{
					if (base.findParentPath(base.NodePath) == "")
					{
						result = "beginplus.gif";
					}
					else
					{
						result = "plus.gif";
					}
				}
				else if (!base.IsFirstNode && !base.IsLastNode)
				{
					result = "plus.gif";
				}
				else if (!base.IsFirstNode && base.IsLastNode)
				{
					result = "lastplus.gif";
				}
				else if (base.findParentPath(base.NodePath) == "")
				{
					result = "singleplus.gif";
				}
				else
				{
					result = "lastplus.gif";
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
