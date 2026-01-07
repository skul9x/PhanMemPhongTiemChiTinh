using System;
using System.Collections;
using System.Xml.XPath;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x0200007A RID: 122
	public class NodeList : IEnumerable
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x0000FE40 File Offset: 0x0000E040
		internal NodeList(XPathNodeIterator iterator)
		{
			this.f0015f3 = iterator;
			this.f0015f4 = new ArrayList();
			this.f0015f5 = false;
		}

		// Token: 0x17000285 RID: 645
		public Node this[int index]
		{
			get
			{
				if (index < 0)
				{
					index = this.Count + index;
					if (index < 0)
					{
						return null;
					}
				}
				if (index >= this.f0015f4.Count)
				{
					this.m000c44(index);
				}
				if (index >= this.f0015f4.Count)
				{
					return null;
				}
				return (Node)this.f0015f4[index];
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0000FEBC File Offset: 0x0000E0BC
		public int Count
		{
			get
			{
				this.m000c44(int.MaxValue);
				return this.f0015f4.Count;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0000FED4 File Offset: 0x0000E0D4
		public Node[] ToArray()
		{
			Node[] array = new Node[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = this[i];
			}
			return array;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0000FF0C File Offset: 0x0000E10C
		public IEnumerator GetEnumerator()
		{
			return new NodeList.c00045f(this);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0000FF14 File Offset: 0x0000E114
		private void m000c44(int p0)
		{
			if (this.f0015f5)
			{
				return;
			}
			while (p0 >= this.f0015f4.Count)
			{
				if (!this.f0015f3.MoveNext())
				{
					this.f0015f5 = true;
					return;
				}
				c000224 c = (c000224)this.f0015f3.Current;
				Node p00018a = c.p00018a;
				if (p00018a != null)
				{
					this.f0015f4.Add(p00018a);
				}
			}
		}

		// Token: 0x040003E4 RID: 996
		private XPathNodeIterator f0015f3;

		// Token: 0x040003E5 RID: 997
		private ArrayList f0015f4;

		// Token: 0x040003E6 RID: 998
		private bool f0015f5;

		// Token: 0x0200007B RID: 123
		private class c00045f : IEnumerator
		{
			// Token: 0x060006B2 RID: 1714 RVA: 0x0000FF78 File Offset: 0x0000E178
			internal c00045f(NodeList nodes)
			{
				this.f0015f2 = nodes;
				this.Reset();
			}

			// Token: 0x17000287 RID: 647
			// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0000FF90 File Offset: 0x0000E190
			public object Current
			{
				get
				{
					return this.f001537;
				}
			}

			// Token: 0x060006B4 RID: 1716 RVA: 0x0000FF98 File Offset: 0x0000E198
			public bool MoveNext()
			{
				this.f000f49++;
				this.f0015f2.m000c44(this.f000f49 + 1);
				this.f001537 = this.f0015f2[this.f000f49];
				return this.f001537 != null;
			}

			// Token: 0x060006B5 RID: 1717 RVA: 0x0000FFEC File Offset: 0x0000E1EC
			public void Reset()
			{
				this.f000f49 = -1;
				this.f001537 = null;
			}

			// Token: 0x040003E7 RID: 999
			private NodeList f0015f2;

			// Token: 0x040003E8 RID: 1000
			private int f000f49;

			// Token: 0x040003E9 RID: 1001
			private Node f001537;
		}
	}
}
