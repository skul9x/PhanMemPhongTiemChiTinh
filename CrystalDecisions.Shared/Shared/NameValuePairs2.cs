using System;
using System.Collections;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000DD RID: 221
	[CLSCompliant(true)]
	public class NameValuePairs2 : ArrayList
	{
		// Token: 0x0600029E RID: 670 RVA: 0x000089F4 File Offset: 0x000079F4
		public NameValuePairs2()
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00008A0A File Offset: 0x00007A0A
		public NameValuePairs2(int iCapacity) : base(iCapacity)
		{
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00008A21 File Offset: 0x00007A21
		public NameValuePairs2(ICollection coll) : base(coll)
		{
			this.AddCollectionToHashtable(coll);
		}

		// Token: 0x17000077 RID: 119
		public override object this[int i]
		{
			get
			{
				return base[i];
			}
			set
			{
				base[i] = value;
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00008A68 File Offset: 0x00007A68
		public virtual object Lookup(object obj)
		{
			NameValuePair2 nameValuePair = this.m_Hashtable[obj] as NameValuePair2;
			return (nameValuePair != null) ? nameValuePair.Value : null;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00008A98 File Offset: 0x00007A98
		public virtual NameValuePair2 LookupNameValuePair(object key)
		{
			object obj = this.m_Hashtable[key];
			return obj as NameValuePair2;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00008AC0 File Offset: 0x00007AC0
		public virtual bool ContainsKey(object key)
		{
			return this.m_Hashtable.ContainsKey(key);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00008AE0 File Offset: 0x00007AE0
		public override object Clone()
		{
			return new NameValuePairs2(this);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00008AF8 File Offset: 0x00007AF8
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00008B10 File Offset: 0x00007B10
		public override int Capacity
		{
			get
			{
				return base.Capacity;
			}
			set
			{
				base.Capacity = value;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00008B1C File Offset: 0x00007B1C
		protected void AddItemToHashtable(object obj)
		{
			if (obj is NameValuePair2)
			{
				NameValuePair2 nameValuePair = obj as NameValuePair2;
				this.m_Hashtable[nameValuePair.Name] = nameValuePair;
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00008B58 File Offset: 0x00007B58
		protected void AddCollectionToHashtable(ICollection coll)
		{
			IEnumerator enumerator = coll.GetEnumerator();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				this.AddItemToHashtable(obj);
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00008B94 File Offset: 0x00007B94
		protected void RemoveItemFromHashtable(object obj)
		{
			if (obj is NameValuePair2)
			{
				NameValuePair2 nameValuePair = obj as NameValuePair2;
				this.m_Hashtable.Remove(nameValuePair.Name);
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00008BD0 File Offset: 0x00007BD0
		public virtual void Set(object key, object value)
		{
			NameValuePair2 nameValuePair = this.LookupNameValuePair(key);
			if (nameValuePair == null)
			{
				nameValuePair = new NameValuePair2(key, value);
				this.Add(nameValuePair);
			}
			else
			{
				nameValuePair.Value = value;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00008C0C File Offset: 0x00007C0C
		public override int Add(object value)
		{
			int num = base.Add(value);
			if (num >= 0)
			{
				this.AddItemToHashtable(value);
			}
			return num;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00008C39 File Offset: 0x00007C39
		public override void AddRange(ICollection c)
		{
			base.AddRange(c);
			this.AddCollectionToHashtable(c);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00008C4C File Offset: 0x00007C4C
		public override void Clear()
		{
			base.Clear();
			this.m_Hashtable.Clear();
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00008C62 File Offset: 0x00007C62
		public override void Insert(int index, object value)
		{
			base.Insert(index, value);
			this.AddItemToHashtable(value);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00008C78 File Offset: 0x00007C78
		public override void InsertRange(int index, ICollection c)
		{
			base.InsertRange(index, c);
			IEnumerator enumerator = c.GetEnumerator();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				this.AddItemToHashtable(obj);
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00008CBA File Offset: 0x00007CBA
		public override void Remove(object obj)
		{
			base.Remove(obj);
			this.RemoveItemFromHashtable(obj);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00008CD0 File Offset: 0x00007CD0
		public override void RemoveAt(int index)
		{
			object obj = this[index];
			base.RemoveAt(index);
			this.RemoveItemFromHashtable(obj);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00008CF8 File Offset: 0x00007CF8
		public override void RemoveRange(int index, int count)
		{
			int num = index + count - 1;
			for (int i = num; i >= index; i--)
			{
				object obj = this[index];
				this.RemoveItemFromHashtable(obj);
			}
			base.RemoveRange(index, count);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00008D3A File Offset: 0x00007D3A
		public override void SetRange(int index, ICollection c)
		{
			throw new CrystalReportsException();
		}

		// Token: 0x04000BC7 RID: 3015
		protected Hashtable m_Hashtable = new Hashtable();
	}
}
