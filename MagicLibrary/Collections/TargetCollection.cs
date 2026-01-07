using System;
using System.Drawing;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Collections
{
	// Token: 0x0200000C RID: 12
	public class TargetCollection : CollectionWithEvents
	{
		// Token: 0x06000076 RID: 118 RVA: 0x0000329C File Offset: 0x0000229C
		public Target Add(Target value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000032BC File Offset: 0x000022BC
		public void AddRange(Target[] values)
		{
			foreach (Target value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000032E5 File Offset: 0x000022E5
		public void Remove(Target value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000032F3 File Offset: 0x000022F3
		public void Insert(int index, Target value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003304 File Offset: 0x00002304
		public bool Contains(Target value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000013 RID: 19
		public Target this[int index]
		{
			get
			{
				return base.List[index] as Target;
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003348 File Offset: 0x00002348
		public int IndexOf(Target value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003368 File Offset: 0x00002368
		public Target Contains(Point pt)
		{
			foreach (object obj in base.List)
			{
				Target target = (Target)obj;
				if (target.HotRect.Contains(pt))
				{
					return target;
				}
			}
			return null;
		}
	}
}
