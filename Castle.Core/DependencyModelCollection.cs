using System;
using System.Collections;

namespace Castle.Core
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class DependencyModelCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060001BB RID: 443 RVA: 0x00003E4C File Offset: 0x00002E4C
		public DependencyModelCollection()
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00003E54 File Offset: 0x00002E54
		public DependencyModelCollection(DependencyModelCollection dependencies)
		{
			base.InnerList.AddRange(dependencies);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00003E68 File Offset: 0x00002E68
		public DependencyModelCollection(DependencyModel[] dependencies)
		{
			base.InnerList.AddRange(dependencies);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00003E7C File Offset: 0x00002E7C
		public void Add(DependencyModel model)
		{
			base.InnerList.Add(model);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00003E8B File Offset: 0x00002E8B
		public void Remove(DependencyModel model)
		{
			base.InnerList.Remove(model);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00003E99 File Offset: 0x00002E99
		public void Clear()
		{
			base.InnerList.Clear();
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00003EA6 File Offset: 0x00002EA6
		public bool Contains(DependencyModel model)
		{
			return base.InnerList.Contains(model);
		}
	}
}
