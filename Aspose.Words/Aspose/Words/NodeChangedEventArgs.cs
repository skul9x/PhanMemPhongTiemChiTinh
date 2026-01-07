using System;

namespace Aspose.Words
{
	// Token: 0x02000075 RID: 117
	public class NodeChangedEventArgs
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x0000F770 File Offset: 0x0000D970
		internal NodeChangedEventArgs(Node node, Node oldParent, Node newParent, NodeChangedAction action)
		{
			this.f000f46 = node;
			this.f0015ea = oldParent;
			this.f0015eb = newParent;
			this.f0015ec = action;
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0000F798 File Offset: 0x0000D998
		public Node Node
		{
			get
			{
				return this.f000f46;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0000F7A0 File Offset: 0x0000D9A0
		public Node OldParent
		{
			get
			{
				return this.f0015ea;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
		public Node NewParent
		{
			get
			{
				return this.f0015eb;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0000F7B0 File Offset: 0x0000D9B0
		public NodeChangedAction Action
		{
			get
			{
				return this.f0015ec;
			}
		}

		// Token: 0x040003D4 RID: 980
		private Node f000f46;

		// Token: 0x040003D5 RID: 981
		private Node f0015ea;

		// Token: 0x040003D6 RID: 982
		private Node f0015eb;

		// Token: 0x040003D7 RID: 983
		private NodeChangedAction f0015ec;
	}
}
