using System;
using System.Collections.Generic;
using System.Linq;
using SolrNet.Exceptions;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000BE RID: 190
	public class AggregateFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x0000DF85 File Offset: 0x0000C185
		public AggregateFieldSerializer(IEnumerable<ISolrFieldSerializer> serializers)
		{
			this.serializers = serializers;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		public bool CanHandleType(Type t)
		{
			return this.serializers.Any((ISolrFieldSerializer s) => s.CanHandleType(t));
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				Type type = obj.GetType();
				foreach (ISolrFieldSerializer solrFieldSerializer in this.serializers)
				{
					if (solrFieldSerializer.CanHandleType(type))
					{
						return solrFieldSerializer.Serialize(obj);
					}
				}
				throw new TypeNotSupportedException(string.Format("Couldn't serialize type '{0}'", type));
			}
			return null;
		}

		// Token: 0x04000190 RID: 400
		private readonly IEnumerable<ISolrFieldSerializer> serializers;
	}
}
