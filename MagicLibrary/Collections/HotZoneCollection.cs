using System;
using System.Drawing;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000006 RID: 6
	public class HotZoneCollection : CollectionWithEvents
	{
		// Token: 0x0600002A RID: 42 RVA: 0x000025BC File Offset: 0x000015BC
		public HotZone Add(HotZone value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000025DC File Offset: 0x000015DC
		public void AddRange(HotZone[] values)
		{
			foreach (HotZone value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002605 File Offset: 0x00001605
		public void Remove(HotZone value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002613 File Offset: 0x00001613
		public void Insert(int index, HotZone value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002624 File Offset: 0x00001624
		public bool Contains(HotZone value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000003 RID: 3
		public HotZone this[int index]
		{
			get
			{
				return base.List[index] as HotZone;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002668 File Offset: 0x00001668
		public int IndexOf(HotZone value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002688 File Offset: 0x00001688
		public HotZone Contains(Point pt)
		{
			foreach (object obj in base.List)
			{
				HotZone hotZone = (HotZone)obj;
				if (hotZone.HotArea.Contains(pt))
				{
					return hotZone;
				}
			}
			return null;
		}
	}
}
