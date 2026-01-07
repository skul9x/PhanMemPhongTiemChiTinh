using System;
using System.Collections.Generic;
using System.Globalization;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C1 RID: 193
	public class DateTimeFieldSerializer : AbstractFieldSerializer<DateTime>
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x0000E62C File Offset: 0x0000C82C
		public static string SerializeDate(DateTime dt)
		{
			return dt.ToString(DateTimeFieldSerializer.DateTimeFormat, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
		public override IEnumerable<PropertyNode> Parse(DateTime obj)
		{
			yield return new PropertyNode
			{
				FieldValue = DateTimeFieldSerializer.SerializeDate(obj)
			};
			yield break;
		}

		// Token: 0x04000192 RID: 402
		public static readonly string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.FFF'Z'";
	}
}
