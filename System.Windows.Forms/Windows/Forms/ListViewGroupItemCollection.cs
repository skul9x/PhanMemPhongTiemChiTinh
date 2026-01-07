using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002D7 RID: 727
	internal class ListViewGroupItemCollection : ListView.ListViewItemCollection.IInnerList
	{
		// Token: 0x06002E13 RID: 11795 RVA: 0x000D1440 File Offset: 0x000CF640
		public ListViewGroupItemCollection(ListViewGroup group)
		{
			this.group = group;
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x000D144F File Offset: 0x000CF64F
		public int Count
		{
			get
			{
				return this.Items.Count;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000D145C File Offset: 0x000CF65C
		private ArrayList Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new ArrayList();
				}
				return this.items;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x000D1477 File Offset: 0x000CF677
		public bool OwnerIsVirtualListView
		{
			get
			{
				return this.group.ListView != null && this.group.ListView.VirtualMode;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x000D1498 File Offset: 0x000CF698
		public bool OwnerIsDesignMode
		{
			get
			{
				if (this.group.ListView != null)
				{
					ISite site = this.group.ListView.Site;
					return site != null && site.DesignMode;
				}
				return false;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		public ListViewItem this[int index]
		{
			get
			{
				return (ListViewItem)this.Items[index];
			}
			set
			{
				if (value != this.Items[index])
				{
					this.MoveToGroup((ListViewItem)this.Items[index], null);
					this.Items[index] = value;
					this.MoveToGroup((ListViewItem)this.Items[index], this.group);
				}
			}
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x000D1542 File Offset: 0x000CF742
		public ListViewItem Add(ListViewItem value)
		{
			this.CheckListViewItem(value);
			this.MoveToGroup(value, this.group);
			this.Items.Add(value);
			return value;
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x000D1568 File Offset: 0x000CF768
		public void AddRange(ListViewItem[] items)
		{
			for (int i = 0; i < items.Length; i++)
			{
				this.CheckListViewItem(items[i]);
			}
			this.Items.AddRange(items);
			for (int j = 0; j < items.Length; j++)
			{
				this.MoveToGroup(items[j], this.group);
			}
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x000D15B8 File Offset: 0x000CF7B8
		private void CheckListViewItem(ListViewItem item)
		{
			if (item.ListView != null && item.ListView != this.group.ListView)
			{
				throw new ArgumentException(SR.GetString("OnlyOneControl", new object[]
				{
					item.Text
				}), "item");
			}
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x000D1604 File Offset: 0x000CF804
		public void Clear()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this.MoveToGroup(this[i], null);
			}
			this.Items.Clear();
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x000D163B File Offset: 0x000CF83B
		public bool Contains(ListViewItem item)
		{
			return this.Items.Contains(item);
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000D1649 File Offset: 0x000CF849
		public void CopyTo(Array dest, int index)
		{
			this.Items.CopyTo(dest, index);
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000D1658 File Offset: 0x000CF858
		public IEnumerator GetEnumerator()
		{
			return this.Items.GetEnumerator();
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x000D1665 File Offset: 0x000CF865
		public int IndexOf(ListViewItem item)
		{
			return this.Items.IndexOf(item);
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000D1673 File Offset: 0x000CF873
		public ListViewItem Insert(int index, ListViewItem item)
		{
			this.CheckListViewItem(item);
			this.MoveToGroup(item, this.group);
			this.Items.Insert(index, item);
			return item;
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000D1698 File Offset: 0x000CF898
		private void MoveToGroup(ListViewItem item, ListViewGroup newGroup)
		{
			ListViewGroup listViewGroup = item.Group;
			if (listViewGroup != newGroup)
			{
				item.group = newGroup;
				if (listViewGroup != null)
				{
					listViewGroup.Items.Remove(item);
				}
				this.UpdateNativeListViewItem(item);
			}
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000D16CD File Offset: 0x000CF8CD
		public void Remove(ListViewItem item)
		{
			this.Items.Remove(item);
			if (item.group == this.group)
			{
				item.group = null;
				this.UpdateNativeListViewItem(item);
			}
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x000D16F7 File Offset: 0x000CF8F7
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000D1706 File Offset: 0x000CF906
		private void UpdateNativeListViewItem(ListViewItem item)
		{
			if (item.ListView != null && item.ListView.IsHandleCreated && !item.ListView.InsertingItemsNatively)
			{
				item.UpdateStateToListView(item.Index);
			}
		}

		// Token: 0x0400130C RID: 4876
		private ListViewGroup group;

		// Token: 0x0400130D RID: 4877
		private ArrayList items;
	}
}
