using System;
using System.Collections;

namespace Castle.MicroKernel.SubSystems.Naming
{
	// Token: 0x0200007F RID: 127
	[Serializable]
	public class BinaryTreeComponentName
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000926E File Offset: 0x0000826E
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00009278 File Offset: 0x00008278
		public IHandler[] Handlers
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				this.Visit(this.root, arrayList);
				return (IHandler[])arrayList.ToArray(typeof(IHandler));
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000092AD File Offset: 0x000082AD
		public bool Contains(ComponentName name)
		{
			return this.FindNode(name) != null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000092BC File Offset: 0x000082BC
		public void Remove(ComponentName name)
		{
			this.Remove(this.FindNode(name));
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000092CC File Offset: 0x000082CC
		public void Add(ComponentName name, IHandler handler)
		{
			if (this.root == null)
			{
				this.root = new TreeNode(name, handler);
				this.count++;
				return;
			}
			TreeNode treeNode = this.root;
			for (;;)
			{
				int num = string.Compare(treeNode.CompName.Service, name.Service);
				if (num < 0)
				{
					if (treeNode.Left == null)
					{
						break;
					}
					treeNode = treeNode.Left;
				}
				else
				{
					if (num <= 0)
					{
						goto IL_A4;
					}
					if (treeNode.Right == null)
					{
						goto IL_88;
					}
					treeNode = treeNode.Right;
				}
			}
			treeNode.Left = new TreeNode(name, handler);
			this.count++;
			return;
			IL_88:
			treeNode.Right = new TreeNode(name, handler);
			this.count++;
			return;
			IL_A4:
			treeNode.AddSibling(new TreeNode(name, handler));
			this.count++;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00009398 File Offset: 0x00008398
		public IHandler GetHandler(ComponentName name)
		{
			TreeNode treeNode = this.FindNode(name);
			if (treeNode == null)
			{
				return null;
			}
			return treeNode.Handler;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000093B8 File Offset: 0x000083B8
		public IHandler[] GetHandlers(ComponentName name)
		{
			TreeNode treeNode = this.FindNode(name);
			if (treeNode != null)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(treeNode.Handler);
				while (treeNode.NextSibling != null)
				{
					treeNode = treeNode.NextSibling.FindBestMatch(name);
					arrayList.Add(treeNode.Handler);
				}
				return (IHandler[])arrayList.ToArray(typeof(IHandler));
			}
			return null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00009420 File Offset: 0x00008420
		internal void Visit(TreeNode node, ArrayList list)
		{
			if (node == null)
			{
				return;
			}
			list.Add(node.Handler);
			if (node.Left != null)
			{
				this.Visit(node.Left, list);
			}
			if (node.Right != null)
			{
				this.Visit(node.Right, list);
			}
			while (node.NextSibling != null)
			{
				list.Add(node.NextSibling.Handler);
				node = node.NextSibling;
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000948C File Offset: 0x0000848C
		internal TreeNode FindNode(ComponentName name)
		{
			if (this.root == null)
			{
				return null;
			}
			TreeNode treeNode = this.root;
			for (;;)
			{
				int num = string.Compare(treeNode.CompName.Service, name.Service);
				if (num < 0)
				{
					if (treeNode.Left == null)
					{
						break;
					}
					treeNode = treeNode.Left;
				}
				else
				{
					if (num <= 0)
					{
						goto IL_56;
					}
					if (treeNode.Right == null)
					{
						goto IL_54;
					}
					treeNode = treeNode.Right;
				}
			}
			return null;
			IL_54:
			return null;
			IL_56:
			return treeNode.FindBestMatch(name);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000094F8 File Offset: 0x000084F8
		private void Remove(TreeNode node)
		{
			if (node == null)
			{
				return;
			}
			if (node.PreviousSibling == null)
			{
				if (node.NextSibling != null)
				{
					TreeNode nextSibling = node.NextSibling;
					nextSibling.PreviousSibling = null;
					this.PromoteNode(node, nextSibling);
				}
				else
				{
					this.RemoveBinaryTreeNode(node);
				}
			}
			else
			{
				node.PreviousSibling.NextSibling = node.NextSibling;
			}
			this.count--;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000955C File Offset: 0x0000855C
		private TreeNode FindSuccessor(TreeNode node)
		{
			TreeNode treeNode = node.Left;
			if (treeNode != null)
			{
				while (treeNode.Right != null)
				{
					treeNode = treeNode.Right;
				}
			}
			return treeNode;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00009588 File Offset: 0x00008588
		private void PromoteNode(TreeNode oldNode, TreeNode promoted)
		{
			if (promoted.Right != null || promoted.Left != null)
			{
				throw new InvalidOperationException("promoted node can not have child nodes, remove node from tree before promoting");
			}
			promoted.Right = oldNode.Right;
			promoted.Left = oldNode.Left;
			if (this.root == oldNode)
			{
				this.root = promoted;
				return;
			}
			this.ReplaceNode(oldNode, promoted);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x000095E4 File Offset: 0x000085E4
		private void ReplaceNode(TreeNode oldNode, TreeNode newNode)
		{
			TreeNode parent = oldNode.Parent;
			if (parent == null)
			{
				this.root = newNode;
				return;
			}
			if (parent.Right == oldNode)
			{
				parent.Right = newNode;
				return;
			}
			if (parent.Left == oldNode)
			{
				parent.Left = newNode;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009624 File Offset: 0x00008624
		private void RemoveBinaryTreeNode(TreeNode node)
		{
			if (node.Left != null && node.Right != null)
			{
				TreeNode treeNode = this.FindSuccessor(node);
				this.RemoveBinaryTreeNode(treeNode);
				this.PromoteNode(node, treeNode);
				return;
			}
			if (node.Left == null && node.Right == null)
			{
				this.ReplaceNode(node, null);
				return;
			}
			if (node.Left != null)
			{
				this.ReplaceNode(node, node.Left);
				node.Left = null;
				return;
			}
			if (node.Right != null)
			{
				this.ReplaceNode(node, node.Right);
				node.Right = null;
			}
		}

		// Token: 0x04000086 RID: 134
		private TreeNode root;

		// Token: 0x04000087 RID: 135
		private int count;
	}
}
