using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000029 RID: 41
	[ToolboxItem(false)]
	public class TotallerTreeView : TreeView
	{
		// Token: 0x06000293 RID: 659 RVA: 0x00010AAD File Offset: 0x0000FAAD
		public TotallerTreeView()
		{
			this.InitTotallerTreeView();
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00010AD4 File Offset: 0x0000FAD4
		protected override void Dispose(bool disposeManaged)
		{
			if (disposeManaged)
			{
				if (this.m_fontTreeView != null)
				{
					this.m_fontTreeView.Dispose();
					this.m_fontTreeView = null;
				}
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00010B10 File Offset: 0x0000FB10
		private void InitTotallerTreeView()
		{
			base.BorderStyle = BorderStyle.FixedSingle;
			if (this.m_fontTreeView == null)
			{
				this.m_fontTreeView = SharedUtils.GetSystemStatusFont(SharedUtils.NonClientMetricsFontType.MessageFont);
			}
			this.Font = this.m_fontTreeView;
			this.loadImageList();
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00010B58 File Offset: 0x0000FB58
		public void Update(TotallerTree tree)
		{
			this.noEvent = true;
			base.BeginUpdate();
			base.CollapseAll();
			this.RemoveAll();
			this.rootNode = null;
			TotallerTreeNode totallerTreeNode = null;
			if (tree != null)
			{
				totallerTreeNode = tree.TreeRoot;
			}
			if (totallerTreeNode != null)
			{
				this.AddNodes(totallerTreeNode);
			}
			this.noEvent = false;
			base.EndUpdate();
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00010BB8 File Offset: 0x0000FBB8
		private void loadImageList()
		{
			Bitmap value = new Bitmap(base.GetType(), "DrillImage.bmp");
			Bitmap value2 = new Bitmap(base.GetType(), "NoDrillImage.bmp");
			base.ImageList = new ImageList
			{
				Images = 
				{
					{
						value,
						Color.FromArgb(255, 0, 255)
					},
					{
						value2,
						Color.FromArgb(255, 0, 255)
					}
				}
			};
			base.ImageIndex = 1;
			base.SelectedImageIndex = 1;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00010C40 File Offset: 0x0000FC40
		private void setNodeImage(ref GroupNodeControl cNode)
		{
			if (cNode.GroupNode.IsDrillDownNode)
			{
				cNode.ImageIndex = 0;
				cNode.SelectedImageIndex = 0;
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00010C78 File Offset: 0x0000FC78
		private void AddNodes(TotallerTreeNode node)
		{
			if (node != null)
			{
				int numberOfLoadedSubgroups = node.getNumberOfLoadedSubgroups();
				for (int i = 0; i < numberOfLoadedSubgroups; i++)
				{
					GroupNodeControl groupNodeControl = new GroupNodeControl(node.getNthSubgroup(i));
					this.setNodeImage(ref groupNodeControl);
					if (i == 0)
					{
						this.rootNode = groupNodeControl;
					}
					base.Nodes.Add(groupNodeControl);
					this.AddNodes(groupNodeControl);
				}
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00010CEC File Offset: 0x0000FCEC
		private void AddNodes(GroupNodeControl cNode)
		{
			if (cNode != null)
			{
				TotallerTreeNode groupNode = cNode.GroupNode;
				int numberOfLoadedSubgroups = groupNode.getNumberOfLoadedSubgroups();
				for (int i = 0; i < numberOfLoadedSubgroups; i++)
				{
					GroupNodeControl groupNodeControl = new GroupNodeControl(groupNode.getNthSubgroup(i));
					this.setNodeImage(ref groupNodeControl);
					cNode.Nodes.Add(groupNodeControl);
					this.AddNodes(groupNodeControl);
				}
				if (groupNode.NodeExpanded)
				{
					cNode.Expand();
				}
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00010D6C File Offset: 0x0000FD6C
		private void RemoveAll()
		{
			this.noEvent = true;
			base.Nodes.Clear();
			this.noEvent = false;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00010D89 File Offset: 0x0000FD89
		protected override void OnAfterExpand(TreeViewEventArgs e)
		{
			this.nodeExpanded(e, false);
			base.OnAfterExpand(e);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00010D9D File Offset: 0x0000FD9D
		protected override void OnAfterCollapse(TreeViewEventArgs e)
		{
			this.nodeExpanded(e, true);
			base.OnAfterCollapse(e);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00010DB4 File Offset: 0x0000FDB4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.noEvent)
			{
				base.OnMouseDown(e);
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00010DDC File Offset: 0x0000FDDC
		protected override void OnAfterSelect(TreeViewEventArgs e)
		{
			if (!this.noEvent)
			{
				base.OnAfterSelect(e);
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00010E04 File Offset: 0x0000FE04
		private void nodeExpanded(TreeViewEventArgs e, bool expanded)
		{
			if (!this.noEvent)
			{
				GroupNodeControl groupNodeControl = (GroupNodeControl)e.Node;
				TotallerTreeNode groupNode = groupNodeControl.GroupNode;
				groupNode.NodeExpanded = expanded;
			}
		}

		// Token: 0x040000DC RID: 220
		private bool noEvent = false;

		// Token: 0x040000DD RID: 221
		private GroupNodeControl rootNode = null;

		// Token: 0x040000DE RID: 222
		private Font m_fontTreeView = null;
	}
}
