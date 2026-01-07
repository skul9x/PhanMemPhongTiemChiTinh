using System;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Collections
{
	// Token: 0x0200000E RID: 14
	public class WindowDetailCollection : CollectionWithEvents
	{
		// Token: 0x06000087 RID: 135 RVA: 0x000034C0 File Offset: 0x000024C0
		public WindowDetail Add(WindowDetail value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000034E0 File Offset: 0x000024E0
		public void AddRange(WindowDetail[] values)
		{
			foreach (WindowDetail value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003509 File Offset: 0x00002509
		public void Remove(WindowDetail value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003517 File Offset: 0x00002517
		public void Insert(int index, WindowDetail value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003528 File Offset: 0x00002528
		public bool Contains(WindowDetail value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000015 RID: 21
		public WindowDetail this[int index]
		{
			get
			{
				return base.List[index] as WindowDetail;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000356C File Offset: 0x0000256C
		public int IndexOf(WindowDetail value)
		{
			return base.List.IndexOf(value);
		}
	}
}
