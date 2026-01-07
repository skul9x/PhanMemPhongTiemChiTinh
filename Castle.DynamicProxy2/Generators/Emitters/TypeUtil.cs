using System;
using System.Collections;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200003D RID: 61
	public abstract class TypeUtil
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00004EDC File Offset: 0x00003EDC
		public static Type[] Union(Type[] set1, Type[] set2)
		{
			ArrayList arrayList = new ArrayList();
			if (set1 != null)
			{
				arrayList.AddRange(set1);
			}
			if (set2 != null)
			{
				arrayList.AddRange(set2);
			}
			return (Type[])arrayList.ToArray(typeof(Type));
		}
	}
}
