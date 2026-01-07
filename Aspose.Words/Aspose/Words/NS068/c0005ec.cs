using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS068
{
	// Token: 0x02000575 RID: 1397
	[DefaultMember("Item")]
	internal abstract class c0005ec : c0005eb, IEnumerable
	{
		// Token: 0x0600357C RID: 13692 RVA: 0x00124E38 File Offset: 0x00123038
		public override void Accept(c0005ed visitor)
		{
			foreach (object obj in this.f001afa)
			{
				c0005eb c0005eb = (c0005eb)obj;
				c0005eb.Accept(visitor);
			}
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x00124E94 File Offset: 0x00123094
		public int m000063(c0005eb p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("node");
			}
			if (p0.p000212 != null)
			{
				throw new ArgumentException(string.Intern("Node already belongs to some other composite node."));
			}
			if (!this.CanInsert(p0))
			{
				throw new InvalidOperationException(string.Intern("Cannot insert a node of this type at this location."));
			}
			p0.p000212 = this;
			return this.f001afa.Add(p0);
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x00124EF8 File Offset: 0x001230F8
		public void m001073(c0005eb[] p0)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000063(p0[i]);
			}
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x00124F20 File Offset: 0x00123120
		protected virtual bool CanInsert(c0005eb node)
		{
			return node is c0005f5;
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06003580 RID: 13696 RVA: 0x00124F30 File Offset: 0x00123130
		public c0005eb p000013
		{
			get
			{
				return (c0005eb)this.f001afa[p0];
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06003581 RID: 13697 RVA: 0x00124F44 File Offset: 0x00123144
		public int p000006
		{
			get
			{
				return this.f001afa.Count;
			}
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x00124F54 File Offset: 0x00123154
		public IEnumerator GetEnumerator()
		{
			return this.f001afa.GetEnumerator();
		}

		// Token: 0x04002761 RID: 10081
		private readonly ArrayList f001afa = new ArrayList();
	}
}
