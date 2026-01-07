using System;
using System.Collections;
using System.Collections.Generic;
using SolrNet.Utils;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C0 RID: 192
	public class CollectionFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x0600040D RID: 1037 RVA: 0x0000E238 File Offset: 0x0000C438
		public CollectionFieldSerializer(ISolrFieldSerializer valueSerializer)
		{
			this.valueSerializer = valueSerializer;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000E24C File Offset: 0x0000C44C
		public bool CanHandleType(Type t)
		{
			return t != typeof(string) && typeof(IEnumerable).IsAssignableFrom(t) && !typeof(IDictionary).IsAssignableFrom(t) && !TypeHelper.IsGenericAssignableFrom(typeof(IDictionary<, >), t);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000E604 File Offset: 0x0000C804
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				foreach (object o in ((IEnumerable)obj))
				{
					IEnumerable<PropertyNode> e = this.valueSerializer.Serialize(o);
					if (e == null)
					{
						yield return new PropertyNode();
					}
					else
					{
						foreach (PropertyNode i in e)
						{
							yield return i;
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x04000191 RID: 401
		private readonly ISolrFieldSerializer valueSerializer;
	}
}
