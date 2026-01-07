using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.TreeView.NodeMouseHover" /> event. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000413 RID: 1043
	[ComVisible(true)]
	public class TreeNodeMouseHoverEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.TreeNodeMouseHoverEventArgs" /> class. </summary>
		/// <param name="node">The <see cref="T:System.Windows.Forms.TreeNode" /> the mouse pointer is currently resting on.</param>
		// Token: 0x060048EC RID: 18668 RVA: 0x0013308E File Offset: 0x0013128E
		public TreeNodeMouseHoverEventArgs(TreeNode node)
		{
			this.node = node;
		}

		/// <summary>Gets the node the mouse pointer is currently resting on.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.TreeNode" /> the mouse pointer is currently resting on.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x060048ED RID: 18669 RVA: 0x0013309D File Offset: 0x0013129D
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x0400273C RID: 10044
		private readonly TreeNode node;
	}
}
