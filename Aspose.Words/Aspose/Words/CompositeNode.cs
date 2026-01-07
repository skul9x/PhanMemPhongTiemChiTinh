using System;
using System.Collections;
using System.Text;
using System.Xml.XPath;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x0200001E RID: 30
	public abstract class CompositeNode : Node, IEnumerable, IXPathNavigable
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00004338 File Offset: 0x00002538
		protected CompositeNode()
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00004340 File Offset: 0x00002540
		protected CompositeNode(DocumentBase doc) : base(doc)
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000434C File Offset: 0x0000254C
		public override bool IsComposite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00004350 File Offset: 0x00002550
		public bool HasChildNodes
		{
			get
			{
				return this.LastChild != null;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00004360 File Offset: 0x00002560
		internal bool p000616
		{
			get
			{
				return this.HasChildNodes && this.FirstChild == this.LastChild;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000437C File Offset: 0x0000257C
		public NodeCollection ChildNodes
		{
			get
			{
				return this.GetChildNodes(NodeType.Any, false);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00004388 File Offset: 0x00002588
		public Node FirstChild
		{
			get
			{
				if (this.LastChild == null)
				{
					return null;
				}
				return this.LastChild.p0002ff;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000043A0 File Offset: 0x000025A0
		public Node LastChild
		{
			get
			{
				return this.f001ef8;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000043A8 File Offset: 0x000025A8
		public int Count
		{
			get
			{
				int num = 0;
				for (Node node = this.FirstChild; node != null; node = node.NextSibling)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000043D0 File Offset: 0x000025D0
		public override Node Clone(bool isCloneChildren)
		{
			CompositeNode compositeNode = (CompositeNode)base.Clone(isCloneChildren);
			compositeNode.f001ef8 = null;
			if (isCloneChildren)
			{
				for (Node node = this.FirstChild; node != null; node = node.NextSibling)
				{
					compositeNode.m001367(node.Clone(true));
				}
			}
			return compositeNode;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004418 File Offset: 0x00002618
		public override string GetText()
		{
			StringBuilder stringBuilder = this.m001370();
			stringBuilder.Append(this.m00136e());
			return stringBuilder.ToString();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004440 File Offset: 0x00002640
		public NodeCollection GetChildNodes(NodeType nodeType, bool isDeep)
		{
			return this.GetChildNodes(nodeType, isDeep, true);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000444C File Offset: 0x0000264C
		public NodeCollection GetChildNodes(NodeType nodeType, bool isDeep, bool isLive)
		{
			return new NodeCollection(this, nodeType, isDeep, isLive);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004458 File Offset: 0x00002658
		public Node GetChild(NodeType nodeType, int index, bool isDeep)
		{
			if (index >= 0 && !isDeep)
			{
				int num = index + 1;
				for (Node node = this.FirstChild; node != null; node = node.NextSibling)
				{
					if (node.NodeType == nodeType || nodeType == NodeType.Any)
					{
						num--;
					}
					if (num == 0)
					{
						return node;
					}
				}
				return null;
			}
			NodeCollection childNodes = this.GetChildNodes(nodeType, isDeep, false);
			return childNodes[index];
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000044B0 File Offset: 0x000026B0
		public NodeList SelectNodes(string xpath)
		{
			XPathNavigator xpathNavigator = new c000224(this);
			return new NodeList(xpathNavigator.Select(xpath));
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000044D0 File Offset: 0x000026D0
		public Node SelectSingleNode(string xpath)
		{
			XPathNavigator xpathNavigator = new c000224(this);
			XPathNodeIterator xpathNodeIterator = xpathNavigator.Select(xpath);
			if (xpathNodeIterator.MoveNext())
			{
				c000224 c = (c000224)xpathNodeIterator.Current;
				return c.p00018a;
			}
			return null;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00004508 File Offset: 0x00002708
		public IEnumerator GetEnumerator()
		{
			return new c00006b(this);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00004510 File Offset: 0x00002710
		public Node AppendChild(Node newChild)
		{
			return this.InsertAfter(newChild, this.LastChild);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00004520 File Offset: 0x00002720
		public Node PrependChild(Node newChild)
		{
			return this.InsertBefore(newChild, this.FirstChild);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00004530 File Offset: 0x00002730
		public Node InsertAfter(Node newChild, Node refChild)
		{
			return this.m00006f(newChild, refChild, true);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000453C File Offset: 0x0000273C
		public Node InsertBefore(Node newChild, Node refChild)
		{
			return this.m00006f(newChild, refChild, false);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00004548 File Offset: 0x00002748
		public Node RemoveChild(Node oldChild)
		{
			if (oldChild == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			if (oldChild.ParentNode != this)
			{
				throw new ArgumentException(string.Intern("This node is not a parent of the oldChild node."));
			}
			DocumentBase document = base.Document;
			NodeChangedEventArgs nodeChangedEventArgs = document.m001373(oldChild, this, null, NodeChangedAction.Remove);
			if (nodeChangedEventArgs != null)
			{
				document.m001374(nodeChangedEventArgs);
			}
			if (oldChild == this.FirstChild)
			{
				if (this.LastChild.p0002ff == this.LastChild)
				{
					this.f001ef8 = null;
				}
				else
				{
					this.LastChild.p0002ff = oldChild.p0002ff;
				}
			}
			else
			{
				Node previousSibling = oldChild.PreviousSibling;
				previousSibling.p0002ff = oldChild.p0002ff;
				if (oldChild == this.LastChild)
				{
					this.f001ef8 = previousSibling;
				}
			}
			oldChild.p0002ff = null;
			oldChild.m000c35(null);
			if (nodeChangedEventArgs != null)
			{
				document.m001375(nodeChangedEventArgs);
			}
			return oldChild;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00004610 File Offset: 0x00002810
		public void RemoveAllChildren()
		{
			CompositeNode.m00136c(this.FirstChild, null);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00004620 File Offset: 0x00002820
		internal Node m001367(Node p0)
		{
			if (this.LastChild == null)
			{
				p0.p0002ff = p0;
			}
			else
			{
				p0.p0002ff = this.LastChild.p0002ff;
				this.LastChild.p0002ff = p0;
			}
			this.f001ef8 = p0;
			p0.m000c35(this);
			return p0;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00004660 File Offset: 0x00002860
		internal void m000b8a(Node p0, Node p1, Node p2)
		{
			if (p1 != null && p1.ParentNode != p0.ParentNode)
			{
				throw new ArgumentException(string.Intern("The start and end nodes should have the same parent."));
			}
			Node nextSibling;
			for (Node node = p0; node != p1; node = nextSibling)
			{
				nextSibling = node.NextSibling;
				p2 = this.InsertAfter(node, p2);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000046AC File Offset: 0x000028AC
		public int IndexOf(Node child)
		{
			int num = 0;
			for (Node node = this.FirstChild; node != null; node = node.NextSibling)
			{
				if (node == child)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000046DC File Offset: 0x000028DC
		internal override Node m000c33(int p0)
		{
			int i = 0;
			int num = this.IndexOf(this.LastChild);
			while (i <= num)
			{
				int num2 = i + num >> 1;
				Node child = this.GetChild(NodeType.Any, num2, false);
				int num3 = child.m000c31();
				int num4 = num3 + child.m00075f();
				if (p0 < num3)
				{
					num = num2 - 1;
				}
				else
				{
					if (p0 < num4)
					{
						return child.m000c33(p0);
					}
					i = num2 + 1;
				}
			}
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00004740 File Offset: 0x00002940
		internal static string m001368(Node p0, CompositeNode p1, Node p2, CompositeNode p3)
		{
			CompositeNode.m00136d(p0, p1, p2, p3);
			StringBuilder stringBuilder = new StringBuilder();
			CompositeNode.m001369(p0, p1, p2, p3, true, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00004770 File Offset: 0x00002970
		private static bool m001369(Node p0, CompositeNode p1, Node p2, CompositeNode p3, bool p4, StringBuilder p5)
		{
			bool flag = p1 == p3;
			if (flag)
			{
				for (Node node = p0; node != null; node = CompositeNode.m00136a(node, p1))
				{
					if (node == p2)
					{
						break;
					}
					p5.Append(node.GetText());
				}
			}
			else
			{
				for (Node node2 = p0; node2 != null; node2 = CompositeNode.m00136a(node2, p1))
				{
					if (node2.IsComposite)
					{
						CompositeNode compositeNode = (CompositeNode)node2;
						if (CompositeNode.m001369(compositeNode.FirstChild, compositeNode, p2, p3, false, p5))
						{
							return true;
						}
					}
					else
					{
						p5.Append(node2.GetText());
					}
				}
				p5.Append(p1.m00136e());
				if (p4)
				{
					CompositeNode parentNode = p1.ParentNode;
					if (parentNode != null)
					{
						flag = CompositeNode.m001369(CompositeNode.m00136a(p1, parentNode), parentNode, p2, p3, true, p5);
					}
				}
			}
			return flag;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00004824 File Offset: 0x00002A24
		private static Node m00136a(Node p0, CompositeNode p1)
		{
			if (p0 != p1.LastChild)
			{
				return p0.p0002ff;
			}
			return null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00004838 File Offset: 0x00002A38
		internal static void m00136b(Node p0, CompositeNode p1, Node p2, CompositeNode p3, bool p4)
		{
			CompositeNode.m00136d(p0, p1, p2, p3);
			if (p1.ParentNode != p3.ParentNode)
			{
				throw new ArgumentException(string.Intern("Start and end node should have the same grand parent."));
			}
			if (p1 == p3)
			{
				CompositeNode.m00136c(p0, p2);
				return;
			}
			CompositeNode.m00136c(p0, null);
			CompositeNode.m00136c(p1.NextSibling, p3);
			CompositeNode.m00136c(p3.FirstChild, p2);
			if (p4)
			{
				p1.m000b8a(p3.FirstChild, null, p1.LastChild);
				p3.Remove();
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000048B8 File Offset: 0x00002AB8
		internal static void m00136c(Node p0, Node p1)
		{
			if (p1 != null && p1.ParentNode != p0.ParentNode)
			{
				throw new ArgumentException(string.Intern("Start and end nodes must have the same parent."));
			}
			Node nextSibling;
			for (Node node = p0; node != p1; node = nextSibling)
			{
				nextSibling = node.NextSibling;
				node.Remove();
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00004900 File Offset: 0x00002B00
		private static void m00136d(Node p0, Node p1, Node p2, Node p3)
		{
			if (p0 != null && p0.ParentNode != p1)
			{
				throw new ArgumentException(string.Intern("startParent should be the parent of the start node."));
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("startParent");
			}
			if (p2 != null && p2.ParentNode != p3)
			{
				throw new ArgumentException(string.Intern("endParent should be the parent of the end node."));
			}
			if (p3 == null)
			{
				throw new ArgumentNullException("endParent");
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00004968 File Offset: 0x00002B68
		internal override int m00075f()
		{
			int num = 0;
			for (Node node = this.FirstChild; node != null; node = node.NextSibling)
			{
				num += node.m00075f();
			}
			return num + this.m00136e().Length;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000049A4 File Offset: 0x00002BA4
		internal virtual string m00136e()
		{
			return string.Empty;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000049AC File Offset: 0x00002BAC
		internal string m00136f()
		{
			return this.m001370().ToString();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000049BC File Offset: 0x00002BBC
		private StringBuilder m001370()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (Node node = this.FirstChild; node != null; node = node.NextSibling)
			{
				stringBuilder.Append(node.GetText());
			}
			return stringBuilder;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000049F0 File Offset: 0x00002BF0
		protected bool m001371(DocumentVisitor p0)
		{
			Node nextSibling;
			for (Node node = this.FirstChild; node != null; node = nextSibling)
			{
				nextSibling = node.NextSibling;
				if (!node.Accept(p0))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000183 RID: 387
		protected abstract bool CanInsert(Node newChild, Node refChild, bool isAfter);

		// Token: 0x06000184 RID: 388 RVA: 0x00004A20 File Offset: 0x00002C20
		private Node m00006f(Node p0, Node p1, bool p2)
		{
			if (p1 != null && p1.ParentNode != this)
			{
				throw new ArgumentException(string.Intern("The reference node is not a child of this node."));
			}
			if (p0 == null)
			{
				throw new ArgumentNullException("newChild", string.Intern("Cannot insert a null node."));
			}
			if (p0 == this)
			{
				throw new ArgumentException(string.Intern("Cannot add a node to self."));
			}
			if (base.m000c37(p0))
			{
				throw new ArgumentException(string.Intern("The newChild is an ancestor of this node."));
			}
			DocumentBase document = base.Document;
			DocumentBase document2 = p0.Document;
			if (document2 != document)
			{
				throw new ArgumentException(string.Intern("The newChild was created from a different document than the one that created this node."));
			}
			if (p0.NodeType != NodeType.System && !this.CanInsert(p0, p1, p2))
			{
				throw new ArgumentException(string.Intern("Cannot insert a node of this type at this location."));
			}
			if (p0.ParentNode != null)
			{
				p0.ParentNode.RemoveChild(p0);
			}
			NodeChangedEventArgs nodeChangedEventArgs = document.m001373(p0, null, this, NodeChangedAction.Insert);
			if (nodeChangedEventArgs != null)
			{
				document.m001374(nodeChangedEventArgs);
			}
			if (this.LastChild == null)
			{
				p0.p0002ff = p0;
				this.f001ef8 = p0;
			}
			else if (p2)
			{
				if (p1 != null)
				{
					CompositeNode.m001372(p0, p1);
					if (p1 == this.LastChild)
					{
						this.f001ef8 = p0;
					}
				}
				else
				{
					CompositeNode.m001372(p0, this.LastChild);
				}
			}
			else if (p1 != null)
			{
				Node node = p1.PreviousSibling;
				if (node == null)
				{
					node = this.LastChild;
				}
				CompositeNode.m001372(p0, node);
			}
			else
			{
				CompositeNode.m001372(p0, this.LastChild);
				this.f001ef8 = p0;
			}
			p0.m000c35(this);
			if (nodeChangedEventArgs != null)
			{
				document.m001375(nodeChangedEventArgs);
			}
			return p0;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00004B94 File Offset: 0x00002D94
		private static void m001372(Node p0, Node p1)
		{
			p0.p0002ff = p1.p0002ff;
			p1.p0002ff = p0;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00004BAC File Offset: 0x00002DAC
		public XPathNavigator CreateNavigator()
		{
			return new c000224(this);
		}

		// Token: 0x040000BE RID: 190
		private Node f001ef8;
	}
}
