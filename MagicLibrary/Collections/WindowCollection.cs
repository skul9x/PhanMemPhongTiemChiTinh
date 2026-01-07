using System;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Collections
{
	// Token: 0x0200000D RID: 13
	public class WindowCollection : CollectionWithEvents
	{
		// Token: 0x0600007F RID: 127 RVA: 0x000033EC File Offset: 0x000023EC
		public Window Add(Window value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000340C File Offset: 0x0000240C
		public void AddRange(Window[] values)
		{
			foreach (Window value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003435 File Offset: 0x00002435
		public void Remove(Window value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003443 File Offset: 0x00002443
		public void Insert(int index, Window value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003454 File Offset: 0x00002454
		public bool Contains(Window value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000014 RID: 20
		public Window this[int index]
		{
			get
			{
				return base.List[index] as Window;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003498 File Offset: 0x00002498
		public int IndexOf(Window value)
		{
			return base.List.IndexOf(value);
		}
	}
}
