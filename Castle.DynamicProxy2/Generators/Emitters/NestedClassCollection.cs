using System;
using System.Collections;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000035 RID: 53
	public class NestedClassCollection : CollectionBase
	{
		// Token: 0x060000FA RID: 250 RVA: 0x00004685 File Offset: 0x00003685
		public void Add(NestedClassEmitter nested)
		{
			base.InnerList.Add(nested);
		}
	}
}
