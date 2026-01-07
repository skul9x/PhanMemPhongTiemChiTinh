using System;
using System.Diagnostics;

namespace Aspose.Words
{
	// Token: 0x02000073 RID: 115
	public abstract class Node
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x0000F33C File Offset: 0x0000D53C
		protected Node()
		{
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0000F344 File Offset: 0x0000D544
		protected Node(DocumentBase doc)
		{
			this.m000c36(doc);
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000663 RID: 1635
		public abstract NodeType NodeType { get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0000F354 File Offset: 0x0000D554
		public CompositeNode ParentNode
		{
			get
			{
				if (this.f0015e8 == null)
				{
					return null;
				}
				if (this.f0015e8.NodeType == NodeType.Null)
				{
					return null;
				}
				return (CompositeNode)this.f0015e8;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0000F37C File Offset: 0x0000D57C
		public DocumentBase Document
		{
			[DebuggerStepThrough]
			get
			{
				DocumentBase documentBase = this as DocumentBase;
				if (documentBase != null)
				{
					return documentBase;
				}
				if (this.f0015e8 == null)
				{
					return null;
				}
				return this.f0015e8.Document;
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0000F3AC File Offset: 0x0000D5AC
		internal Document m000c30()
		{
			Document document = this.Document as Document;
			if (document == null)
			{
				throw new InvalidOperationException("This operation requires the node to be inside the main document.");
			}
			return document;
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0000F3D4 File Offset: 0x0000D5D4
		public Node PreviousSibling
		{
			get
			{
				CompositeNode parentNode = this.ParentNode;
				if (parentNode != null)
				{
					Node node = parentNode.FirstChild;
					while (node != null && node.NextSibling != this)
					{
						node = node.NextSibling;
					}
					return node;
				}
				return null;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0000F40C File Offset: 0x0000D60C
		public Node NextSibling
		{
			get
			{
				CompositeNode parentNode = this.ParentNode;
				if (parentNode != null && this != parentNode.LastChild)
				{
					return this.p0002ff;
				}
				return null;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000F434 File Offset: 0x0000D634
		public virtual bool IsComposite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0000F438 File Offset: 0x0000D638
		public Range Range
		{
			get
			{
				return new Range(this);
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0000F440 File Offset: 0x0000D640
		internal bool p0002fd
		{
			get
			{
				return this == this.ParentNode.LastChild;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0000F450 File Offset: 0x0000D650
		internal bool p0002fe
		{
			get
			{
				return this == this.ParentNode.FirstChild;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0000F460 File Offset: 0x0000D660
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0000F468 File Offset: 0x0000D668
		internal Node p0002ff
		{
			get
			{
				return this.f0015e9;
			}
			set
			{
				this.f0015e9 = value;
			}
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0000F474 File Offset: 0x0000D674
		internal int m000c31()
		{
			if (this.ParentNode == null)
			{
				return 0;
			}
			int num = 0;
			for (Node node = this.ParentNode.FirstChild; node != this; node = node.NextSibling)
			{
				num += node.m00075f();
			}
			return this.ParentNode.m000c31() + num;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0000F4BC File Offset: 0x0000D6BC
		internal int m000c32()
		{
			return this.m000c31() + this.m00075f();
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		internal bool m000066(int p0)
		{
			int num = this.m000c31();
			int num2 = num + this.m00075f();
			return p0 >= num && p0 < num2;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0000F4F4 File Offset: 0x0000D6F4
		internal virtual Node m000c33(int p0)
		{
			if (!this.m000066(p0))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0000F504 File Offset: 0x0000D704
		public virtual Node Clone(bool isCloneChildren)
		{
			Node node = (Node)base.MemberwiseClone();
			if (this.f0015e8 != null)
			{
				node.f0015e8 = this.Document.p000618;
			}
			node.f0015e9 = null;
			return node;
		}

		// Token: 0x06000674 RID: 1652
		public abstract bool Accept(DocumentVisitor visitor);

		// Token: 0x06000675 RID: 1653 RVA: 0x0000F540 File Offset: 0x0000D740
		protected static bool m000c34(VisitorAction p0)
		{
			switch (p0)
			{
			case VisitorAction.Continue:
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			default:
				throw new InvalidOperationException(string.Intern("Unknown visitor action."));
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0000F578 File Offset: 0x0000D778
		public virtual string GetText()
		{
			return string.Empty;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0000F580 File Offset: 0x0000D780
		public Node GetAncestor(Type ancestorType)
		{
			for (Node parentNode = this.ParentNode; parentNode != null; parentNode = parentNode.ParentNode)
			{
				if (parentNode.GetType() == ancestorType || parentNode.GetType().IsSubclassOf(ancestorType))
				{
					return parentNode;
				}
			}
			return null;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0000F5BC File Offset: 0x0000D7BC
		public Node GetAncestor(NodeType ancestorType)
		{
			for (Node parentNode = this.ParentNode; parentNode != null; parentNode = parentNode.ParentNode)
			{
				if (parentNode.NodeType == ancestorType)
				{
					return parentNode;
				}
			}
			return null;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0000F5E8 File Offset: 0x0000D7E8
		public void Remove()
		{
			if (this.ParentNode == null)
			{
				throw new InvalidOperationException(string.Intern("Cannot remove because there is no parent."));
			}
			this.ParentNode.RemoveChild(this);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0000F614 File Offset: 0x0000D814
		internal void m000c35(Node p0)
		{
			this.f0015e8 = ((p0 != null) ? p0 : this.Document.p000618);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0000F630 File Offset: 0x0000D830
		internal void m000c36(DocumentBase p0)
		{
			this.f0015e8 = ((p0 != null) ? p0.p000618 : null);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0000F644 File Offset: 0x0000D844
		internal bool m000c37(Node p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("node");
			}
			Node parentNode = this.ParentNode;
			while (parentNode != null && parentNode != this)
			{
				if (parentNode == p0)
				{
					return true;
				}
				parentNode = parentNode.ParentNode;
			}
			return false;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0000F680 File Offset: 0x0000D880
		internal virtual int m00075f()
		{
			return this.GetText().Length;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0000F690 File Offset: 0x0000D890
		public Node NextPreOrder(Node rootNode)
		{
			Node node = this.IsComposite ? ((CompositeNode)this).FirstChild : null;
			if (node == null)
			{
				node = this;
				while (node != null && node != rootNode && node.NextSibling == null)
				{
					node = node.ParentNode;
				}
				if (node != null && node != rootNode)
				{
					node = node.NextSibling;
				}
			}
			if (node == rootNode)
			{
				node = null;
			}
			return node;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
		public Node PreviousPreOrder(Node rootNode)
		{
			Node node;
			Node node2;
			for (node = this.PreviousSibling; node != null; node = node2)
			{
				node2 = (node.IsComposite ? ((CompositeNode)node).LastChild : null);
				if (node2 == null)
				{
					break;
				}
			}
			if (node == null)
			{
				node = this.ParentNode;
			}
			if (node == rootNode)
			{
				node = null;
			}
			return node;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0000F730 File Offset: 0x0000D930
		internal Node m000c38(NodeType p0)
		{
			Node nextSibling = this.NextSibling;
			while (nextSibling != null && p0 != nextSibling.NodeType)
			{
				nextSibling = nextSibling.NextSibling;
			}
			return nextSibling;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0000F75C File Offset: 0x0000D95C
		public string ToTxt()
		{
			return Aspose.Words.Document.m001409(this, SaveFormat.Text);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0000F768 File Offset: 0x0000D968
		[Conditional("ASPOSE_EDITOR")]
		internal static void m0006f5(bool p0, params object[] p1)
		{
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0000F76C File Offset: 0x0000D96C
		[Conditional("ASPOSE_EDITOR")]
		internal static void m0006f5(object p0, bool p1, params object[] p2)
		{
		}

		// Token: 0x040003CF RID: 975
		private Node f0015e8;

		// Token: 0x040003D0 RID: 976
		private Node f0015e9;
	}
}
