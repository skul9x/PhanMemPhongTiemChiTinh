using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C6 RID: 198
	public class ToStringFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x06000422 RID: 1058 RVA: 0x0000F190 File Offset: 0x0000D390
		public bool CanHandleType(Type t)
		{
			return true;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000F308 File Offset: 0x0000D508
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				yield return new PropertyNode
				{
					FieldValue = obj.ToString()
				};
			}
			yield break;
		}
	}
}
