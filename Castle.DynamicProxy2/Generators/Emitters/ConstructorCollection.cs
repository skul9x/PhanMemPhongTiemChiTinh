using System;
using System.Collections;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000029 RID: 41
	public class ConstructorCollection : CollectionBase
	{
		// Token: 0x060000AC RID: 172 RVA: 0x00003764 File Offset: 0x00002764
		public void Add(ConstructorEmitter constructor)
		{
			base.InnerList.Add(constructor);
		}

		// Token: 0x17000011 RID: 17
		public ConstructorEmitter this[int index]
		{
			get
			{
				return (ConstructorEmitter)base.InnerList[index];
			}
		}
	}
}
