using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x02000055 RID: 85
	public abstract class AbstractFieldSerializer<T> : ISolrFieldSerializer
	{
		// Token: 0x06000181 RID: 385
		public abstract IEnumerable<PropertyNode> Parse(T obj);

		// Token: 0x06000182 RID: 386 RVA: 0x00005218 File Offset: 0x00003418
		public bool CanHandleType(Type t)
		{
			return t == typeof(T);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000523C File Offset: 0x0000343C
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			return this.Parse((T)((object)obj));
		}
	}
}
