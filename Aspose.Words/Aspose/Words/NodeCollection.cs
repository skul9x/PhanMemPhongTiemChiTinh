using System;
using System.Collections;

namespace Aspose.Words
{
	// Token: 0x02000077 RID: 119
	public class NodeCollection : IEnumerable, INodeCollection
	{
		// Token: 0x0600068D RID: 1677 RVA: 0x0000F7B8 File Offset: 0x0000D9B8
		internal NodeCollection(CompositeNode container, NodeType nodeType, bool isDeep, bool isLive)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			this.f000136 = container;
			this.f0000cf = container.Document;
			this.f0015ed = nodeType;
			this.f0015ee = isDeep;
			this.f0015ef = isLive;
			this.m00090b();
		}

		// Token: 0x17000281 RID: 641
		public Node this[int index]
		{
			get
			{
				this.m000c41();
				if (index < 0)
				{
					index = this.Count + index;
					if (index < 0)
					{
						return null;
					}
				}
				if (this.f0015f1 == index)
				{
					return this.f001537;
				}
				int p = index - this.f0015f1;
				Node node = this.m000c3b(this.f001537, p);
				if (node != null)
				{
					this.f0015f1 = index;
					this.f001537 = node;
				}
				return node;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0000F868 File Offset: 0x0000DA68
		public int Count
		{
			get
			{
				this.m000c41();
				if (this.f000f4f == -1)
				{
					this.f000f4f = 0;
					Node p = this.f000136;
					while ((p = this.m000c3a(p, true)) != null)
					{
						this.f000f4f++;
					}
				}
				return this.f000f4f;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0000F8B4 File Offset: 0x0000DAB4
		internal CompositeNode p000288
		{
			get
			{
				return this.f000136;
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public void Add(Node node)
		{
			if (this.f0015ee)
			{
				throw new NotSupportedException(string.Intern("Adding nodes is not yet supported for deep node collections."));
			}
			this.f000136.AppendChild(node);
			this.m00090b();
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0000F8EC File Offset: 0x0000DAEC
		public void Insert(int index, Node node)
		{
			if (this.f0015ee)
			{
				throw new NotSupportedException(string.Intern("Inserting nodes is not yet supported for deep node collections."));
			}
			this.f000136.InsertBefore(node, this[index]);
			this.m00090b();
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0000F924 File Offset: 0x0000DB24
		public void Remove(Node node)
		{
			node.Remove();
			this.m00090b();
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0000F934 File Offset: 0x0000DB34
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0000F944 File Offset: 0x0000DB44
		public void Clear()
		{
			for (int i = this.Count; i > 0; i--)
			{
				this.RemoveAt(0);
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0000F96C File Offset: 0x0000DB6C
		public bool Contains(Node node)
		{
			return this.IndexOf(node) != -1;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0000F97C File Offset: 0x0000DB7C
		public int IndexOf(Node node)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i] == node)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0000F9A8 File Offset: 0x0000DBA8
		public Node[] ToArray()
		{
			Node[] array = new Node[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = this[i];
			}
			return array;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
		public IEnumerator GetEnumerator()
		{
			return new NodeCollection.c00045c(this);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0000F9E8 File Offset: 0x0000DBE8
		private bool m000c39(Node p0)
		{
			return p0.NodeType == this.f0015ed || this.f0015ed == NodeType.Any;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0000FA04 File Offset: 0x0000DC04
		private Node m000c3a(Node p0, bool p1)
		{
			if (this.f0015ee)
			{
				do
				{
					if (p1)
					{
						p0 = this.m000c3f(p0);
					}
					else
					{
						p0 = this.m000c40(p0);
					}
					if (p0 == null)
					{
						break;
					}
				}
				while (!this.m000c39(p0));
			}
			else
			{
				do
				{
					if (p1)
					{
						p0 = this.m000c3d(p0);
					}
					else
					{
						p0 = this.m000c3e(p0);
					}
				}
				while (p0 != null && !this.m000c39(p0));
			}
			return p0;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0000FA64 File Offset: 0x0000DC64
		private Node m000c3b(Node p0, int p1)
		{
			bool p2 = p1 > 0;
			if (p1 < 0)
			{
				p1 = -p1;
			}
			Node node = p0;
			for (int i = 0; i < p1; i++)
			{
				node = this.m000c3a(node, p2);
				if (node == null)
				{
					return null;
				}
			}
			return node;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0000FA9C File Offset: 0x0000DC9C
		private Node m000c3c(Node p0)
		{
			this.m000c41();
			Node p = (p0 == null) ? this.f000136 : p0;
			return this.m000c3a(p, true);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
		private Node m000c3d(Node p0)
		{
			if (p0 != this.f000136)
			{
				return p0.NextSibling;
			}
			return this.f000136.FirstChild;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		private Node m000c3e(Node p0)
		{
			if (p0 != this.f000136)
			{
				return p0.PreviousSibling;
			}
			return this.f000136.LastChild;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0000FB04 File Offset: 0x0000DD04
		private Node m000c3f(Node p0)
		{
			return p0.NextPreOrder(this.f000136);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0000FB14 File Offset: 0x0000DD14
		private Node m000c40(Node p0)
		{
			return p0.PreviousPreOrder(this.f000136);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0000FB24 File Offset: 0x0000DD24
		private void m000c41()
		{
			if (!this.f0015ef)
			{
				return;
			}
			if (this.f0015f0 != this.f0000cf.p000617)
			{
				this.m00090b();
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0000FB48 File Offset: 0x0000DD48
		private void m00090b()
		{
			this.f0015f0 = this.f0000cf.p000617;
			this.f0015f1 = -1;
			this.f001537 = this.f000136;
			this.f000f4f = -1;
		}

		// Token: 0x040003D8 RID: 984
		private readonly CompositeNode f000136;

		// Token: 0x040003D9 RID: 985
		private readonly DocumentBase f0000cf;

		// Token: 0x040003DA RID: 986
		private readonly NodeType f0015ed;

		// Token: 0x040003DB RID: 987
		private readonly bool f0015ee;

		// Token: 0x040003DC RID: 988
		private readonly bool f0015ef;

		// Token: 0x040003DD RID: 989
		private int f0015f0;

		// Token: 0x040003DE RID: 990
		private int f0015f1;

		// Token: 0x040003DF RID: 991
		private Node f001537;

		// Token: 0x040003E0 RID: 992
		private int f000f4f;

		// Token: 0x02000078 RID: 120
		private class c00045c : IEnumerator
		{
			// Token: 0x060006A4 RID: 1700 RVA: 0x0000FB78 File Offset: 0x0000DD78
			internal c00045c(NodeCollection nodes)
			{
				this.f0015f2 = nodes;
				this.Reset();
			}

			// Token: 0x17000284 RID: 644
			// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0000FB90 File Offset: 0x0000DD90
			public object Current
			{
				get
				{
					return this.f001537;
				}
			}

			// Token: 0x060006A6 RID: 1702 RVA: 0x0000FB98 File Offset: 0x0000DD98
			public bool MoveNext()
			{
				this.f001537 = this.f0015f2.m000c3c(this.f001537);
				return this.f001537 != null;
			}

			// Token: 0x060006A7 RID: 1703 RVA: 0x0000FBC0 File Offset: 0x0000DDC0
			public void Reset()
			{
				this.f001537 = null;
			}

			// Token: 0x040003E1 RID: 993
			private readonly NodeCollection f0015f2;

			// Token: 0x040003E2 RID: 994
			private Node f001537;
		}
	}
}
