using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000006 RID: 6
	public class CollapseExpandResults<T>
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000022F8 File Offset: 0x000004F8
		public ICollection<Group<T>> Groups
		{
			get
			{
				return this.groups;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002310 File Offset: 0x00000510
		public CollapseExpandResults(ICollection<Group<T>> groups)
		{
			this.groups = groups;
		}

		// Token: 0x04000005 RID: 5
		private readonly ICollection<Group<T>> groups;
	}
}
