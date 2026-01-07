using System;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Collections
{
	// Token: 0x0200000B RID: 11
	public class TabPageCollection : CollectionWithEvents
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00003150 File Offset: 0x00002150
		public TabPage Add(TabPage value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003170 File Offset: 0x00002170
		public void AddRange(TabPage[] values)
		{
			foreach (TabPage value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003199 File Offset: 0x00002199
		public void Remove(TabPage value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000031A7 File Offset: 0x000021A7
		public void Insert(int index, TabPage value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000031B8 File Offset: 0x000021B8
		public bool Contains(TabPage value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000011 RID: 17
		public TabPage this[int index]
		{
			get
			{
				return base.List[index] as TabPage;
			}
		}

		// Token: 0x17000012 RID: 18
		public TabPage this[string title]
		{
			get
			{
				foreach (object obj in base.List)
				{
					TabPage tabPage = (TabPage)obj;
					if (tabPage.Title == title)
					{
						return tabPage;
					}
				}
				return null;
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003274 File Offset: 0x00002274
		public int IndexOf(TabPage value)
		{
			return base.List.IndexOf(value);
		}
	}
}
