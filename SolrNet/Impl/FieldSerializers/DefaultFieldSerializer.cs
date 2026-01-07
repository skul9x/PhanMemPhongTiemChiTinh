using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C2 RID: 194
	public class DefaultFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x06000414 RID: 1044 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		public DefaultFieldSerializer()
		{
			this.serializer = new AggregateFieldSerializer(new ISolrFieldSerializer[]
			{
				new CollectionFieldSerializer(this),
				new GenericDictionaryFieldSerializer(this),
				new NullableFieldSerializer(new BoolFieldSerializer()),
				new NullableFieldSerializer(new DateTimeFieldSerializer()),
				new NullableFieldSerializer(new DateTimeOffsetFieldSerializer()),
				new MoneyFieldSerializer(),
				new FormattableFieldSerializer(),
				new TypeConvertingFieldSerializer()
			});
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000E858 File Offset: 0x0000CA58
		public bool CanHandleType(Type t)
		{
			return this.serializer.CanHandleType(t);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000E878 File Offset: 0x0000CA78
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			return this.serializer.Serialize(obj);
		}

		// Token: 0x04000193 RID: 403
		private readonly AggregateFieldSerializer serializer;
	}
}
