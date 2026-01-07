using System;
using System.Collections;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200005C RID: 92
	internal sealed class ItemCollection : CollectionBase
	{
		// Token: 0x06000375 RID: 885 RVA: 0x0001E170 File Offset: 0x0001C370
		public int Add(Item val)
		{
			return base.List.Add(val);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0001E18E File Offset: 0x0001C38E
		public new void Clear()
		{
			base.List.Clear();
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0001E1A0 File Offset: 0x0001C3A0
		public int IndexOf(Item val)
		{
			return base.List.IndexOf(val);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0001E1BE File Offset: 0x0001C3BE
		public void Insert(int index, Item val)
		{
			base.List.Insert(index, val);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0001E1CF File Offset: 0x0001C3CF
		public void Remove(Item val)
		{
			base.List.Remove(val);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001E1DF File Offset: 0x0001C3DF
		public new void RemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001E1F0 File Offset: 0x0001C3F0
		public void Replace(Item oldItem, Item newItem)
		{
			int index = this.IndexOf(oldItem);
			this.RemoveAt(index);
			this.Insert(index, newItem);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0001E218 File Offset: 0x0001C418
		public bool Contains(Item val)
		{
			return base.List.Contains(val);
		}

		// Token: 0x17000056 RID: 86
		public Item this[int index]
		{
			get
			{
				return (Item)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}
	}
}
