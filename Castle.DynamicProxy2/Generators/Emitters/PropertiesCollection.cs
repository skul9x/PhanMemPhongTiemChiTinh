using System;
using System.Collections;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000038 RID: 56
	public class PropertiesCollection : CollectionBase
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00004965 File Offset: 0x00003965
		public void Add(PropertyEmitter property)
		{
			base.InnerList.Add(property);
		}
	}
}
