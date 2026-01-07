using System;
using System.Linq;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D2 RID: 210
	public class DateTimeRangeQuerySerializer : SingleTypeQuerySerializer<SolrQueryByRange<DateTime>>
	{
		// Token: 0x06000441 RID: 1089 RVA: 0x0000F6C1 File Offset: 0x0000D8C1
		public DateTimeRangeQuerySerializer(ISolrFieldSerializer fieldSerializer)
		{
			this.fieldSerializer = fieldSerializer;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000F6D4 File Offset: 0x0000D8D4
		public string SerializeSingle(object o)
		{
			return this.fieldSerializer.Serialize(o).First<PropertyNode>().FieldValue;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000F6FC File Offset: 0x0000D8FC
		public override string Serialize(SolrQueryByRange<DateTime> q)
		{
			return RangeQuerySerializer.BuildRange(q.FieldName, this.SerializeSingle(q.From), this.SerializeSingle(q.To), q.InclusiveFrom, q.InclusiveTo);
		}

		// Token: 0x0400019A RID: 410
		private readonly ISolrFieldSerializer fieldSerializer;
	}
}
