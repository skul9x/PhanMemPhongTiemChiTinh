using System;
using System.Collections;
using System.Collections.Generic;
using SolrNet.Utils;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C4 RID: 196
	public class GenericDictionaryFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x0000EA68 File Offset: 0x0000CC68
		public GenericDictionaryFieldSerializer(ISolrFieldSerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000EA7C File Offset: 0x0000CC7C
		public bool CanHandleType(Type t)
		{
			return TypeHelper.IsGenericAssignableFrom(typeof(IDictionary<, >), t);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		public string KVKey(object kv)
		{
			return kv.GetType().GetProperty("Key").GetValue(kv, null).ToString();
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		public object KVValue(object kv)
		{
			return kv.GetType().GetProperty("Value").GetValue(kv, null);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000EECC File Offset: 0x0000D0CC
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				foreach (object de in ((IEnumerable)obj))
				{
					string name = this.KVKey(de);
					IEnumerable<PropertyNode> value = this.serializer.Serialize(this.KVValue(de));
					if (value == null)
					{
						yield return new PropertyNode
						{
							FieldNameSuffix = name
						};
					}
					else
					{
						foreach (PropertyNode v in value)
						{
							yield return new PropertyNode
							{
								FieldValue = v.FieldValue,
								FieldNameSuffix = name
							};
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x04000194 RID: 404
		private readonly ISolrFieldSerializer serializer;
	}
}
