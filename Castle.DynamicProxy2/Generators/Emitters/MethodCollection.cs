using System;
using System.Collections;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000033 RID: 51
	public class MethodCollection : CollectionBase
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x0000442B File Offset: 0x0000342B
		public void Add(MethodEmitter method)
		{
			base.InnerList.Add(method);
		}
	}
}
