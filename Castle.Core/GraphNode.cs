using System;
using System.Collections;

namespace Castle.Core
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class GraphNode : MarshalByRefObject, IVertex
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002272 File Offset: 0x00001272
		public IVertex[] Adjacencies
		{
			get
			{
				return this.Dependents;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000227A File Offset: 0x0000127A
		public void AddDependent(GraphNode node)
		{
			this.Outgoing.Add(node);
			node.Incoming.Add(this);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002296 File Offset: 0x00001296
		private ArrayList Incoming
		{
			get
			{
				if (this.incoming == null)
				{
					this.incoming = new ArrayList();
				}
				return this.incoming;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000022B1 File Offset: 0x000012B1
		private ArrayList Outgoing
		{
			get
			{
				if (this.outgoing == null)
				{
					this.outgoing = new ArrayList();
				}
				return this.outgoing;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000022CC File Offset: 0x000012CC
		public GraphNode[] Dependers
		{
			get
			{
				if (this.incoming == null)
				{
					return new GraphNode[0];
				}
				return (GraphNode[])this.incoming.ToArray(typeof(GraphNode));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000022F7 File Offset: 0x000012F7
		public GraphNode[] Dependents
		{
			get
			{
				if (this.outgoing == null)
				{
					return new GraphNode[0];
				}
				return (GraphNode[])this.outgoing.ToArray(typeof(GraphNode));
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002322 File Offset: 0x00001322
		public void RemoveDepender(GraphNode depender)
		{
			this.Incoming.Remove(depender);
			depender.RemoveDependent(this);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002337 File Offset: 0x00001337
		private void RemoveDependent(GraphNode graphNode)
		{
			this.Outgoing.Remove(graphNode);
		}

		// Token: 0x0400000E RID: 14
		private ArrayList incoming;

		// Token: 0x0400000F RID: 15
		private ArrayList outgoing;
	}
}
