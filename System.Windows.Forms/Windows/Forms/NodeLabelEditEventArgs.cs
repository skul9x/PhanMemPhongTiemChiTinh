using System;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.TreeView.BeforeLabelEdit" /> and <see cref="E:System.Windows.Forms.TreeView.AfterLabelEdit" /> events.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000308 RID: 776
	public class NodeLabelEditEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.NodeLabelEditEventArgs" /> class for the specified <see cref="T:System.Windows.Forms.TreeNode" />.</summary>
		/// <param name="node">The tree node containing the text to edit. </param>
		// Token: 0x06003169 RID: 12649 RVA: 0x000DF60E File Offset: 0x000DD80E
		public NodeLabelEditEventArgs(TreeNode node)
		{
			this.node = node;
			this.label = null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.NodeLabelEditEventArgs" /> class for the specified <see cref="T:System.Windows.Forms.TreeNode" /> and the specified text with which to update the tree node label.</summary>
		/// <param name="node">The tree node containing the text to edit. </param>
		/// <param name="label">The new text to associate with the tree node. </param>
		// Token: 0x0600316A RID: 12650 RVA: 0x000DF624 File Offset: 0x000DD824
		public NodeLabelEditEventArgs(TreeNode node, string label)
		{
			this.node = node;
			this.label = label;
		}

		/// <summary>Gets or sets a value indicating whether the edit has been canceled.</summary>
		/// <returns>true if the edit has been canceled; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600316B RID: 12651 RVA: 0x000DF63A File Offset: 0x000DD83A
		// (set) Token: 0x0600316C RID: 12652 RVA: 0x000DF642 File Offset: 0x000DD842
		public bool CancelEdit
		{
			get
			{
				return this.cancelEdit;
			}
			set
			{
				this.cancelEdit = value;
			}
		}

		/// <summary>Gets the new text to associate with the tree node.</summary>
		/// <returns>The string value that represents the new <see cref="T:System.Windows.Forms.TreeNode" /> label or null if the user cancels the edit. </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x0600316D RID: 12653 RVA: 0x000DF64B File Offset: 0x000DD84B
		public string Label
		{
			get
			{
				return this.label;
			}
		}

		/// <summary>Gets the tree node containing the text to edit.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.TreeNode" /> that represents the tree node containing the text to edit.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x0600316E RID: 12654 RVA: 0x000DF653 File Offset: 0x000DD853
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x04001E1F RID: 7711
		private readonly string label;

		// Token: 0x04001E20 RID: 7712
		private readonly TreeNode node;

		// Token: 0x04001E21 RID: 7713
		private bool cancelEdit;
	}
}
