using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x02000074 RID: 116
	public class MoneyFieldSerializer : AbstractFieldSerializer<Money>
	{
		// Token: 0x0600027F RID: 639 RVA: 0x00006F0C File Offset: 0x0000510C
		public override IEnumerable<PropertyNode> Parse(Money obj)
		{
			yield return new PropertyNode
			{
				FieldValue = obj.ToString()
			};
			yield break;
		}
	}
}
