using System;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000010 RID: 16
	public class ZoneCollection : CollectionWithEvents
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00003754 File Offset: 0x00002754
		public Zone Add(Zone value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003774 File Offset: 0x00002774
		public void AddRange(Zone[] values)
		{
			foreach (Zone value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000379D File Offset: 0x0000279D
		public void Remove(Zone value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000037AB File Offset: 0x000027AB
		public void Insert(int index, Zone value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000037BC File Offset: 0x000027BC
		public bool Contains(Zone value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000018 RID: 24
		public Zone this[int index]
		{
			get
			{
				return base.List[index] as Zone;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003800 File Offset: 0x00002800
		public int IndexOf(Zone value)
		{
			return base.List.IndexOf(value);
		}
	}
}
