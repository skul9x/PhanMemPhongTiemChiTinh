using System;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Collections
{
	// Token: 0x0200000A RID: 10
	public class TabGroupBaseCollection : CollectionWithEvents
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00002FB0 File Offset: 0x00001FB0
		public TabGroupBase Add(TabGroupBase value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002FD0 File Offset: 0x00001FD0
		public void AddRange(TabGroupBase[] values)
		{
			foreach (TabGroupBase value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002FF9 File Offset: 0x00001FF9
		public void Remove(TabGroupBase value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003007 File Offset: 0x00002007
		public void Insert(int index, TabGroupBase value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003018 File Offset: 0x00002018
		public bool Contains(TabGroupBase value)
		{
			foreach (object obj in base.List)
			{
				string obj2 = (string)obj;
				if (value.Equals(obj2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003088 File Offset: 0x00002088
		public bool Contains(TabGroupBaseCollection values)
		{
			foreach (object obj in values)
			{
				TabGroupBase value = (TabGroupBase)obj;
				if (this.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000010 RID: 16
		public TabGroupBase this[int index]
		{
			get
			{
				return base.List[index] as TabGroupBase;
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003128 File Offset: 0x00002128
		public int IndexOf(TabGroupBase value)
		{
			return base.List.IndexOf(value);
		}
	}
}
