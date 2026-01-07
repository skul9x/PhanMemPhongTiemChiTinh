using System;
using System.Collections;

namespace Castle.Core.Internal
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class LinkedList : IList, ICollection, IEnumerable
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000023FB File Offset: 0x000013FB
		public object Head
		{
			get
			{
				if (this.internalhead == null)
				{
					return null;
				}
				return this.internalhead.Value;
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002412 File Offset: 0x00001412
		public virtual void AddFirst(object value)
		{
			if (this.internalhead == null)
			{
				this.internalhead = new LinkNode(value);
			}
			else
			{
				this.internalhead = new LinkNode(value, this.internalhead, null);
			}
			this.internalcount++;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000244C File Offset: 0x0000144C
		public virtual int AddLast(object value)
		{
			if (this.internalhead == null)
			{
				this.internalhead = new LinkNode(value);
			}
			else
			{
				LinkNode linkNode = this.internalhead;
				LinkNode next;
				while ((next = linkNode.Next) != null)
				{
					linkNode = next;
				}
				linkNode.Next = new LinkNode(value, null, linkNode);
			}
			return this.internalcount++;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000024A4 File Offset: 0x000014A4
		public virtual int Add(object value)
		{
			if (this.internalhead == null)
			{
				this.internalhead = new LinkNode(value);
				this.internaltail = this.internalhead;
			}
			else
			{
				if (this.internaltail == null)
				{
					this.internaltail = this.internalhead;
					while (this.internaltail.Next != null)
					{
						this.internaltail = this.internaltail.Next;
					}
				}
				this.internaltail.Next = new LinkNode(value, null, this.internaltail);
				this.internaltail = this.internaltail.Next;
			}
			return this.internalcount++;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002544 File Offset: 0x00001544
		public bool Contains(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (object obj in this)
			{
				if (value.Equals(obj))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000025AC File Offset: 0x000015AC
		public void Clear()
		{
			this.internalhead = (this.internaltail = null);
			this.internalcount = 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000025D0 File Offset: 0x000015D0
		public virtual bool Replace(object old, object value)
		{
			for (LinkNode next = this.internalhead; next != null; next = next.Next)
			{
				if (next.Value.Equals(old))
				{
					next.Value = value;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002608 File Offset: 0x00001608
		public int IndexOf(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = -1;
			foreach (object obj in this)
			{
				num++;
				if (value.Equals(obj))
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002678 File Offset: 0x00001678
		public virtual void Insert(int index, object value)
		{
			if (index == 0)
			{
				this.AddFirst(value);
				return;
			}
			if (index == this.internalcount)
			{
				this.AddLast(value);
				return;
			}
			LinkNode node = this.GetNode(index);
			LinkNode linkNode = new LinkNode(value, node, node.Previous);
			node.Previous.Next = linkNode;
			node.Previous = linkNode;
			this.internalcount++;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000026DC File Offset: 0x000016DC
		private LinkNode GetNode(int index)
		{
			this.ValidateIndex(index);
			LinkNode next = this.internalhead;
			for (int i = 0; i < index; i++)
			{
				next = next.Next;
			}
			return next;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000270B File Offset: 0x0000170B
		private void ValidateIndex(int index)
		{
			if (index < 0 || index >= this.internalcount)
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002728 File Offset: 0x00001728
		public virtual void Remove(object value)
		{
			if (this.internalhead != null)
			{
				if (this.internalhead.Value.Equals(value))
				{
					if (this.internalhead == this.internaltail)
					{
						this.internaltail = null;
					}
					this.internalhead = this.internalhead.Next;
					this.internalcount--;
					return;
				}
				if (this.internaltail.Value.Equals(value))
				{
					this.internaltail.Previous.Next = null;
					this.internaltail = this.internaltail.Previous;
					this.internalcount--;
					return;
				}
				for (LinkNode next = this.internalhead.Next; next != null; next = next.Next)
				{
					if (next.Value.Equals(value))
					{
						next.Previous.Next = next.Next;
						next.Next.Previous = next.Previous;
						this.internalcount--;
						return;
					}
				}
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002823 File Offset: 0x00001823
		public virtual void RemoveAt(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000282A File Offset: 0x0000182A
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0000282D File Offset: 0x0000182D
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001D RID: 29
		public object this[int index]
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000283E File Offset: 0x0000183E
		public int Count
		{
			get
			{
				return this.internalcount;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002848 File Offset: 0x00001848
		public Array ToArray(Type type)
		{
			Array array = Array.CreateInstance(type, this.Count);
			int num = 0;
			foreach (object value in this)
			{
				array.SetValue(value, num++);
			}
			return array;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000028B0 File Offset: 0x000018B0
		public IEnumerator GetEnumerator()
		{
			return new LinkedListEnumerator(this.internalhead);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000028BD File Offset: 0x000018BD
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000028C4 File Offset: 0x000018C4
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000028C7 File Offset: 0x000018C7
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000017 RID: 23
		private LinkNode internalhead;

		// Token: 0x04000018 RID: 24
		private LinkNode internaltail;

		// Token: 0x04000019 RID: 25
		private int internalcount;
	}
}
