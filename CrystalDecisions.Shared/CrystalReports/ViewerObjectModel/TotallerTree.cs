using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C8 RID: 456
	public class TotallerTree
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x00020EA4 File Offset: 0x0001FEA4
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x00020EBC File Offset: 0x0001FEBC
		public TotallerTreeNode TreeRoot
		{
			get
			{
				return this.m_TreeRoot;
			}
			set
			{
				this.m_TreeRoot = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x00020EC8 File Offset: 0x0001FEC8
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x00020EE0 File Offset: 0x0001FEE0
		public bool IsHierarchicalTree
		{
			get
			{
				return this.m_IsHierarchicalTree;
			}
			set
			{
				this.m_IsHierarchicalTree = value;
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00020EEC File Offset: 0x0001FEEC
		private TotallerTree createSubtree(TotallerTreeNode node)
		{
			TotallerTree totallerTree = new TotallerTree();
			TotallerTreeNode totallerTreeNode = new TotallerTreeNode();
			totallerTreeNode.GroupName = "Crystal Report SubGroup Root";
			totallerTreeNode.GroupPath = null;
			totallerTreeNode.GroupLevel = 0;
			totallerTreeNode.Visible = true;
			totallerTreeNode.NumberOfChildren = 0;
			totallerTreeNode.NewQueryNeededForChildren = false;
			totallerTreeNode.IsHierarchicalGroup = false;
			totallerTreeNode.addSubgroup(node);
			totallerTree.TreeRoot = totallerTreeNode;
			totallerTree.IsHierarchicalTree = this.IsHierarchicalTree;
			return totallerTree;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00020F64 File Offset: 0x0001FF64
		public TotallerTree findSubtree(TotallerNodeID nodeID)
		{
			int[] groupPath = nodeID.GroupPath;
			TotallerTreeNode totallerTreeNode = null;
			return this.findSubtree(groupPath, out totallerTreeNode);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00020F88 File Offset: 0x0001FF88
		public TotallerTree findSubtree(int[] logicalGroupPath)
		{
			TotallerTreeNode totallerTreeNode = null;
			return this.findSubtree(logicalGroupPath, out totallerTreeNode);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00020FA8 File Offset: 0x0001FFA8
		public TotallerTree findSubtree(int[] logicalGroupPath, out TotallerTreeNode parent)
		{
			TotallerTreeNode totallerTreeNode = null;
			parent = null;
			int num = logicalGroupPath.Length;
			if (num > 0)
			{
				totallerTreeNode = this.findNodeInPhysicalTree(this.TreeRoot, logicalGroupPath, out parent);
			}
			TotallerTree result;
			if (totallerTreeNode == null)
			{
				parent = null;
				result = null;
			}
			else
			{
				TotallerTree totallerTree = this.createSubtree(totallerTreeNode);
				result = totallerTree;
			}
			return result;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00021000 File Offset: 0x00020000
		private TotallerTreeNode findNodeInPhysicalTree(TotallerTreeNode startNode, int[] logicalGroupPath, out TotallerTreeNode parent)
		{
			TotallerTreeNode result;
			if (startNode == null || logicalGroupPath == null)
			{
				parent = null;
				result = null;
			}
			else
			{
				TotallerTreeNodes subGroupNodes = startNode.SubGroupNodes;
				if (subGroupNodes != null)
				{
					for (int i = 0; i < subGroupNodes.Count; i++)
					{
						TotallerTreeNode totallerTreeNode = subGroupNodes[i];
						if (totallerTreeNode.isEqual(logicalGroupPath))
						{
							parent = startNode;
							return totallerTreeNode;
						}
						TotallerTreeNode totallerTreeNode2 = null;
						totallerTreeNode = this.findNodeInPhysicalTree(totallerTreeNode, logicalGroupPath, out totallerTreeNode2);
						if (totallerTreeNode != null)
						{
							parent = totallerTreeNode2;
							return totallerTreeNode;
						}
					}
				}
				parent = null;
				result = null;
			}
			return result;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000210A8 File Offset: 0x000200A8
		public TotallerTree findSubtree(string stringGroupPath)
		{
			TotallerTreeNode totallerTreeNode = this.findNode(stringGroupPath);
			TotallerTree result;
			if (totallerTreeNode == null)
			{
				result = null;
			}
			else
			{
				TotallerTree totallerTree = this.createSubtree(totallerTreeNode);
				result = totallerTree;
			}
			return result;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000210DC File Offset: 0x000200DC
		private TotallerTreeNode findNode(string stringGroupPath)
		{
			TotallerTreeNode result;
			if (stringGroupPath == null)
			{
				result = null;
			}
			else
			{
				char[] separator = new char[]
				{
					'\\'
				};
				string[] array = stringGroupPath.Split(separator);
				int num = array.Length;
				TotallerTreeNode totallerTreeNode = this.TreeRoot;
				for (int i = 0; i < num; i++)
				{
					TotallerTreeNodes subGroupNodes = totallerTreeNode.SubGroupNodes;
					if (subGroupNodes != null)
					{
						int j;
						for (j = 0; j < subGroupNodes.Count; j++)
						{
							if (subGroupNodes[j].isEqual(array[i]))
							{
								totallerTreeNode = subGroupNodes[j];
								break;
							}
						}
						if (j == subGroupNodes.Count)
						{
							return null;
						}
					}
				}
				result = totallerTreeNode;
			}
			return result;
		}

		// Token: 0x040010AD RID: 4269
		private TotallerTreeNode m_TreeRoot = null;

		// Token: 0x040010AE RID: 4270
		private bool m_IsHierarchicalTree = false;
	}
}
