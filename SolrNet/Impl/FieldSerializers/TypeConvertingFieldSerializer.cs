using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C7 RID: 199
	public class TypeConvertingFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x0000F338 File Offset: 0x0000D538
		public bool CanHandleType(Type t)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(t);
			return converter.CanConvertTo(typeof(string));
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(obj.GetType());
				yield return new PropertyNode
				{
					FieldValue = converter.ConvertToInvariantString(obj)
				};
			}
			yield break;
		}
	}
}
