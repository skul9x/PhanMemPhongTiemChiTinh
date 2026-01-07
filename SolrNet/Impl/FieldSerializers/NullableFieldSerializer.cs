using System;
using System.Collections.Generic;
using SolrNet.Utils;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C5 RID: 197
	public class NullableFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
		public NullableFieldSerializer(ISolrFieldSerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000EF08 File Offset: 0x0000D108
		public bool CanHandleType(Type t)
		{
			return this.serializer.CanHandleType(t) || this.serializer.CanHandleType(TypeHelper.GetUnderlyingNullableType(t));
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000F168 File Offset: 0x0000D368
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				foreach (PropertyNode i in this.serializer.Serialize(obj))
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x04000195 RID: 405
		private readonly ISolrFieldSerializer serializer;
	}
}
