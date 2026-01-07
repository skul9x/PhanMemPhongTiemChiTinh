using System;
using System.Collections;

namespace Castle.MicroKernel.SubSystems.Naming
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	internal class TreeNode
	{
		// Token: 0x0600026B RID: 619 RVA: 0x000096AB File Offset: 0x000086AB
		public TreeNode(ComponentName compName, IHandler handler)
		{
			if (compName == null)
			{
				throw new ArgumentNullException("compName");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.compName = compName;
			this.handler = handler;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600026C RID: 620 RVA: 0x000096DD File Offset: 0x000086DD
		public ComponentName CompName
		{
			get
			{
				return this.compName;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600026D RID: 621 RVA: 0x000096E5 File Offset: 0x000086E5
		public IHandler Handler
		{
			get
			{
				return this.handler;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600026E RID: 622 RVA: 0x000096ED File Offset: 0x000086ED
		// (set) Token: 0x0600026F RID: 623 RVA: 0x000096F5 File Offset: 0x000086F5
		public TreeNode Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000270 RID: 624 RVA: 0x000096FE File Offset: 0x000086FE
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00009706 File Offset: 0x00008706
		public TreeNode Left
		{
			get
			{
				return this.left;
			}
			set
			{
				this.left = value;
				if (this.left != null)
				{
					this.left.Parent = this;
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00009723 File Offset: 0x00008723
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000972B File Offset: 0x0000872B
		public TreeNode Right
		{
			get
			{
				return this.right;
			}
			set
			{
				this.right = value;
				if (this.right != null)
				{
					this.right.Parent = this;
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00009748 File Offset: 0x00008748
		// (set) Token: 0x06000275 RID: 629 RVA: 0x00009750 File Offset: 0x00008750
		public TreeNode NextSibling
		{
			get
			{
				return this.nextSibling;
			}
			set
			{
				this.nextSibling = value;
				if (this.nextSibling != null)
				{
					this.nextSibling.PreviousSibling = this;
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000976D File Offset: 0x0000876D
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00009775 File Offset: 0x00008775
		public TreeNode PreviousSibling
		{
			get
			{
				return this.previousSibling;
			}
			set
			{
				this.previousSibling = value;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00009780 File Offset: 0x00008780
		public void AddSibling(TreeNode node)
		{
			if (this.NextSibling == null)
			{
				this.NextSibling = node;
				return;
			}
			TreeNode treeNode = this.NextSibling;
			while (treeNode.NextSibling != null)
			{
				treeNode = treeNode.NextSibling;
			}
			treeNode.NextSibling = node;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x000097BC File Offset: 0x000087BC
		public TreeNode FindBestMatch(ComponentName name)
		{
			if ("*".Equals(name.LiteralProperties))
			{
				return this;
			}
			if (name.LiteralProperties == null || name.LiteralProperties == string.Empty)
			{
				return this.FindWithEmptyProperties();
			}
			return this.FindBestMatchByProperties(name);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x000097FC File Offset: 0x000087FC
		private TreeNode FindWithEmptyProperties()
		{
			for (TreeNode treeNode = this; treeNode != null; treeNode = treeNode.NextSibling)
			{
				if (treeNode.CompName.LiteralProperties == null || treeNode.CompName.LiteralProperties == string.Empty)
				{
					return treeNode;
				}
			}
			return this;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00009840 File Offset: 0x00008840
		private TreeNode FindBestMatchByProperties(ComponentName name)
		{
			TreeNode treeNode;
			for (treeNode = this; treeNode != null; treeNode = treeNode.NextSibling)
			{
				bool flag = true;
				foreach (object obj in name.Properties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = treeNode.CompName.Properties[dictionaryEntry.Key] as string;
					if (text == null || !text.Equals(dictionaryEntry.Value))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			return treeNode;
		}

		// Token: 0x04000088 RID: 136
		private ComponentName compName;

		// Token: 0x04000089 RID: 137
		private IHandler handler;

		// Token: 0x0400008A RID: 138
		private TreeNode left;

		// Token: 0x0400008B RID: 139
		private TreeNode right;

		// Token: 0x0400008C RID: 140
		private TreeNode parent;

		// Token: 0x0400008D RID: 141
		private TreeNode nextSibling;

		// Token: 0x0400008E RID: 142
		private TreeNode previousSibling;
	}
}
