using System;
using System.Collections.Generic;
using System.Globalization;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x02000056 RID: 86
	public class DateTimeOffsetFieldSerializer : AbstractFieldSerializer<DateTimeOffset>
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00005264 File Offset: 0x00003464
		public static string Serialize(DateTimeOffset dt)
		{
			return dt.ToUniversalTime().ToString(DateTimeFieldSerializer.DateTimeFormat, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000053E0 File Offset: 0x000035E0
		public override IEnumerable<PropertyNode> Parse(DateTimeOffset obj)
		{
			yield return new PropertyNode
			{
				FieldValue = DateTimeOffsetFieldSerializer.Serialize(obj)
			};
			yield break;
		}
	}
}
