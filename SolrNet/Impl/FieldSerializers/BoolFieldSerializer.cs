using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000BF RID: 191
	public class BoolFieldSerializer : AbstractFieldSerializer<bool>
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x0000E090 File Offset: 0x0000C290
		public string SerializeBool(bool o)
		{
			return o.ToString().ToLowerInvariant();
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0000E208 File Offset: 0x0000C408
		public override IEnumerable<PropertyNode> Parse(bool obj)
		{
			yield return new PropertyNode
			{
				FieldValue = this.SerializeBool(obj)
			};
			yield break;
		}
	}
}
